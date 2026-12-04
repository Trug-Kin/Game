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

Cập nhật: 03/12/2026 theo Issue `#7` (`P2-003` — Wireframe và UI Flow).
Owner: **MeDoon33**. Phối hợp: **Trug-Kin** (contract component/state/tích hợp `Investigation.unity`).

### Artifact đầu vào đã tiếp nhận cho `#7`
- **UI Style Guide (`#4` draft):** Nhánh `docs/4-ui-style-guide`, commit `bc24bce13896c0100bbdfb7b105250419774a78a`, file `Docs/ArtDirection/UIUXGuide.md` (`SHA256: B18976A8987286592211971C1728BF91E8093C3C1578E72ED51DE286421EB10B`).
- **Component Contract (`#13` ở `main` `f3399855`):** `Docs/Technical/IntegrationGuide.md` (blob `c08b1acc8a0f7b8f0a5ff11a2bf5bd46f7d4bf8a`, `SHA256: 0084E838A25171B0128D7D9FDF0F9EBA7DDF1BD423855075A01C09EEFC198C30`) cùng các script thật `GameplaySessionHost.cs`, `PuppetComparison.cs`, `PhysicalEvidenceComparison.cs`, `MechanismBoardUI.cs`, `HypothesisBoardUI.cs`, `ConclusionPanelUI.cs`, `GameplayConfiguration.cs`.

---

## 7. Kiểm kê màn hình thực sự cần theo GDD v3.7

Chỉ lập danh sách các màn hình phục vụ đúng vòng chơi điều tra GDD v3.7; không phát sinh màn hình trang bị, cửa hàng, timer hoặc hệ thống ngoài canon:

| Mã luồng | Màn hình / Panel | Vai trò trong vòng chơi | Hiện trạng kỹ thuật trên `main` (`f3399855`) | Issue triển khai |
|---|---|---|---|---|
| `S-01` | **Main Menu** | Vào mới / Tiếp tục (khi Save/Load mở) / Cài đặt / Thoát | **CHƯA CÓ** standalone uGUI | `#20` (`P2-024`) |
| `S-02` | **Pause & Settings** | Tạm dừng (`Esc`), cài đặt âm lượng, cỡ chữ, phụ đề, giảm hiệu ứng | **PARTIAL** (`GameplayConfiguration.Pause`, Editor fallback) | `#21` (`P2-025`) |
| `S-03` | **Explore HUD & Interaction Prompt** | Tâm ngắm nhẹ, mục tiêu ngắn, prompt `[E] + Động từ`, phản hồi gần nhất | **PARTIAL** (`GameplaySessionHost.OnGUI` fallback & `GameplayConfiguration` Text) | `#22` (`P2-009`) |
| `S-04` | **Dialogue & Subtitle Overlay** | Lời khai NPC, chọn chủ đề hỏi dựa trên chứng cứ đã biết, phụ đề tiếng Việt | **PARTIAL / IMGUI** (`GameplaySessionHost.Talk` delegate) | `#23` (`P2-012`) |
| `S-05` | **Phone (3 chức năng)** | `Liên lạc` / `Việc trước mắt` / `Hồ sơ` (không quay/phát lại sự kiện) | **PARTIAL / IMGUI** (`GameplayConfiguration.Media`) | `#23` (`P2-012`) |
| `S-06` | **Evidence Inspection (3D / Chi tiết)** | Soi, xoay, phóng, đọc bản chép chữ, ghi nhận chi tiết vật chứng | **PARTIAL / IMGUI** (`GameplaySessionHost.Inspect`) | `#24` (`P2-010`) |
| `S-07` | **Inventory & Investigation Journal (`P`)** | Danh mục vật chứng đã thu, tách rõ: Quan sát / Lời khai / Giả thuyết | **PARTIAL / IMGUI** (`FullCaseModal.Inspect`, `Config.Notebook`) | `#25`, `#26` |
| `S-08` | **Puppet Comparison (`T4`)** | Đối chiếu Thẻ sửa / Dây treo / Nhãn đạo cụ (`R-03` / `R-12`) | **ĐÃ CÓ uGUI Runtime** (`PuppetComparison.cs`, `T4_Panel`) | `#27` (`P2-011`) |
| `S-09` | **Physical Evidence Comparison (`T5`)** | Soi & ghép vải (`T5.fabric`) và giày (`T5.shoe`) chọn–đặt | **ĐÃ CÓ uGUI Runtime** (`PhysicalEvidenceComparison.cs`, `T5_Panel`) | `#27` (`P2-011`) |
| `S-10` | **Minigames phụ trợ (`T1`–`T3`, `T6`–`T8`, `T11`)** | Mật mã tư thế, ghép mép giấy, phiếu hàng, lớp sàn, vòng bụi hộp đinh, bước sửa–tầm với, hỏi lại | **CHƯA CÓ** standalone uGUI component ở `_Game/Scripts/` | `#28`, `#30` |
| `S-11` | **Mechanism Board (`T9`)** | Bàn cơ cấu rút gọn `D/C/L/M/P/ĐK` với đúng 8 tình huống hữu hạn + `RecordObservation` | **ĐÃ CÓ `#if UNITY_EDITOR` uGUI** (`MechanismBoardUI.cs`, `T9_MechanismBoard`) | `#29` (`P2-015`) |
| `S-12` | **Hypothesis Board (`T10`)** | Gắn quan sát vào thẻ giả thuyết (`Phù hợp / Mâu thuẫn / Chưa phân biệt`, chỉ ghi chú) | **ĐÃ CÓ `#if UNITY_EDITOR` uGUI** (`HypothesisBoardUI.cs`, `T10_HypothesisBoard`) | `#29` (`P2-015`) |
| `S-13` | **Conclusion & Ending Summary** | Chọn 4 kết luận + gắn căn cứ hoặc `Chưa đủ chứng minh`; xem tóm tắt kết | **ĐÃ CÓ `#if UNITY_EDITOR` uGUI** (`ConclusionPanelUI.cs`, `Claims_Dossier`; `Finalize` khóa) | `#31` (`P2-032`) |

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
                                        (Mở Phone [S-05] xem Việc trước mắt / Liên lạc / Hồ sơ)
                                                                  |
                                        (Sau khi thử T9 [S-11] & RecordObservation)
                                                                  v
                                                        [S-12 Hypothesis Board T10]
                                                        (Đánh dấu ghi chú cá nhân — không chấm)
                                                                  |
                                                                  v
                                                        [S-13 Conclusion Panel]
                                            (Gắn căn cứ hoặc chọn "Chưa đủ chứng minh")
                                                                  |
                                                     (Confirm — Ending còn LOCKED)
                                                                  v
                                                      [Tóm tắt giới hạn hồ sơ / Kết]
```

- **Quy tắc chống lạc hướng & mắc kẹt:**
  1. Mọi màn con (`S-04`..`S-13`) đều có ít nhất 2 đường thoát nhất quán: nút `Đóng` hiển thị trên màn hình và phím `Esc` (`Runtime.Cancel()`).
  2. Chưa đủ dữ kiện để vào bước tiếp theo (ví dụ thiếu observation khi mở `T10` hoặc `Conclusion`): panel vẫn mở được để người chơi đọc **trạng thái trống hướng dẫn (`Empty State`)**, tuyệt đối không khóa im lặng không giải thích.
  3. Mở `Phone` (`S-05`) tab `Việc trước mắt` luôn nhắc câu hỏi điều tra hiện tại mà không tiết lộ đáp án hay tọa độ debug.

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
|  | Hà: Chiều hôm đó chú Tư dặn khóa cửa sau rồi mới lên gác sửa con rối lớn.                   | |
|  +---------------------------------------------------------------------------------------------+ |
+--------------------------------------------------------------------------------------------------+
```

### 9.2. `S-06` Evidence Inspection (Vật chứng 3D + Bản chép chữ)

```text
+--------------------------------------------------------------------------------------------------+
|  [Backdrop #121518 @ 80% — giữ >= 55% vùng nhìn bên phải sáng đều cho vật chứng 3D]              |
|                                                                                                  |
|  +-- THẺ VẬT CHỨNG (Trái: 640px ~ 34%, Paper #E8E0CE) --+  +-- VÙNG SOI 3D (Phải: 62%, mở) ----+ |
|  | [Title.Section 24px] MẢNH VẢI RÁCH TRÊN DÂY          |  |                                   | |
|  | [Caption.Meta 16px]  Nguồn: Xưởng rối · Tầng 2       |  |                                   | |
|  | ---------------------------------------------------- |  |        [Vật thể 3D cận cảnh]      | |
|  | [MÔ TẢ VẬT LÝ — không kết luận người]                |  |      (Giữ chuột trái để xoay,     | |
|  | Mảnh vải thô sẫm màu mắc ở đoạn dây ngang tầm tay.   |  |       Cuộn chuột để phóng to)     | |
|  | Mép rách xước ngang, lộ ba sợi chỉ đan chéo.         |  |                                   | |
|  |                                                      |  |                                   | |
|  | +--- BẢN CHÉP CHỮ / CHI TIẾT PHI MÀU (#D7CEB9) ----+ |  |                                   | |
|  | | • Sợi chỉ lộ: 3 sợi dọc, mép rách hình răng cưa. | |  |                                   | |
|  | +--------------------------------------------------+ |  |  [Xoay] [Phóng] [Đặt lại] [Cất R]| |
|  +------------------------------------------------------+  +-----------------------------------+ |
+--------------------------------------------------------------------------------------------------+
```

### 9.3. `S-05` Phone (3 chức năng) & `S-07` Investigation Journal (`P`)

```text
+--------------------------------------------------------------------------------------------------+
|  Panel 1360 x 800px | Nền #1E2328 | Header: [HỒ SƠ ĐIỀU TRA]   (Tab: Quan sát | Lời khai | Notes)|
|  ----------------------------------------------------------------------------------------------  |
|  CỘT TRÁI (38%: Danh sách mục đã thu)          | CỘT PHẢI (62%: Chi tiết nguồn trên nền #E8E0CE) |
|  +------------------------------------------+  | +---------------------------------------------+ |
|  | ▸ [✓] R-03 không khớp buổi sửa R-12      |  | | QUAN SÁT ĐÃ GHI                             | |
|  |   Nguồn: Đối chiếu rối sửa tại xưởng     |  | | Nguồn: Xưởng rối · Đối chiếu thực tế        | |
|  | ---------------------------------------- |  | | Nội dung: Thẻ buổi sửa và dây treo khớp với | |
|  |   [✓] Vết trượt & dấu giày đè trên sàn   |  | | rối sân khấu R-12, không khớp R-03.         | |
|  |   Nguồn: Tầng 2 xưởng                    |  | |                                             | |
|  | ---------------------------------------- |  | | [EMPTY STATE khi chưa có dữ kiện]:          | |
|  |   (Ẩn hoàn toàn mục chưa khám)           |  | | "Chưa có quan sát nào được ghi. Hãy đến     | |
|  +------------------------------------------+  | |  gần vật chứng hoặc NPC và nhấn E để xem."  | |
|                                                | +---------------------------------------------+ |
|  Footer: [Phone: Liên lạc | Việc trước mắt]                                      [ Đóng (P/Esc) ]|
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
|  Chốt:       [Ghi quan sát mô hình] (chỉ mở khi Done)     |                                         |
|  Chuyển:     [Mở bảng giả thuyết]           [Đóng (Esc)] |                            [Đóng (Esc)] |
+-----------------------------------------------------------+-----------------------------------------+
```

### 9.5. `S-13` Conclusion Panel & `S-02` Pause / Settings

```text
+--- [S-13: HỒ SƠ KẾT LUẬN] --------------------------------+--- [S-02: TẠM DỪNG & CÀI ĐẶT] --------+
|  Mục kết luận: [Đổi mục kết luận (4 mục)]                 |  GAME ĐANG TẠM DỪNG                     |
|  Căn cứ chọn:  [< Trước] [Quan sát] [Sau >] [Gắn/Bỏ]      |                                         |
|  -------------------------------------------------------  |  [ Tiếp tục (Esc) ]                     |
|  Lựa chọn kết luận:                                       |  [ Cài đặt âm lượng & chữ ]             |
|   [ Chưa đủ chứng minh ]  [ Khải ]  [ Người khác ]        |  [ Hướng dẫn điều khiển ]               |
|  Trạng thái căn cứ: Đã gắn N mục / Chưa đủ                |                                         |
|  -------------------------------------------------------  |  [!] Lưu/Tải hồ sơ đĩa: ĐANG KHÓA       |
|  [ Xác nhận lựa chọn ]   [ Chốt hồ sơ (LOCKED) ]  [Đóng]  |      (IO-OPEN-01 — chỉ giữ RAM phiên)   |
+-----------------------------------------------------------+-----------------------------------------+
```

---

## 10. Quy chuẩn 7 Trạng thái luồng & Hành vi Modal / Focus / Cancel

### 10.1. Đặc tả trạng thái dữ liệu và điều khiển (`Normal`, `Empty`, `Error`, `Locked`, `Back`, `Cancel`, `Pause`)

| Trạng thái | Khi nào xảy ra | Hành vi UI bắt buộc & Thông điệp mẫu |
|---|---|---|
| **Normal** | Đầy đủ dữ liệu, điều kiện hợp lệ | Hiển thị đúng danh sách/nút theo State Matrix `#4`; nút chính sẵn sàng nhận thao tác |
| **Empty** | Chưa khám vật chứng nào (`S-06`, `S-07`), chưa có ghi chú (`T10`), chưa có model (`T9` trước `Start`) | Hiện văn bản hướng dẫn trung tính (*"Chưa có quan sát nào được ghi..."* hoặc *"Chọn một trong tám tình huống rồi bắt đầu"*); khóa các nút hành động phụ thuộc (`Mark*`, `Release/Clear/FastForward`, `Ground/Confirm`) bằng trạng thái `Disabled` |
| **Error** | Thiếu Inspector reference (`!IsConfigured`), sai nguồn/đối chiếu chưa khớp (`T4`/`T5`), thiếu căn cứ kết luận | Chặn mở hoặc báo rõ trong `Feedback Bar` với nền `#2D1E1E`, viền `#D46A62` + tiền tố `[!]`; **không** tự xóa lựa chọn RAM và **không** fail im lặng |
| **Locked** | Tính năng bị khóa theo quy định GDD/hệ thống: `FinalizeRecord` (`ConclusionPanelUI`), `RecordButton` khi `!kernel.Done` (`T9`), `Save/Load` đĩa (`IO-OPEN-01`) | Hiển thị rõ nhãn trạng thái `[Đã khóa]` hoặc `interactable = false` kèm lý do ngắn (ví dụ: *"Chỉ ghi sau khi lượt thử hoàn tất"* / *"Ending chưa nghiệm thu nội dung"*); không giả lập tính năng đã mở |
| **Back (`R`)** | Đang soi vật chứng (`S-06`) hoặc thoát bước con trong minigame (`T5`/`T4`) | Trả về khung nhìn/lớp ngay trước đó, giữ nguyên RAM state đã ghi; không ảnh hưởng khi đang nhập chữ |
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

| Hành động UI | Component phụ trách | Input thật | Output / State | Trạng thái API trên `main` (`f3399855`) |
|---|---|---|---|---|
| Di chuyển & nhìn | `GameplaySessionHost` + `DieuKhienDiChuyen` + `DieuKhienGocNhin` | `WASD` + Chuột (khi `Runtime.CanMove`) | Di chuyển Player, `Focused` target trong `3.2 m` | **ĐÃ CÓ (Runtime)** |
| Tương tác thế giới (`E`) | `GameplaySessionHost` + `InteractionTarget` | Phím `E` khi `Focused != null` | Gọi `TryCollect`/`Inspect`, `Talk`, `TryTravel`, `SetModal(Page)` hoặc `TryOpenEndingSummary` | **ĐÃ CÓ (Runtime)** |
| Đóng modal / Pause (`Esc`) | `GameplaySessionHost` | Phím `Esc` | `Runtime.Cancel()` (nếu `Modal != None`) hoặc `SetPaused(!Paused)` | **ĐÃ CÓ (Runtime)** |
| Mở/Đóng Hồ sơ (`P`) | `GameplaySessionHost` | Phím `P` (khi `!Paused` & `!typing`) | `SetModal(FullCaseModal.Inspect)` hoặc `Cancel()` | **ĐÃ CÓ (Runtime)** |
| Đối chiếu Rối sửa (`T4`) | `PuppetComparison` | `E` vào `r03`/`r12`; `CycleCard`/`Cord`/`Label`, `Check`, `Close` | Ghi `R03R12` qua `InvestigationSessionBinding.TryRecordPuppetComparison` khi đủ 3 lựa chọn `R12` | **ĐÃ CÓ (Runtime uGUI)** |
| Đối chiếu Vật lý (`T5`) | `PhysicalEvidenceComparison` | `E` vào `fabric`/`coat`/`shoeprint`/`shoe`; nút hoặc `1/2/Tab/Q/Z/F/R` | Ghi `T5.fabric` / `T5.shoe` khi đủ nguồn thật + soi zoom + đặt đúng góc | **ĐÃ CÓ (Runtime uGUI)** |
| Bàn cơ cấu (`T9`) | `MechanismBoardUI` + `InvestigationPresentationAdapter` | 10 nút (`Previous/NextScenario`, `Start`, `Release`, `ClearHolds`, `FastForward`, `ToggleRunning`, `Record`, `Notes`, `Close`) | Hiển thị sơ đồ `D/C/L` và ghi `T9.return` sau `Done` | **ĐÃ CÓ (`#if UNITY_EDITOR` uGUI — chờ tách Runtime Player ở `#13`/`#15`)** |
| Bảng giả thuyết (`T10`) | `HypothesisBoardUI` + `InvestigationPresentationAdapter` | 11 nút chọn giả thuyết/quan sát, `Mark*`, phân trang notes, `Close` | Ghi chú `dossier.notes` (không tham gia chấm kết luận) | **ĐÃ CÓ (`#if UNITY_EDITOR` uGUI — chờ tách Runtime Player)** |
| Hồ sơ kết luận | `ConclusionPanelUI` + `InvestigationPresentationAdapter` | 10 nút (`Draft`, `Obs`, `Ground`, `Insufficient/Khai/Other`, `Confirm`, `Finalize`, `Close`) | Lưu draft/confirm kết luận; `Finalize` khóa | **ĐÃ CÓ (`#if UNITY_EDITOR` uGUI — chờ tách Runtime Player)** |
| Main Menu, Pause/Settings Standalone, Explore HUD/Prompt uGUI | Hiện qua `GameplayConfiguration` (`#if UNITY_EDITOR`) & `OnGUI` | Start, Resume, Volume/Text settings, Prompt text | Điều hướng vào game & hiển thị HUD | **CHƯA CÓ standalone runtime — CHỜ N1 (`#13`, `#15`)** |
| Phone 3 chức năng, Dialogue Panel, Evidence Inspection 3D UI, Journal uGUI, `T1`–`T3`/`T6`–`T8`/`T11` | Hiện là legacy IMGUI (`DrawPanel` / `Inspect` / `Talk`) | Chọn topic, xoay 3D, chọn–đặt vật | Đọc hội thoại, mở chủ đề mới, thu chi tiết vật chứng | **CHƯA CÓ component uGUI độc lập — CHỜ N1 (`#13`, `#15`, `#18`)** |

---

## 12. Walkthrough kiểm tra luồng & Giới hạn bàn giao `#7`

### 12.1. Kết quả Desktop Walkthrough (trên đặc tả & đối chiếu mã nguồn C# tại `main` `f3399855`)

| Ca kiểm thử (Walkthrough) | Kịch bản đi qua | Kết quả rà thiết kế & mã nguồn | Điểm rủi ro / Việc cần xử lý ở `#19`–`#31` |
|---|---|---|---|
| **WT-01: Vòng chơi bình thường (Normal)** | Menu → Explore → `E` soi vật (`S-06`) → `P` xem hồ sơ (`S-07`) → Hỏi NPC/Phone (`S-04`/`S-05`) → `T4`/`T5` (`S-08`/`S-09`) → `T9` chờ hồi & ghi (`S-11`) → `T10` ghi chú (`S-12`) → `Conclusion` chọn `Chưa đủ chứng minh` (`S-13`) | Khớp mạch GDD v3.7 và flow trạng thái trong `UIUXGuide.md` | Cần N1 tách `T9`/`T10`/`Conclusion` khỏi `#if UNITY_EDITOR` và cấp prefab HUD/Inspection/Phone/Journal ở `#13`/`#15` |
| **WT-02: Trạng thái thiếu dữ liệu (`Empty`)** | Vừa vào game chưa có chứng cứ/observation: mở `Journal (P)`, mở `T10`, mở `Conclusion`, mở `T9` trước khi bấm `Start` | `T9` đã khóa 5 nút điều khiển khi `!hasModel` và hiển thị hướng dẫn; `T10` khóa `Mark*` khi `!CanMarkNote`; bản thiết kế `S-07` bổ sung empty text rõ | Khi dựng prefab `Journal`/`Phone` thật ở `#23`/`#25`/`#26`, bắt buộc kiểm empty text không bị trống trơn màn hình |
| **WT-03: Gián đoạn (`Esc` / `Pause` / `OnDisable`)** | Đang chọn dở `T4` (`card=R12, cord=Unassigned`) hoặc đang soi `T5` thì bấm `Esc` | `GameplaySessionHost` gọi `Runtime.Cancel()`; `LateUpdate` của `T4`/`T5` đóng panel, trả `DrawPanel` và `OwnInput()` trả chuột/di chuyển; state `card`/`states[]` giữ nguyên trong RAM | `T4`/`T5` hiện chưa tự gọi `EventSystem.SetSelectedGameObject` khi mở lại; cần bổ sung focus entry ở `#19` |
| **WT-04: Khóa nhập chữ & Rapid Toggle (`Cancel`)** | Bấm `P` khi đang focus ô nhập chữ (`TextInputFocused == true`) hoặc bấm `Esc` khi `Modal != None` | `GameplaySessionHost.Update` kiểm `typing` trước khi xử lý `P` và `F5/F6`; `Esc` ưu tiên đóng `Modal` trước khi bật `Paused` | Khi thêm modal chồng lớp (`Pause` đè lên `Journal`), cần giữ stack layer `sortingOrder` ở Mục 3.6 để không lộ panel dưới |
| **WT-05: Tính năng khóa & Thiếu cấu hình (`Locked` / `Error`)** | Bấm `Finalize` khi chưa mở gate, hoặc chưa gán đủ Inspector field (`!IsConfigured`) | `ConclusionPanelUI` giữ `FinalizeButton.interactable = CanFinalizeDraft`; `T9/T10/Claims` tự tắt `Panel` và báo `Debug.LogError` rõ cấu hình thiếu; `Save/Load` đĩa khóa | Không hiển thị nút Save/Load đĩa như tính năng sẵn sàng trong UI người chơi |
| **WT-06: Quay lại (`Back`) & Sai lựa chọn (`Error`) trên wireframe** | Đang soi vật (`S-06`) hoặc đối chiếu `T4`/`T5` (`S-08`/`S-09`) bấm `R` (`Back`), hoặc bấm `Đối chiếu` khi thiếu/sai lựa chọn | `R` ở `S-06`/`S-09` trả về khung nhìn trước và giữ RAM; `T4`/`T5` khi thiếu/sai giữ nguyên lựa chọn hiện có, `Feedback Bar` đổi viền `Error`/`Warning` kèm `[!]`/`[?]` mà không mất dữ liệu đã chọn | Đảm bảo nút `R` chỉ bắt sự kiện khi không focus ô nhập chữ và không xung đột `CloseButton` |
| **WT-07: Điều hướng bàn phím (`Modal Focus`)** | Mở `S-08`, `S-11`, `S-12`, `S-13` rồi điều hướng bằng phím mũi tên/Tab; bấm `Bắt đầu` hoặc làm nút đang focus chuyển `Disabled` | `T9`/`T10`/`Conclusion` đã gọi `EventSystem.SetSelectedGameObject(...)` vào nút đầu hợp lệ; khi `!hasModel` hoặc `!CanMarkNote`, các nút phụ khóa `interactable = false` | Bổ sung `SetSelectedGameObject` khi mở cho `T4`/`T5` và fallback chuyển focus sang nút hợp lệ kế tiếp ở `#19` để không rơi focus |

### 12.2. Naming Audit & Phạm vi bàn giao `#7`
- **File chỉnh sửa trong `#7`:** `Docs/ArtDirection/UIUXGuide.md` (giữ nguyên Mục 1–6 từ `#4` `bc24bce1`, bổ sung Phần II Mục 7–12) và đồng bộ 1 bảng lưu ý điều khiển ngắn trong `Docs/UserGuide/Controls.md`.
- **Naming Audit:** Tiêu đề phần tài liệu dùng `Wireframe & UI Flow` (không dùng mã `U04` làm tên production); mọi mã `S-01`..`S-13` và `T1`–`T11` chỉ dùng nội bộ đặc tả luồng, không hiển thị lên UI người chơi.
- **Tình trạng kiểm thử (`NOT RUN`):**
  - **Đạt phần tài liệu & đối chiếu mã:** Sơ đồ luồng, wireframe 6 nhóm màn hình chính, 7 trạng thái, modal/focus/cancel, bảng API đã có vs chờ N1, và 7 ca desktop walkthrough (`Normal`, `Empty`, `Error`, `Back`, `Cancel`, `Pause`, `Modal Focus`).
  - **`NOT RUN`:** Unity Play Mode: **NOT RUN** — ngoài phạm vi triển khai tài liệu `#7` (chưa dựng prefab mới, chưa chạy Play Mode trong Editor, chưa test tay cầm phần cứng `Gamepad` nhánh `T5`, chưa chạy playtest người mới thật `#53`). Không dùng desktop walkthrough để thay thế nghiệm thu prefab Unity (`#19`–`#31`) hay playtest người mới.
- **Yêu cầu bàn giao sang N1 (`Trug-Kin`):**
  1. Review/merge `#4` (`docs/4-ui-style-guide`) trước, sau đó review `#7` (`docs/7-wireframe-ui-flow`).
  2. Chốt ở `#3` và `#13`/`#15`: (a) folder chứa prefab UI riêng cho N2, (b) tách `T9`/`T10`/`Conclusion` khỏi `#if UNITY_EDITOR`, (c) contract component độc lập cho `Explore HUD/Prompt`, `Pause/Settings`, `Phone (3 chức năng)`, `Dialogue`, `Evidence Inspection 3D` và `Journal/Inventory` (hiện đang ở `PreviewLocal` / legacy IMGUI).


---

# PHẦN III — TYPOGRAPHY & HỆ THỐNG FONT TIẾNG VIỆT (`#5` / `P2-004`)

Cập nhật: 03/12/2026 theo Issue `#5` (`P2-004` — Typography và font tiếng Việt).
Owner: **MeDoon33**. Phối hợp: **Trug-Kin** (chốt đường dẫn thư mục asset UI `#3`, contract `Text` vs `TMP_Text` `#13`/`#15`, đối chiếu `AssetLicenseManifest.md`).

### Kiểm tra hiện trạng project & Artifact đầu vào
- **Hiện trạng font trong `D:\ConRoi` (`main` `f3399855`):** Trong `Assets/` hiện có `0` file `.ttf`, `.otf` hoặc `TMP_FontAsset`. Toàn bộ `Text` trong `Investigation.unity` đang dùng font mặc định của Unity (`LegacyRuntime.ttf`, fileID `10102`, GUID `0000000000000000e000000000000000`).
- **Trạng thái package:** `com.unity.ugui: 2.6.0` đã cài sẵn (tích hợp TextMeshPro trong Unity `6000.6.2f1`), nhưng các component thật (`PuppetComparison`, `PhysicalEvidenceComparison`, `MechanismBoardUI`, `HypothesisBoardUI`, `ConclusionPanelUI`) hiện đang khai báo field `UnityEngine.UI.Text`.
- **Artifact đầu vào đã nhận:**
  - `#4` UI Style Guide: `docs/4-ui-style-guide` @ `bc24bce1` (`UIUXGuide.md` Mục 1–6).
  - `#7` Wireframe & UI Flow: `docs/7-wireframe-ui-flow` @ `82b11409` (`UIUXGuide.md` Mục 7–12).
  - GDD v3.7 §9 & §10.4–10.5.

---

## 13. Nghiên cứu & So sánh 5 Font Miễn Phí (SIL OFL 1.1) hỗ trợ tiếng Việt

Toàn bộ 5 họ font được kiểm tra nguồn công khai từ kho chính thức **Google Fonts (`ofl/`)** ngày 03/12/2026, sử dụng giấy phép **SIL Open Font License 1.1 (`OFL-1.1`)** — cho phép dùng miễn phí (`$0`), nhúng vào game/repo public và phân phối lại kèm thông báo license (không bán riêng file font).

| Font Family | Tác giả & Nguồn chính thức | License | Phong cách & Độ đọc tiếng Việt | Trọng lượng / Dung lượng tĩnh | Khả năng dùng với TextMeshPro (TMP) | Kết luận chọn |
|---|---|---|---|---|---|---|
| **Be Vietnam Pro** | Lâm Bảo, Tony Le, ViệtAnh Nguyễn — [GitHub](https://github.com/bettergui/BeVietnamPro) / [Google Fonts](https://fonts.google.com/specimen/Be+Vietnam+Pro) | `SIL OFL 1.1` | Neo-Grotesk thiết kế riêng cho tiếng Việt; dấu thanh/mũ tách bạch rất rõ ở cỡ nhỏ (`16–20 px`) | Có sẵn **static `.ttf` đầy đủ 18 style** trên GitHub (`~133–140 KB`/file) | **Rất tốt** — tạo trực tiếp SDF static atlas từng weight không cần tách file variable | **CHỌN FONT CHÍNH (UI Sans)** |
| **Lora** | Cyreal (Olga Karpushina, Alexei Vanyashin) — [Google Fonts](https://fonts.google.com/specimen/Lora) | `SIL OFL 1.1` | Serif đương đại nét bút mềm, gợi chất báo giấy/tài liệu hồ sơ Đà Lạt ấm, dễ đọc dài | Bản repo là `Lora[wght].ttf` (`212 KB`); cần tải bộ **static `.ttf`** (`Regular/SemiBold/Bold/Italic`) từ nút *Download family* (`static/`) | **Tốt** khi dùng đúng file từ thư mục `static/` (TMP không tự đọc trục variable làm các weight riêng) | **CHỌN FONT PHỤ (Dossier Serif)** |
| **Noto Sans** | Google / The Noto Project Authors — [Google Fonts](https://fonts.google.com/specimen/Noto+Sans) | `SIL OFL 1.1` | Sans trung tính chuẩn mực, bộ glyph cực rộng (`3.094` codepoints trên bản variable) | Variable `2.05 MB` (tải bản static khi đưa vào Unity để tiết kiệm dung lượng) | **Tốt** cho vai trò **Fallback** nhờ phủ Unicode và ký hiệu mở rộng | **CHỌN FALLBACK** |
| **Noto Serif** | Google / The Noto Project Authors — [Google Fonts](https://fonts.google.com/specimen/Noto+Serif) | `SIL OFL 1.1` | Serif trung tính truyền thống, phủ `2.965` codepoints | Variable `1.89 MB` (cần bộ `static/`) | Phù hợp nếu cần Serif dự phòng đa ngôn ngữ, nhưng kém chất văn học/hồ sơ cũ hơn `Lora` | Dự phòng Serif |
| **Inter** | Rasmus Andersson — [Google Fonts](https://fonts.google.com/specimen/Inter) | `SIL OFL 1.1` | UI Sans tối ưu màn hình, x-height cao, phủ cả `✓` (`U+2713`), nhưng dấu mũ tiếng Việt hơi khít hơn `Be Vietnam Pro` | Variable `876 KB` (cần lấy `static/` từ release chính thức) | Tốt, nhưng không có lợi thế bản địa hóa dấu Việt bằng `Be Vietnam Pro` | Phương án so sánh |

### Chốt bộ Font chính thức cho CON RỐI
1. **Font chính (`Primary.UI`):** **`Be Vietnam Pro`** (`Regular`, `Medium`, `SemiBold`, `Bold`, `Italic`) — dùng cho toàn bộ HUD, Interaction Prompt, Button, Menu, Subtitle, Dialogue, Label thao tác và Feedback Bar.
2. **Font phụ (`Secondary.Dossier`):** **`Lora`** (`Regular`, `SemiBold`, `Bold`, `Italic`) — dùng cho **Tiêu đề màn hình hồ sơ, Thẻ buổi sửa (`RepairCard`), Nội dung thư/tài liệu vật chứng trên nền giấy `#E8E0CE`**, tách biệt rõ chất "tài liệu hiện trường" với nút điều khiển hệ thống.
3. **Font Fallback (`Fallback.Unicode`):** **`Noto Sans`** (bản static `Regular`) làm Fallback Font Asset trong TMP cho ký tự ngoài tập cơ bản.

---

## 14. Thông số Typography cụ thể cho 7 ngữ cảnh trong game (`1920 x 1080`)

| Ngữ cảnh game | Font & Weight | Cỡ chuẩn (`1080p`) | Cỡ Min | Line Height (tỉ lệ) | Letter Spacing | Căn lề & Giới hạn dòng |
|---|---|---|---|---|---|---|
| **1. Tiêu đề màn / Mục lớn** (`Main Menu`, Header modal, Tên hồ sơ) | `Be Vietnam Pro Bold` (Menu/Modal) hoặc `Lora SemiBold` (Hồ sơ) | `32 px` (`Menu`: `36–40 px`) | `28 px` | `1.20` (`38 px`) | `+0.2 em` (`+1%` nhẹ với `UPPERCASE` header) | Căn trái trong modal; căn giữa ở Main Menu |
| **2. Nội dung hội thoại** (`Dialogue Box`, Phone chat) | `Be Vietnam Pro Regular` (tên người nói: `Bold`) | `22 px` | `20 px` | `1.32` (`29 px`) | `0` | Căn trái; tối đa `60–70` ký tự/dòng (`<= 760 px`), tên người nói tách màu `Accent.LampAmber` |
| **3. Hồ sơ điều tra** (`Journal`, `Thẻ buổi sửa`, `Thư`, `Kết luận`) | `Lora Regular` (thân bài) + `Be Vietnam Pro SemiBold` (tiêu đề cột/tag nguồn) | `20 px` (`Title.Section`: `24 px`) | `18 px` | `1.35` (`27 px`) | `0` | Căn trái trên nền giấy `#E8E0CE`; chiều rộng cột `<= 680 px`, dài hơn dùng `ScrollRect` |
| **4. Vật chứng & Chép chữ** (`Evidence Inspection`, `Transcript`) | `Lora Regular` (mô tả vật) + `Be Vietnam Pro Regular` (chi tiết phi màu) | `20 px` (`Meta`: `16 px`) | `18 px` (`16 px` cho meta) | `1.35` (`27 px`) | `0` | Căn trái; bắt buộc hiện đủ cả mô tả hình khối & bản chép chữ không cần nhìn texture |
| **5. Subtitle** (`Phụ đề thoại` & `[Chú thích âm thanh]`) | `Be Vietnam Pro Regular` (`Speaker`: `Bold`) | `22 px` | `20 px` | `1.30` (`29 px`) | `0` | Căn giữa hoặc trái trong hộp `#121518` @ `82%`; tối đa `2` dòng (`<= 960 px`), `Y = +72 px` |
| **6. HUD & Interaction Prompt** (`Mục tiêu`, `[E] Động từ`) | `Be Vietnam Pro Medium` (Keycap `[E]`: `Bold`) | `20 px` (`Mục tiêu phụ`: `18 px`) | `18 px` | `1.20` (`24 px`) | `+0.01 em` | Mục tiêu căn trái trên–trái (`<= 420 px`); Prompt căn giữa ở `Y = +112 px`, tự ẩn khi có modal/thoại |
| **7. Button & Menu** (`Primary`, `Secondary`, `Tab`, `Settings`) | `Be Vietnam Pro SemiBold` (`Primary`) / `Medium` (`Secondary`) | `20 px` | `18 px` | `1.15` (`23 px`) | `+0.01 em` | Căn giữa (nhãn ngắn) hoặc căn trái (ô chọn–đặt dài); padding ngang `>= 20 px`, trên/dưới `>= 10 px` |

---

## 15. Kiểm tra đầy đủ bộ ký tự tiếng Việt & Hình minh họa Specimen

### 15.1. Kết quả kiểm tra bảng `cmap` trực tiếp từ file `.ttf` (03/12/2026)

Kiểm tra tự động qua bảng `cmap` của các file gốc tải từ kho Google Fonts (`ofl/`) trên 4 nhóm ký tự:
- **67 nguyên âm có dấu + `đ` chữ thường:** `à á ả ã ạ ă ằ ắ ẳ ẵ ặ â ầ ấ ẩ ẫ ậ đ è é ẻ ẽ ẹ ê ề ế ể ễ ệ ì í ỉ ĩ ị ò ó ỏ õ ọ ô ồ ố ổ ỗ ộ ơ ờ ớ ở ỡ ợ ù ú ủ ũ ụ ư ừ ứ ử ữ ự ỳ ý ỷ ỹ ỵ`
- **67 nguyên âm có dấu + `Đ` chữ hoa:** `À Á Ả Ã Á ... Ỳ Ý Ỷ Ỹ Ỵ`
- **62 chữ cái Latin & chữ số:** `a–z`, `A–Z`, `0–9` (bao gồm cụm tiếng Anh `STAND BY` trong GDD v3.7)
- **37 dấu câu & ký hiệu đặc biệt:** `. , ; : ! ? - – — … ( ) [ ] { } " ' “ ” ‘ ’ / \ + * = _ % @ # & • · ▸ ✓`

| File font đã kiểm tra | Tổng glyph (`cmap`) | Tiếng Việt (`134`) | Chữ số + Đặc biệt (`99`) | Ký tự thiếu phát hiện & Cách xử lý |
|---|---|---|---|---|
| `BeVietnamPro-Regular.ttf` | `459` | **`134 / 134`** | `97 / 99` | Thiếu `▸` (`U+25B8`), `✓` (`U+2713`). Dùng `>` / `[+]` (đã xác minh có glyph) hoặc sprite icon `#6` |
| `BeVietnamPro-SemiBold.ttf` | `459` | **`134 / 134`** | `97 / 99` | Như trên |
| `BeVietnamPro-Bold.ttf` | `459` | **`134 / 134`** | `97 / 99` | Như trên |
| `Lora[wght].ttf` | `778` | **`134 / 134`** | `97 / 99` | Thiếu `▸` (`U+25B8`), `✓` (`U+2713`). Không dùng 2 ký hiệu này trong văn bản hồ sơ Serif |
| `NotoSans[wdth,wght].ttf` | `3.094` | **`134 / 134`** | `97 / 99` | Thiếu `▸`, `✓` |
| `NotoSerif[wdth,wght].ttf` | `2.965` | **`134 / 134`** | `97 / 99` | Thiếu `▸`, `✓` |
| `Inter[opsz,wght].ttf` | `2.849` | **`134 / 134`** | `98 / 99` | Có `✓` (`U+2713`), thiếu `▸` (`U+25B8`) |

### 15.2. Bảng minh họa trực quan trong ngữ cảnh game

![Typography Specimen & Vietnamese Font Audit](TypographySpecimen.png)

*(Hình [TypographySpecimen.png](TypographySpecimen.png) được render trực tiếp bằng các file `.ttf` thật của `Be Vietnam Pro`, `Lora`, `Noto Sans`, `Noto Serif`, `Inter` trên bảng màu `#4`, minh họa đủ 4 ngữ cảnh: Thẻ hồ sơ giấy, Explore HUD + Prompt, Dialogue/Subtitle, và Buttons + Feedback states).*

---

## 16. Đặc tả triển khai TextMeshPro, Font Atlas, Fallback & Scaling trong Unity

> **Lưu ý quy trình:** Trong `#5` **chưa** nhập file `.ttf` vào `Assets/` vì cần chốt thư mục UI riêng với `#3` và ghi vào `AssetLicenseManifest.md`. Khi triển khai ở `#19`–`#31`, thực hiện thủ công qua Unity Editor (`Window → TextMeshPro → Font Asset Creator`):

1. **Cấu hình Font Asset (`TMP_FontAsset`) cho từng weight tĩnh:**
   - **Nguồn nhập:** Chỉ dùng các file **static `.ttf`** (`BeVietnamPro-Regular/Medium/SemiBold/Bold/Italic.ttf`, `Lora-Regular/SemiBold/Bold/Italic.ttf`, `NotoSans-Regular.ttf`). Kèm `OFL.txt` trong thư mục font theo đúng điều kiện phân phối `SIL OFL 1.1`.
   - **Atlas Resolution:** `1024 x 1024` (đủ chứa gọn bộ Việt–Anh ~`240` ký tự ở độ nét cao mà nhẹ VRAM).
   - **Sampling Point Size:** `64` (`Custom Size`), **Padding:** `6 px` (tỉ lệ ~`1:10` giúp render mượt viền outline `1–2 px` của subtitle/keycap và không bị lem chữ ở `18–32 px`).
   - **Packing Method:** `Optimum` | **Render Mode:** `SDFAA` | **Atlas Population Mode:** `Static` cho bản build (hoặc `Dynamic` trong giai đoạn dev rồi `Clear & Bake Static` trước nghiệm thu để không sót glyph).
   - **Custom Character Range (Hex) khuyến nghị khi Bake Static:**
     - `20-7E, A0-FF, 102-113, 128-129, 168-169, 1A0-1A1, 1AF-1B0, 1EA0-1EF9, 2013-2014, 2018-201D, 2022, 2026` *(bao phủ toàn bộ ASCII, Latin-1, tiếng Việt dựng sẵn `134` ký tự, dấu gạch ngang `–/—`, ngoặc kép cong `“”/‘’`, bullet `•`, ellipsis `…`)*.
2. **Chuỗi Fallback (`Fallback Font Assets`):**
   - Trong `TMP Settings` (`General Fallback Font Assets`) và từng `TMP_FontAsset` chính:
     - `BeVietnamPro-* SDF` → fallback `NotoSans-Regular SDF`.
     - `Lora-* SDF` → fallback `BeVietnamPro-Regular SDF` → `NotoSans-Regular SDF`.
   - Với ký hiệu điều hướng/trạng thái (`>` / `[+]` / `[!]` / `[?]`), dùng ký tự ASCII có sẵn trong `Be Vietnam Pro` hoặc Image Sprite từ `#6`, **không** chèn `U+25B8` / `U+2713` vào TMP text nếu chưa có fallback symbol font.
3. **Line-Height, Extra Padding & Scaling:**
   - Giữ `CanvasScaler` chuẩn `1920 x 1080`, `Scale With Screen Size`, `Match = 0.5`.
   - Trên component `TMP_Text`: `Text Wrapping = Normal`, `Overflow = Overflow` (hoặc `Page`/`ScrollRect` cho văn bản dài), `Extra Padding = On` (tránh cắt phần dấu mũ chữ hoa như `Ấ`, `Ệ`, `Ở` ở dòng đầu), `Line Spacing` tính theo bảng Mục 14 (`line-height 1.15–1.35`).
   - Tùy chọn phóng to cỡ chữ cho người chơi (planned `#111`): dùng multiplier nhân hệ số `1.0x / 1.15x / 1.25x` trên biến scale UI theo layout group tự giãn, **không** vượt khung safe area.
4. **Ràng buộc tương thích code hiện tại (`UnityEngine.UI.Text`):**
   - Các script đang chạy (`PuppetComparison.cs`, `PhysicalEvidenceComparison.cs`, `MechanismBoardUI.cs`, `HypothesisBoardUI.cs`, `ConclusionPanelUI.cs`) hiện giữ reference `UnityEngine.UI.Text`.
   - Khi chưa có PR migration từ N1 (`#13`/`#15`) đổi sang `TMP_Text`, có thể gán trực tiếp `.ttf` (`BeVietnamPro-Regular.ttf`, `Lora-Regular.ttf`) vào `UnityEngine.UI.Text.Font` với cùng thông số cỡ chữ & `Line Spacing` ở Mục 14; **không** tự ý đổi field code trong `#5`.

---

## 17. Giới hạn `NOT RUN` & Bàn giao `#5` (`P2-004`)

- **Phạm vi file trong `#5`:** `Docs/ArtDirection/UIUXGuide.md` (bổ sung Phần III Mục 13–17, giữ nguyên `#4` Mục 1–6 và `#7` Mục 7–12) và ảnh minh họa `Docs/ArtDirection/TypographySpecimen.png`. Không chỉnh sửa `Assets/`, `.meta`, script C#, `Investigation.unity` hay GDD v3.7.
- **Kiểm thử đã chạy (`PASS`):** Đối chiếu nguồn & license `SIL OFL 1.1` từ kho chính thức Google Fonts, kiểm `cmap` codepoints tự động bằng Python cho 5 họ font (`134/134` ký tự Việt đạt, phát hiện `U+25B8`/`U+2713` thiếu), render và kiểm tra thị giác ảnh [TypographySpecimen.png](TypographySpecimen.png).
- **Kiểm thử Unity (`NOT RUN`):** Chưa nhập file `.ttf` vào `Assets/`, chưa tạo `TMP_FontAsset` trong Unity Editor `6000.6.2f1`, chưa chạy Play Mode kiểm hiển thị ở `720p/1080p/1440p` và chưa đo contrast trên màn render thật (chờ chốt folder UI `#3` và ghi nhận license vào `AssetLicenseManifest.md`).
- **Bàn giao cho N1 (`Trug-Kin`) & các Issue kế tiếp:**
  - Tiếp nhận `#6` (`Icon button panel states` — vẽ icon sprite thay thế `U+25B8`/`U+2713`) và `#19`–`#31`.
  - Khi N1 mở `#3`/`#13`: chốt thư mục đặt static `.ttf` + `OFL.txt` + `TMP_FontAsset` trong `Assets/`, và xác nhận lộ trình giữ `UnityEngine.UI.Text` hay migrate sang `TMP_Text`.


---

# PHẦN IV — UI COMPONENT & ICON SYSTEM (`#6` / `P2-005`)

Cập nhật: 04/12/2026 theo Issue `#6` (`P2-005` — Icon button panel states) và xử lý toàn bộ review findings của `@Trug-Kin` trên **PR `#122`** (`CHANGES_REQUESTED`).

Owner thực hiện: **MeDoon33**. Review phối hợp `/Docs/ArtDirection/`: **anvodangiu**. Người duy nhất quyết định review nghiệm thu & merge `main`: **Trug-Kin**.

### Kiểm tra Preflight, Trạng thái Stack & Ranh giới Artifact
- **`#4` (`PR #119` — MERGED `a3ccea9` / `8ba0c96`):** Đã đồng bộ vào nhánh qua `origin/main` (`294f59d`); nhận Design Tokens, 7 states và quy định bỏ phím tắt cứng `R`/`Enter` trên T4.
- **`#3` (`PR #120` — CLOSED `ecaa8cd`):** Đã nhận thư mục prefab UI thật **`Assets/_Game/UI/Prefabs`** (`README.md`, `CODEOWNERS: /Assets/_Game/UI/ @MeDoon33`) và quy định giữ `AssetLicenseManifest.md`.
- **`#7` (`PR #141` @ `53f0fd3` — OPEN) & `#5` (`PR #121` @ `45e87cb` — OPEN):** Đang chờ nghiệm thu tuần tự `#4 (DONE) → #7 (#141) → #5 (#121) → #6 (#122)`. **PR `#122` không được merge trước `#7` và `#5`.**
- **Phân tách trạng thái hoàn thành của `#6`:**
  - *Đã sản xuất & kiểm tra tĩnh (`PASS`):* `14` cặp SVG/PNG icon (`Docs/ArtDirection/UI/Icons/*`), `2` khung 9-slice (`Docs/ArtDirection/UI/Frames/*`) và bảng minh họa [UIComponentSheet.png](UIComponentSheet.png).
  - *Chưa thực hiện (`NOT RUN`):* Import vào `Assets/_Game/UI/`, Unity Sprite Editor, xác nhận 9-slice, `TMP_FontAsset`, prefab production (`#19`–`#31`) và Unity Play Mode. **Tài liệu & ảnh dưới đây là asset-prep + spec, không phải bằng chứng runtime UI.**

---

## 18. Hệ thống 14 Icon Vector & PNG nền trong suốt (Kiểm định tĩnh: `KEEP`)

### 18.1. Quy chuẩn thiết kế chung
- **Lưới chuẩn & Tỉ lệ:** Thiết kế trên `viewBox="0 0 24 24"`, chừa safe padding để hình bóng (silhouette) không chạm biên khung.
- **Nét & Hình khối:** Stroke đồng nhất `stroke-width="2"` (`stroke-linecap="round"`, `stroke-linejoin="round"`), phân biệt hoàn toàn bằng hình dạng ở cỡ `20 x 20 px` và `24 x 24 px`.
- **Màu xuất & Nhuộm màu runtime:** Xuất PNG `64 x 64 px` hệ **`RGBA`** nền trong suốt, pixel hiển thị dùng trắng thuần **`#FFFFFF`** (`non_white = 0/4096`) để Unity `Image.color` nhuộm trực tiếp theo token (`Text.OnDark`, `Text.OnPaper`, `Accent.LampAmber`, `State.VerifiedDark`, `State.ErrorDark`, `State.Disabled`).
- **Quy tắc chống mơ hồ:** Mọi Icon Button bắt buộc kèm **nhãn chữ** hoặc **Tooltip** giải thích ngắn khi Hover/Focus.

### 18.2. Danh mục 14 Icon chức năng, Hợp đồng Contract & Kết quả kiểm tĩnh (`PASS`)

| Tên Production | Chức năng & Trạng thái Contract (`#13`/`#18`/GDD v3.7) | Shortcut chuẩn (`#4`/`#7`, không tự đặt mới) | Nguồn `.svg` (`24x24`) & `.png` (`64x64 RGBA`) | Kiểm tĩnh SVG/PNG (`KEEP`) |
|---|---|---|---|---|
| `Icon_Interact` | Tương tác vật/điểm (`InteractionTarget`) — **IMPLEMENTED** | `[E]` trên world target (`3.2m`, bỏ layer 29/30) | `UI/Icons/Icon_Interact.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 3px`, `non_white=0`) |
| `Icon_Inspect` | Soi cận vật chứng (`S-06` 3D inspection) — **PLANNED `#24`/`#15`** | `[E]` mở / `[Esc]` đóng | `UI/Icons/Icon_Inspect.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 3px`, `non_white=0`) |
| `Icon_Phone` | Điện thoại 3 chức năng (`S-05`) — **PLANNED** *(legacy mới có Phone inspect)* | `[Esc]` đóng modal đang mở | `UI/Icons/Icon_Phone.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 4px`, `non_white=0`) |
| `Icon_Journal` | Hồ sơ điều tra (`S-07`, `FullCaseModal.Inspect`) — **PARTIAL / UI prefab PLANNED** | `[P]` bật/tắt khi không Pause hoặc nhập chữ | `UI/Icons/Icon_Journal.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 3px`, `non_white=0`) |
| `Icon_Inventory` | Kho vật chứng đã thu (`S-07`) — **PLANNED `#19`–`#31`** | Điều hướng Tab trong Hồ sơ | `UI/Icons/Icon_Inventory.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 3px`, `non_white=0`) |
| `Icon_Note` | Ghi chú / Bảng giả thuyết (`T10 HypothesisBoardUI`) — **PARTIAL (`UNITY_EDITOR`)** | Chuột `OnClick` (chỉ ghi `notes`, không chấm) | `UI/Icons/Icon_Note.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 3px`, `non_white=0`) |
| `Icon_Compare` | Đối chiếu (`T4 PuppetComparison`, `T5 PhysicalEvidenceComparison`) — **IMPLEMENTED logic / UI prefab `#19`–`#31`** | Chuột `OnClick` / Focus nút (không gán `Enter` cứng cho T4) | `UI/Icons/Icon_Compare.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 5px`, `non_white=0`) |
| `Icon_Back` | Quay lại / Đóng lớp UI trên cùng — **IMPLEMENTED (`Esc`)** | **`[Esc]`** đóng modal trên cùng trước `Pause` *(bỏ nhãn `(R)` cố định)* | `UI/Icons/Icon_Back.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 5px`, `non_white=0`) |
| `Icon_Settings` | Cài đặt âm lượng & cỡ chữ (`S-02`, `#50`/`#111`) — **PLANNED** | Mở từ `Main Menu` / `Pause` | `UI/Icons/Icon_Settings.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 2px`, `non_white=0`) |
| `Icon_Pause` | Màn Tạm dừng (`S-02`) — **IMPLEMENTED state `IsPaused`** | **`[Esc]`** khi không còn modal mở | `UI/Icons/Icon_Pause.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 9px`, `non_white=0`) |
| `Icon_Locked` | Trạng thái khóa / Chưa đủ nguồn (`Finalize`, `Save/Load đĩa`) | Chỉ hiển thị khóa + lý do, không nhấn được | `UI/Icons/Icon_Locked.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 4px`, `non_white=0`) |
| `Icon_Warning` | Cảnh báo / Lỗi đối chiếu / Thiếu nguồn (`Error Bar`) | Kèm văn bản nêu đúng điều kiện thiếu | `UI/Icons/Icon_Warning.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 3px`, `non_white=0`) |
| `Icon_Verified` | Đã ghi nhận / Đã chọn hợp lệ (thay `U+2713` `✓` thiếu ở `#5`) | Phản hồi trạng thái `Selected`/`Verified` | `UI/Icons/Icon_Verified.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 5px`, `non_white=0`) |
| `Icon_FocusChevron` | Con trỏ Focus bàn phím/tay cầm (thay `U+25B8` `▸` thiếu ở `#5`) | Theo `EventSystem` / điều hướng focus | `UI/Icons/Icon_FocusChevron.svg` / `.png` | `PASS` (`vb 24x24`, `pad >= 11px`, `non_white=0`) |

---

## 19. UI Component Sheet & Thông số 8 Component / 7 Trạng thái

![UI Component & Icon System Sheet](UIComponentSheet.png)

### 19.1. Bảng thông số 8 Component UI chuẩn (`1920 x 1080`, `CanvasScaler Match = 0.5`)

| Component | Kích thước & Padding chuẩn | Sprite / 9-Slice Border (`px`) | Tín hiệu trạng thái phi màu (`Normal`, `Hover`, `Focus`, `Pressed`, `Selected`, `Disabled` + `Locked`) |
|---|---|---|---|
| **1. Primary Button** | Cao `52–56 px`, Rộng `>= 160 px`, Pad ngang `20 px`, Gap icon–chữ `10 px` | `ButtonFrame_9Slice.png` (`64x64`, `Border = 16`, `Sliced`) | `Normal` viền `#C88D3E` `2px`; `Hover` sáng nền + viền `2px`; `Focus` viền `3px` + `Icon_FocusChevron`; `Pressed` tối nền `0.08s`; `Selected` nền `#C88D3E` chữ tối; `Disabled`/`Locked` `Icon_Locked` + mờ chữ `#5C636B` |
| **2. Secondary Button** | Cao `48–52 px`, Rộng `>= 140 px`, Pad ngang `20 px`, Gap icon–chữ `10 px` | `ButtonFrame_9Slice.png` (`Border = 16`, `Sliced`) | `Normal` nền `#2A3138`, viền `#4A525B` `1px`; `Hover` `#343C45`; `Focus` viền `3px` + `Icon_FocusChevron`; `Selected` thanh dọc trái `5px` + `Icon_Verified`; `Disabled`/`Locked` `Icon_Locked` + `#5C636B` |
| **3. Icon Button** | `48 x 48 px` (hit target `>= 44 x 44 px`), Icon giữa `24 x 24 px` | `ButtonFrame_9Slice.png` (`Border = 16`, `Sliced`) | Đủ `6` state viền/nền như Secondary; bắt buộc kèm **Tooltip** giải thích ngắn khi Hover/Focus |
| **4. Evidence Card** | Rộng `340–420 px`, Cao linh hoạt `>= 180 px`, Pad `20 px` đều | `PanelFrame_9Slice.png` (`Border = 16`, `Sliced`) | `Normal` giấy `#E8E0CE` viền `1px` (`Lora` + `Be Vietnam Pro`); `Selected` giấy `#DDD2BA`, viền `#C88D3E` `3px`, thanh trái `6px` + `Icon_Verified`; `Disabled`/`Locked` nền `#202428` + `Icon_Locked` |
| **5. Panel** | Rộng `680–1360 px`, Pad `24–28 px`, Header `64 px`, Footer `72–76 px` | `PanelFrame_9Slice.png` (`Border = 16`, `Sliced`) | `Normal` `#1E2328 @ 96%`, viền `#4A525B` `2px`; `Error Bar` nền `#2D1E1E`, viền `#D46A62` `2px` + `Icon_Warning` (không dùng màu đỏ đơn lẻ) |
| **6. Modal** | Max `1440 x 860 px`, kèm `Backdrop` `#121518 @ 88%` (`RaycastTarget = ON`) | `PanelFrame_9Slice.png` + `Backdrop` stretch `(0..1)` | Nghe **`GameplaySessionHost`** (`ModalChanged`, `PauseChanged`, `CursorContextChanged`): tự khóa `Movement`/`Look`, hiện Cursor; `Esc` đóng lớp trên cùng trước `Pause`; `SortingOrder` đề xuất (**PLANNED**): `HUD(0) < Modal(10) < Journal(20) < Pause(30) < Confirm(40)` |
| **7. Tooltip** | Max rộng `360 px`, Pad `10 px` dọc × `14 px` ngang, Offset `8 px` | `PanelFrame_9Slice.png` (`Border = 16`, viền `#C88D3E` `1px`) | Nền `#171B1F`, tiêu đề `Be Vietnam Pro SemiBold 16 px`, thân `15 px`, tắt `RaycastTarget` toàn bộ |
| **8. Prompt & Tab Bar** | **Prompt:** Cao `48–50 px`, Keycap `32x32`, `Y=+112 px`. **Tab:** Cao `48–50 px` | `ButtonFrame_9Slice.png` | **Prompt:** Chỉ hiện khi `WorldInputAvailable = true`, ẩn khi mở modal. **Tab (`PLANNED #19–#31`):** `Selected` nền `#2A3138` + gạch dưới `4px` + `Icon_Journal`/`Bold`; `Disabled`/`Locked` có `Icon_Locked` |

---

## 20. Ownership, Đường dẫn Asset & Unity Integration Readiness (`NOT RUN`)

### 20.1. Phân định đường dẫn & Quyền sở hữu (`#3` CLOSED + `GitWorkflow.md`)
- **Asset thiết kế nguồn hiện tại (`Docs/ArtDirection/UI/` — `PASS` static):** `14` cặp icon tại `Docs/ArtDirection/UI/Icons/Icon_*.{svg,png}`, `2` frame tại `Docs/ArtDirection/UI/Frames/{ButtonFrame,PanelFrame}_9Slice.png` và [UIComponentSheet.png](UIComponentSheet.png). Toàn bộ là **tài sản tự thiết kế cho dự án (`Project-authored`, `$0`)**.
- **Thư mục Prefab UI thật đã chốt (`#3` / `PR #120` merged `ecaa8cd`):** **`Assets/_Game/UI/Prefabs`** (`README.md`, `CODEOWNERS: /Assets/_Game/UI/ @MeDoon33`). Hiện có `0` prefab production mới trong thư mục này.
- **Lộ trình nhập Unity ở `#19`–`#31`:** Kéo `.png` vào `Assets/_Game/UI/Sprites/` và static `.ttf` (`#5`) + `OFL.txt` vào `Assets/_Game/UI/Fonts/` trực tiếp trong Unity Editor, khóa lock từng file + `.meta`, không tạo `.meta` bằng script và tuyệt đối **không** lưu scene reference tới `GameplaySystems` hay world evidence bên trong prefab asset.
- **Quyền Review & Merge (`GitWorkflow.md`):** **`MeDoon33`** sản xuất & bàn giao; **`@anvodangiu`** có thể review phối hợp phần `/Docs/ArtDirection/`; chỉ **`@Trug-Kin`** giữ quyền **Merge Gatekeeper** quyết định merge vào `main`. Không tự merge `main` hoặc tự đóng Issue `#6`.

### 20.2. Bảng thông số Unity Integration Readiness (Đề xuất vs Đã xác minh Editor)

| Hạng mục cấu hình | Thông số thiết kế / Đề xuất cho `#19`–`#31` | Trạng thái trong Unity Editor `6000.6.2f1` |
|---|---|---|
| **Texture Type & Sprite Mode** | `Sprite (2D and UI)`, `Sprite Mode = Single`, `Pixels Per Unit = 100` | **NOT RUN** (asset đang ở `Docs/ArtDirection/UI/`, chưa import vào `Assets/`) |
| **Alpha, Filter & Compression** | `Alpha Is Transparency = On`, `Filter Mode = Bilinear`, `Generate Mip Maps = Off`, `Compression = None` (hoặc `High Quality`) | **NOT RUN** (chờ Sprite Import trong Editor) |
| **Sprite Border & 9-Slice** | `ButtonFrame_9Slice.png` & `PanelFrame_9Slice.png`: Sprite Editor `Border L=16, R=16, T=16, B=16`, `Image.type = Sliced`, `Fill Center = On` | **NOT RUN** (`Sprite Editor` & `9-slice validation`: `NOT RUN`) |
| **Canvas Scaling** | `CanvasScaler`: `Scale With Screen Size`, `1920 x 1080`, `Screen Match Mode = Match Width Or Height`, `Match = 0.5` | **NOT RUN** (`720p`/`1080p`/`1440p` layout chưa kiểm Play Mode) |
| **Font & `TMP_Text`** | `Be Vietnam Pro` + `Lora` (`Fallback: Noto Sans`) từ `#5`, `Extra Padding = On` (lưu ý `6` script hiện khai báo `UnityEngine.UI.Text`) | **NOT RUN** (`TMP_FontAsset` chưa tạo, `TMP rendering`: `NOT RUN`) |
| **Selectable Transition & Nav** | `Button`: `Color Tint` / `Sprite Swap` (dùng viền `Focus` + `Icon_FocusChevron`), `Navigation = Explicit` / `Automatic` tránh kẹt focus; không dùng `R`/`Enter` cứng cho `T4` | **NOT RUN** (`Production prefab` & `Unity Play Mode`: `NOT RUN`) |

---

## 21. Review Finding Resolution Matrix, QA Report & Handoff `#6`

### 21.1. Ma trận xử lý toàn bộ Review Findings (`PR #122`)

| Finding ID | Yêu cầu sửa của `@Trug-Kin` | Vị trí liên quan | Cách xử lý & Bằng chứng | Trạng thái |
|---|---|---|---|---|
| **PR122-F1** | Stack chứa `#4`/`#7`/`#5` chưa nghiệm thu (`#119`/`#121`); không merge cả stack trước dependency | Git ancestry `docs/6-ui-component-system` + PHẦN IV Preflight | Merge `origin/main` (`294f59d`, đã gồm `#4` PR `#119`), cập nhật Preflight; giữ cổng tuần tự `#7 (#141) → #5 (#121) → #6 (#122)` | **FIXED (Waiting `#7` & `#5`)** |
| **PR122-F2** | `UIComponentSheet.png` còn ghi chưa vào `Assets/` vì chưa chốt thư mục `#3`, dù `#3` đã CLOSED (`Assets/_Game/UI/Prefabs`) | [UIComponentSheet.png](UIComponentSheet.png) footer & banner + Mục 20.1 | Sửa caption ghi rõ folder `#3` đã chốt `Assets/_Game/UI/Prefabs` (lock từng file), asset-prep ở `Docs/ArtDirection/UI/`, Unity import/Play = `NOT RUN` | **FIXED** |
| **PR122-F3** | Kế thừa `Quay lại (R)`, T4 `R`/`Enter`, text mẫu cũ (`lộ 3 sợi chỉ`, `Phòng Khải`) và đánh chưa rõ `IMPLEMENTED`/`PLANNED` | [UIComponentSheet.png](UIComponentSheet.png) + Mục 18.2, 19.1 (`Modal`, `Tab`) | Bỏ `(R)` trên nút & `Icon_Back`; chuẩn hóa canon `T5.fabric`/`T5.shoe`; bỏ `OwnInput()` private thay bằng `ModalChanged`/`CursorContextChanged`; đánh rõ `IMPLEMENTED` vs `PLANNED` | **FIXED** |
| **PR122-F4** | PR body ghi `@Trug-Kin` và `@anvodangiu` cùng làm Reviewer/Merge gatekeeper | PR `#122` body & Mục 20.1 | Sửa vai trò: `@Trug-Kin` là **Merge Gatekeeper** duy nhất quyết định merge `main`; `@anvodangiu` review phối hợp `/Docs/ArtDirection/` | **FIXED** |

### 21.2. Báo cáo QA tổng hợp (`#6`)

| Hạng mục QA | Trạng thái | Kết quả kiểm tra thực tế |
|---|---|---|
| Kiểm định tĩnh 14 cặp SVG/PNG & 2 Frame 9-slice (`verify_icons_frames.py`) | **PASS** | `14/14` SVG `viewBox="0 0 24 24"`, `stroke-width="2"`; `14/14` PNG `64x64 RGBA`, `non_white = 0` (`#FFFFFF`), viền alpha trong suốt (`min_pad >= 2px`); `2/2` Frame `64x64 RGBA` góc trong suốt, ruột trắng đặc |
| Kiểm tra thị giác `UIComponentSheet.png` & đồng bộ `#4`/`#5`/`#7`/Canon | **PASS** | Đã kiểm trực quan toàn ảnh sau render (`1680x1340`): sửa xong `(R)`, canon `T5.fabric`/`T5.shoe`, folder `#3`, tab `PLANNED` và tách bạch `NOT RUN` |
| Phân biệt 7 trạng thái phi màu & tỷ lệ chữ/tương phản thiết kế | **PASS** (static design) | Đủ `Normal/Hover/Focus/Pressed/Selected/Disabled/Locked` bằng hình + viền + thanh; dùng màu `#4` & font `#5` *(lưu ý: đo contrast khung hình Unity Play Mode vẫn `NOT RUN`)* |
| Quy chuẩn đường dẫn, License (`$0`), Markdown & `git diff --check` | **PASS** | 100% project-authored (`$0`), không `.meta` tự sinh trong `Assets/`, không sửa file ngoài scope `#6` |
| **Unity Import, Sprite Editor, 9-slice, TMP, Prefab & Play Mode** | **NOT RUN** | **`NOT RUN`** — giữ phạm vi asset-prep tại `Docs/ArtDirection/UI/`; triển khai Unity thực tế thuộc `#19`–`#31`. Giữ Issue `#6` **OPEN (`Related to #6`)** |
