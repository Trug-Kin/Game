# UI Style Guide & UX Guidelines — CON RỐI

Căn cứ: GDD v3.7 §9 & §10.4–10.5, [VisualDirection.md](VisualDirection.md), [NamingConvention.md](../Technical/NamingConvention.md), [IntegrationGuide.md](../Technical/IntegrationGuide.md), [TaskDependencies.md](../Production/TaskDependencies.md).
Cập nhật: 04/12/2026 theo Issue `#4` (`P2-001` — UI Style Guide, đã rà soát review PR `#119`).
Owner: **MeDoon33** (UI/UX, Narrative, Audio). Phối hợp: **Trug-Kin** (contract component/state/tích hợp `Investigation.unity`), **anvodangiu** (model/texture vật chứng cận cảnh).

Tài liệu này là quy chuẩn thiết kế UI/UX chính thức cho toàn bộ các màn hình và prefab uGUI của CON RỐI ở mốc M0. Phạm vi `#4` dừng ở thiết kế hệ thống UI, một màn hình mẫu trực quan và quy chuẩn triển khai uGUI thủ công; chọn file font Việt/license thuộc `#5`, bộ icon thuộc `#6`, wireframe toàn vòng chơi thuộc `#7`, thư mục prefab gốc `Assets/_Game/UI/Prefabs` đã chốt ở `#3`, dựng prefab sản xuất thuộc `#19`–`#31`.

---

## 1. Kiểm tra hiện trạng & Phân loại baseline (`origin/main` `63a1f148`)

Đối chiếu bản gốc `Docs/ArtDirection/UIUXGuide.md` (02/12/2026), `Investigation.unity` (`UI/GameCanvas`, `T4_Panel`, `T5_Panel`), `Assets/_Game/UI/Prefabs/README.md` (`#3`, `ecaa8cd`) và `IntegrationGuide.md` (`#13` `5addd571`, `#18` `18e80681`):

| Nhóm nội dung | Phân loại | Hiện trạng quan sát được & Quyết định xử lý |
|---|---|---|
| Flow chuẩn toàn vòng chơi & bảng màn hình (`Main Menu` → `Conclusion`) | **KEEP** | Giữ nguyên mạch `Explore → E → Inspect/So sánh → Esc` (riêng `R` mới có ở viewer/`T5`; hỗ trợ `R` toàn cục cho `T4`/modal khác là `PLANNED`), quy tắc khóa modal, không lộ ID/debug label và không đổi canon/grader |
| Nguyên tắc handoff wireframe/prefab & authoring thủ công Editor | **KEEP** | Giữ nguyên quy tắc dựng tay trong Unity Editor, cấm script sinh UI/YAML/Reflection, giữ Play Mode walkthrough khi dựng prefab |
| Cảnh báo GDD v3.7 (không mã hóa đáp án bằng màu, không mở ending/gate) | **KEEP** | Giữ nguyên làm nền bắt buộc cho mọi quy chuẩn bên dưới |
| Mục Style & Accessibility + ngưỡng `1080p` | **IMPROVE** | Bản gốc mới nêu định hướng chung (`4.5:1`, không ép diegetic); bổ sung bảng mã màu Hex/RGBA, thang chữ px cụ thể gắn với `CanvasScaler` `1920 x 1080` (`Match = 0.5`) đang có trong `Investigation.unity` |
| Hệ thống Spacing/Alignment, Panel/Button/Icon/Prompt, 7 State (gồm `Error`), Modal/Focus stack, đọc vật chứng/subtitle, giảm che khuất môi trường | **MISSING** | Bổ sung đầy đủ thông số định lượng ở Mục 3 để người khác dựng lại UI mà không phải tự đoán |
| Màn hình điều tra mẫu trực quan & Quy chuẩn triển khai uGUI phân biệt contract thật vs chờ N1 | **MISSING** | Bổ sung màn mẫu `PuppetComparisonPanel` (nâng cấp từ `T4_Panel` trắng đục `a=0.392`) ở Mục 4 và quy chuẩn triển khai Unity ở Mục 5 |

---

## 2. Flow chuẩn theo GDD v3.7

Explore → prompt `E` theo ngữ cảnh → inspect / đối chiếu → `Esc` (hoặc `R` tại `T5`/viewer đã kiểm) đóng về explore. Journal / Phone mở riêng; chọn fact đã khám → xem nguồn → ghi giả thuyết (T10 chỉ là ghi chú cá nhân, không tham gia chấm). Conclusion chọn claim + grounds → confirm → hiển thị giới hạn kết luận; finalization giữ khóa cho tới khi nội dung được duyệt. `Esc` luôn đóng lớp trên cùng trước; pause/resume không mất dữ liệu RAM; movement/camera khóa khi mở modal. Không chồng nhiều panel che nhau, không lộ ID nội bộ (`T1`–`T11`, `P1`–`P3`, `Đ1`–`Đ6`, `R03R12`, `TEST_ONLY`, namespace, debug label) ra chữ người chơi.

| Màn | Input / State | UI Output / Điều hướng | Acceptance |
|---|---|---|---|
| Main Menu / Settings / Pause | Start / Settings / Pause | Focus tuần tự, back/confirm/cancel rõ; volume/subtitle/reduced effects theo phạm vi duyệt | Font Việt đầy đủ dấu, scaling chuẩn, không mất RAM state |
| HUD / Prompt / Tutorial | Target / eligibility / objective | Gợi thao tác ngắn theo phím đang dùng, chỉ hiện thông tin đã biết | Không spam, không tự giải puzzle |
| Phone / Dialogue | Topic / known evidence / call | Đọc rõ, history, skip/cancel, subtitle timing | Không topic lộ đáp án; hỗ trợ keyboard/mouse |
| Inventory / Journal | Discovered evidence / notes RAM | Card/filter/nguồn thu; empty state hữu ích | Không hiển thị vật chứng chưa khám |
| Inspection / Comparison | Model pose / zoom / feature | Xoay/zoom/reset/so sánh cùng scale, nền trung tính | Dấu vết đọc được không chỉ bằng màu |
| Timeline / Hypothesis | Facts + unverified links | Phân biệt đã quan sát vs giả thuyết bằng chữ + icon | Không đổi grader; giữ `Chưa phân biệt` hợp lệ |
| Minigames (`T1`–`T11`) | Input validator / feedback | Thiếu / chưa khớp / đã ghi kèm giải thích phạm vi | Giữ nguyên `T4`/`T5` source, `T9` 8 ca, `T10` notes only |
| Conclusion / Ending / Hint | Claim / grounds / hint tier | Kiểm căn cứ, cho chọn `Chưa đủ chứng minh` | Ending khóa cho tới content approval |

---

## 3. Hệ thống UI (Design Tokens & Quy chuẩn chi tiết)

### 3.1. Bảng màu & Ý nghĩa từng màu

Hệ màu lấy cảm hứng từ **Đà Lạt lạnh ẩm (`Cinematic Realism, u ám`)** kết hợp **giấy hồ sơ cũ và ánh đèn bàn xưởng ~3000K**, thay thế hoàn toàn màu trắng đục mặc định (`#FFFFFF` alpha `0.392`) và nút `UISprite` xám-trắng của prototype. Tuyệt đối không dùng màu sắc đơn lẻ để báo đúng/sai hay mã hóa đáp án vật chứng.

| Token | Mã Hex | RGBA (Unity `0–1`) | Ý nghĩa & Vai trò sử dụng |
|---|---|---|---|
| `Surface.Backdrop` | `#121518` | `(0.071, 0.082, 0.094, 0.88)` | Lớp phủ tối sau modal panel để tách UI khỏi cảnh 3D và chặn click xuyên xuống world |
| `Surface.PanelDark` | `#1E2328` | `(0.118, 0.137, 0.157, 0.96)` | Nền khung panel chính (HUD, Pause, Settings, khung ngoài Minigame, Bàn cơ cấu) |
| `Surface.SlotDark` | `#2A3138` | `(0.165, 0.192, 0.220, 1.00)` | Ô tương tác, nút chọn trên nền tối, thẻ chưa chọn |
| `Surface.HeaderFooter` | `#171B1F` | `(0.090, 0.106, 0.122, 0.98)` | Thanh tiêu đề trên (Header) và thanh hành động dưới (Footer) trong modal |
| `Surface.Paper` | `#E8E0CE` | `(0.910, 0.878, 0.808, 1.00)` | Thẻ hồ sơ, thẻ buổi sửa, trang sổ tay, tờ tài liệu đọc dài |
| `Surface.PaperSubtle` | `#D7CEB9` | `(0.843, 0.808, 0.725, 1.00)` | Khối trích dẫn phụ, hộp nguồn thu trên nền giấy |
| `Border.Subtle` | `#4A525B` | `(0.290, 0.322, 0.357, 1.00)` | Viền chia cột, viền nút chuẩn trên nền tối |
| `Border.Paper` | `#8F846F` | `(0.561, 0.518, 0.435, 1.00)` | Viền thẻ giấy, đường kẻ phân cách trên nền giấy |
| `Text.OnDark` | `#EFECE4` | `(0.937, 0.925, 0.894, 1.00)` | Chữ chính trên nền tối (tránh trắng tinh `#FFFFFF` gây lóa mắt) |
| `Text.OnDarkMuted` | `#B2ACA0` | `(0.698, 0.675, 0.627, 1.00)` | Chữ phụ, gợi ý phím tắt (`Esc · Đóng`), metadata phụ trên nền tối |
| `Text.OnPaper` | `#1F1D19` | `(0.122, 0.114, 0.098, 1.00)` | Chữ mực chính trên nền giấy hồ sơ |
| `Text.OnPaperMuted` | `#544E43` | `(0.329, 0.306, 0.263, 1.00)` | Chữ chú thích nguồn thu, phụ lục trên nền giấy |
| `Accent.LampAmber` | `#C88D3E` | `(0.784, 0.553, 0.243, 1.00)` | Điểm nhấn đèn bàn xưởng: viền Focus, thanh đánh dấu mục đang chọn, nút hành động chính |
| `Accent.LampAmberHover` | `#DDA558` | `(0.867, 0.647, 0.345, 1.00)` | Trạng thái Hover/Pressed của nút hành động chính |
| `State.VerifiedDark` | `#6FA883` | `(0.435, 0.659, 0.514, 1.00)` | Đã ghi nhận / Khớp đối chiếu trên nền tối (bắt buộc kèm `[✓]` + chữ) |
| `State.VerifiedPaper` | `#2F6342` | `(0.184, 0.388, 0.259, 1.00)` | Đã ghi nhận / Phù hợp trên nền giấy (bắt buộc kèm `[✓]` + chữ) |
| `State.WarningDark` | `#D19E4E` | `(0.820, 0.620, 0.306, 1.00)` | Thiếu lựa chọn / Chưa phân biệt (bắt buộc kèm `[?]` + chữ) |
| `State.ErrorDark` | `#D46A62` | `(0.831, 0.416, 0.380, 1.00)` | Chưa khớp / Mâu thuẫn / Thiếu reference (bắt buộc kèm `[!]` + chữ) |
| `State.ErrorSurface` | `#2D1E1E` | `(0.176, 0.118, 0.118, 0.96)` | Nền khối phản hồi khi đang báo trạng thái Error |
| `State.Disabled` | `#5C636B` | `(0.361, 0.392, 0.420, 0.65)` | Chữ và viền khi điều khiển không khả dụng |

- **Ngưỡng tương phản mục tiêu:** Văn bản thường `>= 4.5:1`, tiêu đề lớn/icon chức năng `>= 3.0:1` (cần đo xác minh trên màn hình render thực tế khi dựng prefab ở `#5`, `#19`–`#31`; không tuyên bố đã đo PASS trước khi đo).

### 3.2. Typography, Phân cấp nội dung & Khả năng đọc tiếng Việt

Quy chuẩn kích thước tính trên khung tham chiếu `1920 x 1080` (`Match = 0.5`). Việc chọn gói font cụ thể có license phát hành và kiểm tra đủ dấu tiếng Việt thuộc `#5` (`P2-004`).

| Vai trò chữ | Cỡ chuẩn (`1080p`) | Cỡ tối thiểu | Kiểu chữ | Line Spacing | Phạm vi sử dụng |
|---|---|---|---|---|---|
| `Title.Screen` | `32 px` | `28 px` | SemiBold / Bold | `1.20` | Tiêu đề modal, tiêu đề hồ sơ, Main Menu |
| `Title.Section` | `24 px` | `22 px` | SemiBold | `1.25` | Tiêu đề cột, tên vật chứng, đề mục thẻ sửa |
| `Body.Primary` | `20 px` | `18 px` | Regular | `1.35` | Nội dung tài liệu, mô tả vật chứng, phản hồi điều tra |
| `Control.Button` | `20 px` | `18 px` | Medium / SemiBold | `1.15` | Nhãn nút hành động, tab, ô chọn–đặt |
| `HUD.Prompt` | `20 px` | `18 px` | Medium | `1.20` | Interaction prompt (`E · Kiểm tra...`), mục tiêu góc trên |
| `Subtitle.Dialogue` | `22 px` | `20 px` | Regular / Medium | `1.30` | Phụ đề lời thoại NPC, chú thích âm thanh |
| `Caption.Meta` | `16 px` | `16 px` | Regular / Italic | `1.25` | Nguồn thu, gợi ý phím (`Esc · Đóng`), nhãn phụ |

- **Quy tắc khả năng đọc tiếng Việt:**
  - Không đặt bất kỳ chữ người chơi nào nhỏ hơn `16 px` ở `1080p`.
  - `Line Spacing >= 1.25` (nội dung dài `1.35`) để các chữ chồng dấu (`ệ`, `ữ`, `ậ`, `ổ`, `ặ`) không dính dòng trên/dưới.
  - Khung `Text` có nền phải chừa padding trên/dưới tối thiểu `6 px` và đặt `Vertical Overflow = Overflow` (hoặc bọc trong `ScrollRect` với văn bản dài) để không bao giờ bị xén nửa dấu.
  - Khi cần dùng `Best Fit`, khóa chặt `Min Size >= 16`, `Max Size` bằng cỡ chuẩn của vai trò để không lệch kích thước giữa các nút cạnh nhau.
  - **Tương thích code hiện tại:** Các component thật đang dùng `UnityEngine.UI.Text` (`PuppetComparison`, `PhysicalEvidenceComparison`, `MechanismBoardUI`, `HypothesisBoardUI`, `ConclusionPanelUI`). Style Guide dùng chung thông số kích thước cho cả `Text` và `TMP` (nếu sau này `#5`/`#13` thống nhất chuyển đổi).

### 3.3. Spacing, Padding, Margin & Alignment

- **Đơn vị lưới:** `8 px` (`4 px` chỉ dùng cho viền khung `1–4 px` và khoảng đệm icon nhỏ).
- **Thang khoảng cách chuẩn:** `4` · `8` · `12` · `16` · `24` · `32` · `48 px`.
- **Safe Area & Margin ngoài (`1920 x 1080`):**
  - Khoảng lề an toàn ngoài biên màn hình cho mọi HUD: tối thiểu **`48 px` ngang** (trái/phải) và **`36 px` dọc** (trên/dưới).
  - Khoảng thở tối thiểu của modal so với mép màn hình: `>= 96 px` ngang, `>= 90 px` dọc (tối đa `1440 x 860 px` cho modal lớn để luôn thấy không gian xung quanh).
- **Padding & Gap bên trong:**
  - Padding trong panel modal: `24 px` (panel vừa) hoặc `28–32 px` (panel 2 cột).
  - Padding trong thẻ giấy hồ sơ (`Surface.Paper`): `24 px` đều 4 cạnh.
  - Gap giữa 2 cột chính: `24 px`; gap giữa các nút cùng nhóm: `12 px` (ngang) hoặc `12–16 px` (dọc); gap giữa icon và chữ trong cùng 1 nút: `8–10 px`.
- **Quy tắc Alignment (Căn lề):**
  - **Căn trái (`Left`):** Toàn bộ đoạn văn bản hồ sơ, lời khai, feedback dài, danh sách vật chứng, tiêu đề cột (tiếng Việt đọc nhanh và ổn định nhất khi căn trái).
  - **Căn giữa (`Center`):** Nhãn nút hành động ngắn (`Đối chiếu`, `Đóng`), badge phím tắt (`[E]`, `[Esc]`), chữ trong `Interaction Prompt`, và `Subtitle` tối đa 2 dòng.
  - **Căn phải (`Right`):** Nhóm nút hành động chính ở Footer modal (`[Đóng]` bên trái, `[Đối chiếu]` nằm ngoài cùng bên phải để thuận mắt đọc từ trái sang phải).

### 3.4. Quy chuẩn Panel, Button, Icon & Interaction Prompt

| Thành phần | Quy chuẩn kích thước & cấu tạo | Ràng buộc chức năng & thẩm mỹ |
|---|---|---|
| **Panel (Modal / Card)** | Max container `1440 x 860 px` (modal lớn) hoặc `680–920 px` rộng (panel vừa). Header cao `64 px`, Footer cao `72–76 px`. Viền `1–2 px` (`Border.Subtle` / `Border.Paper`). | Không bo góc quá tròn kiểu app hiện đại (`corner <= 2–4 px` hoặc vuông sắc nét có viền mảnh). Bắt buộc có `Backdrop` `#121518` @ `88%` phía sau modal. |
| **Button** | Chiều cao tối thiểu `48 px` (chuẩn `52–56 px`), chiều rộng tối thiểu `140 px`, padding ngang chữ `>= 20 px`. | Phân biệt 3 cấp: **Primary** (viền `Accent.LampAmber` `2 px`, nền `#382B1B`), **Secondary** (nền `SlotDark`, viền `Border.Subtle`), **Ghost/Close** (viền mảnh `1 px`, chữ `Text.OnDarkMuted`). |
| **Icon** | Cỡ chuẩn `16 px` (inline tag), `20 px` (trong nút), `24 px` (tab/mục lục), `32 px` (trạng thái lớn). Nét vẽ `1.5–2 px` đồng nhất. | Monochrome/line-art theo tông mực (`#1F1D19`) hoặc giấy (`#EFECE4`). **Bắt buộc đi kèm nhãn chữ hoặc tooltip**, không dùng icon trần gây mơ hồ; bộ icon chính thức giao ở `#6`. |
| **Interaction Prompt** | Pill tối `#121518` @ `82%`, viền `Border.Subtle` `1 px`, padding `12 px` ngang × `8 px` dọc. Keycap `[E]` kích thước tối thiểu `32 x 32 px`, viền `1.5 px` `Accent.LampAmber`. | Đặt ở **giữa–dưới khung nhìn (`Y = +112 px` từ đáy)** hoặc dưới tâm ngắm `32 px` (chưa bao giờ đè trực tiếp lên vật chứng đang soi). Hiển thị động từ đúng từ `InteractionTarget.Label`. Tối đa 1 prompt tại 1 thời điểm; tự ẩn khi mở modal/thoại. |

### 3.5. Ma trận đầy đủ 7 Trạng thái UI

Áp dụng cho mọi `Button`, ô chọn–đặt và khối phản hồi (bổ sung đầy đủ `Error` và giữ `fadeDuration = 0.08–0.10 s`):

| Trạng thái | Nền (`Surface`) | Viền (`Border`) | Màu chữ (`Text`) | Dấu hiệu phi màu bắt buộc |
|---|---|---|---|---|
| **Normal** | Dark: `SlotDark` (`#2A3138`) / Paper: `#E8E0CE` | `1 px` `Border.Subtle` / `Border.Paper` | `Text.OnDark` / `Text.OnPaper` | Nhãn chữ rõ ràng, trạng thái tĩnh |
| **Hover** | Dark: `#343C45` / Paper: `#F0E9D8` | `1.5 px` `#7C8794` / `#5D5342` | `#FAF7F0` / `Text.OnPaper` | Con trỏ hover, nâng nhẹ độ sáng bề mặt |
| **Focus (Key/Pad)** | Dark: `#343C45` / Paper: `#F0E9D8` | **`3 px` `Accent.LampAmber` (`#C88D3E`)** | `#FAF7F0` / `Text.OnPaper` | Dấu `▸` bên trái nhãn hoặc thanh dọc `4 px` |
| **Pressed** | Dark: `#1E2328` / Paper: `PaperSubtle` | `2 px` `Accent.LampAmber` / `#3F392E` | `Text.OnDark` / `Text.OnPaper` | Fade `0.08 s`; không bounce/rung quá mức |
| **Selected / Active** | Dark: `#2C363F` / Paper: `#DDD2BA` | `2 px` `Accent.LampAmber` / `#2B2720` | `Text.OnDark` / `Text.OnPaper` | Tag chữ hoặc ký hiệu (`[Đang chọn]`, `[✓]`) |
| **Disabled** | Dark: `#202428` @ `70%` / Paper: `#DBD4C5` @ `70%` | `1 px` `#363C42` / `#ACA392` | `State.Disabled` (`#5C636B`) | Không nhận click/focus; ghi lý do ở feedback nếu cần |
| **Error** | Dark: `State.ErrorSurface` (`#2D1E1E`) / Paper: `#F2DFDD` | `2 px` `State.ErrorDark` (`#D46A62`) | `#F5D6D3` / `#6E241E` | **Bắt buộc tiền tố `[!]`** + thông báo lỗi rõ, không xóa dữ liệu RAM đã nhập |

### 3.6. Modal, Overlay, Back, Cancel & Focus

- **Thứ tự tầng hiển thị (`Canvas.sortingOrder`):**
  1. `0` — Explore HUD & Interaction Prompt (`Gameplay` layer).
  2. `10` — Dialogue / Subtitle & Inspection / Minigame Modal (`Investigation` layer).
  3. `20` — Investigation Journal / Phone (`Reference` layer).
  4. `30` — Pause & Settings (`System` layer).
  5. `40` — Confirm Dialog (`Critical` layer — ví dụ xác nhận trước khi chốt kết luận hoặc thoát về Main Menu).
- **Quy tắc khóa Input & Cursor:** Khi bất kỳ tầng `>= 10` mở, host (`GameplaySessionHost`) khóa movement & camera look, hiện con trỏ chuột và ẩn Explore HUD/Interaction Prompt; nếu có legacy `DrawPanel`, panel uGUI mới phải báo host để không chồng 2 giao diện cùng lúc.
- **Quy tắc `Cancel` (`Esc`) vs `Back` (`R` — theo module):**
  - `Esc` luôn đóng **duy nhất lớp trên cùng** qua `Runtime.Cancel()` (ví dụ đang mở Journal đè lên Inspect thì `Esc` đóng Journal về Inspect, bấm `Esc` lần nữa mới về Explore; ở Explore thì `Esc` mở Pause).
  - `R` hiện chỉ là phím `Close/Cất` riêng của `T5` (`PhysicalEvidenceComparison.LateUpdate`) và viewer đã kiểm; `PuppetComparison` (`T4`) hiện **chỉ xử lý `E` để mở**, đóng qua `CloseButton` (`Close()`) hoặc `Esc` (`Runtime.Cancel()`). Hỗ trợ phím `R` làm nút Back toàn cục cho `T4` và các modal mới thuộc trạng thái **`PLANNED` (chờ `#13` / `#19`)** — không mô tả là đã hoạt động trong runtime.
  - Đóng/Cancel **không được xóa** lựa chọn hoặc ghi chú đã lưu hợp lệ trong RAM, trừ khi có nút xác nhận đặt lại riêng.
- **Quy tắc `Focus`:**
  - Khi mở modal bằng bàn phím/tay cầm hoặc chuột, controller focus (thuộc `#19`) đặt focus mặc định vào control tương tác chính đầu tiên (không đặt vào nút `Đóng` để tránh bấm nhầm).
  - Focus bị khóa vòng tròn trong phạm vi modal đang mở (`Navigation` không thoát xuống HUD phía sau).
  - Khi một nút đang focus chuyển sang `Disabled` hoặc bị ẩn, phải tự chuyển focus sang nút hợp lệ kế tiếp.

### 3.7. Khả năng đọc vật chứng, Subtitle & Nội dung điều tra

- **Vật chứng & Tài liệu điều tra:**
  - Chiều rộng cột văn bản đọc dài giới hạn **`60–70` ký tự/dòng (`~620–680 px` ở cỡ `20 px`)**; vượt quá thì dùng `ScrollRect` có thanh cuộn rõ.
  - Khi xem cận 3D (`Inspection`), luôn có nút/khung hiển thị **bản chép chữ (transcript)** và mô tả chi tiết phi màu song song với vật thể 3D, không bắt người chơi căng mắt đọc chữ viết tay mờ trên texture.
- **Subtitle & Chú thích âm thanh:**
  - Vị trí: giữa–dưới màn hình, đáy cách mép dưới **`72 px`** (`1080p`), chiều rộng tối đa `960 px`, tối đa `2` dòng/lượt.
  - Nền hộp: `#121518` @ `82%` alpha, padding `16 px` ngang × `10 px` dọc để đọc rõ cả trên nền sáng lẫn tối.
  - Định dạng: `[Tên người nói]: Nội dung thoại` (tên người nói in đậm hoặc màu `Accent.LampAmber`, lời thoại `Text.OnDark` cỡ `22 px`); chú thích âm thanh môi trường đặt trong ngoặc vuông `[Tiếng chốt gỗ cạch nhẹ]` ở dòng phụ.
  - Không hiển thị đồng thời với Interaction Prompt tại cùng vùng đáy màn hình.

### 3.8. Nguyên tắc giảm che khuất môi trường game

- **Explore HUD (< 12–15% diện tích màn hình):** Giữ hoàn toàn thông thoáng **`60%` vùng trung tâm** khung nhìn góc nhìn thứ nhất. Không vẽ minimap, không đặt bảng nhiệm vụ lớn cố định chiếm cạnh màn hình; chỉ giữ dải mục tiêu gọn ở góc trên–trái (`max-width 420 px`, tối đa 2 dòng) và ẩn bớt khi người chơi mở modal.
- **Inspection 3D (`>= 50–55%` vùng nhìn cho vật thể):** Không dùng nền kín che 100% khung hình nếu đang xoay vật 3D; bố trí thẻ mô tả ở 1 bên (`36–40%` chiều rộng) để vật chứng luôn nằm rõ ở vùng trống đối diện.
- **Chống chồng lấn:** Tại một thời điểm chỉ có tối đa 1 panel nội dung chính đang mở (ngoại trừ mở Pause đè lên trên để tạm dừng).

---

## 4. Thiết kế màn hình mẫu: Màn Đối chiếu Rối Sửa (`PuppetComparisonPanel`)

Màn mẫu nâng cấp trực tiếp giao diện cho **`T4_Panel`** trong `Investigation.unity`, bám sát contract C# thật của `Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs` (đối chiếu Rối tập `R-03` và Rối sân khấu `R-12` tại xưởng).

### 4.1. Mockup trực quan (Khung tham chiếu `1920 x 1080`)

#### Trạng thái A — Mở lần đầu / Đang chọn (`Normal` + `Focus`)

```text
+--------------------------------------------------------------------------------------------------+
|  Backdrop: Surface.Backdrop (#121518 @ 88%) — Khóa Move/Look, hiện Cursor                        |
|                                                                                                  |
|    +----------------------------------------------------------------------------------------+    |
|    |  Panel Container: 1360 x 780 px | Nền Surface.PanelDark (#1E2328 @ 96%) | Viền 2px     |    |
|    |                                                                                        |    |
|    |  [HEADER: H 64px | Surface.HeaderFooter #171B1F | Padding 28px | Viền đáy #4A525B]     |    |
|    |   ĐỐI CHIẾU RỐI SỬA TẠI XƯỞNG                                       [ Đóng (Esc) ]     |    |
|    |  ------------------------------------------------------------------------------------  |    |
|    |  [BODY: Padding 28px | Layout 2 cột | Gap giữa 2 cột: 24px]                            |    |
|    |                                                                                        |    |
|    |  +--- CỘT TRÁI (540px ~ 42%) -------------------+  +--- CỘT PHẢI (740px ~ 58%) -----+  |    |
|    |  | Nền: Surface.Paper (#E8E0CE) | Pad: 24px     |  | Nền trong suốt trên PanelDark  |  |    |
|    |  | Viền: Border.Paper (#8F846F) 1px             |  |                                |  |    |
|    |  |                                              |  | Gắn từng nguồn tại xưởng với   |  |    |
|    |  | THẺ BUỔI SỬA (TÀI LIỆU HIỆN TRƯỜNG)          |  | đúng con rối đang kiểm tra:    |  |    |
|    |  | [Title.Section 24px #1F1D19]                 |  |                                |  |    |
|    |  |                                              |  | 1. Thẻ buổi sửa (CardButton)   |  |    |
|    |  | "Thẻ buổi sửa: rối sân khấu lớn R-12.        |  | +----------------------------+ |  |    |
|    |  |  Đối chiếu với dây treo còn ở vị trí sửa     |  | | ▸ Đang chọn: R-12          | |  |    |
|    |  |  và nhãn R-12. R-03 là rối tập của xưởng."   |  | | [Focus: viền 3px #C88D3E]  | |  |    |
|    |  | [Body.Primary 20px #1F1D19, line 1.35]       |  | +----------------------------+ |  |    |
|    |  |                                              |  |                                |  |    |
|    |  | +------------------------------------------+ |  | 2. Dây treo sửa (CordButton)   |  |    |
|    |  | | NGUỒN ĐỐI CHIẾU HIỆN CÓ (#D7CEB9)        | |  | +----------------------------+ |  |    |
|    |  | | • Rối tập xưởng (R-03)                   | |  | |   Đang chọn: Chưa chọn     | |  |    |
|    |  | | • Rối sân khấu lớn (R-12)                | |  | | [Normal: #2A3138, viền 1px]| |  |    |
|    |  | | • Dây treo & Nhãn đạo cụ tại bàn sửa     | |  | +----------------------------+ |  |    |
|    |  | +------------------------------------------+ |  |                                |  |    |
|    |  | [Caption.Meta 16px #544E43]                  |  | 3. Nhãn đạo cụ (LabelButton)   |  |    |
|    |  |                                              |  | +----------------------------+ |  |    |
|    |  |                                              |  | |   Đang chọn: Chưa chọn     | |  |    |
|    |  |                                              |  | | [Normal: #2A3138, viền 1px]| |  |    |
|    |  |                                              |  | +----------------------------+ |  |    |
|    |  +----------------------------------------------+  +--------------------------------+  |    |
|    |                                                                                        |    |
|    |  [FEEDBACK BAR: Min-H 84px | Padding 16x20px | Nền #171B1F | Viền 1.5px #4A525B]       |    |
|    |   [?] Chọn con rối cho từng nguồn, rồi bấm Đối chiếu.                                  |    |
|    |  ------------------------------------------------------------------------------------  |    |
|    |  [FOOTER: H 76px | Padding 28px | Căn phải | Gap giữa 2 nút: 16px]                     |    |
|    |                                            [ Đóng ]              [ Đối chiếu ]         |    |
|    |                                            (Secondary 52px)   (Primary #382B1B 52px)   |    |
|    +----------------------------------------------------------------------------------------+    |
+--------------------------------------------------------------------------------------------------+
```

#### Trạng thái B — Lỗi / Thiếu / Chưa khớp (`Error`) và Khớp hợp lệ (`Verified`)

```text
[Trạng thái Error / Chưa khớp — Nền #2D1E1E, Viền 2px #D46A62]
  [!] Chưa khớp. Đọc mã trên thẻ, dây treo tại vị trí sửa và nhãn; chưa ghi nhận quan sát.

[Trạng thái Thiếu lựa chọn — Nền #171B1F, Viền 2px #D19E4E]
  [?] Chưa ghép đủ ba nguồn; chưa ghi nhận quan sát.

[Trạng thái Khớp hợp lệ lần đầu — Nền #171B1F, Viền 2px #6FA883]
  [✓] R-03 không khớp buổi sửa R-12. Đã ghi kết quả đối chiếu vào hồ sơ.
      Không xác định người vận hành D, người gây ngã, thời điểm hay ý định.
```

### 4.2. Giải thích các quyết định thiết kế

1. **Tách đôi Giấy hồ sơ (`Surface.Paper`) và Khu thao tác (`Surface.PanelDark`):**
   - Trong `T4_Panel` cũ, toàn bộ nội dung thẻ sửa bị nhồi vào cùng chuỗi `Feedback.text` trên nền trắng mờ nên người chơi khó phân biệt đâu là dữ liệu cố định của thẻ sửa, đâu là lựa chọn hiện tại, đâu là thông báo lỗi.
   - Đặt `RepairCard` cố định ở cột trái trên nền giấy `#E8E0CE` giúp người chơi đọc chứng cứ theo đúng tinh thần GDD v3.7 §10.4, còn 3 nút chọn–đặt ở cột phải giữ tương tác rõ ràng theo mạch nhìn trái → phải.
2. **Không khóa cứng nút `Đối chiếu` khi chưa chọn đủ:**
   - Theo contract `PuppetComparison.Check()`, khi thiếu lựa chọn, controller trả về thông điệp hướng dẫn cụ thể. Giữ nút `Đối chiếu` luôn bấm được giúp người mới hiểu rõ mình còn thiếu bước nào thay vì thấy nút mờ im lặng.
3. **Không hiển thị mã nội bộ và không tự kết luận vượt chứng cứ:**
   - Bỏ chữ `T4_Panel` / `R03R12` khỏi tiêu đề hiển thị. Thông điệp khi khớp giữ nguyên giới hạn GDD v3.7 (chỉ ghi `R-03 không khớp buổi sửa R-12`, không nêu người vận hành hay ý định).
4. **Hỗ trợ đầy đủ thao tác chọn–đặt, không timer:**
   - Tuân thủ GDD v3.7 §6 & §9: dùng thao tác nhấn nút tuần tự (`CycleCard`, `CycleCord`, `CycleLabel`), có `Focus` ring `3 px` cho bàn phím/tay cầm, không cần kéo thả hay bấm nhanh.

> **Ghi chú trung thực & Contract phím `T4`:** Màn hình trên là **mockup thiết kế** cho Issue `#4`, bám sát contract `PuppetComparison.cs`, **chưa phải** prefab/gameplay đã tích hợp vào `Assets/_Game/UI/Prefabs` hay `Investigation.unity`. `PuppetComparison.LateUpdate` hiện chỉ xử lý phím `E` để mở; nút `[Đóng]` và `[Đối chiếu]` gọi `Close()` / `Check()` qua `UnityEvent` persistent (trên UI chuẩn, `Enter` chỉ là sự kiện `Submit` của Unity `EventSystem` khi focus đang nằm trên đúng nút đó, **không** phải hotkey Check toàn panel; còn phím `R` là phím riêng của `T5`, hỗ trợ `R`/`Enter` làm hotkey toàn panel cho `T4` hiện là **`PLANNED`**, chờ `#13`/`#19`). Không tạo thêm bất kỳ evidence ID, observation ID hoặc nhánh suy luận nào ngoài GDD v3.7.

---

## 5. Quy chuẩn triển khai Unity (uGUI thủ công trong Editor)

Mọi triển khai ở `#19`–`#31` phải dựng trực tiếp trong Unity Editor, không dùng script tạo Hierarchy/Canvas cố định, không sửa YAML/Reflection/SerializedObject để né thao tác tay.

### 5.1. Canvas & Scaling
- Giữ cấu hình chuẩn của `UI/GameCanvas` hiện hành trong `Investigation.unity`:
  - `Canvas`: `Render Mode = Screen Space - Overlay`, `Pixel Perfect = Off`.
  - `CanvasScaler`: `UI Scale Mode = Scale With Screen Size`, `Reference Resolution = 1920 x 1080`, `Screen Match Mode = Match Width Or Height`, `Match = 0.5`.
  - `GraphicRaycaster`: `Ignore Reversed Graphics = On`, `Blocking Objects = None`.
- Không tạo thêm `EventSystem` trùng lặp trong prefab panel con; dùng chung `EventSystem` (`InputSystemUIInputModule`) của scene.

### 5.2. RectTransform & Anchor
- **Lớp `Backdrop`:** `Anchor Min (0, 0)`, `Anchor Max (1, 1)`, `Offset = (0, 0, 0, 0)` để phủ kín mọi tỉ lệ màn hình.
- **Khung `PanelContainer`:** `Anchor (0.5, 0.5)`, `Pivot (0.5, 0.5)`, kích thước cố định trong giới hạn `1360 x 780` (tối đa `1440 x 860`) hoặc stretch có margin tối thiểu `96 px` ngang / `90 px` dọc; không dùng tọa độ pixel rời rạc kiểu `-500, -250` cho từng nút con.
- **Sắp xếp phần tử con:** Bắt buộc dùng `VerticalLayoutGroup`, `HorizontalLayoutGroup`, `GridLayoutGroup` + `LayoutElement` (`minHeight`, `preferredWidth`) để các chuỗi tiếng Việt không đè lên nhau.

### 5.3. Button, Text, Image & Panel
- **Image / Panel:** Khi `#6` bàn giao sprite khung, dùng `Image Type = Sliced` để viền `1–2 px` không bị méo ở độ phân giải khác nhau; khi chưa có sprite riêng, tạm dùng hình khối đồng màu theo đúng mã RGBA ở Mục 3.1 (tuyệt đối không để alpha trắng đục `0.392`).
- **Tối ưu Raycast:** Chỉ bật `Raycast Target` trên `Backdrop` (để chặn click xuống world), `Button`, `Scrollbar` và vùng `ScrollView Viewport`. **Tắt `Raycast Target`** trên mọi `Text`, icon trang trí và khung viền để tránh chắn click chuột.
- **Text:** Giữ tương thích với `UnityEngine.UI.Text` hiện hành trên các script runtime; cấu hình `Horizontal Overflow = Wrap`, `Vertical Overflow = Overflow` (hoặc `Truncate` chỉ khi nằm trong `ScrollRect` / tiêu đề 1 dòng có tính trước độ rộng).

### 5.4. Trạng thái tương tác (Button & Focus)
- Thiết lập `Button.Transition = Color Tint` (hoặc `Sprite Swap` khi có asset từ `#6`) với `Fade Duration = 0.08`:
  - `Normal Color`: `#FFFFFF` (nhân với màu nền Image gốc, ví dụ `SlotDark` `#2A3138`).
  - `Highlighted Color`: `#C6D0DB` (sáng hơn hoặc dùng `SpriteSwap` để đạt đúng `#343C45`).
  - `Pressed Color`: `#858E99`.
  - `Selected Color`: `#E0BA7D` (hoặc dùng object con `FocusOutline` bật khi `OnSelect` để hiện viền `3 px` `Accent.LampAmber` rõ hơn Color Tint đơn thuần).
  - `Disabled Color`: `#70767D` (alpha `0.65`).
- Thiết lập `Navigation` tuần tự từ trên xuống dưới, trái sang phải (`CardButton` → `CordButton` → `LabelButton` → `CheckButton` ↔ `CloseButton`).

### 5.5. Component & Reference dự kiến (Đã có vs Chờ Contract từ N1)

| Màn / Hệ thống | Contract & Reference ĐÃ CÓ trên `main` (`63a1f148`) | Phần CHƯA CÓ — Chờ triển khai / contract (`PLANNED` / `NOT RUN`) |
|---|---|---|
| **Host & Session Bridge** | `ConRoi.Core.GameplaySessionHost`, `ConRoi.Interaction.InteractionTarget`, `ConRoi.Investigation.InvestigationSessionBinding` (khóa Move/Look/Cursor, `DrawPanel`, `IsBound`, `ReadObservations/Claims/Notes` `#18`) | Chuẩn hóa HUD/Prompt standalone tách khỏi `Assets/PreviewLocal/GameplayConfiguration.cs` (`#15`, `#22`) |
| **Puppet Comparison (T4)** | `ConRoi.Minigames.PuppetComparison` (`GameplaySystems/PuppetComparison`): `Panel`, `Feedback` (`Text`), `CardButton`, `CordButton`, `LabelButton`, `CheckButton`, `CloseButton`, `ValidatedMatch` UnityEvent, `R03/R12/SuspensionSource/PropLabelSource`; thư mục UI prefab **`Assets/_Game/UI/Prefabs`** đã có trên `main` (`ecaa8cd`, `#3` CLOSED) | `RepairCardText` optional tách cột trái khỏi `Feedback` giữ **`PLANNED`** (`#13`/`#27`); hotkey toàn panel `R`/`Enter` cho `T4` giữ **`PLANNED`**; prefab `PuppetComparisonPanel` chưa dựng trong `Assets/_Game/UI/Prefabs` (`NOT RUN` — chỉ xin lock file cụ thể khi dựng ở `#27`). Khi dựng prefab, controller giữ ở root riêng khác `Panel` và không lưu scene ref trong asset prefab |
| **Physical Comparison (T5)** | `ConRoi.Minigames.PhysicalEvidenceComparison`: `Panel`, `Help`/`Result` (`Text`), `Mode`/`Pick`/`Turn`/`Zoom`/`Place`/`CloseButton`, `Fabric`/`Shoe` board `Root + Target/A/B/C RectTransform`; phím `1/2`, `Tab`, `Q`, `Z`, `F`, `R` | Chưa có UnityEvent riêng cho SFX thành công/lỗi; chưa có contract mesh 3D (`InspectionAnchor`/`InteractionPoint` tùy chọn trên `InteractionTarget` ở `#13`, view 3D `#24` là `PLANNED`) |
| **Mechanism / Hypothesis / Conclusion (T9 / T10 / Claims)** | `MechanismBoardUI`, `HypothesisBoardUI`, `ConclusionPanelUI` (`_Game/Scripts/UI/*.cs`) đã có Context/Panel/Selection/Button binding trong `UNITY_EDITOR` | Đang thuộc Editor/UI prototype; chờ tách khỏi `UNITY_EDITOR` sang runtime player composition (`#15`, `#29`, `#30`, `#31`) |
| **HUD, Prompt, Phone, Journal, Menu, Settings** | Đường dẫn prefab **`Assets/_Game/UI/Prefabs`** và quyền sở hữu (`README.md`, `.github/CODEOWNERS` `@MeDoon33`) đã chốt tại `#3` (`CLOSED`, `ecaa8cd`); màn chạy thử vẫn nằm ở `PreviewLocal/GameplayConfiguration.cs` & legacy IMGUI | **Chưa có prefab UI gameplay mới nào trong `Assets/_Game/UI/Prefabs`** (`NOT RUN`); controller/component runtime standalone cho HUD/Phone/Journal vẫn chờ `#15` & từng Issue `#19`–`#26` (xin lock từng file `.prefab` + `.meta` trước khi tạo/sửa) |

---

## 6. Checklist kiểm tra, Naming Audit, Giới hạn `NOT RUN` & Bàn giao N1

### 6.1. Checklist kiểm tra khi áp dụng Style Guide (cho `#5`, `#6`, `#7`, `#19`–`#31`)
- [ ] Mọi panel mới không còn nền trắng đục mặc định (`a=0.392`), dùng đúng token ở Mục 3.1.
- [ ] Chữ tiếng Việt hiển thị đủ dấu ở `1280 x 720`, `1920 x 1080` và `2560 x 1440`, không bị cắt đầu/đuôi.
- [ ] Có đủ 7 state (`Normal`, `Hover`, `Focus`, `Pressed`, `Selected`, `Disabled`, `Error`) và dấu hiệu phi màu cho mọi trạng thái ngữ nghĩa.
- [ ] Focus bàn phím/tay cầm đi hết mọi nút trong modal, không thoát ra world và không kẹt khi nút tắt.
- [ ] `Esc` đóng lớp trên cùng trước; Movement/Look khóa khi modal mở và khôi phục sạch khi đóng.
- [ ] Không hiển thị mã nội bộ (`T1`–`T11`, `R03R12`, `TEST_ONLY`, namespace) trên UI người chơi.
- [ ] Mọi `RaycastTarget` trang trí đã tắt; cấu trúc dựng tay trong Editor, `OnClick` gắn persistent trong Inspector.

### 6.2. Naming Audit trong phạm vi `#4` (`NamingConvention.md`)
- **Phạm vi rà soát:** Tài liệu `Docs/ArtDirection/UIUXGuide.md` và đối chiếu tên các object UI hiện hữu trong `Investigation.unity`.
- **Mapping tên cũ → tên mới đã thực hiện trong `#4`:**
  - Tiêu đề tài liệu: `Immersive Investigation UI / UX Guide` → `UI Style Guide & UX Guidelines — CON RỐI` (không dùng mã `U01` làm tên production).
- **Tên thử nghiệm quan sát thấy trong `Investigation.unity` (ghi nhận để chuyển owner xử lý đúng Issue, KHÔNG tự ý sửa trong `#4`):**
  - `T4_Panel` → đề xuất đích `PuppetComparisonPanel` (chuyển `#27`, N2 + N1 phối hợp bảo toàn reference).
  - `T5_Panel`, `T5_Help`, `T5_Result`, `T5_Mode`, `T5_Pick`, `T5_Turn`, `T5_Zoom`, `T5_Place`, `T5_Close` → đích `PhysicalEvidenceComparisonPanel` và các nút chức năng theo `NamingConvention.md` (chuyển `#27`).
  - `T9_MechanismBoard`, `T10_HypothesisBoard`, `T10_MarkContradiction` → chuyển `#29`, `#30` phối hợp N1.
  - ID nghiệp vụ `T5.fabric`, `T5.shoe`, `T9.return`, `R03R12`, `R-03`, `R-12` **giữ nguyên tuyệt đối**.

### 6.3. Giới hạn `NOT RUN`, Ownership Prefab (`#3`) & Hướng dẫn bàn giao N1 (`Trug-Kin`)
- **Phạm vi file đã sửa:** Chỉ `Docs/ArtDirection/UIUXGuide.md` (đúng phạm vi Issue `#4` của MeDoon33). Không sửa `Assets/`, `.meta`, `Investigation.unity`, script C#, `Packages/` hay `ProjectSettings/`.
- **Hiện trạng thư mục prefab & ownership (`#3` CLOSED `ecaa8cd`):** Đường dẫn UI prefab thật **`Assets/_Game/UI/Prefabs`** kèm `README.md`, `.meta` và `.github/CODEOWNERS` (`/Assets/_Game/UI/ @MeDoon33`) đã tồn tại trên `main`. Hiện **chưa có prefab UI gameplay mới** nào được dựng trong thư mục này; N2 giữ quyền author view prefab thủ công trong Unity Editor (xin lock từng file `.prefab` + `.meta` trước khi tạo/sửa), controller đặt ở root riêng tách `Panel`, không lưu reference tới `GameplaySystems`/scene object trong prefab asset; N1 (`Trug-Kin`) giữ logic C#, scene `Investigation.unity` và gán scene reference trên instance.
- **Mục `NOT RUN` / `PLANNED` (tuyệt đối không báo đã triển khai):**
  - Chưa dựng prefab UI mới trong `Assets/_Game/UI/Prefabs`, chưa chạy Play Mode/UI regression trong Editor `6000.6.2f1`, chưa kiểm Build/Player và chưa đo contrast ratio thực tế trên màn render (`#5`, `#6`, `#19`–`#31`).
  - `RepairCardText` optional trên `PuppetComparison`, hotkey `R`/`Enter` toàn panel cho `T4` và chuyển `Text` → `TMP` vẫn ở trạng thái **`PLANNED` / `NOT RUN`**.
- **Hướng dẫn bàn giao sang N1 (`Trug-Kin`) & Các PR kế thừa (`#7`, `#5`, `#6`):**
  1. Review các token, quy tắc modal/focus, nhãn mockup `T4` (`[Đóng]` / `[Đối chiếu]`, `Esc`) và mapping contract trong `Docs/ArtDirection/UIUXGuide.md` tại HEAD mới sau khi đã đồng bộ `origin/main` (`63a1f148`).
  2. Kế thừa sang `#7` (`#121`), `#5` (`#121`), `#6` (`#122`): mọi mockup/text kế thừa Mục 1–6 trên các nhánh `#5/#6/#7` cần được nhánh tương ứng đồng bộ bỏ nhãn `Đóng (R)` / `Đối chiếu (Enter)` ở `T4` và dẫn chiếu `Assets/_Game/UI/Prefabs` của `#3` trước khi merge vào `main` (không tự ý chỉnh nhánh `#5/#6/#7` trong PR `#119`).
  3. Không tự đóng `#5`, `#6`, `#7` hoặc các Issue prefab `#19`–`#31` từ tài liệu `#4` này.


---

# PHẦN II — WIREFRAME & UI FLOW TOÀN VÒNG CHƠI (`#7` / `P2-003`)

Cập nhật: 04/12/2026 theo Issue `#7` (`P2-003` — Wireframe và UI Flow, đã xử lý review finding từ PR `#121`).
Owner: **MeDoon33**. Phối hợp: **Trug-Kin** (contract component/state/tích hợp `Investigation.unity`).

### Artifact đầu vào đã tiếp nhận cho `#7`
- **UI Style Guide (`#4` — ĐÃ MERGE `main` qua PR `#119`):** Commit `8ba0c9670b1b49e186fb6f5df7d403c1697b540d` (merge `a3ccea9`), file `Docs/ArtDirection/UIUXGuide.md` Mục `1–6`.
- **UI Prefab Ownership (`#3` — CLOSED):** PR `#120` (`ecaa8cd`), thư mục `Assets/_Game/UI/Prefabs` cùng `README.md`, `.meta` và `.github/CODEOWNERS` (`/Assets/_Game/UI/ @MeDoon33`).
- **Component & Observation Contracts (`#13` & `#18` — CLOSED trên `origin/main` `83d5f12`):** `Docs/Technical/IntegrationGuide.md` (`5addd571`, `18e80681`) cùng các script thật `GameplaySessionHost.cs`, `PuppetComparison.cs`, `PhysicalEvidenceComparison.cs`, `MechanismBoardUI.cs`, `HypothesisBoardUI.cs`, `ConclusionPanelUI.cs`, `InvestigationPresentationAdapter.cs`, `InvestigationDossier.cs`, `GameplayConfiguration.cs`.

---

## 7. Kiểm kê màn hình thực sự cần theo GDD v3.7

Chỉ lập danh sách các màn hình phục vụ đúng vòng chơi điều tra GDD v3.7; không phát sinh màn hình trang bị, cửa hàng, timer hoặc hệ thống ngoài canon. Phân định rõ **Đã triển khai (`Runtime / Editor Prototype`)** vs **Mục tiêu `PLANNED`**:

| Mã luồng | Màn hình / Panel | Vai trò trong vòng chơi | Hiện trạng kỹ thuật trên `origin/main` (`83d5f12`) | Issue triển khai |
|---|---|---|---|---|
| `S-01` | **Main Menu** | Vào mới / Tiếp tục (khi Save/Load mở) / Cài đặt / Thoát | **CHƯA CÓ (`PLANNED`)** — chưa có standalone uGUI | `#20` (`P2-024`) |
| `S-02` | **Pause & Settings** | Tạm dừng (`Esc`), cài đặt âm lượng, cỡ chữ, phụ đề, giảm hiệu ứng | **PARTIAL (`UNITY_EDITOR`)** — `GameplayConfiguration.Pause`, Editor fallback | `#21` (`P2-025`) |
| `S-03` | **Explore HUD & Interaction Prompt** | Tâm ngắm nhẹ, mục tiêu ngắn, prompt `[E] + Động từ`, phản hồi gần nhất | **PARTIAL (`UNITY_EDITOR`)** — `GameplaySessionHost.OnGUI` & `GameplayConfiguration` | `#22` (`P2-009`) |
| `S-04` | **Dialogue & Subtitle Overlay** | Lời khai NPC, chọn chủ đề hỏi dựa trên chứng cứ đã biết, phụ đề tiếng Việt | **PARTIAL / IMGUI** — `GameplaySessionHost.Talk` delegate | `#23` (`P2-012`) |
| `S-05` | **Phone (3 chức năng)** | `Liên lạc` / `Việc trước mắt` / `Hồ sơ` (chỉ giữ 3 mục canon GDD §4; không quay/phát lại sự kiện) | **CHƯA CÓ component Phone 3 chức năng (`PLANNED`)** — Lưu ý: `GameplayConfiguration.Media` hiện đi vào `FullCaseModal.Reconstruction` (`T10`/claims qua `InvestigationPresentationAdapter`) hoặc nhánh media legacy, **không phải** Phone 3 chức năng | `#23` (`P2-012`) |
| `S-06` | **Evidence Inspection (3D / Chi tiết)** | Soi, xoay, phóng, đọc bản chép chữ, ghi nhận chi tiết vật chứng | **PARTIAL / IMGUI** — `GameplaySessionHost.Inspect` (`InspectionAnchor`/`InteractionPoint` tùy chọn đã có ở `#13`; UI 3D là **`PLANNED`**) | `#24` (`P2-010`) |
| `S-07` | **Inventory & Investigation Journal (`P`)** | Danh mục vật chứng đã thu, tách rõ: Quan sát / Lời kể / Giả thuyết (`ReadObservations/Claims/Notes` `#18`) | **PARTIAL / IMGUI** — `FullCaseModal.Inspect`, `Config.Notebook`; prefab Journal/Inventory là **`PLANNED`** | `#25`, `#26` |
| `S-08` | **Puppet Comparison (`T4`)** | Đối chiếu Thẻ sửa / Dây treo / Nhãn đạo cụ (`R-03` / `R-12`) | **ĐÃ CÓ uGUI Runtime** — `PuppetComparison.cs`, `T4_Panel` (mở bằng `E`; đóng bằng `CloseButton`/`Esc`; hotkey `R`/`Enter` toàn panel là **`PLANNED`**) | `#27` (`P2-011`) |
| `S-09` | **Physical Evidence Comparison (`T5`)** | Soi & ghép vải (`T5.fabric`) và giày (`T5.shoe`) chọn–đặt (`1/2`, `Tab`, `Q`, `Z`, `F`, `R`) | **ĐÃ CÓ uGUI Runtime** — `PhysicalEvidenceComparison.cs`, `T5_Panel` (nhánh Gamepad có logic nhưng hardware `NOT RUN`) | `#27` (`P2-011`) |
| `S-10` | **Minigames phụ trợ (`T1`–`T3`, `T6`–`T8`, `T11`)** | Mật mã tư thế, ghép mép giấy, phiếu hàng, lớp sàn, vòng bụi hộp đinh, bước sửa–tầm với, hỏi lại | **CHƯA CÓ (`PLANNED`)** — chưa có standalone uGUI component ở `_Game/Scripts/` | `#28`, `#30` |
| `S-11` | **Mechanism Board (`T9`)** | Bàn cơ cấu rút gọn `D/C/L/M/P/ĐK` với đúng 8 tình huống hữu hạn + `RecordObservation` | **ĐÃ CÓ `#if UNITY_EDITOR` uGUI** — `MechanismBoardUI.cs`, `T9_MechanismBoard` (chờ tách Runtime Player `#15`) | `#29` (`P2-015`) |
| `S-12` | **Hypothesis Board (`T10`)** | Gắn quan sát vào 9 thẻ giả thuyết (`Phù hợp / Mâu thuẫn / Chưa phân biệt`, chỉ ghi chú) | **ĐÃ CÓ `#if UNITY_EDITOR` uGUI** — `HypothesisBoardUI.cs`, `T10_HypothesisBoard` (tách khỏi `GradeInput`) | `#29` (`P2-015`) |
| `S-13` | **Conclusion & Ending Summary** | **Canon GDD §7.3 (`4` kết luận):** `Người gửi thư (sender)`, `Có mặt & dàn dựng (presence)`, `Vai trò trong cú ngã (fall)`, `Động cơ (motive)` *(hoặc `Chưa đủ chứng minh`)*. **Prototype hiện hành (`ConclusionEvaluator`):** mới chấm **`2` claim** (`presence`, `fall`) | **ĐÃ CÓ uGUI prototype `2` claim** — `ConclusionPanelUI.cs`, `Claims_Dossier`: ở prototype RAM, `FinalizeButton.interactable = CanFinalizeDraft` (chỉ kiểm `ClaimsOpen`, `!dossier.finalized`, `confirmation == ClaimSignature()`, gọi `FinalizeDraft()` ghi **kết quả kỹ thuật trong RAM** sau `ConfirmDraft()`, **không** kiểm `IO-OPEN-01` hay `reviewed`/`fallChainReviewed`). Tách riêng: mở rộng `4` kết luận là **`PLANNED` (`#94`)**, gate nội dung ending thật/chuỗi `D` vẫn **chưa nghiệm thu** (`reviewed = false`, `fallChainReviewed = false`), và Save/Load đĩa + `FullInvestigationPersistence.TryFinalize` bị khóa bởi `IO-OPEN-01` | `#31` (`P2-032`), `#94` |

---
## 8. Sơ đồ User Flow toàn vòng chơi (Khám → Hỏi → Đối chiếu → Ghi chú → Kết luận)

```text
[S-01 Main Menu] --(Bắt đầu)--> [S-03 Explore (World 3D: WASD + Chuột)]
                                   |
   +-------------------------------+-------------------------------+-------------------------------+
   | (Esc khi Modal==None)         | (P khi không Pause/gõ chữ)    | (E vào Target trong 3.2m)     |
   v                               v                               v                               |
[S-02 Pause/Settings]       [S-07 Journal / Inventory]     +-------+-------+-------+-------+       |
   | (Esc/Resume)                  | (Esc/P)               |               |               |       |
   +-----> [S-03] <----------------+                 [Evidence]         [Actor]         [Page/T4/T5]|
                                                         |                 |               |       |
                                                         v                 v               v       |
                                                   [S-06 Inspect]   [S-04 Dialogue]  [S-08/S-09/   |
                                                   (Xoay/Zoom/Chữ)  (Hỏi theo clue)   S-10/S-11]   |
                                                         |                 |               |       |
                                                         +--------+--------+---------------+       |
                                                                  | (Thu quan sát vào dossier)     |
                                                                  v                                |
                                                           [S-03 Explore] <------------------------+
                                                                  |
                                        (Mở Phone [S-05 PLANNED #23]: Liên lạc / Việc / Hồ sơ)
                                                                  |
                                        (Sau khi thử T9 [S-11]: RecordModel ghi model.T9-xx [TEST_ONLY_MODEL];
                                         chỉ T9-04 đạt đủ guard hồi hữu hạn mới ghi canonical T9.return — không phải hiện trường)
                                                                  v
                                                        [S-12 Hypothesis Board T10]
                                               (Ghi chú cá nhân — KHÔNG vào GradeInput)
                                                                  |
                                                                  v
                                                        [S-13 Conclusion Panel]
                                          (Prototype 2 claim / Canon GDD §7.3 4 kết luận;
                                           gắn căn cứ hoặc chọn "Chưa đủ chứng minh")
                                                                  |
                                          (ConfirmDraft -> CanFinalizeDraft mở FinalizeDraft RAM;
                                           Ending thật chưa nghiệm thu [!reviewed], đĩa khóa IO-OPEN-01 ở TryFinalize/Save)
                                                                  v
                                                      [Kết quả kỹ thuật RAM / Ending thật LOCKED]
```

- **Quy tắc chống lạc hướng & mắc kẹt:**
  1. Mọi màn con (`S-04`..`S-13`) đều có ít nhất 2 đường thoát nhất quán: nút `Đóng` hiển thị trên màn hình và phím `Esc` (`Runtime.Cancel()`); riêng `T5` (`S-09`) có thêm `R` (`Close/Cất`), không áp đặt `R` toàn cục cho `T4` (`PLANNED #13/#19`).
  2. Chưa đủ dữ kiện để vào bước tiếp theo (ví dụ thiếu observation khi mở `T10` hoặc `Conclusion`): panel vẫn mở được để người chơi đọc **trạng thái trống hướng dẫn (`Empty State`)**, tuyệt đối không khóa im lặng không giải thích.
  3. Mở `Phone` (`S-05`, **`PLANNED #23`**) tab `Việc trước mắt` chỉ nhắc câu hỏi điều tra hiện tại theo các khu vực đã mở mà không tiết lộ đáp án, không thay `GameplayConfiguration.Media` (`T10`/legacy playback).
---

## 9. Wireframes các màn hình chính (theo Design Tokens `#4`)

*(Màn mẫu đối chiếu `S-08 PuppetComparisonPanel` đã thiết kế chi tiết tại Mục 4 ở Phần I).*

### 9.1. `S-03` Explore HUD + Interaction Prompt + Subtitle (`1920 x 1080`)

```text
+--------------------------------------------------------------------------------------------------+
|  Safe Margin: 48px ngang, 36px dọc | >60% trung tâm màn hình hoàn toàn trống                     |
|                                                                                                  |
|  +-- MỤC TIÊU (Top-Left, max 420x80px) --+              +-- PHÍM NHANH (Top-Right, max 260px) -+ |
|  | #121518 @ 78% | Viền #4A525B 1px      |              | [P] Hồ sơ  [Esc] Tạm dừng          | |
|  | Việc trước mắt:                       |              +--------------------------------------+ |
|  | Kiểm tra xưởng rối và dấu trên sàn.   |                                                       |
|  +---------------------------------------+                                                       |
|                                                                                                  |
|                                            (+) Tâm ngắm 4px                                      |
|                                                #EFECE4 @ 75%                                     |
|                                                                                                  |
|                                    +--------------------------------+                            |
|                                    | [E] Kiểm tra dấu trên sàn      |  <- Y=+112px (ẩn khi có    |
|                                    | (#121518 @ 82%, Keycap #C88D3E)|     Subtitle/Modal)        |
|                                    +--------------------------------+                            |
|                                                                                                  |
|  +----------------------- SUBTITLE BOX (Y=+72px, max 960px, tối đa 2 dòng) --------------------+ |
|  | [PLACEHOLDER BỐ CỤC] Hà: Phiếu chỉ ghi ba kiện gửi Kho Sáu, không kê bên trong là gì.       | |
|  +---------------------------------------------------------------------------------------------+ |
+--------------------------------------------------------------------------------------------------+
```
*(Ghi chú: Câu thoại minh họa ở `S-03` khớp đúng nội dung phiếu `M2`/`receipt` và `ha.receipt.facts` trong `FullApprovedStatements`; không thêm tình tiết ngoài canon GDD v3.7).*

### 9.2. `S-06` Evidence Inspection (Vật chứng 3D + Bản chép chữ — `PLANNED #24`)

```text
+--------------------------------------------------------------------------------------------------+
|  [Backdrop #121518 @ 80% — giữ >= 55% vùng nhìn bên phải sáng đều cho vật chứng 3D]              |
|                                                                                                  |
|  +-- THẺ VẬT CHỨNG (Trái: 640px ~ 34%, Paper #E8E0CE) --+  +-- VÙNG SOI 3D (Phải: 62%, mở) ----+ |
|  | [Title.Section 24px] MẢNH VẢI RÁCH TRÊN DÂY          |  |                                   | |
|  | [Caption.Meta 16px]  Nguồn: Xưởng rối · Khu điều khiển  |                                   | |
|  | ---------------------------------------------------- |  |        [Vật thể 3D cận cảnh]      | |
|  | [MÔ TẢ VẬT LÝ — không kết luận người]                |  |      (Giữ chuột trái để xoay,     | |
|  | Mảnh vải thô sẫm màu mắc gần tay nắm dây. Mép may    |  |       Cuộn chuột để phóng to)     | |
|  | rách bất đối xứng, có đoạn chỉ lệch và đường dệt.    |  |                                   | |
|  |                                                      |  |                                   | |
|  | +--- BẢN CHÉP CHỮ / CHI TIẾT PHI MÀU (#D7CEB9) ----+ |  |                                   | |
|  | | • Chi tiết (Catalog): 3 chỗ gãy lớn, chỉ bám mép,| |  |                                   | |
|  | |   đường dệt song song.                           | |  |  [Xoay] [Phóng] [Đặt lại] [Đóng]  | |
|  +------------------------------------------------------+  +-----------------------------------+ |
+--------------------------------------------------------------------------------------------------+
```
*(Ghi chú: Mô tả mảnh vải trích theo `Catalog_PREVIEW_TEST_ONLY.asset` (`fabric`) và `GDD §3.4`; giao diện 3D `S-06` là **`PLANNED (#24)`** — nút `[Đóng]` dùng `Esc`/`Close`, phím `R` cho `S-06` giữ `PLANNED` cho tới contract `#13`/`#24`).*

### 9.3. `S-05` Phone (3 chức năng — `PLANNED`) & `S-07` Investigation Journal (`P`)

```text
+--------------------------------------------------------------------------------------------------+
|  Panel 1360 x 800px | Nền #1E2328 | Header: [HỒ SƠ ĐIỀU TRA]   (Tab: Quan sát | Lời kể | Ghi chú)|
|  ----------------------------------------------------------------------------------------------  |
|  CỘT TRÁI (38%: Danh sách mục đã thu)          | CỘT PHẢI (62%: Chi tiết nguồn trên nền #E8E0CE) |
|  +------------------------------------------+  | +---------------------------------------------+ |
|  | ▸ [✓] R-03 không khớp buổi sửa R-12      |  | | QUAN SÁT ĐÃ GHI (R03R12 - ẨN MÃ TRÊN UI)    | |
|  |   Nguồn: Đối chiếu rối sửa tại xưởng     |  | | Nguồn: Xưởng rối · Đối chiếu thực tế        | |
|  | ---------------------------------------- |  | | Nội dung: Thẻ buổi sửa và dây treo khớp với | |
|  |   [✓] Vết trượt & dấu giày đè trên sàn   |  | | rối sân khấu R-12, không khớp R-03.         | |
|  |   Nguồn: Tầng 2 xưởng                    |  | |                                             | |
|  | ---------------------------------------- |  | | [EMPTY STATE khi chưa có dữ kiện]:          | |
|  |   (Ẩn hoàn toàn mục chưa khám)           |  | | "Chưa có quan sát nào được ghi. Hãy đến     | |
|  |                                          |  | |  gần vật chứng hoặc NPC và nhấn E để xem."  | |
|  +------------------------------------------+  | +---------------------------------------------+ |
|                                                |                                                 |
|  Footer: [Phone (PLANNED #23): Liên lạc | Việc trước mắt | Hồ sơ]              [ Đóng (Esc / P) ]|
+--------------------------------------------------------------------------------------------------+
```
### 9.4. `S-11` Mechanism Board (`T9`) & `S-12` Hypothesis Board (`T10`)

```text
+--- [S-11: BÀN CƠ CẤU MÔ HÌNH (T9)] -----------------------+--- [S-12: BẢNG GIẢ THUYẾT (T10)] -------+
|  [!] Mô hình thử luật — không phải video sự kiện          |  [?] Ghi chú cá nhân — không chấm điểm |
|                                                           |                                         |
|  Chọn tình huống (1/8): [< Trước]  [Tình huống]  [Sau >] |  Giả thuyết: [< Trước] [Thẻ] [Sau >]    |
|  +-----------------------------------------------------+  |  Quan sát:   [< Trước] [Mục] [Sau >]    |
|  | SƠ ĐỒ: [Bản lề]---[Cánh L]---[Chốt C]---[Dây D]     |  |                                         |
|  |        (Tư tại P)              (Người tại ĐK)       |  |  Đánh dấu quan hệ (khóa nếu trống):     |
|  |        [Vật chèn / Móc M]                           |  |  [Phù hợp] [Mâu thuẫn] [Chưa phân biệt] |
|  +-----------------------------------------------------+  |                                         |
|  Report: Trạng thái D, C, L & vị trí Tư / người tại ĐK   |  Danh sách ghi chú (2 mục/trang):       |
|  Điều khiển: [Bắt đầu] [Thả D] [Xóa giữ] [Tua] [Tạm dừng] |  [< Trang trước]          [Trang sau >] |
|  Chốt:       [Ghi quan sát mô hình] (mở khi Done & !finalized) |                                    |
|  Chuyển:     [Mở bảng giả thuyết]           [Đóng (Esc)] |                            [Đóng (Esc)] |
+-----------------------------------------------------------+-----------------------------------------+
```
*(Contract `T9` trên `main`: `RecordModel()` ghi `model.T9-xx` sau `Kernel.Done && !finalized`; riêng canonical `T9.return` chỉ được `RecordFiniteReturnObservation()` ghi từ đúng ca **`T9-04`** đạt đủ cấu hình & chuyển động hồi hữu hạn — không phải mọi tình huống trong 8 scenario. Mọi bản ghi mang provenance `TEST_ONLY_MODEL`, chỉ là mô hình bản sao, **không phải quan sát hiện trường thật** và không xác nhận người vận hành).*

### 9.5. `S-13` Conclusion Panel & `S-02` Pause / Settings

```text
+--- [S-13: HỒ SƠ KẾT LUẬN] ----------------------------------+--- [S-02: TẠM DỪNG & CÀI ĐẶT] --------+
|  Prototype: 2 claim (Có mặt / Vai trò ngã)                |  GAME ĐANG TẠM DỪNG                     |
|  Canon GDD §7.3 (PLANNED #94): 4 kết luận                 |                                         |
|    (Người gửi thư / Có mặt / Vai trò ngã / Động cơ)       |  [ Tiếp tục (Esc) ]                     |
|  -------------------------------------------------------  |  [ Cài đặt âm lượng & chữ ]             |
|  Chọn mục (DraftButton): [< Mục hiện tại >]               |  [ Hướng dẫn điều khiển ]               |
|  Căn cứ gắn: [< Trước] [Quan sát (C)] [Sau >] [Gắn/Bỏ]    |                                         |
|  Lựa chọn claim:                                          |  [!] Lưu/Tải hồ sơ đĩa: ĐANG KHÓA       |
|   [ Chưa đủ chứng minh ]  [ Khải ]  [ Người khác ]        |      (IO-OPEN-01 — chỉ giữ RAM phiên)   |
|  Trạng thái: Đã gắn N căn cứ / Chưa xác nhận              |                                         |
|  -------------------------------------------------------  |                                         |
|  [ Xác nhận ] [ Chốt (mở sau Xác nhận — RAM) ]    [Đóng]  |  (Chỉ giữ tiến trình trên RAM phiên)    |
+-----------------------------------------------------------+-----------------------------------------+
```
- **Phân biệt bắt buộc ở `S-13` (Phase 2 — tách rõ 3 lớp theo source `main`):**
  1. **Giả thuyết (`T10` / `S-12`):** Chỉ là ghi chú `phù hợp / mâu thuẫn / chưa phân biệt` vào `dossier.notes`, **không** đi vào `ClaimSignature()` và **không** tự tạo claim.
  2. **Claim Draft & Prototype Finalize trong RAM (`S-13`):** Prototype `ConclusionEvaluator` chấm `2` claim (`presence`, `fall`), trong khi canon `GDD §7.3` gồm `4` kết luận (`sender`, `presence`, `fall`, `motive` — giữ đầy đủ trong `Catalog_PREVIEW_TEST_ONLY` & `FullInvestigationRuntime`, mở rộng UI tại `#94`). Trên `main` (`InvestigationPresentationAdapter.cs` L265–268, L319–326; `ConclusionPanelUI.cs` L36), `FinalizeButton.interactable` gắn trực tiếp từ `CanFinalizeDraft` — **chỉ kiểm `ClaimsOpen`, `!dossier.finalized` và `confirmation == ClaimSignature()`** (không kiểm `IO-OPEN-01` hay `reviewed`/`fallChainReviewed`). Sau `ConfirmDraft()`, prototype có thể gọi `FinalizeDraft()` để ghi **kết quả kỹ thuật trong RAM** (`DraftStatusText` luôn báo *"Nội dung ending và chuỗi vận hành D chưa được nghiệm thu... Chỉ làm việc trong RAM"*).
  3. **Gate nghiệp vụ / Ending thật & Save/Load đĩa (tách biệt với `FinalizeDraft`):** Nội dung ending thật và chuỗi vận hành `D` vẫn **chưa được nghiệm thu** (`reviewed = false`, `fallChainReviewed = false`); riêng luồng `FullInvestigationPersistence.TryFinalize` & `TrySave`/`TryLoad` đĩa (`L147–177`) mới bị khóa bởi `IO-OPEN-01` (`io-blocked` khi `InvestigationModelActive`) và `GetRubricReadiness()`/`Assess` (`content-pending`). Không sửa runtime/schema để khớp wireframe và không tuyên bố ending đã được nghiệm thu.

---

## 10. Quy chuẩn 7 Trạng thái luồng & Hành vi Modal / Focus / Cancel

### 10.1. Đặc tả trạng thái dữ liệu và điều khiển (`Normal`, `Empty`, `Error`, `Locked`, `Back`, `Cancel`, `Pause`)

| Trạng thái | Khi nào xảy ra | Hành vi UI bắt buộc & Thông điệp mẫu |
|---|---|---|
| **Normal** | Đầy đủ dữ liệu, điều kiện hợp lệ | Hiển thị đúng danh sách/nút theo State Matrix `#4`; nút chính sẵn sàng nhận thao tác |
| **Empty** | Chưa khám vật chứng nào (`S-06`, `S-07`), chưa có ghi chú (`T10`), chưa có model (`T9` trước `Start`) | Hiện văn bản hướng dẫn trung tính (*"Chưa có quan sát nào được ghi..."* hoặc *"Chọn một trong tám tình huống rồi bắt đầu"*); khóa các nút hành động phụ thuộc (`Mark*`, `Release/Clear/FastForward`, `Ground/Confirm`) bằng trạng thái `Disabled` |
| **Error** | Thiếu Inspector reference (`!IsConfigured`), sai nguồn/đối chiếu chưa khớp (`T4`/`T5`), thiếu căn cứ kết luận | Chặn mở hoặc báo rõ trong `Feedback Bar` với nền `#2D1E1E`, viền `#D46A62` + tiền tố `[!]`; **không** tự xóa lựa chọn RAM và **không** fail im lặng |
| **Locked** | Tính năng bị khóa theo guard riêng từng lớp: `FinalizeButton` (`ConclusionPanelUI`) chỉ khóa khi `!CanFinalizeDraft` (`!ClaimsOpen \|\| dossier.finalized \|\| confirmation != ClaimSignature()`, **không** kiểm `IO-OPEN-01`/`reviewed`); `RecordButton` (`T9`) khóa khi `!hasModel \|\| !kernel.Done \|\| dossier.finalized`; `Save/Load` đĩa & `FullInvestigationPersistence.TryFinalize` khóa bởi `IO-OPEN-01` (`io-blocked`), còn ending thật & chuỗi `D` chưa nghiệm thu (`!reviewed` / `!fallChainReviewed` → `content-pending`) | Hiển thị rõ nhãn trạng thái `[Đã khóa]` hoặc `interactable = false` kèm đúng lý do của lớp đó (ví dụ: *"Cần xác nhận bản ghi trước khi chốt RAM"*, *"Chỉ ghi sau khi lượt thử hoàn tất"*, *"Lưu hồ sơ đĩa chưa khả dụng (`IO-OPEN-01`)"*, *"Nội dung kết thúc và chuỗi D chưa được nghiệm thu"*); không trộn guard giữa các lớp và không giả lập tính năng đã mở |
| **Back (`R` — chỉ `T5` / viewer; toàn cục là `PLANNED`)** | Đang thao tác `T5` (`PhysicalEvidenceComparison.Close/Cất`) hoặc thoát bước con ở viewer preview | Trả về khung nhìn/trạng thái ngay trước đó, giữ nguyên RAM state; **không** dùng `R` cho `T4` (`PuppetComparison` chỉ dùng `CloseButton`/`Esc`); mở rộng `Back (R)` cho `S-06`/minigame khác là **`PLANNED` (`#13`/`#19`)** |
| **Cancel (`Esc`)** | Bấm `Esc` hoặc nút `Đóng` ở bất kỳ modal nào | `GameplaySessionHost` gọi `Runtime.Cancel()` nếu `Modal != None` (đóng lớp trên cùng, trả movement/look/cursor về `Explore` hoặc lớp dưới); nếu `Modal == None` thì mở/đóng `Pause` |
| **Pause** | `Runtime.Paused == true` | Dừng chuyển động, khóa raycast world, tạm dừng mô phỏng `T9` và hạ/tạm dừng audio nền theo `AudioDirection.md`; mọi panel minigame đang mở (`T4`/`T5`) tự đóng an toàn qua `LateUpdate` mà không mất state RAM |

### 10.2. Modal Owner, Focus & Chống xung đột `DrawPanel`
- **Modal Owner duy nhất:** `GameplaySessionHost.Runtime` (`FullInvestigationRuntime.Modal` + `Paused`). Mọi panel uGUI không tự ý mở/đổi `Cursor.lockState` trực tiếp; mọi quyền khóa di chuyển (`Movement.enabled`), khóa nhìn (`Look.enabled`) và hiện con trỏ chuột đi qua `GameplaySessionHost.OwnInput()`.
- **Chống chồng lấn Legacy IMGUI:** Khi panel uGUI mở (`PuppetComparison.Open`, `PhysicalEvidenceComparison.Open`), controller lưu `previousDraw = GameplayHost.DrawPanel`, thay bằng `SuppressLegacyBody` trong lúc mở và trả lại `previousDraw` khi `Close()`/`OnDisable()`.
- **Focus Rule (Keyboard & Gamepad):**
  - `MechanismBoardUI`, `HypothesisBoardUI`, `ConclusionPanelUI` đã gọi `EventSystem.SetSelectedGameObject(...)` vào nút đầu tiên hợp lệ ngay frame panel mở (`opened`/`becameVisible`).
  - Các panel uGUI runtime mới (`T4`, `T5`, `HUD`, `Journal`, `Phone`, `Pause`) khi nâng cấp ở `#19`–`#27` phải áp dụng cùng quy tắc: đặt focus vào control tương tác đầu tiên (không đặt vào `CloseButton`), giữ vòng lặp `Navigation` trong modal, và dịch chuyển focus tự động nếu button đang chọn chuyển sang `interactable = false`.
  - Khi `TextInputFocused?.Invoke() == true`, `GameplaySessionHost` bỏ qua phím tắt `P` và `F5/F6` để tránh đóng mất panel khi người chơi đang gõ.

---

## 11. Bảng UI Interaction → Component → Input / Output & Ranh giới API

| Hành động UI | Component phụ trách | Input thật | Output / State | Trạng thái API trên `origin/main` (`83d5f12`) |
|---|---|---|---|---|
| Di chuyển & nhìn | `GameplaySessionHost` + `DieuKhienDiChuyen` + `DieuKhienGocNhin` | `WASD` + Chuột (khi `Runtime.CanMove`) | Di chuyển Player, `Focused` target trong `3.2 m` | **ĐÃ CÓ (Runtime `#13`)** |
| Tương tác thế giới (`E`) | `GameplaySessionHost` + `InteractionTarget` | Phím `E` khi `Focused != null` | Gọi `TryCollect`/`Inspect`, `Talk`, `TryTravel`, `SetModal(Page)` hoặc `TryOpenEndingSummary` (`InteractionCompleted` sự kiện raw) | **ĐÃ CÓ (Runtime `#13`)** |
| Đóng modal / Pause (`Esc`) | `GameplaySessionHost` | Phím `Esc` | `Runtime.Cancel()` (nếu `Modal != None`) hoặc `SetPaused(!Paused)` | **ĐÃ CÓ (Runtime `#13`)** |
| Mở/Đóng Hồ sơ (`P`) | `GameplaySessionHost` | Phím `P` (khi `!Paused` & `!typing`) | `SetModal(FullCaseModal.Inspect)` hoặc `Cancel()` | **ĐÃ CÓ (Runtime)** |
| Đối chiếu Rối sửa (`T4`) | `PuppetComparison` | `E` vào `r03`/`r12`; nút `CycleCard`/`Cord`/`Label`, `Check`, `Close` (`Enter` chỉ là EventSystem Submit khi focus ở nút; **`R` chưa có ở `T4`**) | Ghi `R03R12` qua `InvestigationSessionBinding.TryRecordPuppetComparison` khi đủ 3 lựa chọn `R12` | **ĐÃ CÓ (Runtime uGUI `#13`/`#18`)** |
| Đối chiếu Vật lý (`T5`) | `PhysicalEvidenceComparison` | `E` vào `fabric`/`coat`/`shoeprint`/`shoe`; nút hoặc `1/2/Tab/Q/Z/F/R` (Gamepad chưa test phần cứng) | Ghi `T5.fabric` / `T5.shoe` khi đủ nguồn thật + soi zoom + đặt đúng góc (`Completed` UI chưa tự cấp nếu thiếu nguồn) | **ĐÃ CÓ (Runtime uGUI `#13`/`#18`)** |
| Bàn cơ cấu (`T9`) | `MechanismBoardUI` + `InvestigationPresentationAdapter` + `MechanismSimulation` | 10 nút (`Previous/NextScenario`, `Start`, `Release`, `ClearHolds`, `FastForward`, `ToggleRunning`, `Record`, `Notes`, `Close`) | Hiển thị sơ đồ `D/C/L` (`FrameAdvanced` / `ReadCurrentFrame`). Khi `Kernel.Done && !finalized`, `RecordModel()` ghi `model.T9-xx` (`source = "TEST_ONLY_MODEL"`); riêng canonical **`T9.return`** chỉ được `RecordFiniteReturnObservation()` (`InvestigationPresentationAdapter.cs` L111–126) ghi từ đúng ca **`T9-04`** thỏa toàn bộ cấu hình (`startOpen`, `pull`, `release`, không `lean`/`hook`/`wedge`/`personAtP`), trạng thái cuối (`released`, `!holdsCleared`, `angle == 0`, `latched`, `!ropeTaut`, `!fallen`) và diễn tiến hồi hữu hạn (`t0 >= 0`, `t1 > t0`, `t2 > t1`, `t3 >= t2` hữu hạn, `frames` có `> 2` góc khác nhau) — **không phải mọi tình huống trong 8 scenario**. Provenance `TEST_ONLY_MODEL`: chỉ là mô hình bản sao, **không phải quan sát hiện trường thật** | **ĐÃ CÓ uGUI (`MechanismBoardUI`, tách khỏi `UNITY_EDITOR` ở `#15`)** |
| Bảng giả thuyết (`T10`) | `HypothesisBoardUI` + `InvestigationPresentationAdapter` | 11 nút chọn giả thuyết/quan sát, `Mark*`, phân trang notes, `Close` | Ghi chú `dossier.notes` (`ReadNotes()` `#18`, **không** vào `ClaimSignature`) | **ĐÃ CÓ uGUI (`HypothesisBoardUI`, tách khỏi `UNITY_EDITOR` ở `#15`)** |
| Hồ sơ kết luận (`S-13`) | `ConclusionPanelUI` + `InvestigationPresentationAdapter` + `ConclusionEvaluator` (`2` claim RAM) tách riêng `FullInvestigationPersistence.TryFinalize` (`4` kết luận / đĩa) | 10 nút (`Draft`, `Obs`, `Ground`, `Insufficient/Khai/Other`, `Confirm`, `Finalize`, `Close`) | **Prototype RAM (`CanFinalizeDraft`/`FinalizeDraft`, `L265–268`, `L319–326`):** `FinalizeButton.interactable = CanFinalizeDraft` (chỉ kiểm `ClaimsOpen`, `!dossier.finalized`, `confirmation == ClaimSignature()`, **không** kiểm `IO-OPEN-01` hay `reviewed`/`fallChainReviewed`); sau `ConfirmDraft()`, `FinalizeDraft()` chấm 2 claim (`presence`, `fall`) và ghi **kết quả kỹ thuật trong RAM**. **Tách riêng:** mở rộng 4 kết luận GDD §7.3 (`PLANNED #94`), gate nội dung ending thật/chuỗi `D` vẫn chưa nghiệm thu (`reviewed = false`, `fallChainReviewed = false`), và Save/Load đĩa + `FullInvestigationPersistence.TryFinalize` bị khóa bởi `IO-OPEN-01` (`io-blocked`) / `content-pending` | **ĐÃ CÓ uGUI prototype `2` claim RAM (`ConclusionPanelUI`, `#15`) — 4 kết luận là `PLANNED #94`, ending thật chưa nghiệm thu** |
| `Media` nút thử hiện tại | `GameplayConfiguration.Media` -> `InvestigationPresentationAdapter` | Click button `"Ghi chú giả thuyết"` (adapter đổi nhãn) hoặc modal `Media` cũ | Mở `FullCaseModal.Reconstruction` (`T10`/claims) chứ **không phải Phone** | **LEGACY/ADAPTER BRIDGE — KHÔNG PHẢI `S-05` PHONE** |
| Main Menu, Pause/Settings Standalone, Explore HUD/Prompt uGUI | Hiện qua `GameplayConfiguration` (`#if UNITY_EDITOR`) & `OnGUI` | Start, Resume, Volume/Text settings, Prompt text | Điều hướng vào game & hiển thị HUD | **CHƯA CÓ standalone runtime — `PLANNED` (`#15`, `#20–#22`)** |
| **Phone 3 chức năng (`S-05`)**, Dialogue Panel, Evidence Inspection 3D (`InspectionAnchor`), Journal (`S-07`), `T1`–`T3`/`T6`–`T8`/`T11` | Chưa có component Phone 3 thẻ; `Dialogue/Inspect/Journal` đang là legacy IMGUI | Liên lạc / Việc trước mắt / Hồ sơ; chọn topic, xoay 3D | Đọc hội thoại, mở chủ đề mới, thu chi tiết vật chứng (`ReadObservations/Claims/Notes` `#18` đã sẵn) | **CHƯA CÓ component uGUI độc lập — `PLANNED` (`#15`, `#23–#26`, `#28`, `#30`)** |

---

## 12. Walkthrough kiểm tra luồng, Consistency Đa nhánh & Bàn giao `#7`

### 12.1. Kết quả Desktop Walkthrough (trên đặc tả & đối chiếu mã nguồn C# tại `origin/main` `83d5f12`)

| Ca kiểm thử (Walkthrough) | Kịch bản đi qua | Kết quả rà thiết kế & mã nguồn | Điểm rủi ro / Việc cần xử lý ở `#19`–`#31` |
|---|---|---|---|
| **WT-01: Vòng chơi bình thường (Normal)** | Menu → Explore → `E` soi vật (`S-06`) → `P` xem hồ sơ (`S-07`) → Hỏi NPC (`S-04`) / Phone dự kiến (`S-05`) → `T4`/`T5` (`S-08`/`S-09`) → `T9` chạy & `RecordModel` (`S-11`: `model.T9-xx` mọi ca sau `Done`, riêng `T9-04` đạt đủ guard hồi hữu hạn mới ghi `T9.return` với provenance `TEST_ONLY_MODEL`, không thay hiện trường) → `T10` ghi chú (`S-12`) → `Conclusion` chọn `Chưa đủ chứng minh`, `ConfirmDraft` mở `CanFinalizeDraft` cho `FinalizeDraft` RAM (`S-13`) | Khớp mạch GDD v3.7 và contract source `main` (`InvestigationPresentationAdapter.cs`, `MechanismBoardUI.cs`, `ConclusionPanelUI.cs`) | Cần dựng Phone/HUD/Inspection/Journal standalone ở `#20–#26`; giữ rõ `T9` là mô hình bản sao và ending thật chưa nghiệm thu |
| **WT-02: Trạng thái thiếu dữ liệu (`Empty`)** | Vừa vào game chưa có chứng cứ/observation: mở `Journal (P)`, mở `T10`, mở `Conclusion`, mở `T9` trước khi bấm `Start` | `T9` khóa 5 nút điều khiển khi `!hasModel` và hiển thị hướng dẫn; `T10` khóa `Mark*` khi `!CanMarkNote`; bản thiết kế `S-07` bổ sung empty text rõ | Khi dựng prefab `Journal`/`Phone` thật ở `#23`/`#25`/`#26`, bắt buộc kiểm empty text không bị trống trơn màn hình |
| **WT-03: Gián đoạn (`Esc` / `Pause` / `OnDisable`)** | Đang chọn dở `T4` (`card=R12, cord=Unassigned`) hoặc đang soi `T5` thì bấm `Esc` | `GameplaySessionHost` gọi `Runtime.Cancel()`; `LateUpdate` của `T4`/`T5` đóng panel, trả `DrawPanel` và `OwnInput()` trả chuột/di chuyển; state `card`/`states[]` giữ nguyên trong RAM | `T4`/`T5` hiện chưa tự gọi `EventSystem.SetSelectedGameObject` khi mở lại; cần bổ sung focus entry ở `#19` |
| **WT-04: Khóa nhập chữ & Rapid Toggle (`Cancel`)** | Bấm `P` khi đang focus ô nhập chữ (`TextInputFocused == true`) hoặc bấm `Esc` khi `Modal != None` | `GameplaySessionHost.Update` kiểm `typing` trước khi xử lý `P` và `F5/F6`; `Esc` ưu tiên đóng `Modal` trước khi bật `Paused` | Khi thêm modal chồng lớp (`Pause` đè lên `Journal`), cần giữ stack layer `sortingOrder` ở Mục 3.6 để không lộ panel dưới |
| **WT-05: Tính năng khóa, tách lớp Finalize & Thiếu cấu hình (`Locked` / `Error`)** | (1) Kiểm `FinalizeButton` khi `!CanFinalizeDraft` (chưa `ConfirmDraft()` hoặc đã `finalized`) vs sau `ConfirmDraft()` (`FinalizeDraft()` ghi kết quả kỹ thuật RAM, không kiểm `IO-OPEN-01`/`reviewed`); (2) kiểm `FullInvestigationPersistence.TryFinalize` & Save/Load đĩa bị chặn bởi `IO-OPEN-01` (`io-blocked`) / `!reviewed` (`content-pending`); (3) kiểm `T9` ghi ở ca khác `T9-04` chỉ ghi `model.T9-xx`, không cấp `T9.return`; (4) thiếu Inspector field (`!IsConfigured`) | `ConclusionPanelUI.LateUpdate` (`L36`) gán `FinalizeButton.interactable = CanFinalizeDraft` (`InvestigationPresentationAdapter.cs` L265–268, L319–326); `FullInvestigationPersistence.TryFinalize`/`TrySave`/`TryLoad` (`L147–177`) chặn riêng `IO-OPEN-01`/`!reviewed`; `RecordFiniteReturnObservation` (`L111–126`) chỉ cấp `T9.return` cho `T9-04` đạt đủ guard; `!IsConfigured` tự tắt `Panel` và báo `Debug.LogError` | Không hiển thị nút Save/Load đĩa như tính năng sẵn sàng và không tuyên bố ending thật đã nghiệm thu; desktop walkthrough tài liệu không thay thế kiểm thử Unity Play Mode |
| **WT-06: Đóng/Quay lại (`Esc`/`R`) & Sai lựa chọn (`Error`) trên wireframe** | Đang đối chiếu `T4` (`S-08`) bấm nút `Đóng` / `Esc` hoặc `Check()`; đang ở `T5` (`S-09`) bấm `R` (`Close/Cất`) hoặc đặt mẫu sai | `T4` đóng sạch qua `CloseButton`/`Esc` (không phụ thuộc `R`/`Enter` hotkey); `T5` nhận `R` trả về khung trước và giữ RAM; `T4`/`T5` khi thiếu/sai giữ nguyên lựa chọn hiện có, `Feedback Bar` đổi viền `Error`/`Warning` kèm `[!]`/`[?]` | Đảm bảo ở `T5` nút `R` chỉ bắt sự kiện khi không focus ô nhập chữ; mọi mở rộng `Back (R)` cho `S-06`/`T4` chờ `#13`/`#19` |
| **WT-07: Điều hướng bàn phím (`Modal Focus`)** | Mở `S-08`, `S-11`, `S-12`, `S-13` rồi điều hướng bằng phím mũi tên/Tab; bấm `Bắt đầu` hoặc làm nút đang focus chuyển `Disabled` | `T9`/`T10`/`Conclusion` đã gọi `EventSystem.SetSelectedGameObject(...)` vào nút đầu hợp lệ; khi `!hasModel` hoặc `!CanMarkNote`, các nút phụ khóa `interactable = false` | Bổ sung `SetSelectedGameObject` khi mở cho `T4`/`T5` (`Enter` chỉ là Submit tại nút đang focus) và fallback chuyển focus sang nút hợp lệ kế tiếp ở `#19` |

### 12.2. Đối chiếu nhất quán liên nhiệm vụ & Ảnh hưởng tới branch phụ thuộc (Phase 4)
| Nhiệm vụ liên quan | Điểm kiểm tra & Ảnh hưởng từ bản sửa `#7` | Hành động tiếp nhận (Không sửa chéo trong `#7`) |
|---|---|---|
| **`#4` (`UIUXGuide` Mục 1–6, ĐÃ MERGE `83d5f12`)** | Đồng bộ 100%: bỏ nhãn `Đóng (R)`/`Đối chiếu (Enter)` ở `T4`, giữ `Assets/_Game/UI/Prefabs` (`#3 CLOSED`). | Giữ nguyên vẹn Mục 1–6 từ `main`. |
| **`#5` (`docs/5-typography-vietnamese-font` — PR `#121`)** | `#5` đang đứng trên commit `82b1140` cũ của `#7`. Sau khi sửa `#7` trên nhánh `docs/7-wireframe-ui-flow` độc lập, PR `#121` cần tách/merge phần `#7` xong hoặc cập nhật đồng bộ `main` + specimen/tracking trước khi review lại `#5`. | Xem riêng ở lượt xử lý `#5` (`PR #121`). |
| **`#6` (`docs/6-ui-component-system` — PR `#122`)** | `#6` kế thừa luồng `S-01..S-13` từ `#7`; cần cập nhật theo `S-05` Phone (`PLANNED`), `S-13` (`4` kết luận GDD vs `2` prototype) và shortcut `T4` không có `R`/`Enter` toàn panel khi `#6` đồng bộ từ `main`. | Xem riêng ở lượt xử lý `#6` (`PR #122`). |
| **`#13` & `#18` (`main` `83d5f12`, CLOSED)** | Giữ nguyên mọi API thật (`GameplaySessionHost`, `PuppetComparison`, `PhysicalEvidenceComparison`, `ReadObservations/Claims/Notes`, `InspectionAnchor` tùy chọn); không thêm/sửa script hay schema. | Đã xác nhận khớp contract 100%. |
| **`#19–#31` (Triển khai Prefab UI)** | Toàn bộ prefab UI tác giả thủ công trong **`Assets/_Game/UI/Prefabs`** (`#3`, xin lock từng file `.prefab` + `.meta`). Controller tách khỏi `Panel`; `S-05` Phone, `S-06` 3D, `S-07` Journal & mở rộng `4` kết luận (`#94`) chờ `#15` & từng Issue tương ứng. | Bàn giao trực tiếp cho `#19–#31`. |

### 12.3. Naming Audit & Phạm vi bàn giao `#7`
- **File chỉnh sửa trong `#7`:** `Docs/ArtDirection/UIUXGuide.md` (giữ nguyên Mục 1–6 từ `origin/main` `83d5f12`, cập nhật Phần II Mục 7–12) và đồng bộ bảng lưu ý điều khiển ngắn trong `Docs/UserGuide/Controls.md`.
- **Naming Audit:** Tiêu đề phần tài liệu dùng `Wireframe & UI Flow` (không dùng mã `U04` làm tên production); mọi mã `S-01`..`S-13` và `T1`–`T11` chỉ dùng nội bộ đặc tả luồng, không hiển thị lên UI người chơi.
- **Tình trạng kiểm thử (`NOT RUN`):**
  - **Đạt phần tài liệu & đối chiếu mã:** Sơ đồ luồng, wireframe 6 nhóm màn hình chính, phân biệt `Phone S-05 PLANNED` vs `Media` adapter, `4` kết luận canon `GDD §7.3` vs `2` claim prototype, tách rạch ròi prototype `FinalizeDraft` RAM (`CanFinalizeDraft`) khỏi gate nội dung ending thật (`reviewed=false`/`fallChainReviewed=false`) và Save/Load đĩa (`IO-OPEN-01` trên `FullInvestigationPersistence.TryFinalize`/`TrySave`/`TryLoad`), tách `RecordModel` (`model.T9-xx`) với các guard của `RecordFiniteReturnObservation()` (`T9-04` -> `T9.return`, provenance `TEST_ONLY_MODEL` không phải hiện trường), shortcut `T4/T5` khớp runtime, 7 trạng thái, modal/focus/cancel, bảng API thật vs `PLANNED` và 7 ca desktop walkthrough (`WT-01..WT-07`). Giữ Issue **`#7` OPEN / PARTIAL (`Related to #7`)**.
  - **`NOT RUN`:** Unity Play Mode: **NOT RUN** — ngoài phạm vi tài liệu `#7` (chưa dựng prefab mới trong `Assets/_Game/UI/Prefabs`, chưa chạy Play Mode trong Editor, chưa test tay cầm phần cứng `Gamepad` nhánh `T5`, chưa chạy playtest người mới thật `#53`). Không dùng desktop walkthrough để thay thế nghiệm thu prefab Unity (`#19`–`#31`) hay playtest người mới.
- **Yêu cầu bàn giao sang N1 (`Trug-Kin`) & Phương án tách Git (`Option A`):**
  1. `#4` (`PR #119`) và `#3` (`PR #120`) đã merge vào `origin/main` (`83d5f12`). Bản `#7` được xử lý độc lập ngay trên branch **`docs/7-wireframe-ui-flow`** (đã merge `origin/main` an toàn, không chứa commit `90409a6` của `#5`) để review/nghiệm thu riêng cho `#7` trước `#5`/`#6`.
  2. Công việc N1 còn chờ cho `#15` / `#19–#31` / `#94`: tách `T9`/`T10`/`Conclusion` khỏi `#if UNITY_EDITOR`, mở rộng UI/Rubric đủ 4 kết luận canon (`#94`), cung cấp component standalone cho `Explore HUD/Prompt`, `Pause/Settings`, `Phone 3 chức năng (S-05)`, `Dialogue`, `Evidence Inspection 3D (S-06)` và `Journal/Inventory (S-07)`.


---

# PHẦN III — TYPOGRAPHY & HỆ THỐNG FONT TIẾNG VIỆT (`#5` / `P2-004`)

Cập nhật: 04/12/2026 theo Issue `#5` (`P2-004`) và xử lý review **PR `#121`** (`CHANGES_REQUESTED`).

Owner: **MeDoon33**. Phối hợp: **Trug-Kin** (nghiệm thu `#7` trên PR `#141`, chốt thư mục font trong `Assets/_Game/UI`, ghi sổ `AssetLicenseManifest.md`, migration `UnityEngine.UI.Text` → `TMP_Text` ở `#13`/`#15`).

### Kiểm tra hiện trạng project & Artifact đầu vào
- **Hiện trạng font trong `D:\ConRoi` (`origin/main` @ `294f59d`):** Trong `Assets/` hiện có `0` file `.ttf`, `.otf` hoặc `TMP_FontAsset`. Toàn bộ `Text` trong `Investigation.unity` đang dùng font mặc định của Unity (`LegacyRuntime.ttf`, fileID `10102`, GUID `0000000000000000e000000000000000`).
- **Thư mục UI thật & quyền tài nguyên:** `Assets/_Game/UI/Prefabs` (`README.md`) đã có trên `main` cho N2 với `AssetLicenseManifest.md` cấm copy font hệ thống (`EXCLUDED`). Vì vậy `#5` chưa nhập `.ttf` vào `Assets/` trước khi N1/N2 chốt sub-folder `Assets/_Game/UI/Fonts` và bổ sung bản ghi license `SIL OFL 1.1` vào `AssetLicenseManifest.md`.
- **Trạng thái package & C# (`Packages/manifest.json`):** `"com.unity.ugui": "2.6.0"` đã cài sẵn (tích hợp TextMeshPro trên Unity `6000.6.2f1`, URP `17.6.0`), nhưng `6` script UI/minigame hiện hành (`PuppetComparison.cs`, `PhysicalEvidenceComparison.cs`, `MechanismBoardUI.cs`, `HypothesisBoardUI.cs`, `ConclusionPanelUI.cs`, `InvestigationPresentationAdapter.cs`) đều khai báo `UnityEngine.UI.Text` (chưa có trường `TMP_Text`).
- **Artifact đầu vào & thứ tự stack:**
  - `#4` UI Style Guide: đã merge vào `main` qua **PR `#119`** (`8ba0c967` / `a3ccea9`), được đồng bộ đầy đủ vào branch này ở Mục 1–6.
  - `#7` Wireframe & UI Flow: commit gốc `82b11409` nằm trong tổ tiên của branch; bản sửa review `#7` hiện nằm trên **PR `#141`** (`docs/7-wireframe-ui-flow` @ `53f0fd3`, chưa merge). Theo quy trình, **PR `#121` (`#5`) giữ trạng thái `WAITING #7 / PR #141`** và chỉ merge sau khi `#7` đã vào `main`.
  - GDD v3.7 §9 & §10.4–10.5.

---

## 13. Nghiên cứu & So sánh 5 Font Miễn Phí (SIL OFL 1.1) hỗ trợ tiếng Việt

Toàn bộ 5 họ font được kiểm tra từ kho chính thức **Google Fonts (`github.com/google/fonts/tree/main/ofl`)** ngày 03–04/12/2026 và xác minh trực tiếp file `OFL.txt` (`SIL Open Font License Version 1.1`) — chi phí `$0`, được phép nhúng vào repo/game khi giữ nguyên `OFL.txt` và ghi nhận vào `AssetLicenseManifest.md` (không dùng font hệ thống OS).

| Font Family | Tác giả, Nguồn & `OFL.txt` | License | Phong cách & Độ đọc tiếng Việt | Trọng lượng / Dung lượng tĩnh | Khả năng dùng với TextMeshPro (TMP) | Kết luận chọn |
|---|---|---|---|---|---|---|
| **Be Vietnam Pro** (`v1.002`) | Lâm Bảo, Tony Le, ViệtAnh Nguyễn — [GitHub](https://github.com/bettergui/BeVietnamPro) / [Google Fonts](https://fonts.google.com/specimen/Be+Vietnam+Pro) (`OFL.txt`: Copyright 2021) | `SIL OFL 1.1` | Neo-Grotesk thiết kế riêng cho tiếng Việt; dấu thanh/mũ tách bạch rõ ở cỡ nhỏ (`16–20 px`) | Đã tải & hash đủ **static `.ttf`**: `Regular` (`132.948 B`), `Medium` (`135.980 B`), `SemiBold` (`136.736 B`), `Bold` (`140.300 B`), `Italic` (`137.244 B`) | **Rất tốt** — tạo trực tiếp SDF static atlas từng weight | **CHỌN FONT CHÍNH (UI Sans)** |
| **Lora** (`v3.008`) | Cyreal — [Google Fonts](https://fonts.google.com/specimen/Lora) (`OFL.txt`: Copyright 2011) | `SIL OFL 1.1` | Serif đương đại nét bút mềm, phù hợp hồ sơ giấy/tài liệu Đà Lạt `#E8E0CE` | Bản repo là Variable (`Lora[wght].ttf`, `212.196 B`); khi đưa vào Unity tải bộ **`static/`** (`Regular/SemiBold/Bold/Italic`) | **Tốt** khi dùng file từ `static/` (TMP Static Atlas không tự trích trục `fvar`) | **CHỌN FONT PHỤ (Dossier Serif)** |
| **Noto Sans** (`v2.015`) | Google / The Noto Project Authors — [Google Fonts](https://fonts.google.com/specimen/Noto+Sans) (`OFL.txt`: Copyright 2022) | `SIL OFL 1.1` | Sans trung tính chuẩn mực, phủ glyph Unicode rộng (`3.094` codepoints trên Variable) | Bản audit Variable (`2.049.096 B`); khi đưa vào Unity chọn `NotoSans-Regular.ttf` static | **Tốt** cho vai trò **Fallback** (không phụ thuộc OS fallback) | **CHỌN FALLBACK** |
| **Noto Serif** (`v2.015`) | Google / The Noto Project Authors (`OFL.txt`: Copyright 2022) | `SIL OFL 1.1` | Serif trung tính, phủ `2.965` codepoints | Variable (`1.887.192 B`); cần `static/` nếu dùng | Dự phòng Serif đa ngôn ngữ, kém chất hồ sơ cũ hơn `Lora` | Dự phòng Serif |
| **Inter** (`v4.001`) | Rasmus Andersson (`OFL.txt`: Copyright 2020) | `SIL OFL 1.1` | UI Sans `x-height` cao (`2.849` codepoints, có `✓ U+2713`), dấu mũ Việt hơi khít hơn `Be Vietnam Pro` | Variable (`876.576 B`); cần `static/` nếu dùng | Tốt nhưng thua `Be Vietnam Pro` về dấu Việt | Phương án so sánh |

### Chốt bộ Font chính thức cho CON RỐI
1. **Font chính (`Primary.UI`):** **`Be Vietnam Pro`** (`Regular`, `Medium`, `SemiBold`, `Bold`, `Italic`) — dùng cho HUD, Interaction Prompt, Button, Menu, Subtitle, Dialogue, Label thao tác và Feedback Bar.
2. **Font phụ (`Secondary.Dossier`):** **`Lora`** (`Regular`, `SemiBold`, `Bold`, `Italic` từ gói `static/`) — dùng cho **Tiêu đề hồ sơ, Thẻ buổi sửa (`RepairCard`), Nội dung thư/tài liệu vật chứng trên nền giấy `#E8E0CE`**.
3. **Font Fallback (`Fallback.Unicode`):** **`Noto Sans`** (`NotoSans-Regular.ttf` từ gói `static/`) làm Fallback Font Asset tường minh cho cả UI và Dossier; tuyệt đối **không** dùng `"Symbols"` chưa kiểm chứng hoặc OS font fallback ẩn.

---

## 14. Thông số Typography cụ thể cho 7 ngữ cảnh trong game (`1920 x 1080`)

| Ngữ cảnh game | Font & Weight | Cỡ chuẩn (`1080p`) | Cỡ Min | Line Height (tỉ lệ) | Tracking (CSS / `em`) | TMP `characterSpacing` (`1/100 em`) | Căn lề & Giới hạn dòng |
|---|---|---|---|---|---|---|---|
| **1. Tiêu đề màn / Mục lớn** (`Main Menu`, Header modal, Tên hồ sơ) | `Be Vietnam Pro Bold` (Menu/Modal) hoặc `Lora SemiBold` (Hồ sơ) | `32 px` (`Menu`: `36–40 px`) | `28 px` | `1.20` (`38 px`) | `+0.015 em` (`+1.5%`) | **`+1.5`** | Căn trái trong modal; căn giữa ở Main Menu |
| **2. Nội dung hội thoại** (`Dialogue Box`, Phone chat) | `Be Vietnam Pro Regular` (`Speaker`: `Bold`) | `22 px` | `20 px` | `1.32` (`29 px`) | `0 em` (`0%`) | **`0`** | Căn trái; tối đa `60–70` ký tự/dòng (`<= 760 px`), tên người nói màu `Accent.LampAmber` |
| **3. Hồ sơ điều tra** (`Journal`, `Thẻ buổi sửa`, `Thư`, `Kết luận`) | `Lora Regular` (thân bài) + `Be Vietnam Pro SemiBold` (tiêu đề cột/tag) | `20 px` (`Section`: `24 px`) | `18 px` | `1.35` (`27 px`) | `0 em` (`0%`) | **`0`** | Căn trái trên nền `#E8E0CE`; cột `<= 680 px`, dài hơn dùng `ScrollRect` |
| **4. Vật chứng & Chép chữ** (`Evidence Inspection`, `Transcript`) | `Lora Regular` (mô tả vật) + `Be Vietnam Pro Regular` (chi tiết phi màu) | `20 px` (`Meta`: `16 px`) | `18 px` (`16 px` meta) | `1.35` (`27 px`) | `0 em` (`0%`) | **`0`** | Căn trái; hiện đủ mô tả hình khối, vết xước, đoạn chỉ, đường dệt và bản chép chữ |
| **5. Subtitle** (`Phụ đề thoại` & `[Chú thích âm thanh]`) | `Be Vietnam Pro Regular` (`Speaker`: `Bold`) | `22 px` | `20 px` | `1.30` (`29 px`) | `0 em` (`0%`) | **`0`** | Hộp `#121518` @ `82%`; tối đa `2` dòng (`<= 960 px`), `Y = +72 px` |
| **6. HUD & Interaction Prompt** (`Mục tiêu`, `[E] Động từ`) | `Be Vietnam Pro Medium` (Keycap `[E]`: `Bold`) | `20 px` (`Subgoal`: `18 px`) | `18 px` | `1.20` (`24 px`) | `+0.01 em` (`+1.0%`) | **`+1.0`** | Mục tiêu trên–trái (`<= 420 px`); Prompt căn giữa `Y = +112 px`, ẩn khi mở modal/thoại |
| **7. Button & Menu** (`Primary`, `Secondary`, `Tab`, `Settings`) | `Be Vietnam Pro SemiBold` (`Primary`) / `Medium` (`Secondary`) | `20 px` | `18 px` | `1.15` (`23 px`) | `+0.01 em` (`+1.0%`) | **`+1.0`** | Căn giữa (nhãn ngắn) hoặc trái (ô chọn dài); padding ngang `>= 20 px`, dọc `>= 10 px` |

### 14.1. Quy đổi đơn vị Tracking & Ranh giới `Design Token` vs `Unity Runtime`
- **Sửa lỗi đơn vị review PR `#121`:** Phiên bản cũ ghi `+0.2 em (+1%)` là sai quy đổi (`0.2 em = 20%`, quá thưa). Giá trị chuẩn hóa là **`+0.015 em` (`+1.5%`)** cho `UPPERCASE` Header/Menu Title và **`+0.01 em` (`+1.0%`)** cho Prompt/Button.
- **Quy đổi sang TextMeshPro (`TMP_Text.characterSpacing`):** Trong TextMeshPro (`com.unity.ugui 2.6.0`), `1` đơn vị `characterSpacing` bằng **`1/100 em`** (tương ứng `+1%` cỡ chữ). Do đó `+0.015 em = +1.5` TMP units và `+0.01 em = +1.0` TMP unit.
- **Tương thích với `UnityEngine.UI.Text` hiện tại (Design Token vs Verified Runtime):** Legacy `UnityEngine.UI.Text` (đang được `6` script C# sử dụng) **không** có thuộc tính letter-spacing/tracking theo ký tự. Thông số tracking ở bảng trên là **Design Token áp dụng khi N1 chuyển component sang `TMP_Text`** (`#13`/`#15`/`#19`–`#31`); trên `UI.Text` hiện hành giữ tracking mặc định (`0`), không giả lập hoặc đếm là đã verify ở runtime (`Unity Runtime: NOT RUN`).

---

## 15. Kiểm tra đầy đủ bộ ký tự tiếng Việt, NFC/NFD & Hình minh họa Specimen

### 15.1. Kết quả kiểm tra tự động trực tiếp từ file `.ttf` (04/12/2026)

Kiểm tra tái lập bằng script Python đọc trực tiếp bảng SFNT (`name`, `cmap` format 4/12, `GDEF`, `GSUB`, `GPOS`) trên 9 file `.ttf` tải từ kho `google/fonts/main/ofl/`:
- **NFC dựng sẵn (`134` ký tự):** `67` chữ thường (`à..ỵ`) + `67` chữ hoa (`À..Ỵ`).
- **NFD tổ hợp (`14` nguyên âm/chữ gốc + `8` dấu tổ hợp Unicode):** `a,e,i,o,u,y,d` (thường/hoa) + `U+0300` (huyền), `U+0301` (sắc), `U+0303` (ngã), `U+0309` (hỏi), `U+0323` (nặng), `U+0302` (mũ), `U+0306` (trăng), `U+031B` (móc).
- **ASCII + Ký hiệu đặc biệt (`99` ký tự):** `a–z`, `A–Z`, `0–9`, dấu câu & ký hiệu UI (`. , ; : ! ? - – — … ( ) [ ] { } " ' “ ” ‘ ’ / \ + * = _ % @ # & • · ▸ ✓`).

| File `.ttf` đã kiểm tra | Loại & Version (`nameID 5`) | `SHA-256` (16 ký tự đầu + đuôi) | `cmap` | NFC (`134`) | NFD dấu (`8`) | GDEF / GSUB / GPOS | Ký tự thiếu & Cách xử lý |
|---|---|---|---|---|---|---|---|
| `BeVietnamPro-Regular.ttf` | Static · `v1.002; ttfautohint (v1.8.3)` | `cd1ef6e9d7db28ad...342b4fe4c3` | `459` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Thiếu `▸` (`U+25B8`), `✓` (`U+2713`) → dùng `>` / `[+]` hoặc sprite `#6` |
| `BeVietnamPro-Medium.ttf` | Static · `v1.002; ttfautohint (v1.8.3)` | `b60832bfa0fcd015...36e845268` | `459` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Như trên |
| `BeVietnamPro-SemiBold.ttf` | Static · `v1.002; ttfautohint (v1.8.3)` | `bd8e27eb02720b9d...88d3bb71` | `459` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Như trên |
| `BeVietnamPro-Bold.ttf` | Static · `v1.002; ttfautohint (v1.8.3)` | `7f738fe5c43c8872...c32c16847` | `459` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Như trên |
| `BeVietnamPro-Italic.ttf` | Static · `v1.002; ttfautohint (v1.8.3)` | `a33ebb3f68e0e260...70bce535f` | `459` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Như trên |
| `Lora[wght].ttf` | Variable (`fvar`) · `Version 3.008` | `822a6621ccbe8d97...aac6475a7` | `778` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Thiếu `▸`, `✓`; khi đưa vào Unity chọn gói `static/` |
| `NotoSans[wdth,wght].ttf` | Variable (`fvar`) · `Version 2.015` | `bfb7bb691513f12e...06fe86b3d` | `3.094` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Thiếu `▸`, `✓`; vai trò Fallback Unicode, chọn `NotoSans-Regular.ttf` static |
| `NotoSerif[wdth,wght].ttf` | Variable (`fvar`) · `Version 2.015` | `4d8e676142465686...33f782713` | `2.965` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Thiếu `▸`, `✓` |
| `Inter[opsz,wght].ttf` | Variable (`fvar`) · `Version 4.001` | `29160a80ff49ddca...dc559031` | `2.849` | **`134/134`** | **`8/8`** | `GDEF` + `ccmp` + `mark/mkmk/kern` | Có `✓` (`U+2713`), thiếu `▸` (`U+25B8`) |

### 15.2. Chuẩn hóa NFC vs NFD & Ranh giới kiểm chứng tĩnh vs Unity Runtime
- **Quy tắc dữ liệu game:** Tuy cả 9 file `.ttf` đều có đủ `8/8` dấu tổ hợp NFD (`cmap`) và bảng OpenType `GSUB/GPOS (ccmp, mark, mkmk)`, khi bake **Static SDF Atlas** trong TextMeshPro hoặc fallback về `UnityEngine.UI.Text`, chuỗi NFD tách dấu có thể lệch vị trí nếu chưa bật HarfBuzz shaping. Vì vậy, toàn bộ text trong dữ liệu JSON/C# của CON RỐI **bắt buộc chuẩn hóa NFC (`NormalizationForm.FormC`)** trước khi build atlas/runtime.
- **Tách biệt phạm vi bằng chứng:**
  - **`PASS` (Static Font Audit & Raster Specimen):** Đọc bảng SFNT trực tiếp từ `.ttf`, kiểm `OFL.txt` và render mẫu qua Pillow `ImageFont` ngoài Unity.
  - **`NOT RUN` (Unity Runtime & Shaping):** Tạo `TMP_FontAsset`, render SDF, kerning/NFD shaping trong Unity `6000.6.2f1` Play Mode và kiểm đọc ở `720p/1080p/1440p`.

### 15.3. Bảng minh họa trực quan trong ngữ cảnh game (`TypographySpecimen.png`)

![Typography Specimen & Vietnamese Font Audit](TypographySpecimen.png)

- **Thông số tạo ảnh:** Render bằng `Pillow ImageDraw/ImageFont` từ các file `.ttf` thật trên bảng màu `#4`; độ phân giải canvas **`1600 x 1260 px`** (ghi chú tỉ lệ target game **`1920 x 1080 px`**); **không** phải ảnh chụp từ Unity Play Mode.
- **Ngữ cảnh bao phủ & đồng bộ canon/review:**
  - Tiêu đề, Menu (`TIẾP TỤC`, `HỒ SƠ [P]`, `CÀI ĐẶT`, `VỀ MENU CHÍNH`), Explore HUD, Interaction Prompt (`[E] Kiểm tra dấu trên sàn`), Dialogue/Subtitle (nội dung Sổ Henri & Kho Sáu từ canon), Hồ sơ điều tra (`Thẻ buổi sửa R-12`), Mô tả vật chứng (`Mảnh mép vải có đường may bị xé`: *đối chiếu hình mép rách, đoạn chỉ và họa tiết dệt* theo canon `#39`), Ghi chú dài nhiều dấu, và Buttons (`[ Đóng ]`, `> Đối chiếu`, `Chốt hồ sơ [Khóa]`, bỏ hoàn toàn phím cứng `R`/`Enter` theo `#4`/`#7`).
  - Chuỗi Fallback ghi trên ảnh thống nhất 100% với Mục 16: `UI: BeVietnamPro -> NotoSans | Dossier: Lora -> BeVietnamPro -> NotoSans`.

---

## 16. Ma trận Fallback, Unity TMP Readiness & Mục 3/13 Handoff

### 16.1. Ma trận Fallback thống nhất (tuyệt đối không phụ thuộc OS fallback)

| Ngữ cảnh / Font chính | Fallback Tier 1 | Fallback Tier 2 | Xử lý ký hiệu đặc biệt thiếu (`▸ U+25B8`, `✓ U+2713`) |
|---|---|---|---|
| **UI (`BeVietnamPro-* SDF`)** | `NotoSans-Regular SDF` | *Không dùng OS fallback ẩn* | Dùng ASCII `>` / `[+]` (đã verify trong `cmap`) hoặc Image Sprite UI từ `#6` |
| **Dossier (`Lora-* SDF`)** | `BeVietnamPro-Regular SDF` | `NotoSans-Regular SDF` | Không chèn `U+25B8` / `U+2713` vào text giấy; dùng `•` (`U+2022`), `[+]`, `[!]` |

### 16.2. Unity TextMeshPro Readiness Matrix (chuẩn bị cho `#3` / `#13` / `#19`–`#31`)

| Thành phần / Hạng mục | Quy chuẩn áp dụng từ `#5` | Thực trạng hiện hành (`D:\ConRoi` @ `294f59d`) | Trạng thái |
|---|---|---|---|
| **Package TMP** | `TextMeshPro` tích hợp sẵn trong `com.unity.ugui` | `Packages/manifest.json` đã có `"com.unity.ugui": "2.6.0"` (Unity `6000.6.2f1`) | **READY (Package)** |
| **Thư mục chứa Font & `.ttf`** | Dự kiến `Assets/_Game/UI/Fonts/` (kèm `OFL.txt`, khóa lock qua Project Window + đăng ký `AssetLicenseManifest.md`) | `Assets/_Game/UI/Prefabs` đã tạo qua `#3`; chưa có thư mục `Fonts/` và `0` `.ttf` trong `Assets/` | **NOT RUN (Chờ `#3`/`#13`)** |
| **Cấu hình `TMP_FontAsset`** | `1024 x 1024`, Sampling `64 pt`, Padding `6 px`, `Optimum`, `SDFAA`, **`Atlas Population Mode = Static`** khi build (`Dynamic` khi dev rồi `Clear & Bake Static`) | Chưa tạo `.asset` bằng *Font Asset Creator* | **NOT RUN (Ngoài scope doc `#5`)** |
| **Custom Character Range (Hex)** | `20-7E, A0-FF, 102-113, 128-129, 168-169, 1A0-1A1, 1AF-1B0, 1EA0-1EF9, 2013-2014, 2018-201D, 2022, 2026` *(bao phủ ASCII + Latin-1 + `134` NFC Việt + gạch/ngoặc/bullet/ellipsis)* | Áp dụng khi bake Static Atlas cho `BeVietnamPro-*`, `Lora-*`, `NotoSans-Regular` | **PLANNED (`#19`–`#31`)** |
| **Component & `CanvasScaler`** | `CanvasScaler` `1920 x 1080` (`Scale With Screen Size`, `Match = 0.5`); `TMP_Text` bật `Extra Padding = On`, `Wrapping = Normal`, hỗ trợ scale `1.0x / 1.15x / 1.25x` (`#50`/`#111`) | `6` script đang khai báo `UnityEngine.UI.Text`; chưa migrate `TMP_Text` | **PLANNED (Chờ N1 `#13`/`#15`)** |

---

## 17. Bảng đối chiếu Review PR `#121`, Tác động chéo & Bàn giao `#5` (`P2-004`)

### 17.1. Checklist xử lý toàn bộ Review Findings (`PR #121`)

| Hạng mục Review của `@Trug-Kin` | Vị trí sửa | Trạng thái xử lý |
|---|---|---|
| Lỗi đơn vị tracking (`+0.2 em` mâu thuẫn `+1%`) & thiếu ranh giới `UI.Text` vs `TMP_Text` | Mục 14 & 14.1, [TypographySpecimen.png](TypographySpecimen.png) | **FIXED:** Đổi thành `+0.015 em (+1.5%) = +1.5 TMP characterSpacing (1/100 em)`; ghi rõ `UI.Text` không có letterSpacing |
| Mâu thuẫn Fallback giữa `UIUXGuide.md` và `TypographySpecimen.png` (`Symbols`, OS fallback) | Mục 16.1 & Footer ảnh Specimen | **FIXED:** Thống nhất `UI: BeVietnamPro -> NotoSans` & `Dossier: Lora -> BeVietnamPro -> NotoSans`; bỏ `"Symbols"`, cấm OS fallback |
| Chữ mẫu/phím/nội dung cũ trong Specimen (`Đóng (R)`, `Đối chiếu (Enter)`, lời Hà & mô tả vải chưa khớp canon) | [TypographySpecimen.png](TypographySpecimen.png) & Mục 15.3 | **FIXED:** Cập nhật `[ Đóng ]`, `> Đối chiếu`, canon Sổ Henri/Kho Sáu và *mảnh mép vải có đường may bị xé* |
| Thiếu Font Version, SHA-256, kiểm NFD combining marks và tách biệt static vs Unity runtime | Mục 13, 15.1, 15.2 | **FIXED:** Đầy đủ `nameID 5` Version, SHA-256, `OFL.txt`, NFC `134/134`, NFD `8/8` + `GSUB/GPOS`, tách `PASS` tĩnh vs `NOT RUN` Unity |
| Thiếu bảng Unity TMP Readiness & đồng bộ `main` (`#4` PR `#119` đã merge, giữ gate sau `#7`) | Kiểm tra hiện trạng, Mục 16.2, Mục 17.2 | **FIXED:** Merge `origin/main` (`294f59d`), giữ branch chỉ sửa file của `#5`, chờ `#7` (`PR #141`) merge trước |

### 17.2. Tác động chéo sang các Issue liên quan (`#4`, `#7`, `#6`, `#19–#31`, `#50`)
- **`#4` (`PR #119` — Merged):** Bảo toàn 100% Mục 1–6 từ `main`; dùng đúng bảng màu `#1E2328`, `#E8E0CE`, `#C88D3E` và bỏ phím `R`/`Enter` cứng trên mẫu Typography.
- **`#7` (`PR #141` — Open):** Bảo toàn Mục 7–12 trên nhánh; mọi prompt/button mẫu trong `#5` bám quy tắc `Esc`/`[ Đóng ]`/`> Đối chiếu` và làm đầu vào chữ cho wireframe `#7`. **Cổng merge:** `#121` (`#5`) chờ `#141` (`#7`) được duyệt/merge vào `main` trước.
- **`#6` (`PR #122` — Icon & Button Panel States):** Cung cấp icon sprite UI thay thế hai glyph thiếu `U+25B8` / `U+2713` và đồng bộ nhãn nút ASCII `>` / `[+]` / `[!]`.
- **`#19–#31` (Triển khai UI Unity) & `#50` (Text scaling / Accessibility):** Dùng chính bảng cỡ chữ Mục 14, ma trận Fallback Mục 16.1, cấu hình `TMP_FontAsset` Mục 16.2 và chuẩn hóa chuỗi NFC khi author từng panel trên `Assets/_Game/UI/Prefabs`.

### 17.3. Giới hạn kiểm thử & Cổng bàn giao
- **Phạm vi file do `#5` chỉnh sửa:** Chỉ `Docs/ArtDirection/UIUXGuide.md` (Phần III Mục 13–17) và `Docs/ArtDirection/TypographySpecimen.png`. Không tạo PR mới, không rewrite lịch sử Git, không đụng `Assets/`, script C#, scene hay `Docs/UserGuide/Controls.md`.
- **Kiểm thử đã chạy (`PASS`):**
  1. Xác minh `SIL OFL 1.1` (`OFL.txt`) và `SHA-256` cho 9 file `.ttf` từ kho chính thức `google/fonts/main/ofl`.
  2. Chạy audit Python đọc SFNT (`name`, `cmap`, `GDEF`, `GSUB`, `GPOS`) kiểm `134/134` NFC và `8/8` NFD combining marks + danh sách ký tự đặc biệt.
  3. Render và kiểm tra thị giác [TypographySpecimen.png](TypographySpecimen.png) (`1600 x 1260`, Pillow `ImageFont` ngoài Unity).
- **Kiểm thử chưa chạy (`NOT RUN`):** Chưa nhập `.ttf` vào `Assets/`, chưa bake `TMP_FontAsset` trong Unity `6000.6.2f1`, chưa kiểm Play Mode ở `720p/1080p/1440p` và chưa đo contrast render thật trên khung hình Unity.
- **Trạng thái Issue `#5`:** Giữ **OPEN (`Related to #5`)** cho đến khi `#7` (`PR #141`) merge xong, `#121` vào `main`, và `TMP_FontAsset` được xác nhận runtime ở phase dựng UI Unity.
