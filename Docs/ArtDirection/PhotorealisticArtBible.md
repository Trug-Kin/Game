# Art Bible — Photorealistic Cinematic Realism

Cập nhật `03/12/2026` theo `#17` (`P3-005`). Canon hiện hành: **GDD v3.7**; các nội dung mở rộng ngoài canon giữ trạng thái `PROPOSED` tới khi được duyệt.  
Owner: **anvodangiu** (Environment / 3D Artist). Phối hợp: **Trug-Kin** (tích hợp `Investigation.unity`, benchmark `#95`), **MeDoon33** (độ đọc UI/text/audio).  

**Tài liệu đầu vào đã hợp nhất:**
- [VisualDirection.md](VisualDirection.md) (`#10` / `P3-002`, commit `d88ca00`)
- [EnvironmentGuide.md](EnvironmentGuide.md) (`#11` / `P3-003`, commit `6145613`)
- [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md) (`#12` / `P3-001`, commit `f22fc07`)
- Các guide chuyên môn: [LightingAndMaterials.md](LightingAndMaterials.md), [EvidenceArtGuide.md](EvidenceArtGuide.md), [CharacterAndPropGuide.md](CharacterAndPropGuide.md), [PerformanceBudget.md](PerformanceBudget.md), [AssetRequirements.md](AssetRequirements.md).

---

## 1. Tầm nhìn thẩm mỹ & Trụ cột hình ảnh

Phong cách thống nhất toàn dự án là **Photorealistic Cinematic Realism / Atmospheric Investigation** lấy bối cảnh Đà Lạt:
- **Không gian thực tế, có chiều sâu đời sống:** Công trình, vật liệu, tỷ lệ (`1u = 1m`) và dấu vết mòn phản ánh đúng khí hậu lạnh–ẩm cao nguyên và nghề làm rối thủ công; không siêu nhiên, không jump scare, không hiệu ứng làm rối mắt có ý thức.
- **Bảng màu & Ánh sáng có động cơ:** Nền xanh–xám lạnh ẩm và gỗ/đất trầm; ánh sáng ấm (`~3000K–3500K`) chỉ xuất phát từ nguồn thực dụng (đèn bàn xưởng, đèn sạp chợ đêm, đèn hành lang/tiếp tân). Sương không gian chạy qua URP RendererFeature `Regional atmosphere` (`WorldMist.shader`) để tách lớp chiều sâu, không tăng độ tối hay phủ sương đặc để che khuyết điểm greybox.
- **Kỷ luật điều tra (Investigation Integrity):**
  - Tuyệt đối **không dùng màu sắc hoặc nhãn chữ chèn vào texture để tiết lộ đáp án**.
  - Mọi dấu vết quan trọng phải đọc được bằng cấu trúc hình học, roughness, normal, độ mòn hoặc hướng dệt dưới cấu hình sáng mặc định.
  - Chế độ xem cận (`inspection`) dùng nền trung tính và ánh sáng đều, **tắt DOF và motion blur** để giữ nguyên độ nét của chữ, đường chỉ, vết xước và dấu mòn.
- **Ranh giới kỹ thuật:** Giữ nguyên **Unity `6000.6.2f1` + URP `17.6.0`** (`SceneryR22/Pipeline.asset` & `Renderer.asset`); không chuyển HDRP, không cài thêm package, không dùng script tự dựng scene/component/light/material.

---

## 2. Hợp nhất chuẩn chuyên môn theo từng mảng sản xuất

### 2.1. Môi trường & Địa điểm (`EnvironmentGuide.md`)
- Tách bạch **Nội thất điều tra** (`office`, `workshop`, `school`, `theatre`, `homestay` — gọn 1–2 phòng/hành lang, dẫn mắt trực tiếp vào cụm bàn/vật chứng) với **Tuyến kết nối / Ngoại thất giới hạn** (`lake`, `market`, `slope`, `garden`, `station` — 1 đoạn tuyến ngắn, chặn biên tự nhiên bằng lan can, taluy, sạp hàng, hàng rào, tuyệt đối không dựng cả thành phố).
- Không dùng một bộ modular giống hệt cho mọi khu; mỗi khu giữ silhouette, bảng vật liệu và dấu ấn Đà Lạt riêng dựa trên bộ `15` ảnh reference hợp pháp tại [VisualDirection.md](VisualDirection.md).

### 2.2. Ánh sáng & Vật liệu PBR (`LightingAndMaterials.md`)
- Dùng PBR chuẩn URP (`BaseColor`, `Normal`, `Metallic/Smoothness`, `AO`), kiểm đúng `sRGB` / `Linear`; không bake ánh sáng giả vào `BaseColor`.
- Phân tách vật liệu bằng phản xạ và bề mặt thay vì chỉ đổi màu: gỗ (thớ đúng hướng, endgrain, mòn ở tay cầm), kim loại (sắt xỉn giữ rõ cạnh chốt/rãnh), vải/giấy (roughness cao, thấy sợi dệt/nếp gấp, chữ không bị specular che), vữa/bê tông/đá (ẩm/rêu ở chân tường và mép cầu/dốc, không lặp tile).
- Khắc phục nhược điểm baseline (`97` đèn trong `Investigation.unity` nhưng chỉ `2` đèn có bóng đổ): chọn lọc đèn chính/đèn làm việc có shadow hợp lý sau khi có số đo `#95`, giữ tổng chi phí shadow trong budget.

### 2.3. Vật chứng xem cận (`EvidenceArtGuide.md`)
- Ưu tiên chất lượng cao hơn prop trang trí thông thường. Cặp mẫu so sánh (T5 vải/cổ tay áo, T5 giày/dấu giày, hộp đinh/vòng bụi, R-03/R-12) phải nhìn rõ **ít nhất 2 khác biệt** khi đặt cạnh nhau ở cùng scale, hướng và ánh sáng.
- Không dịch chuyển vị trí dấu vết mang ý nghĩa gameplay (`T5.fabric`, `T5.shoe`, `T9.return`, `R03R12`, `R-03/R-12`, vệt trượt, vòng bụi) khi polish hình ảnh; mọi thay đổi tọa độ/pivot phải khớp contract `#33` & `#13`.

### 2.4. Nhân vật, Props & Animation (`CharacterAndPropGuide.md`)
- Tỷ lệ thực tế theo tuổi/nghề/hồ sơ nhân vật GDD v3.7; trang phục nhất quán với vật chứng liên quan (ví dụ: tay áo/giày).
- Nhân vật đối thoại gần ưu tiên khuôn mặt, tóc, vải, bàn tay và animation tự nhiên (`Idle/Walk/Turn/Talk/LookAt/Sit/Stand/Interact/Hold/Inspect` theo nhu cầu thật); kiểm không trượt chân, không clipping áo/tóc, không teleport chuyển trạng thái.

---

## 3. Quy định phân tầng Asset: Hero / Secondary / Background

| Tiêu chí | Tier 1 — Hero Asset | Tier 2 — Secondary Asset | Tier 3 — Background Asset |
|---|---|---|---|
| **Đối tượng áp dụng** | Vật chứng điều tra T4–T10 (`R-03/R-12`, vải/cổ tay áo, giày/dấu giày, hộp đinh, dụng cụ, cơ cấu, tài liệu/mật thư), bàn thao tác chính, NPC đối thoại gần | Kiến trúc cận cảnh (cửa, khung cửa sổ, lan can cầu, sạp chợ, bậc thềm, bàn ghế, tường chắn dốc), props đời sống quanh tuyến đi | Khung nhà nền xa, cụm đồi thông, địa hình ngoại vi, mái nhà và vật cản biên xa |
| **Khoảng nhìn ưu tiên** | `0.2m – 2.0m` (xem cận / inspect / đối thoại) | `2.0m – 15.0m` (tầm đi bộ FP trong khu vực) | `> 15.0m – 50.0m+` (nền chiều sâu & `WorldMist`) |
| **Silhouette & Geometry** | Chi tiết hình học rõ (mép rách, chốt cơ cấu, độ mòn gót giày, nếp gấp); silhouette phân biệt rõ ở cỡ nhỏ (`~128px`) | Độ dày hình học thật (tránh plane 1 mặt nhìn xuyên); bevel nhẹ các cạnh đón sáng | Khối tối giản giữ đúng dáng tổng thể (mái dốc, tán thông, dãy phố) |
| **Texel Density & PBR** | Cao nhất trong scene; đủ `BaseColor + Normal + Smoothness/Metallic + AO`; chữ/đường chỉ sắc nét không nén nhòe | Vừa phải, ưu tiên tái sử dụng material/trim/atlas hợp lý giữa các mảng tường, gỗ, bê tông mà không lộ lặp tile | Thấp; vật liệu đơn giản, độ tương phản dịu để hòa vào sương `WorldMist` |
| **Chính sách LOD** | **Cấm LOD drop làm mất hoặc biến dạng dấu hiệu vật chứng** ở khoảng cách quan sát; chỉ dùng LOD0/LOD1 an toàn khi ở xa hẳn | Bắt buộc có LOD hợp lý khi mesh trung bình/nặng để giảm vertex & draw call (`#101`) | Proxy / billboard / LOD thấp nhất; phối hợp culling |
| **Collider & Physics** | Box/Capsule/Mesh đơn giản đúng bounds tương tác (theo contract `#33`/`#13`); không tự bật rigidbody ngoài GDD | Tách mesh hiển thị khỏi collider đi bộ đơn giản (mặt dốc liên tục, tường phẳng, không kẹt capsule FP) | Không gắn collider chi tiết nếu người chơi không tới được; chỉ dùng collider chặn biên lớn |
| **Bàn giao & Quyền** | Đủ source editable, `.meta`/GUID giữ nguyên, phiếu vật chứng và ghi rõ license trong [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md) | Đủ prefab dựng tay trong Editor, manifest nguồn/license nếu dùng asset mới | Tuân thủ ODbL 1.0 + Copernicus GLO30-F nếu thuộc dữ liệu địa lý (`Source/Geography/`) |

---

## 4. Review Gate: Ảnh tham chiếu & Hiệu năng (Performance)

Mọi sản phẩm art/environment khi đi qua sản xuất (`#54`–`#69`, `#86`–`#93`, `#97`–`#103`) phải vượt qua đủ **3 Gate** sau (tách biệt với `Technical PASS` của code):

### Gate 1 — Reference & License Gate (Trước khi dựng asset)
1. **Nguồn hợp pháp:** Mọi ảnh tham khảo phải có trong bảng ledger tại [VisualDirection.md](VisualDirection.md) (hoặc bổ sung URL, tác giả, license, ngày tra cứu trước khi dùng). Ảnh tham khảo giữ ngoài `Assets/`.
2. **Quyền phân phối:** Mọi gói asset/texture/shader mới đưa vào repo phải ghi rõ quyền dùng nội bộ vs Public và attribution trong [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md); tuyệt đối không đưa tài nguyên `UNKNOWN` lên nhánh `main` hay xóa dependency đang có consumer.

### Gate 2 — Visual & Readability Gate (Trong lúc dựng mẫu & Vertical Slice)
1. **Quy trình 1 mẫu chuẩn trước khi nhân rộng:** `Greybox đúng mét → Material & Lighting mẫu → Kiểm cận trên camera thật → Polish vừa đủ`. Không nhân bản hàng loạt khi chưa qua bước review góc xưởng/vật chứng mẫu.
2. **Ảnh đối chiếu trước/sau bắt buộc:** Chụp **cùng góc camera, cùng exposure, cùng resolution và quality URP hiện hành** giữa bản baseline/greybox và bản nâng cấp.
3. **Kiểm tra mù (Blind Readability Check):** Người chưa biết đáp án (`MeDoon33` / tester) quan sát vật chứng trong ánh sáng mặc định (không chỉnh gamma) phải nêu được đúng đặc điểm phân biệt; chữ tiếng Việt trên giấy/nhãn không bị specular hay DOF che.
4. **Phân vai duyệt:** `anvodangiu` (N3) chịu trách nhiệm chất lượng hình ảnh/tỷ lệ/vật liệu; `MeDoon33` (N2) kiểm độ đọc UI/text/chỉ dẫn; `Trug-Kin` (N1) kiểm tính tương thích tích hợp và không lệch ID/rubric; Chủ dự án duyệt cuối về định hướng hình ảnh.

### Gate 3 — Performance & Technical Hygiene Gate (Trước khi chốt tích hợp)
1. **Neo vào baseline `#95`:** Mọi tối ưu (`#98`–`#103`) phải đo so sánh với số đo baseline `#95` theo đúng protocol tại [PerformanceBudget.md](PerformanceBudget.md) (mục tiêu tham chiếu: `1080p / 60FPS / <= 16.67ms` frame time; ghi rõ SHA, OS/CPU/GPU/RAM/VRAM, Profiler median & p95, scene/route đo).
2. **Không đánh đổi sự thật điều tra lấy FPS:** Không nén texture hay giảm LOD làm mờ chữ, đường chỉ, vết mòn giày hay dấu bụi trên cơ cấu.
3. **Sạch trong Unity Editor:** Prefab/scene bàn giao kiểm trong Edit Mode và Play Mode phải đạt `0` missing script, `0` broken reference, `0` missing material, `0` z-fighting / vật nổi lơ lửng; toàn bộ Hierarchy/Component/Collider/Light cấu hình thủ công bằng Editor.

---

## 5. Quy chuẩn đặt tên & Giới hạn kiểm thử (`#17` / `P3-005`)

- **Phạm vi file của `#17`:** Chỉ chỉnh sửa [PhotorealisticArtBible.md](PhotorealisticArtBible.md). Tiêu đề giữ chuẩn chức năng sản phẩm **`Art Bible — Photorealistic Cinematic Realism`** (không dùng mã `A05` làm tên production).
- **Mapping đổi tên trong phạm vi `#17`:** **Không phát hiện tên asset/code cần sửa** trong phạm vi tài liệu hợp nhất này; không sửa `Assets/`, `.meta`, `Investigation.unity`, `Packages/`, `ProjectSettings/` hay `URP`.
- **Giới hạn kiểm thử (`NOT RUN`):** Đây là tài liệu hợp nhất quy chuẩn (`Art Bible`); các bước chụp ảnh đối chiếu runtime, đo Profiler/FPS, kiểm LOD/collision/PBR thực tế trong Editor & Play Mode được ghi nhận **`NOT RUN`** tại `#17` và sẽ được mở khóa thực hiện trực tiếp ở **`#98`–`#103`** (`V01`–`V06`) sau khi có baseline `#95`.
