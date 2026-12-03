# Environment Guide — CON RỐI

Căn cứ: GDD v3.7, [Locations.md](../GameDesign/Locations.md) và [LevelDesignGuide.md](../GameDesign/LevelDesignGuide.md). Cập nhật `03/12/2026` theo `#11` (`P3-003`).  
Owner: **anvodangiu** (Environment / 3D Artist). Phối hợp: **Trug-Kin** (tích hợp `Investigation.unity`, contract `#13`, benchmark `#95`), **MeDoon33** (nội dung, độ đọc UI/audio).  
Đầu vào liên quan: [VisualDirection.md](VisualDirection.md) (`#10`, commit `d88ca00`), [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md) (`#12`, commit `f22fc07`), [PerformanceBudget.md](PerformanceBudget.md), [LightingAndMaterials.md](LightingAndMaterials.md).

---

## 1. Quy tắc chung về Tỷ lệ, Kỹ thuật URP & Chống trùng lặp Map

- **Đơn vị & Tỷ lệ First-Person (`1 Unity unit = 1 mét`):**
  - Chiều cao thông thủy cửa đi: `2.1–2.4m`; chiều rộng cửa đơn: `0.85–1.0m` (cửa đôi `1.4–1.8m`).
  - Hành lang nội thất tối thiểu: `1.4–2.0m`; tuyến đi ngoài trời / chợ đêm / cầu: `2.5–4.0m` để tránh kẹt camera/controller.
  - Bàn thao tác & bàn đọc chứng cứ: cao `0.75–0.85m`; lan can cầu/ban công/gác: cao `1.0–1.1m`; bậc thang/bậc dốc: cao `0.15–0.18m`, mặt bậc sâu `0.28–0.32m`.
- **Giới hạn kỹ thuật URP hiện hành (Unity `6000.6.2f1`):**
  - Chỉ sử dụng tính năng có sẵn trong URP `17.6.0` (`SceneryR22/Pipeline.asset` & `Renderer.asset`): PBR material, terrain/mesh hợp lý, decal có độ dày/chống z-fighting, LOD, light probe / reflection probe và occlusion culling khi đo thấy hiệu quả.
  - Không cài package mới, không chuyển HDRP, không tự tạo script dựng world/collider/light/material/camera/reference.
  - Photogrammetry chỉ dùng khi có bằng chứng quyền chụp/tái phân phối; mọi ảnh tham khảo Đà Lạt tại [VisualDirection.md](VisualDirection.md) giữ ở ngoài `Assets/`.
- **Chống lặp bộ kit (Kit-fatigue prevention):**
  - Không dùng một bộ modular giống hệt cho mọi map; mỗi địa điểm phải có silhouette kiến trúc, vật liệu chủ đạo, mảng màu và dấu vết đời sống riêng đúng theo Đà Lạt thực tế.
  - Không tạo bản map trùng chức năng; không xây thành phố rộng trống — mọi khoảng không gian phải phục vụ trực tiếp tuyến điều tra hoặc mốc định hướng.

---

## 2. Phân biệt Nội thất (Interior) vs Tuyến kết nối nhỏ (Exterior / Connector)

| Tiêu chí | Nội thất điều tra (Interior) | Tuyến kết nối & Ngoại thất giới hạn (Connector / Exterior) |
|---|---|---|
| **Địa điểm áp dụng** | `office`, `workshop`, `school` (lớp 203 & hành lang), `theatre` (phòng hậu đài), `homestay` (tiếp tân & 1 phòng) | `lake` (bờ hồ & cầu Ông Đạo), `market` (lối vào & cụm sạp), `slope` (dốc ngắn & sân trước nhà Tùng), `garden` (sân/lối vào nhà Lan), `station` (khu hẹn tại ga) |
| **Phạm vi dựng & biên** | Giới hạn trong **1–2 phòng/tầng chức năng**; khóa bằng cửa đóng, vách tường, rèm/kệ, không dựng các phòng trống không có vai trò GDD | Chỉ dựng **1 đoạn tuyến ngắn có điểm bắt đầu/kết thúc rõ**; chặn biên tự nhiên bằng lan can, tường rào, taluy, tán cây, sạp hàng hoặc cổng khóa — tuyệt đối không mở rộng ra cả thành phố |
| **Cao độ & địa hình** | Sàn phẳng hoặc giật cấp rõ (bục sân khấu, gác nhỏ, bậc thềm), sai số độ phẳng ở chỗ đặt bàn/vật chứng = `0` để không lơ lửng | Địa hình bám độ dốc thực tế Đà Lạt (độ nghiêng dốc, taluy đá, mặt cầu, mép nước); bước chuyển giữa đường nhựa, vỉa hè và bậc thềm phải có gờ/collider mượt |
| **Đường đi & khoảng dừng** | Lối đi vòng quanh bàn thao tác/tủ đủ `>= 1.2m`; tách rõ vùng đi bộ với vùng dừng quan sát cận (`inspect`) | Tuyến chính rõ hướng dẫn mắt (leading lines từ lan can, dãy sạp, vỉa hè, hàng rào); không đặt vật cản nhỏ gây vướng bước ở lối hẹp |
| **Tầm nhìn (Sightline) & Landmark** | Tầm nhìn dẫn thẳng từ cửa vào tới **cụm trung tâm** (bàn cơ cấu, bàn hồ sơ, giá rối, bàn học) nhờ đèn chiếu điểm thực dụng | Tầm nhìn `15–50m` khóa vào **mốc nhận diện địa phương** (mái cầu/mặt nước, cổng/biển chợ, mái dốc ga, tường chắn đá dốc) và dùng `WorldMist` tách lớp nền xa |
| **Mức chi tiết & Texel Density** | Ưu tiên cao nhất ở vật chứng cận (`0.2–2.0m`) và bề mặt tiếp xúc tay (mặt bàn gỗ, chốt sắt, giấy, vải); tường trần giữ sạch, không noise thừa | Phân tầng rõ giữa tiền cảnh tuyến đi (`2–10m`: vỉa hè, lan can, biển hiệu, bạt sạp) và nền cảnh xa (`>15m`: dãy nhà, đồi thông dùng LOD thấp/proxy) |
| **Collider & Ánh sáng** | Collider box/capsule đơn giản bám sát cạnh bàn/tường để không chặn raycast tương tác; ánh sáng có nguồn trong phòng (đèn bàn, cửa sổ) + contact shadow hợp lý | Mesh nhìn tách khỏi collider đi bộ đơn giản (độ dốc liên tục không vấp cạnh triangle); ánh sáng khuếch tán lạnh ngoài trời phối hợp đèn đường/đèn sạp ấm thực dụng |

---

## 3. Quy tắc Kiến trúc, Địa hình, Bề mặt & Tầm nhìn theo 10 Địa điểm GDD v3.7

> Tên scene tiếng Anh kèm bên dưới vẫn giữ trạng thái **đề xuất** theo [Locations.md](../GameDesign/Locations.md); không tạo file scene rỗng mới hoặc tự sửa `Investigation.unity`.

| ID & Địa điểm (Issue) | Loại & Phạm vi dựng | Kiến trúc & Địa hình | Bề mặt & Vật liệu đặc trưng | Đường đi, Biên & Tầm nhìn |
|---|---|---|---|---|
| **1. `office`** — Văn phòng điều tra (`#82`) | **Nội thất** (1 phòng hub) | Phòng làm việc gọn kiểu Đà Lạt cũ: trần gỗ/vữa cao `2.8–3.2m`, 1 cửa sổ đón sáng khuếch tán lạnh, bàn hồ sơ trung tâm | Gỗ sẫm có vết xước nhẹ tại mặt bàn, vữa tường xám-ngà trầm, giấy hồ sơ và điện thoại bàn đặt chắc trên mặt phẳng | Tầm nhìn ngay khi vào hướng thẳng bàn hồ sơ và bảng ghi mục tiêu; biên là tường phòng và cửa ra/vào có trigger chuyển khu theo N1 |
| **2. `workshop`** — Xưởng rối (`#54`–`#64`) | **Nội thất** (ưu tiên 1 — vertical slice) | Không gian nghề nhỏ có bàn thao tác chính, kệ dụng cụ, khung/lan can và phần gác/khung treo phục vụ cơ cấu R-03/R-12 & T4–T10 | Sàn gỗ/bê tông có lớp dấu vết tách biệt (bụi M, vệt trượt, đinh vãi — không vẽ ngẫu nhiên), sắt xỉn ở cơ cấu, gỗ thô ở rối và hộp đinh | Tuyến vào dẫn từ cửa tới bàn cơ cấu → khu thử lan can → khu kiểm cận vật chứng; mọi điểm tương tác có tầm với và collider kiểm bằng controller FP |
| **3. `lake`** — Hồ Xuân Hương & Cầu Ông Đạo (`#86`) | **Tuyến kết nối ngoài trời** (1 đoạn bờ & cầu) | Đoạn đường ven hồ nối lên mặt cầu/đập với lan can bê tông/kim loại cao `~1.05m`, mép bờ kè sát mặt nước; không dựng cả chu vi hồ | Mặt nhựa đường ẩm sẫm, bê tông lan can có vết rêu/ẩm sát chân, thảm cỏ bờ hồ và mặt nước phản xạ trầm (`LakeReflection`) | Tuyến đi dọc vỉa hè/cầu dẫn mắt tới vị trí NPC Bảo (giữ nguyên pose tựa lan can theo GDD) và bệ xem vật; nền xa là đồi thông mờ trong `WorldMist` |
| **4. `market`** — Chợ đêm Đà Lạt (`#87`) | **Tuyến kết nối ngoài trời** (lối vào + cụm sạp) | Dốc bậc/lối vào khu chợ ngoài trời với mái che bạt/tôn nhẹ, khung sắt mảnh, vài sạp hàng đặc trưng; không dựng cả tòa nhà chợ nhiều tầng | Bê tông bậc thang/nền ướt, bạt sạp vải dệt sẫm/ấm, gỗ pallet, tôn kẽm xỉn; đèn vàng ấm treo sạp đối lập nền đêm xanh-xám | Lối đi rộng `>= 2.5m` xuyên qua cụm sạp tới quầy NPC Hà và điểm nhận/trả phiếu hàng; hai bên chặn biên tự nhiên bằng sạp, thùng hàng và hàng rào |
| **5. `school`** — Trường Đà Lạt / Lớp 203 (`#88`) | **Nội thất + Hành lang** (1 đoạn hành lang & lớp 203) | Hành lang vòm/nhịp cột kiểu trường Pháp cũ dẫn vào phòng lớp 203; cửa sổ cao lấy sáng một bên, trần cao `3.2–3.6m` | Tường vữa vôi cũ/gạch trần, khung cửa gỗ sơn tróc nhẹ, sàn gạch bông/gỗ cũ, bàn ghế học sinh và bảng/tủ lưu hộp đạo cụ | Tuyến tuyến tính ngắn: đầu hành lang (biển lớp 203) → cửa lớp → bàn tài liệu/hộp đạo cụ/NPC Mai; chữ trên biên bản & sổ nhận hộp đọc rõ không lóa specular |
| **6. `slope`** — Dốc & Nhà Tùng (`#89`) | **Kết hợp** (tuyến dốc ngắn + không gian trước/trong nhà Tùng) | Đường dốc lấy cảm hứng Dốc Nhà Bò (nhưng không đo đạc tái dựng 1:1), nhà cấp 4/nhà gỗ áp taluy có hiên hẹp và bậc thềm vào nhà | Nhựa/bê tông dốc thô có rãnh thoát nước, tường chắn đá chẻ bám rêu ẩm, tôn mái cũ, tường vữa và cửa gỗ | Tầm nhìn từ chân/đỉnh dốc hướng rõ vào cổng/hiên nhà Tùng; collider dốc dùng mặt phẳng nghiêng trơn thay vì mesh lồi lõm để FP bước đều không rung camera |
| **7. `garden`** — Vườn nhà Lan (`#90`) | **Ngoại thất giới hạn** (sân & lối vào nhỏ) | Một khoảng sân/hiên nhỏ có cổng rào gỗ/sắt, bồn cây/chậu cảnh và lối lát đá vào hiên nhà; không mở cả khu vườn rộng | Đất ẩm, đá lát sân có rêu khe, hàng rào gỗ mục/sơn cũ, tán thông/cây bụi có silhouette rõ | Lối lát dẫn trực tiếp từ cổng vào hiên nơi gặp bà Lan; rào và bụi cây dày đóng vai trò tường chặn biên tự nhiên |
| **8. `theatre`** — Nhà hát hậu đài (`#91`) | **Nội thất** (1 phòng hậu đài) | Phòng hậu đài nhỏ gọn: bàn trang điểm/sổ nghề Henri, giá treo/kệ đạo cụ rối và phông rèm ngăn khu sân khấu chính; không dựng cả khán phòng | Gỗ tối, vải rèm dày (roughness cao), kim loại xỉn ở móc/khung treo, giấy sổ nghề và bảng tư thế | Đường đi vòng từ cửa hậu đài tới bàn sổ Henri và bảng tư thế; rèm nặng và cửa khóa đóng kín biên sang sân khấu |
| **9. `homestay`** — Homestay (`#92`) | **Nội thất** (quầy tiếp tân + 1 phòng) | Quầy tiếp tân nhỏ nối hành lang ngắn vào 1 phòng nghỉ có giường, tủ, bàn nhỏ (giữ áo/giày/nháp thư đúng vị trí GDD, không dời sang xưởng) | Gỗ thông ấm cũ, tường sơn ngà/xám ẩm, vải ga/rèm, sàn gỗ/gạch sạch dễ đọc dấu giày | Tầm nhìn rõ từ cửa vào → quầy tiếp tân (sổ ra vào) → cửa phòng cần kiểm tra; hành lang rộng tối thiểu `1.4m` |
| **10. `station`** — Ga Đà Lạt (`#93`) | **Ngoại thất bán lộ thiên** (1 khu hẹn) | Gợi dấu ấn mái tam giác/khung kính Art Deco và một đoạn sân ga có mái hiên, ghế chờ, biển báo; không dựng toàn bộ nhà ga hay đường ray dài | Gạch lát sân ga, tường vữa vàng/xám, khung thép sơn sẫm, cửa kính lấy sáng có phản xạ vừa phải | Luồng vào từ sảnh/cổng ga → khu hẹn có ánh đèn ấm nổi bật trên nền sương lạnh; rào chắn sân ga giới hạn biên an toàn |

---

## 4. Phân tầng Mức chi tiết (LOD / Detail Tiers) & Điều kiện Tích hợp

### Mức chi tiết theo khoảng nhìn
1. **Tier 1 — Hero & Vật chứng (`0.2–2.0m`):** Rối R-03/R-12, mảnh vải, giày, cơ cấu, dụng cụ, tài liệu/nhãn. Giữ nguyên silhouette và normal/roughness cận cảnh; **không bật LOD drop làm biến dạng dấu vết điều tra**.
2. **Tier 2 — Kiến trúc cận & Props tuyến đi (`2–15m`):** Cửa, bàn ghế, sạp chợ, lan can cầu, bậc thềm, tường chắn dốc. Có độ dày hình học thật (không dùng plane 1 mặt nhìn xuyên từ góc khác), mép bevel nhẹ hoặc normal hợp lý.
3. **Tier 3 — Nền cảnh & Địa hình ngoại vi (`>15–50m`):** Nhà nền xa, cụm thông xa, mái tôn phụ. Bắt buộc dùng mesh tối giản / LOD và phối hợp `WorldMist` để giữ frame budget theo [PerformanceBudget.md](PerformanceBudget.md).

### Quy trình dựng & Điều kiện tích hợp bàn giao
1. **Thứ tự thực hiện:** Reference & license (`#10`, `#12`) → Brief 20 mục (`Docs/GameDesign/Maps/`) → Greybox đúng mét bằng tay → Kiểm tuyến đi/collider bằng controller FP → Gắn hero evidence theo `#33` & `#13` → Material/lighting mẫu → Review N1/N2/N3 → Đo benchmark (`#95`).
2. **Quy tắc Unity Editor vs Blender:**
   - Có thể dựng/tách mesh và export FBX từ Blender (thủ công, Blender Python, Geometry Nodes, AI hỗ trợ).
   - Khi đưa vào Unity: toàn bộ Hierarchy, Prefab, Transform, Collider, Material, Light, Probe và reference **phải cấu hình trực tiếp trong Unity Editor**. Tuyệt đối không dùng Editor script / runtime bootstrap để tự ráp cả map.
3. **Điều kiện bàn giao & Ownership tích hợp:**
   - File editable (`.blend` lưu local/theo quy định manifest, `.fbx` sạch), `.meta` nguyên vẹn, prefab dựng tay đã kiểm trong Edit Mode (`0` missing script, `0` broken reference, `0` z-fighting / floating).
   - Khi đổi tên hoặc di chuyển file phải thực hiện qua **Unity Project Window** để giữ nguyên GUID, và cập nhật vào [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md) nếu có gói asset mới.
   - `anvodangiu` bàn giao prefab hoặc scene môi trường riêng; **chỉ `Trug-Kin` (N1) được quyền tích hợp vào `Assets/_Game/Scenes/Investigation.unity`**.

---

## 5. Quy chuẩn đặt tên & Giới hạn kiểm thử (`#11` / `P3-003`)

- **Phạm vi file của `#11`:** Chỉ chỉnh sửa [EnvironmentGuide.md](EnvironmentGuide.md). Tiêu đề tài liệu được chuẩn hóa thành **`Environment Guide — CON RỐI`** (khớp tên chức năng sản phẩm trong `#11`, không dùng mã `A02` làm tên production).
- **Mapping đổi tên trong phạm vi `#11`:** **Không phát hiện tên asset/code cần sửa** trong phạm vi tài liệu quy chuẩn này (`Docs/ArtDirection/EnvironmentGuide.md`); không chạm `Assets/`, `.meta`, `Investigation.unity`, `Packages/`, `ProjectSettings/` hay `URP`.
- **Giới hạn kiểm thử (`NOT RUN`):** Đây là tài liệu hướng dẫn sản xuất (`Environment Guide`); phần chạy thử controller FP trên greybox, kiểm collider, Edit/Play Mode và đo hiệu năng trên từng địa điểm được ghi nhận là **`NOT RUN`** tại `#11` và sẽ nghiệm thu trực tiếp ở `#54`–`#64` (Xưởng) và `#86`–`#93` (8 địa điểm `L01`–`L08`).
