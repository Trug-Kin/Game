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
