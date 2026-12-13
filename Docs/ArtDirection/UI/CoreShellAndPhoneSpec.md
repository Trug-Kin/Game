# Module Handoff Spec — Core UI Shell, Navigation, HUD & Phone (`#19`–`#23`)

- **Issues liên quan:**
  - `#19` (`P2-008` — Navigation, Focus & Cancel)
  - `#20` (`P2-024` — Main Menu `S-01`)
  - `#21` (`P2-025` — Settings & Pause `S-02`/`S-03`)
  - `#22` (`P2-009` — HUD & Interaction Prompt `S-04`)
  - `#23` (`P2-012` — Phone 3 chức năng `S-05`)
- **SHA nền đối chiếu:** `origin/main` `7a673bf04cdf0e374c7b2e49908b50418e749cc0`
- **Owner sản phẩm:** `MeDoon33` (N2 — UI/UX & Audio)
- **Người nhận bàn giao:** `Trug-Kin` (N1 — logic C#, tích hợp scene & Merge Gatekeeper); phối hợp `anvodangiu` (Review `/Docs/ArtDirection/`)
- **Trạng thái thực tế:**
  - **Module Handoff Specification (`#19`–`#23`):** **`READY FOR N1 REVIEW`** (đối chiếu 100% mã nguồn C# thật trên `origin/main` `7a673bf`, không bịa API giả).
  - **Unity Editor Prefab GUI Authoring / Play Mode / Gamepad Hardware:** **`NOT RUN`** (chưa tạo `.prefab`/`.meta` trong `Assets/_Game/UI/Prefabs/`, giữ cả 5 Issue `#19`–`#23` ở trạng thái **`OPEN / PARTIAL`**).
- **Tuân thủ `UNITY EDITOR FIRST / SCRIPT LOGIC ONLY` (`PR #155`):** Mọi Canvas/Panel/Button/Slider/RectTransform/Navigation/UnityEvent phải được author thủ công trên **Unity Editor `6000.6.2f1` GUI** khi mở lock file.

---

## 1. `#19` (`P2-008`) — Navigation, Focus & Cancel Contract

### 1.1. Hiện trạng thật trên `origin/main` (`7a673bf`)
- `GameplaySessionHost.cs:135-144`:
  - `Esc`: nếu `Runtime.Modal != FullCaseModal.None` → gọi `Runtime.Cancel()`; ngược lại gọi `Runtime.SetPaused(!Runtime.Paused)`.
  - `P`: khi `!Runtime.Paused` và không đang nhập liệu (`!(Modal != None && TextInputFocused())`) → nếu `Modal != None` gọi `Runtime.Cancel()`, ngược lại `Runtime.SetModal(FullCaseModal.Inspect)`.
  - `F5` / `F6`: bị chặn khi `TextInputFocused() == true` (`L137-138`), và disk profile hiện khóa (`IO-OPEN-01`, `Host.Profile = null` tại `GameplayConfiguration.cs:65`).
- `GameplayConfiguration.cs:85-86`:
  - Khi `presenter.IsPresenting == true` (text menu Pause/Inspect/Conversation), `EventSystem.sendNavigationEvents = false` và xóa selection (`SetSelectedGameObject(null)`) để mũi tên `↑`/`↓` không xung đột với `InvestigationCasePresenter.Tick()`.
- `MechanismBoardUI.cs:48`, `HypothesisBoardUI.cs:53`, `ConclusionPanelUI.cs:32`:
  - Mỗi panel khi vừa mở (`opened`) đặt `EventSystem.SetSelectedGameObject(firstValidButton)`.

### 1.2. Hợp đồng Navigation, Focus & Cancel cho toàn bộ uGUI Production
1. **Stack đóng theo LIFO (`Cancel / Esc`):**
   - Lớp con trên cùng luôn đóng trước lớp cha:
     `ConfirmDialog / Sub-overlay (Transcript, Settings)` → `Panel hiện hành (Inspect / Inventory / Journal / Phone / Minigame)` → `World` (nếu đang ở World thì `Esc` bật `PauseMenu`).
   - Không có trường hợp một lần bấm `Esc` vừa đóng dialog con vừa bật Pause trong cùng frame.
2. **Focus Trap & Không có Dead Focus:**
   - Khi bất kỳ modal nào mở, focus bị khóa trong phạm vi modal đó (`Navigation = Explicit` hoặc vòng lặp nội bộ) — nhấn `Tab`/`Arrow`/`D-pad` không bao giờ nhảy sang nút bị ẩn hoặc ra ngoài modal.
   - **Quy tắc chống kẹt nút `Disabled`:** Bất cứ khi nào nút đang giữ `EventSystem.currentSelectedGameObject` chuyển sang `interactable = false` (ví dụ nút `Trang sau` ở trang cuối, `Ghi quan sát` sau khi `finalized`, hoặc `FinalizeButton` khi khóa), controller **phải** chuyển focus sang nút hợp lệ gần nhất trong cùng nhóm hoặc nút `Đóng`.
   - Khi đóng lớp con (ví dụ `Settings` trong `Pause`, hoặc `Transcript` trong `#24`), khôi phục focus về đúng nút đã mở lớp con đó.
3. **Chuyển đổi Chuột ↔ Bàn phím / Gamepad:**
   - Hover chuột không làm mất viền focus khi quay lại điều hướng bàn phím; cả 2 chế độ giữ đủ **7 trạng thái phi màu** (`Normal`, `Hover`, `Focus`, `Pressed`, `Selected`, `Disabled`, `Error`, viền Focus `>= 2 px` theo `#4`).
   - Khi di chuyển từ `InvestigationCasePresenter` (text) sang uGUI production (`#21`, `#24`, `#25`, `#26`), bật lại `EventSystem.sendNavigationEvents = true` thống nhất và bỏ nhánh `Up/Down` thủ công của text presenter.
   - Gamepad hardware navigation (`D-pad` / `A` / `B` / `LB` / `RB`) hiện **`NOT RUN`** (chờ kiểm thiết bị thật ở `#49`).

---

## 2. `#20` (`P2-024`) — Main Menu (`S-01`)

### 2.1. Hiện trạng thật trên `origin/main` (`7a673bf`)
- **`[D — PLANNED]`:** Chưa có Scene hoặc Panel `MainMenu` standalone trên `main`; `Investigation.unity` khởi chạy trực tiếp vào `GameplayConfiguration.Start()` → `office`.
- **Save/Load đĩa (`IO-OPEN-01`):** Vẫn **OPEN/KHÓA** (chưa có file lưu đĩa hợp lệ để nạp từ Main Menu).

### 2.2. Thiết kế màn hình & Hành vi nút (`Assets/_Game/UI/Prefabs/MainMenuPanel.prefab`)

| Nút (thứ tự Focus từ trên xuống) | Hành vi thiết kế | Trạng thái điều kiện | Lưu ý API / Canon |
|---|---|---|---|
| **1. `Bắt đầu điều tra`** *(mặc định Focus)* | Vào phiên mới (`office`), reset trạng thái RAM sạch, fade-out `MUS_01` nếu chuyển sang `workshop` | Luôn bật (`Enabled`) | Nối scene/session starter `[D — PLANNED N1]` |
| **2. `Tiếp tục`** | Nạp hồ sơ lưu gần nhất | **`Disabled` (khóa rõ với nhãn phụ `"Chưa hỗ trợ lưu đĩa"`)** chừng nào `IO-OPEN-01` còn OPEN | Tuyệt đối không giả vờ nút hoạt động hay đọc file rác |
| **3. `Cài đặt`** | Mở `SettingsPanel` (`#21`) đè lên Main Menu; đóng `Settings` trả focus về nút `Cài đặt` | Luôn bật | Dùng chung prefab `SettingsPanel.prefab` với Pause Menu |
| **4. `Hướng dẫn nhanh`** *(tùy chọn)* | Mở bản tóm tắt thao tác không spoiler từ `#41` (`PR #139`) | Luôn bật | Tuyệt đối không lộ nội dung vụ án |
| **5. `Thoát`** | Mở hộp xác nhận 2 nút (`Hủy` mặc định focus / `Thoát trò chơi`) rồi gọi `Application.Quit()` | Luôn bật (ở Editor ghi rõ hành vi dừng Play) | Chống bấm nhầm |

- **Thẩm mỹ & Âm thanh:** Bố cục trầm tĩnh phong cách hồ sơ/Đà Lạt tối giản (`#4`), phát `MUS_01` (`-18 dB`, fade-in `2.0 s`, `#46`) — tuyệt đối không dùng hình ảnh hay âm thanh kinh dị/giật gân.

---

## 3. `#21` (`P2-025`) — Settings & Pause Menu (`S-02`, `S-03`)

### 3.1. Hiện trạng thật trên `origin/main` (`7a673bf`)
- **Pause (`[A — IMPLEMENTED]`):** `GameplaySessionHost.cs:29, 35, 136` (`PauseChanged`, `IsPaused`, `Runtime.SetPaused`), `GameplayConfiguration.cs:116` (`Pause()`).
- **Chuyển địa điểm từ Pause (`[A — IMPLEMENTED]` `#83`):** `InvestigationCasePresenter.cs:54-59` đọc `Runtime.GetLocations()`, kiểm `config.Host.CanTransition(id, true)` và gọi `config.Host.TryTransition(id, true)` (giữ nguyên pose nếu cùng khu, tự resume khi travel hợp lệ, không thay đổi dữ liệu khi khu đang khóa).
- **Save/Load hiện có (`[A — RAM ONLY]`):** `GameplayConfiguration.cs:117-118` → `InvestigationPresentationAdapter.cs:154` gọi `CaptureRam()` / `RestoreRam()` (lưu bộ nhớ tạm RAM, **không ghi đĩa**).
- **Audio Mixer & Settings Persistence (`[D — PLANNED]`):** Chưa có `ConRoiAudioMixer.mixer` (`#42`) và chưa có settings store runtime.

### 3.2. Thiết kế `PauseMenuPanel.prefab` (`S-02`)
- **Kích hoạt:** Nhấn `Esc` khi `ActiveModal == None` → `PauseChanged(true)` → kích hoạt `TRN_03` Pause Snapshot (hạ `Ambience`/`Music` `-12 dB`, đóng băng `MEC_04` `L hồi`, giữ `UI 0 dB`).
- **2 cột chính:**
  - **Cột trái — Tác vụ phiên chơi:**
    1. `Tiếp tục` (mặc định Focus) → `Runtime.SetPaused(false)`.
    2. `Cài đặt` → mở `SettingsPanel` (`S-03`) đè lên Pause.
    3. `Lưu tạm RAM` / `Khôi phục RAM` *(gắn nhãn rõ **"Chỉ trong phiên (RAM)"** — không ghi nhãn gây hiểu nhầm là lưu ổ đĩa khi `IO-OPEN-01` còn OPEN)*.
    4. `Về màn hình chính` (mở hộp xác nhận cảnh báo dữ liệu RAM chưa lưu đĩa).
  - **Cột phải — Danh sách 10 Địa điểm (`#83` Transition Contract):**
    - Hiển thị danh sách 10 địa điểm qua `InvestigationPresentationText.Place(id)`:
      - Khu hiện tại: nhãn `[Đang ở đây]` (chọn lại không reset pose).
      - Khu đã mở (`CanTransition(id, true) == true`): bấm gọi `Host.TryTransition(id, true)`.
      - Khu đang khóa (`CanTransition(id, true) == false`): trạng thái `Disabled` phi màu `[Khóa]` + hiển thị gợi ý hợp lệ từ `InvestigationPresentationText.TravelHint(Runtime, id)` (không spoiler).

### 3.3. Thiết kế `SettingsPanel.prefab` (`S-03`)
- **Tab Âm thanh (khớp 100% 7 bus & exposed params của `#42` PR `#159`):**
  - 6 thanh trượt `0%–100%` (bước bàn phím `5%`, mapping logarit `20*log10(v)` xuống `-80 dB` khi `0%`):
    1. `Âm lượng tổng` → `MasterVolume`
    2. `Môi trường` → `AmbienceVolume`
    3. `Hiệu ứng & Cơ cấu` → `SfxMasterVolume` *(đồng bộ `SFX_Foley`, `SFX_Interaction`, `SFX_Mechanism`)*
    4. `Giao diện` → `UiVolume`
    5. `Nhạc nền` → `MusicVolume`
    6. `Hội thoại` → `DialogueVolume`
  - Công tắc **`Phụ đề tiếng Việt`** (mặc định `Bật` — bắt buộc luôn bật khi `#47` chưa thu voice) và **`Chú thích âm thanh (Audio Captions)`** (mặc định `Bật`, phục vụ `#48` & `GDD §10.6`).
- **Tab Hiển thị & Điều khiển (`PLANNED` nối N1):**
  - Độ phân giải (`1280×720`, `1920×1080`, `2560×1440`), Chế độ màn hình (`Fullscreen` / `Windowed`), Độ nhạy chuột (`DieuKhienGocNhin.mouseSensitivity`), Cỡ chữ UI (`Chuẩn` / `Lớn`).
- **Nút chân trang:** `Đặt lại mặc định` · `Áp dụng & Quay lại` (`Esc` đóng và trả focus về nút `Cài đặt`).

---

## 4. `#22` (`P2-009`) — HUD & Interaction Prompt (`S-04`)

### 4.1. Hiện trạng thật trên `origin/main` (`7a673bf`)
- `GameplayConfiguration.cs:26, 35, 75-81`:
  - `Header`: `"CON RỐI • " + Place(runtime.Location) + (Paused ? " / TẠM DỪNG" : "")`
  - `Goal`: `InvestigationPresentationText.Next(runtime)` (gợi ý bước đầu không spoiler)
  - `Prompt`: khi `Host.Focused != null` → `"E • " + Host.Focused.Label`, ngược lại hướng dẫn phím cơ bản.
  - `Footer`: thông báo trạng thái RAM + `Host.LastFeedback`.
  - `InteractionReticle`: bật khi `!open` (`Modal == None && !Paused`), ẩn khi có modal/pause.

### 4.2. Thiết kế `GameplayHudPanel.prefab` (`S-04`)
1. **Tâm ngắm (`InteractionReticle`):**
   - Trạng thái nghỉ (`Host.Focused == null`): chấm mảnh trung tính `4–6 px` (`#F2ECE4` alpha `0.65`) có viền tối mỏng `1 px` để nổi trên cả nền sáng ngoài trời lẫn nền tối trong xưởng.
   - Trạng thái ngắm trúng mục tiêu hợp lệ (`Host.Focused != null`, raycast `3.2 m` bỏ layer `29`/`30` & trigger): mở vòng mảnh + hiển thị `InteractionPromptPill` phía dưới tâm ngắm: **`[E] <Nhãn tiếng Việt>`** (lấy từ `Host.DescribeTarget(target)`, ví dụ `[E] Khám Vệt trượt trên gác`, `[E] Nói chuyện với Phương`, `[E] Đi tới Xưởng`).
   - Mục tiêu khóa: hiển thị icon khóa phi màu + thông điệp ngắn từ `Host.LastFeedback` (qua `InvestigationPresentationText.Present`).
2. **Góc trên trái — Địa điểm & Mục tiêu gọn (`LocationHeader` + `SubtleHintBanner`):**
   - Luôn chỉ hiển thị tên địa điểm tiếng Việt (`Văn phòng`, `Xưởng`, `Hồ`, ...) và một dòng gợi ý ngắn có thể ẩn/thu gọn (không choán quá `12%` diện tích màn hình).
3. **Góc dưới phải — Phím tắt gọn & Phản hồi (`ShortcutBar` + `FeedbackToast`):**
   - 3 phím gọn: `[P] Hồ sơ` · `[Esc] Tạm dừng / Địa điểm` · *(chỉ hiện `[Phone]` khi `#23` được triển khai)*.
   - `FeedbackToast`: hiển thị `Host.LastFeedback` (`4–5 s` tự mờ), kèm khu vực **`AudioCaptionBanner`** (căn giữa dưới, cách đáy `10%`, bật/tắt theo `#21`/`#48`, hiển thị tối đa 2 dòng `[Dây D căng]`, `[Chốt C nhả]`…).
4. **Quy tắc ẩn sạch:** Khi `ActiveModal != None || IsPaused`, ẩn `InteractionReticle` và `InteractionPromptPill`; giữ `AudioCaptionBanner` hoạt động được trong cả `T9` và `Inspect`. Không hiển thị `StableId`, tọa độ hay debug string trên HUD người chơi.

---

## 5. `#23` (`P2-012`) — Phone 3 chức năng (`S-05`)

### 5.1. Ranh giới bắt buộc & Hiện trạng thật trên `origin/main` (`7a673bf`)
- **Cảnh báo API (đã audit ở `#128` & `#141`):**
  - `InvestigationPresentationAdapter.cs:155`: `Command("Media")` chuyển `Session.page = "T10"` ở `FullCaseModal.Reconstruction` (**KHÔNG phải Phone!**).
  - Baseline hiện tại trên `main`: `phone` chỉ là world `InteractionTarget` mở `FullCaseModal.Inspect` với câu text: `"Điện thoại • liên lạc đã nghe và hồ sơ; không có đoạn quay sự cố."` (`InvestigationCasePresenter.cs:100`).
  - **Cấm tuyệt đối (`NARR-CLIP-01`):** Phone **KHÔNG** có tab/nút *"Đoạn quay / Video / Clip hiện trường"* (đã bị loại từ GDD v3.7).
- **Trạng thái API Phone UI `S-05`:** **`[D — PLANNED]`** (chưa có `FullCaseModal.Phone` hay event `OnPhoneOpened` / `OnPhoneClosed` / `OnPhoneNotification` trong C# `#13`).

### 5.2. Thiết kế 3 chức năng chuẩn của `PhoneOverlayPanel.prefab` (`S-05`)

| Tab Phone (3 chức năng) | Nội dung hiển thị | Nguồn dữ liệu hợp lệ | Ràng buộc chống spoiler |
|---|---|---|---|
| **1. Liên lạc (`Phương`)** | Gọi nhanh Phương để hỏi đầu mối chung hoặc xin quyền `test.samples` khi đã đủ điều kiện gặp Khải (`#36`/`#37`), hoặc xem lại các cuộc gọi đã nghe (`DLG_02` phụ đề TV + audio `PENDING #47`) | `Runtime.GetConversationTopics()` / `GetHeardStatements()` lọc `participantId == "npc.phuong"`, `Runtime.GetPermissions()` | Không tự mở khóa chủ đề bị chặn bởi `LockedTopic` (`InvestigationPresentationText.cs:29-35`); không thay thế điều kiện gặp mặt trực tiếp bắt buộc |
| **2. Tin nhắn & Đầu mối** | Danh sách tin nhắn ngắn nhận được từ Phương / thông báo mở khóa địa điểm / xác nhận quyền nhận mẫu | Sự kiện đã xảy ra từ `Runtime` (`HasPermission`, `CanTravel`, `HeardStatements`) | Chỉ hiện tin đã thực sự kích hoạt trong phiên; không hiện lịch sử tương lai hay tin giả |
| **3. Tóm tắt Hồ sơ nhanh** | Điểm nhanh tình trạng phiên hiện tại: địa điểm đang ở, số vật chứng đã thu/ghi, nhắc việc kế tiếp không spoiler (`InvestigationPresentationText.Next(Runtime)`) | Read-only từ `Runtime` & `InvestigationSessionBinding.ReadObservations()` | Không cho sửa/ghi dossier từ màn Phone; không chứa nút mở Ending hay chấm đúng/sai |

- **Audio & Feedback:** Khi mở/đóng nối `INT_08` (`PhoneOpen.wav` / `Receiver.wav`), khi có tin nhắn mới nối `UI_07` (`UI_SystemNotice.wav`, kèm icon badge chưa đọc phi màu + Audio Caption `[Thông báo điện thoại]`).
- **Control & Đóng:** Mở bằng phím tắt riêng (đề xuất `Tab` hoặc `F` — chốt với N1 tránh trùng `T5` `F`/`Tab`) hoặc tương tác `phone` tại `office`/`workshop`; khóa `Movement`/`Look` và hiện chuột; `Esc` đóng ngay về trạng thái trước đó.

---

## 6. Quy chuẩn Prefab, Lock (`Assets/_Game/UI/Prefabs/`) & Khai báo `NOT RUN`

### 6.1. Danh sách Prefab đích (chỉ tạo bằng Unity Editor GUI khi mở lock từng file)
- `Assets/_Game/UI/Prefabs/MainMenuPanel.prefab` (+ `.meta`) — `#20`
- `Assets/_Game/UI/Prefabs/PauseMenuPanel.prefab` (+ `.meta`) — `#21`
- `Assets/_Game/UI/Prefabs/SettingsPanel.prefab` (+ `.meta`) — `#21`
- `Assets/_Game/UI/Prefabs/GameplayHudPanel.prefab` (+ `.meta`) — `#22`
- `Assets/_Game/UI/Prefabs/PhoneOverlayPanel.prefab` (+ `.meta`) — `#23`

*(Quy tắc chung: controller đặt ở root riêng luôn active tách khỏi `Panel` con; không lưu scene reference tới `GameplaySystems` trong prefab asset; tắt `RaycastTarget` trên mọi `Image` trang trí; gắn `Button.OnClick` persistent qua Inspector.)*

### 6.2. Khai báo minh bạch `NOT RUN` & Trạng thái Issues
- **Đã hoàn tất trong PR này:** Spec Handoff đối chiếu mã nguồn thật `origin/main` `7a673bf` cho 5 Issue `#19`–`#23` tại `Docs/ArtDirection/UI/CoreShellAndPhoneSpec.md`.
- **`UNITY PREFAB GUI AUTHORING / EVENT SYSTEM PLAY MODE / GAMEPAD HARDWARE / SETTINGS PERSISTENCE`: `NOT RUN`.**
- **Trạng thái 5 Issues (`#19`, `#20`, `#21`, `#22`, `#23`):** Giữ **`OPEN / PARTIAL`** (`Related to #19..#23`, tuyệt đối không đóng Issue nào khi merge PR tài liệu này).
