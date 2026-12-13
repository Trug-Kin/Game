# Module Handoff Spec — Evidence Inventory / Catalog UI (`#25` / `P2-013`)

- **Issue liên quan:** `#25` (`P2-013` — Evidence Inventory), bàn giao đầu vào gỡ artifact gate cho **`#71` (`P1-012`)**
- **Phiên bản / SHA nền đối chiếu:** `origin/main` `7a673bf04cdf0e374c7b2e49908b50418e749cc0` (nhận `#13`, `#18`, `#15`, `#70`, `#72`, `#83`, `#74`)
- **Owner sản phẩm:** `MeDoon33` (N2 — UI/UX & Narrative)
- **Người nhận bàn giao:** `Trug-Kin` (N1 — tích hợp `#71` & Merge Gatekeeper); phối hợp `anvodangiu` (N3 — icon/thumbnail vật chứng nếu có)
- **Trạng thái sản phẩm:**
  - **Module Handoff Specification (`#25` → `#71`):** **`READY FOR N1 REVIEW`** (đủ hợp đồng danh mục, `collected`/`viewed`/`empty`/filter/pagination/return, nguồn dữ liệu được phép hiển thị vs chống spoiler, API thật vs `PLANNED`, và quy chuẩn tên/folder/lock).
  - **Unity Editor Prefab GUI Authoring / Play Mode:** **`NOT RUN`** (chưa tạo `.prefab`/`.meta` trong `Assets/_Game/UI/Prefabs/`, giữ Issue `#25` ở trạng thái **`OPEN / PARTIAL`**).
- **Tuân thủ `UNITY EDITOR FIRST / SCRIPT LOGIC ONLY` (`PR #155`):** Mọi cấu trúc cố định (`EvidenceInventoryPanel.prefab`, `RectTransform`, card template, nút phân trang/lọc, `Button.OnClick`, `.meta`) bắt buộc được author trực tiếp trong **Unity Editor `6000.6.2f1` GUI**. Dynamic instantiation chỉ được phép nhân bản từ **card prefab/template đã author thủ công** với lifecycle dọn sạch khi đổi trang/bộ lọc/restore RAM.

---

## 1. Phạm vi & Đối chiếu API thật trên `origin/main` (`7a673bf`)

| Hạng mục | Bằng chứng C# thật trên `origin/main` (`7a673bf`) | Phân loại | Ghi chú cho `#25` & `#71` |
|---|---|---|---|
| **Mở / Đóng Modal Inventory (`P` / `Esc`)** | `GameplaySessionHost.Update` (`Assets/_Game/Scripts/Gameplay/GameplaySessionHost.cs:136-139`): nhấn `P` (khi `!Runtime.Paused` và không typing) mở `Runtime.SetModal(FullCaseModal.Inspect)` hoặc `Runtime.Cancel()`; nhấn `Esc` gọi `Runtime.Cancel()` | `[A — IMPLEMENTED]` | Inventory `#25` và Inspection `#24` hiện dùng chung modal `FullCaseModal.Inspect`; điều hướng nội bộ giữa Danh mục (`#25`) ↔ Xem cận (`#24`) do Presenter/View quản lý, không tự tạo modal trái contract |
| **Kho nguồn Evidence (`collected`/`viewed`)** | `FullInvestigationRuntime.GetRecords()` (`InvestigationCasePresenter.cs:77`): trả danh sách `FullEvidenceRecord` (`id`, `collected`, `viewed`, `observations`); lọc bỏ `r.id != "clip"` | `[A — IMPLEMENTED]` | **Bắt buộc phân biệt** với `InvestigationSession.dossier.observations` (`#18`): `collected`/`viewed` là trạng thái kho nguồn, KHÔNG phải observation canonical |
| **Tên hiển thị, Mô tả & Ghi nhận** | `InvestigationPresentationText.Evidence(id)` (`L12`), `Runtime.GetDescription(id)` (`L100`), `Runtime.GetRecordedNotes(id)` (`L101`) | `[A — IMPLEMENTED]` | Dùng tiêu đề tiếng Việt; không hiện `StableId` kỹ thuật |
| **Canonical Dossier Readers (Detached)** | `InvestigationSessionBinding` (`Assets/_Game/Scripts/Investigation/Runtime/InvestigationSessionBinding.cs:25-36, 77-78`): `ReadObservations()`, `ReadSessionSnapshot()`, `SessionGeneration` | `[A — IMPLEMENTED]` | UI đọc bản sao tách rời; khi `SessionGeneration` thay đổi (ví dụ sau `RestoreRam()`), Inventory **bắt buộc nạp lại toàn bộ danh mục** và reset selection nếu item cũ không còn tồn tại |
| **Phân trang hiện tại (Transitional Text)** | `InvestigationCasePresenter.cs:104-107`: phân trang `7` mục/trang (`Trang X/Y`) trong text panel | `[A — TRANSITIONAL]` | Nâng cấp sang Card Grid có bộ lọc & phân trang rõ ràng ở `#25`/`#71` |
| **UI Filter Metadata & Prefab uGUI** | Chưa có metadata nhóm hiển thị cố định trên `FullEvidenceRecord` và chưa có `EvidenceInventoryPanel.prefab` trong `Assets/_Game/UI/Prefabs/` | `[D — PLANNED (#25/#71)]` | Bảng mapping nhóm hiển thị nằm tại Mục 2.1 bên dưới (read-only presentation mapping, không thay đổi schema DTO) |

---

## 2. Hợp đồng chức năng: Danh mục, `collected`/`viewed`, `empty`, Filter, Pagination & Return

### 2.1. Danh mục (`Catalog`) & Nhóm lọc (`Filter`)

| Tab Filter (nhãn người chơi) | Mã nội bộ trình bày (UI-only) | Đối tượng thuộc nhóm (lọc chỉ theo `id` đã có trên runtime) | Ghi chú chống spoiler |
|---|---|---|---|
| **`Tất cả`** *(mặc định)* | `All` | Toàn bộ vật chứng đã `collected` hoặc `viewed` (trừ `clip` và `phone`) | Sắp xếp ưu tiên mới thu gần nhất hoặc theo thứ tự thu nhận nhất quán |
| **`Hiện trường & Vật lý`** | `Physical` | Vệt trượt (`slide`), mảnh vải (`fabric`), áo (`coat`), dấu giày (`shoeprint`), giày (`shoe`, `shoecontrol`), rối (`r03`, `r12`), hộp đinh / dấu sàn / cơ cấu hiện trường (`hook`, `mechanism`, ...) | Không hiện nhãn đáp án (ví dụ không ghi *"vải của Khải"* hay *"giày thủ phạm"*) |
| **`Tài liệu & Mật thư`** | `Documents` | Các mật thư (`letter.bao`, `letter.mai`, `letter.tung`, `letter.lan`), giấy/nháp (`paper.khai`), phiếu (`receipt.channel`, `M2`), biên bản (`M3`), sổ (`M1`, `M6`, `log.homestay`), bản thỏa thuận (`M5`), nguồn giấy tờ khác | Mật thư chưa `Decoded(id)` chỉ hiện mô tả vật lý trung tính trên thẻ (`#39`) |
| **`Mẫu & Đối chiếu`** | `Samples` | Bộ mẫu đối chiếu (`samples`, `coat`, `shoe`, `shoecontrol`, `fabric`, `shoeprint`) đã mở hợp lệ sau khi có quyền/nguồn thật | Chỉ hiện vật thực sự đã thu/mở; không hiện bóng ma (silhouette) vật chưa thu |

- **Lọc phụ trạng thái (tùy chọn gọn trên thanh phụ):** `Tất cả trạng thái` | `Chưa ghi quan sát` | `Đã ghi quan sát`.
- **Thao tác đổi Filter:** Click chuột vào tab hoặc nhấn `Q` / `E` (`LB` / `RB` trên gamepad). Đổi tab lập tức đưa `currentPage = 0` và chuyển focus vào thẻ đầu tiên của trang (hoặc nút `Xem tất cả` nếu tab rỗng).

### 2.2. Phân biệt trạng thái `collected` / `viewed` / `recorded` (Phi màu, khớp `#18`)

| Trạng thái dữ liệu nguồn | Điều kiện kiểm trên API thật | Hiển thị trên Card Inventory (bắt buộc phi màu) | Hành vi khi bấm chọn (`Enter` / Click) |
|---|---|---|---|
| **Chưa có (`!collected && !viewed`)** | Không nằm trong danh sách hợp lệ | **KHÔNG hiển thị thẻ** (chống lộ danh sách vật chứng chưa khám phá) | N/A |
| **Đã thu — Chưa khám (`collected && !viewed`)** | `record.collected && !record.viewed` | Khung nhấn nhẹ + badge phi màu **`[Mới]`** (`● Chưa khám`) | Mở Evidence Inspection `#24` (`Inspect(id)`) để xem lần đầu → cập nhật `viewed = true` |
| **Đã khám — Chưa ghi (`viewed`, `0` ghi nhận)** | `record.viewed && GetRecordedNotes(id).Length == 0` | Badge phi màu **`[Đã khám]`** (biểu tượng mắt + chữ) | Mở `#24` ở chế độ xem lại (`Replay`) để đọc mô tả/Transcript hoặc chọn `Ghi quan sát` |
| **Đã ghi quan sát (`recorded`)** | `GetRecordedNotes(id).Length > 0` (hoặc có observation ứng với nguồn trong `ReadObservations()`) | Badge phi màu **`[Đã ghi]`** (biểu tượng bút/tích + chữ + số mục đã ghi, ví dụ `Đã ghi (1)`) | Mở `#24` xem lại đầy đủ + danh sách ghi nhận đã chốt |

> **Ràng buộc bất biến (`#18` / `#72`):** Inventory chỉ **hiển thị** trạng thái; mở Inventory hoặc chọn thẻ **tuyệt đối không** gọi `TryRecordObservation`, không tự cấp `R03R12` / `T5.fabric` / `T5.shoe` / `T9.return`, và không đánh đồng `viewed` với `recorded`.

### 2.3. Trạng thái Rỗng (`Empty State`)
1. **Rỗng toàn bộ hồ sơ (`totalEligibleRecords == 0`):**
   - Ẩn lưới thẻ & thanh phân trang.
   - Hiển thị hộp thông điệp trung tính ở giữa khung:
     - Tiêu đề: **`Hồ sơ vật chứng đang trống`**
     - Nội dung: **`Bạn chưa thu hoặc khám vật chứng nào. Hãy quan sát hiện trường và nhấn E để kiểm tra các chi tiết xung quanh.`**
   - Đặt focus mặc định vào nút **`Đóng / Trở lại`** (tuyệt đối không để `EventSystem` mất focus hoặc kẹt trên object bị tắt).
2. **Rỗng theo bộ lọc hiện tại (`totalEligibleRecords > 0 && filteredCount == 0`):**
   - Hiển thị thông điệp: **`Chưa có vật chứng nào thuộc nhóm này.`** kèm nút **`Xem tất cả`** (`ResetFilter()`).
   - Đặt focus mặc định vào nút **`Xem tất cả`**.

### 2.4. Phân trang (`Pagination`)
- **Mức chuẩn uGUI Production (`#25`):** Lưới **6 thẻ/trang** (`2 cột × 3 hàng`) hoặc **8 thẻ/trang** (`2 cột × 4 hàng`) có kích thước cố định, đảm bảo chữ tiếng Việt không bị cắt và không phải cuộn thanh trượt lồng nhau ở `1280×720`, `1920×1080`, `2560×1440`. *(Trong giai đoạn text transition trước khi dựng card grid, giữ tương thích `7` dòng/trang của `InvestigationCasePresenter.cs:104-107`.)*
- **Điều khiển trang:**
  - Cụm `PaginationBar` phía dưới lưới: **`[◀ Trang trước]`** · **`Trang X / Y`** · **`[Trang sau ▶]`** (tắt hiển thị hoặc mờ `Disabled` khi `totalPages <= 1`).
  - Hỗ trợ phím `PageUp` / `PageDown` hoặc nút mũi tên chuyển sang nút `Trang trước`/`Trang sau`.
  - Khi đổi trang: nếu focus đang ở nút `Trang sau` mà sang trang cuối nút đó bị `Disabled`, lập tức chuyển focus sang `Trang trước` hoặc thẻ đầu tiên của trang mới (tránh dead focus).

### 2.5. Luồng Quay lại (`Return Flow`) & Đồng bộ `RestoreRam()`
- **Từ Inventory `#25` → mở Inspection `#24` → bấm `Esc` / `Đóng`:**
  - Đóng lớp `#24` và quay lại đúng Inventory `#25` (giữ nguyên `FullCaseModal.Inspect`), **bảo toàn `activeFilter`, `activeStatusFilter`, `currentPage`, và `lastSelectedEvidenceId`**.
  - Trả focus bàn phím/gamepad về đúng thẻ `lastSelectedEvidenceId` (nếu thẻ đổi badge từ `[Mới]` → `[Đã khám]` hoặc `[Đã ghi]`, làm mới badge tại chỗ).
- **Từ Inventory `#25` → bấm `Esc` / `P` / nút `Đóng`:**
  - Gọi `Runtime.Cancel()` đóng `FullCaseModal.Inspect`; `GameplaySessionHost` tự khôi phục `WorldInputAvailable`, `Movement`, `Look`, và `Cursor.lockState = Locked`.
- **Sau khi `RestoreRam()` (`SessionGeneration` thay đổi):**
  - Controller kiểm `binding.SessionGeneration != lastObservedGeneration` → làm mới hoàn toàn danh sách từ `Runtime.GetRecords()` + `binding.ReadObservations()`; nếu `currentPage >= totalPages` thì kẹp về trang hợp lệ cuối cùng; không giữ con trỏ tới record cũ đã detached.

---

## 3. Nguồn dữ liệu được phép hiển thị & Ràng buộc Chống Spoiler

### 3.1. Bảng nguồn dữ liệu ĐƯỢC PHÉP vs CẤM

| Dữ liệu | Được phép hiển thị trên `#25`? | Nguồn đọc hợp lệ (`origin/main` `7a673bf`) | Quy tắc lọc / chống spoiler |
|---|---|---|---|
| **Tiêu đề tiếng Việt vật chứng** | **CÓ** | `InvestigationPresentationText.Evidence(id)` (`L12`) / title canon `#39` | Cấm hiện `StableId` (`shoeprint`, `M1`–`M6`, `T5.fabric`, `R03R12`) |
| **Tóm tắt ngắn trên thẻ (`1–2` dòng)** | **CÓ (có điều kiện)** | `Runtime.GetDescription(id)` (rút gọn theo giới hạn dòng, có `...`) | **CHẶN SPOILER MẬT THƯ (`#39`):** `letter.bao`, `letter.mai`, `letter.tung`, `letter.lan` trước `Decoded(id)` chỉ hiển thị mô tả vật lý trung tính (giấy/mực/nơi thu), không lộ nghĩa hay giờ hẹn |
| **Địa điểm thu thập** | **CÓ** | `InvestigationPresentationText.Place(locationId)` (`L11`) | Hiển thị tên tiếng Việt (`Xưởng`, `Homestay`, `Chợ`, ...) |
| **Trạng thái nguồn (`Mới` / `Đã khám` / `Đã ghi`)** | **CÓ** | `FullEvidenceRecord.collected`, `.viewed`, `Runtime.GetRecordedNotes(id)`, `InvestigationSessionBinding.ReadObservations()` | Dùng nhãn + icon phi màu; không đánh đồng `viewed` với `recorded` |
| **`clip` (v3.6 đã bỏ — `NARR-CLIP-01`)** | **CẤM TUYỆT ĐỐI** | Phải lọc cứng `r.id != "clip"` (`InvestigationCasePresenter.cs:77`) | Không bao giờ xuất hiện trong Inventory hay tổng đếm |
| **`phone` (thiết bị liên lạc)** | **TÁCH RIÊNG** | `r.id != "phone"` khỏi lưới vật chứng vụ án | Điện thoại thuộc luồng `Phone S-05` (`#23` `PLANNED`), không trộn thành thẻ vật chứng |
| **Lời khai NPC (`GetHeardStatements`)** | **KHÔNG TRỘN VÀO LƯỚI VẬT CHỨNG** | Thuộc Journal / Hồ sơ lời khai (`#26`, `#40`) | `InvestigationCasePresenter.cs:86` hiện gộp tạm lời kể vào màn `Inspect` text; ở uGUI production `#25` tách riêng lưới Vật chứng khỏi tab Lời kể (`#26`) để tránh rối người chơi |
| **Ghi chú `T10` (`ReadNotes`), `Claims`, `reviewed`/`fallChainReviewed`, gợi ý đúng/sai** | **CẤM** | Thuộc `T10` (`#29`) & `Claims` (`#31`) | Inventory tuyệt đối không chấm đúng/sai, không gợi ý thủ phạm |

---

## 4. Quy chuẩn Tên, Thư mục, Hierarchy Prefab & Thỏa thuận Lock (`#3` / `#25` / `#71`)

### 4.1. Đường dẫn, Ownership & Thỏa thuận Lock
- **Thư mục chuẩn trên `main` (`#3` CLOSED):** `Assets/_Game/UI/Prefabs/` (CODEOWNER `@MeDoon33`, quy định tại `Assets/_Game/UI/Prefabs/README.md`).
- **Tên file đích đề xuất (chỉ tạo sau khi đăng ký lock trong Issue `#25` / `#71`):**
  - `Assets/_Game/UI/Prefabs/EvidenceInventoryPanel.prefab` (+ `.meta`)
  - `Assets/_Game/UI/Prefabs/EvidenceInventoryCardItem.prefab` (+ `.meta` — template thẻ vật chứng dựng thủ công để controller nhân bản động đúng chuẩn `PR #155`)
- **Thỏa thuận lock với N1 (`#71`):** Nếu N1 cần dựng trực tiếp bản view Inventory trong Unity Editor cho `#71` theo spec này trước khi N2 bàn giao prefab hoàn chỉnh, N1 và N2 chốt lock từng file `.prefab` + `.meta` trong comment Issue `#25`/`#71` để tránh chỉnh sửa song song, giữ đúng tên chức năng trên và bàn giao lại cho N2 hoàn thiện mỹ thuật/sprite (`#5`/`#6`).

### 4.2. Cấu trúc Hierarchy đề xuất (Author thủ công trong Unity Editor GUI)
```text
EvidenceInventoryRoot                   [Controller component đặt tại root luôn active; KHÔNG tắt object này]
└── EvidenceInventoryPanel              [RectTransform full-screen overlay; ẩn khi mở Inspection #24 đè lên hoặc switch sub-view]
    ├── BackdropDim                     [Image #161412 alpha 0.80, RaycastTarget = true]
    ├── HeaderBar
    │   ├── PanelTitleText              ["Hồ sơ vật chứng"]
    │   ├── CollectedCountBadge         [Ví dụ: "Đã thu: 6" — chỉ đếm vật hợp lệ, không lộ tổng số vật chưa khám phá nếu gây spoiler]
    │   └── CloseButton                 [Button OnClick -> Controller.CloseInventory()]
    ├── FilterTabBar                    [HorizontalLayoutGroup]
    │   ├── FilterAllButton             ["Tất cả"]
    │   ├── FilterPhysicalButton        ["Hiện trường & Vật lý"]
    │   ├── FilterDocumentsButton       ["Tài liệu & Mật thư"]
    │   ├── FilterSamplesButton         ["Mẫu & Đối chiếu"]
    │   └── StatusFilterToggleButton    ["Trạng thái: Tất cả / Chưa ghi / Đã ghi"]
    ├── ContentArea
    │   ├── CardGridRoot                [GridLayoutGroup 2 cột × 3 hàng (hoặc 2×4), chứa các instance từ EvidenceInventoryCardItem]
    │   └── EmptyStateContainer         [Hiện khi danh sách rỗng hoặc filter rỗng]
    │       ├── EmptyStateTitleText
    │       ├── EmptyStateBodyText
    │       └── ResetFilterButton       [Chỉ hiện khi rỗng do bộ lọc; ẩn khi rỗng toàn bộ hồ sơ]
    ├── PaginationBar                   [HorizontalLayoutGroup]
    │   ├── PrevPageButton              [Button OnClick -> Controller.PreviousPage()]
    │   ├── PageIndicatorText           ["Trang 1 / 2"]
    │   └── NextPageButton              [Button OnClick -> Controller.NextPage()]
    └── FooterHintBar                   [Gợi ý phím: Q/E đổi nhóm • ↑↓←→ chọn • Enter khám vật • Esc đóng]

EvidenceInventoryCardItem (Prefab template dựng thủ công)
├── CardButton                          [Button với đủ 7 state #4, viền focus >= 2 px]
├── ThumbnailFrame                      [Icon nhóm / ảnh thu nhỏ tĩnh, RaycastTarget = false]
├── CardTitleText                       [Tên tiếng Việt từ InvestigationPresentationText.Evidence(id)]
├── LocationTagText                     [Tên khu vực tiếng Việt]
├── ShortSummaryText                    [1–2 dòng mô tả trung tính, chặn spoiler mật thư chưa giải]
└── StatusBadge                         [Nhãn phi màu: [Mới] / [Đã khám] / [Đã ghi (n)]]
```

### 4.3. Ràng buộc Prefab & Danh sách phần còn thiếu (`WAITING / PLANNED`)
- `Controller` đặt tại `EvidenceInventoryRoot` tách khỏi `EvidenceInventoryPanel`; prefab asset **không** lưu scene reference tới `GameplaySystems` hay world objects.
- Khi nhân bản `EvidenceInventoryCardItem` vào `CardGridRoot`, phải hủy/thu hồi đúng các instance cũ khi đổi trang/filter/restore RAM (không tích lũy object rác).
- **Danh sách chờ phối hợp:**
  1. **N1 (`#71`):** `EvidenceInventoryController` C# logic-only + nối chuyển cảnh mượt giữa `#25` (Danh mục) ↔ `#24` (Xem cận) trong `FullCaseModal.Inspect` + đồng bộ `SessionGeneration`.
  2. **N2 (`#5`, `#6`, `#7`):** Hoàn tất review/merge PR `#141`, `#121`, `#122` cho font tiếng Việt TMP và sprite 9-slice/icon trạng thái.
  3. **N2 (`#42`):** SFX bấm tab/chuyển trang/mở sổ (`UI_01`, `UI_02`, `UI_03` đã chuẩn bị `Prep42` ở PR `#159`).

---

## 5. Tiêu chí nghiệm thu & Khai báo `NOT RUN` (`#25`)

### 5.1. Checklist nghiệm thu khi dựng prefab & chạy Play Mode (`#25` + `#71`)
- [ ] Hồ sơ trống khi mới khởi tạo hiện đúng `EmptyState`, không lỗi null, focus đặt đúng tại `Đóng`.
- [ ] Thu vật (`collected`) nhưng chưa xem hiện `[Mới]`; xem xong hiện `[Đã khám]`; ghi quan sát hiện `[Đã ghi]`; không tự cấp observation từ Inventory.
- [ ] Lọc theo 4 nhóm + lọc phụ trạng thái hoạt động đúng; tab rỗng hiện nút `Xem tất cả`; đổi filter reset về trang 1.
- [ ] Phân trang `Trang trước` / `Trang sau` không bị dead focus ở biên; hiển thị rõ ở `1280×720`, `1920×1080`, `2560×1440`.
- [ ] Chọn thẻ mở `#24` rồi bấm `Esc` quay lại đúng `#25` giữ nguyên `filter`, `page`, và focus đúng thẻ vừa chọn; bấm `Esc` lần nữa trả sạch về world.
- [ ] `clip` tuyệt đối không xuất hiện; mật thư chưa `Decoded` không lộ đáp án trên thẻ; sau `RestoreRam()` danh mục đồng bộ theo `SessionGeneration` mới, không giữ stale record.

### 5.2. Trạng thái thực tế hiện tại
- **Hoàn tất trong PR này:** Tài liệu Spec Handoff `#25` → `#71` tại `Docs/ArtDirection/UI/EvidenceInventorySpec.md` đối chiếu trực tiếp C# trên `origin/main` `7a673bf`.
- **`UNITY PREFAB AUTHORING / CARD TEMPLATE / PLAY MODE / PLAYER BUILD`: `NOT RUN`.**
- **Trạng thái Issue `#25`:** Giữ **`OPEN / PARTIAL`** (`Related to #25`, tuyệt đối không đóng Issue cho tới khi hoàn tất dựng prefab GUI & nghiệm thu Play Mode).
