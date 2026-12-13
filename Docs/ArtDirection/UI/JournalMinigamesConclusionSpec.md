# Module Handoff Spec — Journal, Minigames (`T1`–`T11`) & Conclusion / Ending UI (`#26`–`#31`)

- **Issues liên quan:**
  - `#26` (`P2-014` — Investigation Journal `S-07`)
  - `#27` (`P2-011` — Giao diện đối chiếu rối sửa `T4` & vật chứng vật lý `T5`)
  - `#28` (`P2-016` — Giao diện lớp dấu vết `T6`, hộp đinh `T7` & trình tự sửa `T8`)
  - `#29` (`P2-015` — Giao diện bàn cơ cấu `T9` & ghi chú giả thuyết `T10`)
  - `#30` (`P2-027` — Giao diện mật mã `T1`–`T3`, thư & hỏi lại `T11`)
  - `#31` (`P2-032` — Conclusion & Ending UI `S-13`)
- **SHA nền đối chiếu:** `origin/main` `7a673bf04cdf0e374c7b2e49908b50418e749cc0`
- **Owner sản phẩm:** `MeDoon33` (N2 — UI/UX & Narrative)
- **Người nhận bàn giao:** `Trug-Kin` (N1 — logic/validator C#, scene integration & Merge Gatekeeper); phối hợp `anvodangiu` (N3 — art/model `#56`–`#64` & review `/Docs/ArtDirection/`)
- **Trạng thái thực tế:**
  - **Module Handoff Specification (`#26`–`#31`):** **`READY FOR N1 REVIEW`** (đối chiếu 100% mã nguồn thật trên `origin/main` `7a673bf` và đồng bộ đầy đủ các quyết định review PR `#129`, `#135`, `#137`, `#138`, `#141`).
  - **Unity Editor Prefab GUI Authoring / Play Mode / Player Build:** **`NOT RUN`** (chưa tạo `.prefab`/`.meta` trong `Assets/_Game/UI/Prefabs/`, giữ cả 6 Issue `#26`–`#31` ở trạng thái **`OPEN / PARTIAL`**).
- **Tuân thủ `UNITY EDITOR FIRST / SCRIPT LOGIC ONLY` (`PR #155`):** Mọi cấu trúc panel, nút, layout, `Button.OnClick`, reference và `.meta` phải được author thủ công trên **Unity Editor `6000.6.2f1` GUI** khi mở lock file.

---

## 1. `#26` (`P2-014`) — Investigation Journal (`S-07`)

### 1.1. Hiện trạng thật trên `origin/main` (`7a673bf`)
- **Readers thật (`[A — IMPLEMENTED]`):**
  - `InvestigationSessionBinding.cs:25-36, 77-78`: `ReadObservations()`, `ReadClaims()`, `ReadNotes()`, `ReadSessionSnapshot()`, `SessionGeneration` (trả detached clone, không sửa trực tiếp dossier).
  - `FullInvestigationRuntime`: `GetHeardStatements()`, `TryRecordStatement(id)`, `GetRecords()`, `GetRecordedNotes(id)`.
- **UI Journal standalone:** **`[D — PLANNED]`** (hiện chỉ có text menu tạm trong `InvestigationCasePresenter.cs:75-88`).

### 1.2. Kiến trúc 5 Tab của `InvestigationJournalPanel.prefab` (`S-07`)
1. **Tab 1 — `Tổng quan vụ án`:** Hiển thị mốc sự việc đã được xác nhận trong hồ sơ (khớp `#40` PR `#138`), tuyệt đối không lộ kết luận hay chi tiết chưa khám.
2. **Tab 2 — `Nhân vật`:** Danh sách nhân vật liên quan, **tách cứng phần tiểu sử khởi tạo khi vào khu vực khỏi phần cập nhật sau nguồn** (ví dụ `CHAR-01` chỉ cập nhật thông tin hộp đinh trên thanh `L` và sổ `~18:00` sau khi đã xem nguồn `T7`/sổ nghề; tương tự giữ nguyên ranh giới khởi tạo/cập nhật của `CHAR-04/06/07/09`).
3. **Tab 3 — `Lời kể`:**
   - **Tách rành ròi 2 trạng thái phi màu:** **`[Đã nghe]`** (`Heard`, từ `Runtime.GetHeardStatements()`) vs **`[Đã ghi vào hồ sơ]`** (`Recorded`, sau khi bấm `Ghi lời kể` gọi `Runtime.TryRecordStatement(id)`).
   - Tách riêng từng nguồn Hà / Mai / Lan; giữ đúng điều kiện `STMT-06b` đòi **`Inspected(M3) AND Inspected(M5)`**; giữ nguyên wording trung tính *"chưa xác nhận thanh toán"*.
4. **Tab 4 — `Quan sát đã ghi`:** Đọc danh sách detached từ `InvestigationSessionBinding.ReadObservations()`. Phân biệt rõ nhãn phi màu giữa **Quan sát hiện trường** (`source != "TEST_ONLY_MODEL"`) và **Kết quả thử mô hình `T9`** (`source == "TEST_ONLY_MODEL"`, luôn gắn ghi chú `"Chỉ trên bản sao mô hình, không phải quan sát hiện trường"`).
5. **Tab 5 — `Ghi chú & Kết luận`:** Lối dẫn nhanh tới `T10` (`#29`) và `Conclusion` (`#31`).

- **Đồng bộ `RestoreRam()` & Chống lộ mã nội bộ:** Khi `SessionGeneration` đổi, nạp lại toàn bộ 5 tab; không hiển thị mã `CASE-02`, `CHAR-01`, `STMT-06b`, `TEST_ONLY_MODEL` lên UI người chơi; nối SFX `UI_03` (mở/đóng/lật trang) và `UI_04` (ghi hồ sơ trung tính).

---

## 2. `#27` (`P2-011`) — Đối chiếu Rối sửa (`T4`) & Vật chứng Vật lý (`T5`)

### 2.1. `T4` — `PuppetComparisonPanel.prefab` (Đối chiếu `PuppetComparison.cs` `[A — IMPLEMENTED]`)
- **Component & Field thật trên `main` (`Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs`):**
  - Root controller `GameplaySystems/PuppetComparison` (tách riêng với `Panel` con!): `R03`, `R12`, `SuspensionSource`, `PropLabelSource`, `Panel`, `Feedback` (`Text`), 5 nút `CardButton`, `CordButton`, `LabelButton`, `CheckButton`, `CloseButton`, `GameplayHost`, `InvestigationBinding`, và `ValidatedMatch` (`UnityEvent`).
  - Persistent `OnClick` (1 listener/nút): `CycleCard`, `CycleCord`, `CycleLabel`, `Check`, `Close`.
- **Thiết kế nâng cấp UI `#27` (giữ 100% contract validator `#13`/`#18`):**
  - Mapping rename khi mở lock phối hợp N1: `T4_Panel` → `PuppetComparisonPanel` (giữ nguyên ID nghiệp vụ `R03R12`, `R-03`, `R-12`).
  - `RepairCardText` optional tách cột trái khỏi `Feedback` & hotkey `R`/`Enter` giữ **`PLANNED`** (chỉ bật khi N1 mở rộng controller).
  - Phản hồi `Check`: ghi một bản ghi `R03R12` (`T4_REPAIR_MATCH_TEST_ONLY`) chỉ khi đủ 3 lựa chọn `R-12` + đúng modal/workshop/source; **chỉ khẳng định rối đang sửa là `R-12` (không suy luận diễn biến sau cú ngã)**.
  - SFX trung tính: `UI_05` (`UI_CompareMatchNeutral`) khi `ValidatedMatch` hoặc khớp, `UI_06` (`UI_CompareMismatchNeutral`) khi chưa khớp, `INT_05` (`WoodPuppetJoint`) khi xoay/chọn mục rối.

### 2.2. `T5` — `PhysicalEvidenceComparisonPanel.prefab` (Đối chiếu `PhysicalEvidenceComparison.cs` `[A — IMPLEMENTED]`)
- **Component & Field thật trên `main` (`Assets/_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs`):**
  - `Panel`, `Help`/`Result` (`Text`), 6 nút `Mode`/`Pick`/`Turn`/`Zoom`/`Place`/`CloseButton`, `GameplayHost`/`InvestigationBinding`, `Fabric`/`Shoe` board (`Root + Target/A/B/C RectTransform`).
  - Persistent `OnClick`: `ToggleMode`, `NextSample`, `Rotate`, `Zoom`, `Place`, `Close` (`PreviousSample` sẵn API). Phím tắt thật: `1/2`, `Tab`, `Q`, `Z`, `F`, `R`.
- **Ranh giới thiết kế & Chống drift (`#18` / `#39` PR `#137`):**
  - Mapping rename khi mở lock phối hợp N1: `T5_Panel` → `PhysicalEvidenceComparisonPanel` cùng các nút chức năng; giữ nguyên `Expected`/`FeaturesA/B/C` làm input validator và không đổi ID `T5.fabric`/`T5.shoe`.
  - **Không đồng nhất UI `Completed` với canonical observation:** chỉ ghi khi đủ `verifiedSources` từ `E` thật tại đúng location (`fabric`+`coat` hoặc `shoeprint`+`shoe`), `viewed` và quyền `test.samples` (`shoecontrol` không thay `shoe`).
  - **Ranh giới `T5.shoe` (`#39`):** nhánh chỉ có `T5.shoe` chỉ xác nhận khớp hình thái/mẫu mòn gót — **tuyệt đối không** viết copy suy ra *"dấu giày bước tới mép sau cú ngã (`P2`)"* (thứ tự lớp sàn chỉ mở khi có `P2.order`/nguồn `T6`).
  - Audio events `T5` (`OnRotated`/`OnPlaced`/`OnComparisonAttempted`) giữ **`[D — PROPOSED]`**; SFX dùng `INT_02` (vải), `INT_03` (giày) và cặp trung tính `UI_05`/`UI_06`.

---

## 3. `#28` (`P2-016`) — Lớp dấu vết (`T6`), Hộp đinh (`T7`) & Trình tự sửa (`T8`)

- **Hiện trạng trên `origin/main` (`7a673bf`):** **`[D — PLANNED]`** — chưa có producer/validator C# cho `T6`/`T7`/`T8` (chờ N1 `#76`/`#77`/`#78` và art N3 `#59`/`#60`).
- **Hợp đồng UI chuẩn bị trước (trung tính, phi màu, không tự cấp observation):**
  1. **`T6` — `TraceLayerInspectionPanel.prefab` (Lớp dấu vết `P2.order`):**
     - Cho phép bật/tắt góc chiếu/lớp đối chiếu độc lập giữa `vệt trượt`, `dấu giày`, và `bụi/dấu sàn` để người chơi tự xác định trình tự bề mặt (`P2.order`) độc lập với `T5.shoe`.
     - Hiển thị thanh thước tỷ lệ / hướng mặt sàn rõ ràng; không tô màu đỏ/xanh đáp án.
  2. **`T7` — `NailBoxComparisonPanel.prefab` (3 hộp đinh + vòng bụi trên thanh `L`):**
     - So sánh kích thước đáy hộp / dấu vòng bụi / loại đinh giữa 3 hộp trung lập.
     - 3 hộp dùng **cùng chất liệu âm thanh `INT_04` (`NailBoxHandle.wav`)**, không có âm thanh hay viền màu báo hộp đúng; hoàn tất nguồn `T7`/sổ nghề mới mở cập nhật `CHAR-01` trong Journal `#26`.
  3. **`T8` — `RepairSequencePanel.prefab` (Trình tự sửa rối `R-12`):**
     - Các thẻ bước sửa sắp xếp bằng chọn-đổi vị trí (hỗ trợ 100% bàn phím/gamepad không phụ thuộc kéo-thả chuột); nút kiểm tra phát phản hồi trung tính `UI_05`/`UI_06` (ghép được / chưa khớp) và chỉ ghi khi validator N1 chấp thuận.

---

## 4. `#29` (`P2-015`) — Bàn cơ cấu (`T9`) & Ghi chú giả thuyết (`T10`)

### 4.1. `T9` — `MechanismBoardPanel.prefab` (Đối chiếu `MechanismBoardUI.cs` `[A — IMPLEMENTED]`)
- **Exact Fields & 10 Buttons trên `origin/main` (`Assets/_Game/Scripts/UI/MechanismBoardUI.cs:11-26`):**
  - `Context` (`InvestigationSessionBinding`), `Panel` (khác controller root), `Selection`, `Report`, `Diagram`, `Door`, `RepairPoint`, `ControlPoint`, `Person`.
  - 10 nút: `PreviousButton`, `NextButton`, `StartButton`, `ReleaseButton`, `ClearHoldsButton`, `FastForwardButton`, `ToggleRunningButton`, `RecordButton`, `NotesButton`, `CloseButton`.
  - Persistent `OnClick`: `PreviousScenario`, `NextScenario`, `StartScenario`, `Release`, `ClearHolds`, `FastForward`, `ToggleRunning`, `RecordObservation`, `OpenNotes` (gọi `Context.Configuration.Media()`), `Close`.
- **Ràng buộc hiển thị & Quyền ghi (`#13` / `#72` / `#141`):**
  - `ReleaseButton`, `ClearHoldsButton`, `FastForwardButton`, `ToggleRunningButton` chỉ `interactable` khi `hasModel == true`; `RecordButton.interactable = hasModel && kernel.Done && !adapter.Session.dossier.finalized` (`L57`).
  - **Nhãn cảnh báo mô hình bắt buộc:** Luôn hiển thị tiêu đề phụ rõ ràng **`"Bàn mô hình bản sao — kết quả thử không phải chứng cứ hiện trường"`**.
  - **Contract `RecordModel` vs `T9.return` (`InvestigationPresentationAdapter.cs:99-126`):** Bấm `RecordObservation()` ghi `model.<scenarioId>` (`TEST_ONLY_MODEL`); **chỉ riêng kịch bản `T9-04`** hoàn tất đủ guard (`RecordFiniteReturnObservation()`) mới ghi thêm `T9.return` (`TEST_ONLY_MODEL`). Không hiển thị lời giải hay gán tên nghi phạm từ sơ đồ `Diagram`.
  - **Audio `T9` (`#44`/`#46`):** Chỉ dùng 7 cue mô hình khô `MEC_01`–`MEC_07` derive từ `MechanismSimulation.FrameAdvanced` (kèm Audio Captions `[Dây D căng]`, `[Chốt C nhả]`, `[Cánh L mở]`, `[Cánh L đang hồi đóng]`, `[Chốt C cài]`, `[Cánh L giữ chặt]`); **nhạc nền `MUS_*` bắt buộc mute về `0`**.

### 4.2. `T10` — `HypothesisBoardPanel.prefab` (Đối chiếu `HypothesisBoardUI.cs` `[A — IMPLEMENTED]`)
- **Exact Fields & 10 Buttons trên `origin/main` (`Assets/_Game/Scripts/UI/HypothesisBoardUI.cs:12-29`):**
  - `Context`, `Panel` (khác controller root), `Selection`, `Notes` (`NotesPerPage = 2`), 10 nút: `PreviousHypothesisButton`, `NextHypothesisButton`, `PreviousObservationButton`, `NextObservationButton`, `ContradictionButton`, `CompatibleButton`, `UndifferentiatedButton`, `PreviousNotesButton`, `NextNotesButton`, `CloseButton`.
  - Truy cập hiện hành qua `FullCaseModal.Reconstruction` với `Session.page = "T10"` (`Command("Media")` tại `InvestigationPresentationAdapter.cs:155`).
- **Ranh giới bắt buộc:**
  - Hiển thị rõ 9 giả thuyết và 3 nút đánh dấu cá nhân (`mâu thuẫn` / `phù hợp` / `chưa phân biệt`) với 3 icon **phi màu** khác hình (`✕` / `○` / `—`), dùng **cùng 1 SFX trung tính `UI_04`**.
  - Ghi chú rõ ở chân bảng: **`"Bảng ghi chú cá nhân — không ảnh hưởng chấm điểm hay kết luận hồ sơ"`** (100% notes-only theo `#18`/`#72`).

---

## 5. `#30` (`P2-027`) — Mật mã (`T1`–`T3`), Thư & Hỏi lại (`T11`)

### 5.1. Giao diện Mật mã & Thư (`T1`–`T3` — `CipherWorkspacePanel.prefab`, `[D — PLANNED]`)
- **Đầu vào nội dung đã nghiệm thu/đang review:** 5 bản rõ & glossary từ `#38` (`PR #136`, đã merge) + 4 mật thư `letter.bao`, `letter.mai`, `letter.tung`, `letter.lan` từ `#39` (`PR #137`).
- **Luồng UI:**
  - 2 cột rõ nét: cột trái hiển thị **Thư gốc & bảng ký tự / chú giải đã thu**, cột phải hiển thị **khung đối chiếu bản đọc từng đoạn**.
  - **Chặn spoiler:** trước khi `Decoded(id) == true`, tuyệt đối không hiển thị nghĩa, giờ hẹn, hay nút "tự giải hộ"; chỉ mở bản đọc đầy đủ sau khi người chơi hoàn tất ghép hợp lệ.
  - Phản hồi ghép dùng `UI_05`/`UI_06` trung tính và `INT_01` (`PaperInspect`).

### 5.2. Giao diện Hội thoại & Hỏi lại (`T11` — `DialoguePanel.prefab`, transitional ở `InvestigationCasePresenter.cs:61-74`, uGUI `[D — PLANNED]`)
- **API thật trên `origin/main`:** `Runtime.GetConversationTopics()`, `Runtime.TryAskTopic(id, out answer)`, `Runtime.GetPermissions()`, `Runtime.TryRequestAccess(id)`, `Runtime.GetHeardStatements()`, `Runtime.TryRecordStatement(id)`, `InvestigationPresentationText.LockedTopic(Runtime, topic)`.
- **Thiết kế 2 vùng:**
  - **Vùng thoại chính (Phụ đề tiếng Việt 100%):** tên nhân vật tiếng Việt (`InvestigationPresentationText.Person(id)`), lời đáp rõ dấu, hỗ trợ đọc lại / bỏ qua an toàn (`Skip` dừng audio nếu `#47` bật sau này mà không mất lời kể đã nghe).
  - **Vùng chủ đề hỏi & Ghi lời kể:**
    - Chủ đề đang mở (`item.CanAsk == true`): hiển thị câu hỏi đầy đủ theo `#36`/`#37` (ví dụ `tung.slope.revisit_delivery` yêu cầu đủ `HasHeardStatement("ha.receipt.facts")` theo `#135`).
    - Chủ đề đang khóa (`item.CanAsk == false`): trạng thái `Disabled` phi màu `[Chưa mở]` + thông điệp gợi ý trung tính từ `LockedTopic`, **không lộ đáp án hay nguồn chưa nghe**.
    - Cụm **`Ghi lời kể`** nằm tách biệt rõ với danh sách chủ đề để người chơi chủ động ghi những câu muốn lưu vào hồ sơ (`Heard` ≠ `Recorded`).
  - Lồng tiếng `DLG_01`/`DLG_02` giữ **`PENDING #47`**; khi thoại chạy, `Ambience` duck `-6 dB` và `Music` duck `-10 dB`.

---

## 6. `#31` (`P2-032`) — Conclusion & Ending UI (`S-13`)

### 6.1. `ConclusionPanel.prefab` (Đối chiếu `ConclusionPanelUI.cs` `[A — IMPLEMENTED]`)
- **Exact Fields & 10 Buttons trên `origin/main` (`Assets/_Game/Scripts/UI/ConclusionPanelUI.cs:9-37`):**
  - `Context`, `Panel` (khác controller root), `Selection`, `Status`.
  - 10 nút: `DraftButton`, `PreviousObservationButton`, `NextObservationButton`, `GroundButton`, `InsufficientButton`, `KhaiButton`, `OtherButton`, `ConfirmButton`, `FinalizeButton`, `CloseButton`.
  - Quy tắc `interactable` thật (`L34-36`):
    - `GroundButton.interactable = a.CanToggleDraftGround`
    - `InsufficientButton/KhaiButton/OtherButton/ConfirmButton.interactable = a.CanEditClaims`
    - `FinalizeButton.interactable = a.CanFinalizeDraft`
- **Ranh giới API Finalize bắt buộc (đồng bộ review PR `#138` & `#141`):**
  - **`Adapter.CanFinalizeDraft` / `FinalizeDraft()` (RAM hiện hành):** Chỉ kiểm `ClaimsOpen`, chưa `finalized`, và `confirmation == ClaimSignature` — **KHÔNG** kiểm `IO-OPEN-01`, `reviewed`, hay `fallChainReviewed`. UI không được viết mô tả sai sự thật rằng nút này đã qua bước review độc lập hay đã lưu ra đĩa.
  - **`FullInvestigationPersistence.TryFinalize` & Save/Load đĩa (`IO-OPEN-01`):** Vẫn **KHÓA**; chân trang hiển thị rõ `"Hồ sơ chỉ lưu trong RAM; lưu tệp đĩa chưa mở"`.
  - Không thay đổi rubric/IDs/gates hay mở `reviewed`/`fallChainReviewed`.

### 6.2. `EndingSummaryPanel.prefab` (Trình diễn 3 biến thể Ending — **`[D — PLANNED / INCONCLUSIVE]`**)
- **Hiện trạng trên `origin/main`:** `GameplayConfiguration.EndingText` / `EndingStage`, `GameplaySessionHost.Interact(Appointment)` → `Runtime.TryOpenEndingSummary()`, `EndingPlaying`; nội dung & trình diễn `D/ending` vẫn **chưa nghiệm thu (`INCONCLUSIVE`)**, callback chọn nhạc theo từng Ending cho `#46` là **`[D — PLANNED]`**.
- **Quy chuẩn sắc thái cho 3 màn Ending trung thực (`#40` / `#46`):**
  1. **Ending `C` (`Complete` — Hoàn tất hồ sơ):** Tông chữ ấm, trang trọng, tóm tắt rõ các căn cứ người chơi đã gắn; nhạc `MUS_03` nhẹ nhõm nhưng **không ăn mừng chiến thắng / không điểm số kiểu game show**.
  2. **Ending `A-treo` (`Open` — Điều tra còn mở):** Tông trầm lắng trung thực, nêu rõ những khoảng trống chưa đủ chứng cứ để kết luận; nhạc `MUS_04` quãng treo, **không mang cảm giác trách phạt hay thất bại**.
  3. **Ending `A-sai` (`Unsupported` — Khẳng định vượt chứng cứ):** Tông nghiêm túc, chỉ ra điểm chưa có căn cứ hỗ trợ cho cáo buộc; nhạc `MUS_05` trầm nặng tiết chế, **không chế giễu hay gây sốc kinh dị**.
- **Nút cuối màn Ending:** `Xem lại hồ sơ` (read-only) · `Chơi lại phiên mới` (reset RAM sạch) · *(mục tải lại bản lưu đĩa ghi rõ `PLANNED / IO-OPEN-01 khóa`)*.

---

## 7. Danh sách Prefab đích, Lock (`Assets/_Game/UI/Prefabs/`) & Khai báo `NOT RUN`

### 7.1. Prefab đích đề xuất (chỉ tạo bằng Unity Editor GUI khi mở lock từng file)
- `Assets/_Game/UI/Prefabs/InvestigationJournalPanel.prefab` (+ `.meta`) — `#26`
- `Assets/_Game/UI/Prefabs/PuppetComparisonPanel.prefab` & `PhysicalEvidenceComparisonPanel.prefab` (+ `.meta`) — `#27` (phối hợp N1 bảo toàn refs `T4_Panel`/`T5_Panel`)
- `Assets/_Game/UI/Prefabs/TraceLayerInspectionPanel.prefab`, `NailBoxComparisonPanel.prefab`, `RepairSequencePanel.prefab` (+ `.meta`) — `#28` (chờ producer N1 `#76`–`#78`)
- `Assets/_Game/UI/Prefabs/MechanismBoardPanel.prefab` & `HypothesisBoardPanel.prefab` (+ `.meta`) — `#29`
- `Assets/_Game/UI/Prefabs/CipherWorkspacePanel.prefab` & `DialoguePanel.prefab` (+ `.meta`) — `#30`
- `Assets/_Game/UI/Prefabs/ConclusionPanel.prefab` & `EndingSummaryPanel.prefab` (+ `.meta`) — `#31`

### 7.2. Khai báo minh bạch `NOT RUN` & Trạng thái Issues
- **Đã hoàn tất trong PR này:** Spec Handoff đối chiếu mã nguồn thật `origin/main` `7a673bf` cho 6 Issue `#26`–`#31` tại `Docs/ArtDirection/UI/JournalMinigamesConclusionSpec.md`.
- **`UNITY PREFAB GUI AUTHORING / T6-T8 PRODUCERS / ENDING CONTENT ACCEPTANCE / PLAY MODE / PLAYER BUILD`: `NOT RUN`.**
- **Trạng thái 6 Issues (`#26`, `#27`, `#28`, `#29`, `#30`, `#31`):** Giữ **`OPEN / PARTIAL`** (`Related to #26..#31`, tuyệt đối không đóng Issue nào khi merge PR tài liệu này).
