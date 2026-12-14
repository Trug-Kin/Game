# Module Handoff Spec — Evidence Inspection UI (`#24` / `P2-010`)

- **Issue liên quan:** `#24` (`P2-010` — Evidence Inspection), bàn giao đầu vào gỡ artifact gate cho **`#71` (`P1-012`)**
- **Phiên bản / SHA nền đối chiếu:** `origin/main` `7a673bf04cdf0e374c7b2e49908b50418e749cc0` (nhận `#13`, `#18`, `#15`, `#70`, `#72`, `#83`, `#74`)
- **Owner sản phẩm:** `MeDoon33` (N2 — UI/UX & Narrative)
- **Người nhận bàn giao:** `Trug-Kin` (N1 — tích hợp `#71` & Merge Gatekeeper); phối hợp `anvodangiu` (N3 — model/material/anchor `#33`, `#56`–`#64`)
- **Trạng thái sản phẩm:**
  - **Module Handoff Specification (`#24` → `#71`):** **`READY FOR N1 REVIEW`** (đủ hợp đồng flow, control/modal/focus/cursor, camera/light/model/material, API thật vs `PLANNED`, và quy chuẩn tên/folder/lock).
  - **Unity Editor Prefab GUI Authoring / 3D Inspection Stage / Play Mode:** **`NOT RUN`** (chưa tạo `.prefab`/`.meta` trong `Assets/_Game/UI/Prefabs/`, giữ Issue `#24` ở trạng thái **`OPEN / PARTIAL`**).
- **Tuân thủ `UNITY EDITOR FIRST / SCRIPT LOGIC ONLY` (`PR #155`):** Tài liệu này chốt đặc tả giao diện, hợp đồng tương tác và cấu trúc Hierarchy/Inspector để tác giả (N2 hoặc N1 theo thỏa thuận lock `#71`) dựng thủ công trực tiếp bằng **Unity Editor GUI**. Tuyệt đối **không** sinh Hierarchy/Camera/Light/Panel bằng script (`CreateViewer`/`ComparisonPreview` legacy bị cấm dùng làm fallback production).

---

## 1. Phạm vi & Bối cảnh đối chiếu mã nguồn thật trên `origin/main` (`7a673bf`)

| Hạng mục | Bằng chứng C# thật trên `origin/main` (`7a673bf`) | Phân loại | Ghi chú cho `#24` & `#71` |
|---|---|---|---|
| **Thu & mở Inspect từ World** | `GameplaySessionHost.Interact` (`Assets/_Game/Scripts/Gameplay/GameplaySessionHost.cs:147-148`): kiểm `target.LocationId == Runtime.Location`, kiểm `Inspect != null`, gọi `Runtime.TryCollect(target.StableId)` → thành công gọi `Inspect(target.StableId)` | `[A — IMPLEMENTED]` | `Inspect` hiện nối vào `InvestigationCasePresenter.Inspect(id)` (`L26`) → gọi `Runtime.TryInspect(id)` mở `FullCaseModal.Inspect` |
| **Spatial Pose tùy chọn trên Target** | `InteractionTarget` (`Assets/_Game/Scripts/Gameplay/InteractionTarget.cs:10-21`): `InspectionAnchor`, `InteractionPoint`, `InteractionPosition`, `TryGetInspectionPose(out Pose pose)` | `[A — IMPLEMENTED]` | Đọc pose đã author thủ công nếu có; **cấm** tự tạo/di chuyển Transform khi `InspectionAnchor == null` |
| **Input / Modal / Cursor Ownership** | `GameplaySessionHost.cs:28-37, 97-144`: `WorldInputAvailable`, `ActiveModal`, `IsPaused`, `LocationChanged`, `PauseChanged`, `ModalChanged`, `CursorContextChanged(bool)`, `TextInputFocused`, `Esc` (`Runtime.Cancel()`), `P` (toggle `FullCaseModal.Inspect`) | `[A — IMPLEMENTED]` | Modal do `FullInvestigationRuntime` sở hữu; UI không tự mở khóa `Movement`/`Look` hay tự chỉnh `Cursor.lockState` trực tiếp |
| **Trình bày Inspect hiện tại (Transitional Text)** | `InvestigationCasePresenter` (`Assets/_Game/Scripts/UI/InvestigationCasePresenter.cs:24-109`): đọc `Runtime.GetDescription(id)`, `Runtime.GetObservationOptions(id)`, `Runtime.GetRecordedNotes(id)`, gọi `Runtime.TryRecordObservation(id, index)` | `[A — TRANSITIONAL]` | Chỉ là danh sách text 7 dòng/trang; **chưa có** view 3D xoay/phóng/reset, panel Transcript tách riêng hay layout uGUI production |
| **Canonical Dossier Readers** | `InvestigationSessionBinding` (`Assets/_Game/Scripts/Investigation/Runtime/InvestigationSessionBinding.cs:25-36, 77-78`): `ReadObservations()`, `ReadClaims()`, `ReadNotes()`, `ReadSessionSnapshot()`, `SessionGeneration` | `[A — IMPLEMENTED]` | UI mới đọc bản sao tách rời (detached clones), không giữ stale reference qua `RestoreRam()` |
| **3D Inspection Stage & View Prefab** | Chưa có `EvidenceInspectionPanel.prefab` trong `Assets/_Game/UI/Prefabs/`; chưa có `EvidenceInspectionController` / `InspectionStageCamera` production | `[D — PLANNED (#24/#71)]` | **Cấm** nối `CreateViewer` / `ComparisonPreview` legacy làm fallback thay cho Stage thủ công |

---

## 2. Luồng tương tác đầy đủ: Đọc / Xoay / Phóng / Reset / Transcript / Ghi quan sát

### 2.1. Điểm vào & Ngữ cảnh mở (`Entry Flow`)
1. **Từ hiện trường 3D (nhấn `E` vào `InteractionTarget` có `Action == Evidence`):**
   - `GameplaySessionHost.Interact` kiểm đúng `LocationId` và gọi `Runtime.TryCollect(stableId)` → `Inspect(stableId)` → `Runtime.TryInspect(stableId)`.
   - Khi `ActiveModal` chuyển sang `FullCaseModal.Inspect`, mở `EvidenceInspectionPanel` với vật chứng `selectedEvidence = stableId` ở chế độ xem cận mặc định.
   - Chú ý: **Thu (`TryCollect`) và Xem (`TryInspect`) KHÔNG tự cấp observation canonical (`#18`).**
2. **Từ Inventory `#25` (chọn một vật chứng đã `viewed`):**
   - Gọi `Inspect(id)` (`id != "clip"`). Lưu lại cờ `openedFromInventory = true` trong state presenter để khi đóng Inspect quay đúng về Inventory `#25` thay vì thoát thẳng ra world.
3. **Ngoại lệ `phone` & `clip` (`NARR-CLIP-01`):**
   - `clip` bị loại hoàn toàn khỏi mọi danh sách/vật chứng mở được (`r.id != "clip"` tại `InvestigationCasePresenter.cs:77`).
   - `phone` (ở trạng thái baseline trước khi `#23` Phone UI `S-05` hoàn tất) hiển thị đúng thông điệp canon trung tính (`"Điện thoại • liên lạc đã nghe và hồ sơ; không có đoạn quay sự cố."`), không kích hoạt nút `Ghi quan sát` (`selectedEvidence != "phone"`, `L78`).

### 2.2. Các chế độ thao tác bên trong `EvidenceInspectionPanel`

| Thao tác | Input Chuột / Bàn phím | Input Gamepad (`PLANNED` phần cứng) | Hành vi thiết kế & Giới hạn an toàn |
|---|---|---|---|
| **Xoay vật 3D (`Rotate`)** | Kéo chuột trái (`LMB Drag`) trong vùng Stage Viewport, hoặc phím mũi tên / `A`/`D`/`W`/`S` khi Stage đang focus | `Right Stick` | Xoay vật chứng quanh pivot đã author (hoặc camera orbit quanh tâm Stage) theo 2 trục yaw (tự do `360°`) & pitch (kẹp `[-80°, +80°]` tránh lật trục). Damping mượt nhẹ (`~0.08 s`). **Đóng băng ngay** khi `IsPaused == true` |
| **Phóng to / Thu nhỏ (`Zoom`)** | Con lăn chuột (`Scroll Wheel`), phím `+`/`-` (hoặc `Z` chuyển mức `1.0x → 1.8x → 2.6x`) | `LT` / `RT` | Zoom liên tục hoặc theo nấc trong khoảng `[1.0x .. 3.0x]` (nấc macro `>= 2.2x` đủ đọc rõ chữ viết tay trên mật thư, sợi dệt vải, vết khuyết gót giày mà không cắt mép mesh bởi `nearClipPlane`) |
| **Đặt lại góc nhìn (`Reset`)** | Phím `R` hoặc nút UI **`Đặt lại góc nhìn`** | `Y` / `North` | Đưa rotation & zoom về góc xem chuẩn ban đầu (`DefaultInspectPose` theo `InspectionAnchor` hoặc hướng mặt chính của prefab). **KHÔNG** xóa ghi chú, **KHÔNG** đóng panel, **KHÔNG** ghi observation |
| **Bản đọc chữ (`Transcript`)** | Phím `T` hoặc nút UI **`Bản đọc chữ`** (chỉ bật khi vật chứng thuộc nhóm tài liệu/thư/sổ/nhãn có văn bản) | `X` / `West` | Mở/đóng lớp phủ văn bản cuộn được bên phải hoặc toàn khung đọc dễ nhìn (font tiếng Việt đủ dấu theo `#4`/`#5`, nền tối `#161412` alpha `0.94`, tương phản cao). **Cấm spoiler:** mật thư `letter.bao/mai/tung/lan` trước `Decoded(id)` chỉ hiển thị bản mô tả vật lý & chuỗi mã gốc, không hiển thị bản giải mã |
| **Ghi quan sát (`Record`)** | Chọn mục từ danh sách `Runtime.GetObservationOptions(id)` + bấm **`Ghi quan sát`** (`Enter` / Click) | `D-pad` + `A` | Gọi `Runtime.TryRecordObservation(id, index)` (API thật `InvestigationCasePresenter.cs:82`). Hiển thị trạng thái `Đã ghi` bằng biểu tượng phi màu + chữ `"Đã ghi"` từ `Runtime.GetRecordedNotes(id)`. **KHÔNG** báo đúng/sai, **KHÔNG** mint `R03R12` / `T5.fabric` / `T5.shoe` từ panel Inspect |
| **Chuyển sang Đối chiếu (`T4/T5`)** | Không tự mở trực tiếp từ panel Inspect nếu chưa đủ nguồn/điều kiện (tránh vượt rào `verifiedSources` của `#18`) | N/A | Giữ đúng contract `#18`: `T4`/`T5` mở qua đường hợp lệ của `PuppetComparison` / `PhysicalEvidenceComparison` |
| **Đóng / Quay lại (`Close / Back`)** | `Esc` hoặc nút UI **`Đóng`** (hoặc `P` khi không nhập liệu) | `B` / `East` | Đóng lớp trên cùng trước: (1) Nếu `Transcript` đang mở → đóng `Transcript`; (2) Nếu mở từ Inventory `#25` → quay lại `#25`; (3) Ngược lại gọi `Runtime.Cancel()` trở về world |

---

## 3. Hợp đồng Control, Modal, Focus & Cursor (`#13` / `#70`)

1. **Modal & World Input:**
   - Khi `Runtime.Modal == FullCaseModal.Inspect`: `GameplaySessionHost.WorldInputAvailable` tự trả về `false`; `Movement` & `Look` bị tắt; `Cursor.lockState = None` và `Cursor.visible = true`; `CursorContextChanged(false)` được phát **sau khi** khóa input và hiện chuột hoàn tất (`GameplaySessionHost.cs:97-105`).
   - UI `EvidenceInspectionPanel` **không được** tự ghi đè `Cursor.lockState` hay tự gọi `Movement.enabled = true`.
2. **Focus & Navigation Trap:**
   - Khi mở panel, `EventSystem.current.SetSelectedGameObject(defaultFocusButton)` trỏ vào nút chính đầu tiên hợp lệ (ưu tiên mục `Ghi quan sát` đầu tiên nếu có, hoặc nút `Bản đọc chữ` / `Đóng`).
   - Toàn bộ nút tương tác dùng `Navigation.Mode = Explicit` (hoặc vòng khép kín trong panel) để bàn phím/gamepad không bao giờ thoát focus ra ngoài panel hay vào nút đã `interactable = false`.
   - Khi người chơi đóng `Transcript` overlay, trả focus về đúng nút `Bản đọc chữ` vừa bấm.
3. **TextInputFocused & Pause:**
   - Nếu sau này có ô tìm kiếm/nhập text trong Transcript, phải đăng ký `GameplaySessionHost.TextInputFocused` trả về `true` để chặn `P`, `F5`, `F6` (`GameplaySessionHost.cs:137-139`).
   - Khi mất focus cửa sổ (`OnApplicationFocus(false)`), dừng xoay 3D tức thì để không bị kẹt trạng thái kéo chuột (`dragging = false`).
4. **Hồ sơ hóa & Chống lộ mã nội bộ (`#4` / `#39`):**
   - Mọi tiêu đề hiển thị qua `InvestigationPresentationText.Evidence(id)` (hoặc bản title tiếng Việt chuẩn của `#39`); **tuyệt đối không** hiển thị `StableId` (`shoeprint`, `T5.fabric`, `R03R12`, `TEST_ONLY`, `M1`–`M6`) trên UI người chơi.
   - Bật đủ **7 trạng thái tương tác** (`Normal`, `Hover`, `Focus`, `Pressed`, `Selected`, `Disabled`, `Error`) với dấu hiệu **phi màu** (viền khung, icon `[Khóa]` / `[Đã ghi]`, độ dày viền focus `>= 2 px`) đúng token `#4` (`UIUXGuide.md`).

---

## 4. Thiết kế Camera, Lighting, Model, Material & Danh sách Reference còn thiếu

### 4.1. Inspection Stage Camera (Author thủ công trên GUI Unity)
- **Kiến trúc render đề xuất cho `#71`:** Dựng một `InspectionStage` tĩnh tách biệt (hoặc đặt xa vùng world, culling riêng 1 Layer `InspectionStage` đã thống nhất với N1) gồm:
  - `InspectionStageCamera`: `Camera` chuyên dụng, `Clear Flags = Solid Color` (`#161412`, alpha `0` hoặc `1` khớp nền panel `#4`), `FOV = 35°` (giảm biến dạng chữ giấy và tỷ lệ giày), `Near Clip = 0.03`, `Far Clip = 10.0`, `Depth` không ghi đè `MainCamera`, xuất vào `RenderTexture` (`EvidenceInspectionRT.renderTexture`, `1024×1024`, `ARGB32`, `Depth 24-bit`, Anti-Aliasing `4x`).
  - `StageViewportImage` (`RawImage` trong `EvidenceInspectionPanel`) hiển thị `EvidenceInspectionRT`.
  - **Cấm:** không dùng layer `29` hoặc `30` (đang được world raycast / `R12_Investigation` sử dụng), không dùng `MainCamera` trực tiếp để dời vật chứng trong world, không dùng `CreateViewer()` runtime bootstrap.
- **Lấy Pose & Khung hình vật chứng:**
  - Nếu `InteractionTarget.TryGetInspectionPose(out Pose pose)` trả về `true`, đọc hướng chuẩn đã author; với vật hiển thị trong Stage từ prefab mẫu, gắn vật chứng vào `InspectObjectPivot` đã author thủ công trong Stage rồi tính hệ số scale/khoảng cách camera động dựa trên `Renderer.bounds` (chỉ điều chỉnh camera zoom/orbit runtime, **không** sửa đổi prefab gốc hay tạo Anchor mới lúc startup).

### 4.2. Inspection Stage Lighting (Author thủ công trên GUI Unity — khớp `EvidenceArtGuide.md`)
- **Mục tiêu thẩm mỹ:** Tái hiện ánh sáng bàn làm việc hồ sơ Đà Lạt ấm dịu, làm nổi chi tiết vật lý (vết rách sợi vải, khuyết gót giày, nếp gấp giấy) mà **không gây bóng lóa specular che chữ**.
- **Rig 3 đèn tối thiểu (chỉ chiếu Layer `InspectionStage`):**
  1. `KeyLight` (`Directional` hoặc `Spot` mềm): đặt lệch `~40°` ngang, `~30°` trên; màu ấm trung tính `#FFF4E4`, cường độ `1.1–1.3` (`PROPOSED`), bóng mềm (`Soft Shadows` dịu) để lộ độ nổi relief đế giày/nếp gấp.
  2. `FillLight`: đặt đối diện lệch `~50°` ngang, cao `~15°`; màu lạnh nhẹ Đà Lạt `#D8E4F0`, cường độ `0.35–0.45`, không đổ bóng (`No Shadows`) để giữ chi tiết vùng tối.
  3. `RimLight`: đặt sau-trên nhẹ; màu trung tính `#F0ECE6`, cường độ `0.25`, tách viền vật chứng tối màu (giày, vải tối) khỏi nền `#161412`.
- **Cấm:** không dùng đèn màu kịch tính (đỏ/xanh ma mị), không chói lóa bề mặt giấy (`smoothness <= 0.25` trên material giấy).

### 4.3. Model & Material (Phối hợp N3 `#33`, `#56`–`#64`)
- Mỗi vật chứng inspect dùng prefab art production từ N3 (thay thế dần `Mau_*_TEST_ONLY` legacy), đảm bảo:
  - Chi tiết chứng cứ **phi màu** (mép rách, đường chỉ, vết khuyết gót, chữ Việt trên mật thư/phiếu) đọc rõ ở zoom `1.0x–2.5x`.
  - Mọi `Material` dùng URP Lit/SimpleLit tương thích `6000.6.2f1`, không dùng shader `EXCLUDED` (`ReadableUI.shader`).
  - Khi chưa có prefab 3D production cho một vật chứng cụ thể (ví dụ tài liệu giấy chỉ có texture 2D hoặc vật chưa nhận từ N3), hiển thị trạng thái **Document / Card Preview sạch** kèm `Transcript` thay vì nối fallback `CreateViewer` hay hiển thị hộp xám không chú thích.

### 4.4. Danh sách Reference & Dependency còn thiếu (`WAITING / PLANNED`)

| Hạng mục còn thiếu | Owner chịu trách nhiệm | Trạng thái | Ghi chú tích hợp `#71` |
|---|---|---|---|
| `EvidenceInspectionController` / view binder C# (logic-only, nối `GameplaySessionHost` + `InvestigationSessionBinding` + `InspectionStage`) | **N1 (`Trug-Kin`)** — `#71` | `PLANNED` | Đọc `Runtime.GetDescription`, `GetObservationOptions`, `GetRecordedNotes`, `TryRecordObservation`; không cấp observation khi chưa bấm Ghi |
| Layer `InspectionStage` & `EvidenceInspectionRT.renderTexture` | **N1 (`Trug-Kin`)** + **N2 (`MeDoon33`)** | `PLANNED` | Thống nhất trước khi author `EvidenceInspectionStage.prefab`; không đụng layer `29`/`30` |
| Prefab 3D vật chứng production + `InspectionAnchor` chuẩn | **N3 (`anvodangiu`)** — `#33`, `#56`–`#64` | `WAITING` | Không lấy `Mau_*_TEST_ONLY` làm hoàn tất `#24` |
| Prefab uGUI `EvidenceInspectionPanel.prefab` (+ `.meta`) | **N2 (`MeDoon33`)** (hoặc N1 dựng theo lock `#71`) | `NOT RUN` | Dựng thủ công trong Unity Editor `6000.6.2f1` GUI |
| Font Việt TMP & Sprite 9-slice chính thức (`#5`, `#6`, `#7`) | **N2 (`MeDoon33`)** — PR `#141`, `#121`, `#122` | `IN REVIEW` | Áp token `#4` đã merge trên `main` (`UIUXGuide.md`) trong lúc chờ `#5`/`#6` |
| SFX cầm/lật giấy, xoay vải/giày (`INT_01`–`INT_08`) | **N2 (`MeDoon33`)** — `#44` (PR `#160`) | `IN REVIEW` | Nối khi có `.mixer` `#42` & audio sink |

---

## 5. Quy chuẩn Tên, Thư mục, Hierarchy Prefab & Thỏa thuận Lock (`#3` / `#24` / `#71`)

### 5.1. Đường dẫn & Ownership Prefab
- **Thư mục chuẩn đã có trên `main` (`#3` CLOSED):** `Assets/_Game/UI/Prefabs/` (CODEOWNER `@MeDoon33`, quy định tại `Assets/_Game/UI/Prefabs/README.md`).
- **Tên file đích đề xuất (chỉ tạo khi đăng ký lock trong Issue `#24` / `#71`):**
  - `Assets/_Game/UI/Prefabs/EvidenceInspectionPanel.prefab` (+ `.meta`)
  - `Assets/_Game/UI/Prefabs/EvidenceInspectionStage.prefab` (+ `.meta` — phối hợp N1 xác nhận vị trí folder nếu N1 đặt stage trong hệ prefab gameplay)
- **Thỏa thuận lock với N1 (`#71`):** Theo `IntegrationGuide.md` §"Gate tích hợp `#71` hiện tại", nếu N1 cần dựng trực tiếp bản view/stage trong Unity Editor cho `#71` dựa trên spec này trước khi N2 bàn giao prefab hoàn chỉnh, N1 và N2 chốt lock từng file `.prefab` + `.meta` trong comment của Issue `#24`/`#71` để bảo đảm **không 2 người sửa cùng 1 prefab**, giữ đúng tên chức năng trên và giao lại cho N2 tinh chỉnh mỹ thuật/icon ở đợt polish tiếp theo.

### 5.2. Cấu trúc Hierarchy đề xuất (Author thủ công trong Unity Editor GUI)
```text
EvidenceInspectionRoot                  [Controller component đặt tại root luôn active; KHÔNG tắt object này]
└── EvidenceInspectionPanel             [RectTransform full-screen overlay; bật/tắt theo ActiveModal == Inspect]
    ├── BackdropDim                     [Image #161412 alpha 0.78, RaycastTarget = true chặn click xuống world]
    ├── TopHeaderBar
    │   ├── EvidenceTitleText           [Text / TMP — tên tiếng Việt, KHÔNG hiện StableId]
    │   ├── CategoryLocationBadge       [Nhãn nhóm vật chứng + địa điểm thu, phi màu]
    │   └── CloseButton                 [Button OnClick -> Controller.CloseOrBack()]
    ├── MainContentSplit
    │   ├── StageViewportColumn         [Chiếm ~58% bề rộng]
    │   │   ├── StageViewportFrame      [9-slice viền mảnh, RaycastTarget = false]
    │   │   ├── StageViewportImage      [RawImage hiển thị EvidenceInspectionRT, nhận Drag/Scroll xoay-zoom]
    │   │   ├── DocumentFallbackCard    [Chỉ hiện khi vật chưa có mesh 3D; KHÔNG dùng CreateViewer]
    │   │   └── StageControlBar
    │   │       ├── ZoomOutButton       [Button -> ZoomStep(-1)]
    │   │       ├── ZoomInButton        [Button -> ZoomStep(+1)]
    │   │       ├── ResetViewButton     [Button -> ResetView()]
    │   │       └── TranscriptButton    [Button -> ToggleTranscript()]
    │   └── InspectorDetailColumn       [Chiếm ~42% bề rộng]
    │       ├── DescriptionScrollView   [Nội dung Runtime.GetDescription(id) — không spoiler]
    │       ├── ObservationOptionsRoot  [Danh sách nút Ghi quan sát từ Runtime.GetObservationOptions(id)]
    │       │   └── ObservationOptionItemTemplate [Prefab/template nút dựng tay, inactive làm mẫu]
    │       └── RecordedNotesRoot       [Hiển thị Runtime.GetRecordedNotes(id) với icon "Đã ghi" phi màu]
    ├── TranscriptOverlayPanel          [Ẩn mặc định; bật qua TranscriptButton / phím T; đóng trước bằng Esc]
    │   ├── TranscriptTitleText
    │   ├── TranscriptScrollView
    │   └── TranscriptCloseButton
    └── FooterHintBar                   [Gợi ý phím động: Kéo xoay • Cuộn phóng • R đặt lại • T bản đọc • Esc đóng]
```

### 5.3. Ràng buộc Prefab bắt buộc (`Assets/_Game/UI/Prefabs/README.md`)
- `Controller` đặt tại `EvidenceInspectionRoot` (khác GameObject `EvidenceInspectionPanel`) để không mất `Update`/subscription khi ẩn panel.
- Prefab asset **không** lưu reference trỏ ra scene `GameplaySystems` hay world `InteractionTarget`; N1 gán `GameplayHost` và `InvestigationBinding` trên instance trong `Investigation.unity` bằng Inspector.
- Mọi `Image` trang trí tắt `RaycastTarget`; mọi `Button.OnClick` gắn persistent trong Inspector; không dùng `AddListener` để bù cấu trúc cố định.

---

## 6. Tiêu chí nghiệm thu & Khai báo `NOT RUN` (`#24`)

### 6.1. Checklist nghiệm thu khi dựng prefab & chạy Play Mode (`#24` + `#71`)
- [ ] Mở Inspect từ `E` ở hiện trường và từ Inventory `#25` đều khóa `Movement`/`Look`, hiện chuột, phát `ModalChanged(Inspect)` và `CursorContextChanged(false)` đúng thứ tự.
- [ ] Xoay 3D, Zoom (`1.0x–3.0x`), Reset (`R`) hoạt động mượt; Pause đóng băng xoay 3D; mất focus cửa sổ không kẹt kéo chuột.
- [ ] `Transcript` bật/tắt đúng với tài liệu có chữ; **không** lộ đáp án mật thư chưa giải (`letter.*`); `Esc` đóng `Transcript` trước rồi mới đóng Inspect.
- [ ] Bấm `Ghi quan sát` ghi đúng qua `Runtime.TryRecordObservation(id, index)` và hiển thị trong `RecordedNotes`; chỉ thu/xem không tự tạo observation; không hiện `StableId`/`TEST_ONLY`.
- [ ] Không missing script, không broken reference, không gọi `CreateViewer`/`ComparisonPreview` legacy, kiểm đủ 3 độ phân giải `1280×720`, `1920×1080`, `2560×1440`.

### 6.2. Trạng thái thực tế hiện tại
- **Hoàn tất trong PR này:** Tài liệu Spec Handoff `#24` → `#71` tại `Docs/ArtDirection/UI/EvidenceInspectionSpec.md` đối chiếu trực tiếp C# trên `origin/main` `7a673bf`.
- **`UNITY PREFAB AUTHORING / STAGE CAMERA & LIGHTING / PLAY MODE / PLAYER BUILD`: `NOT RUN`.**
- **Trạng thái Issue `#24`:** Giữ **`OPEN / PARTIAL`** (`Related to #24`, tuyệt đối không đóng Issue cho tới khi hoàn tất dựng prefab GUI & nghiệm thu Play Mode).
