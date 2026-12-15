# Asset Contract — CON RỐI

Cập nhật `07/12/2026` theo `#33` (`P3-004`, đồng bộ hợp đồng `#13` `5addd57`, `#18` `18e8068` và nghiệm thu asset-prep `PR #143` `0ec6a4b` trên `main` `a1f7e3f`). Canon hiện hành: **GDD v3.7**.

Owner: **anvodangiu** (Environment / 3D Artist). Phối hợp: **Trug-Kin** (N1 — chốt component/Inspector contract `#13` và tích hợp `Investigation.unity`), **MeDoon33** (N2 — nhu cầu trình bày/mô tả vật chứng).  
Đầu vào liên quan: [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md) (`#12`, commit `f22fc07`), [VisualDirection.md](VisualDirection.md) (`#10`, commit `1faf686`), [EnvironmentGuide.md](EnvironmentGuide.md) (`#11`, commit `6145613`), [PhotorealisticArtBible.md](PhotorealisticArtBible.md) (`#17`, commit `5275595`), [NamingConvention.md](../Technical/NamingConvention.md), [EvidenceArtGuide.md](EvidenceArtGuide.md).

> **Trạng thái cổng phụ thuộc (`Artifact Gate` sau khi `#13` & `#18` `COMPLETED`):**
> - **Đã hoàn thiện quy chuẩn art/export (`ca31f58`) & phiếu kiểm tĩnh 9 prefab (`e119dbc`):** Đầy đủ quy chuẩn 3D (`scale`, `pivot`, `axes`, `UV`, `material`, `collision`, `LOD`), naming, đặc điểm vật chứng được phép thể hiện và kiểm kê tĩnh `9` prefab + `185` dòng ledger.
> - **Đã nhận đủ hợp đồng `#13` (`5addd57` / PR #131) & `#18` (`18e8068` / PR #132):** `InteractionTarget` đã `IMPLEMENTED` thêm hai field tùy chọn `InspectionAnchor` và `InteractionPoint` (`Transform`), `TryGetInspectionPose(out Pose)` và `InteractionPosition` (không có class `InspectionAnchor` riêng). Ranh giới canonical producer chưa triển khai (`P1/P2/T7/T8/T9`) đã chốt là `PLANNED` theo `#76`–`#79` / `#84`.
> - **Đã hoàn tất asset-prep 4 prefab T5 (`PR #143` / `0ec6a4b`, `07/12/2026`):** Bốn prefab `Mau_fabric_TEST_ONLY`, `Mau_coat_TEST_ONLY`, `Mau_shoe_TEST_ONLY`, `Mau_shoecontrol_TEST_ONLY` đã được author thủ công trong Unity Editor `6000.6.2f1` (`BoxCollider` `isTrigger = false`, `Layer 0`, `0 Rigidbody`, `InteractionTarget` + `InspectionAnchor`/`InteractionPoint` nội bộ, bảo toàn `GUID`/`.meta`/`fileID`) và được `@Trug-Kin` nghiệm thu asset-prep.
> - **Còn cần hoàn tất để đóng `#33` (`OPEN/PARTIAL`):** Phía N1 (`@Trug-Kin`) tích hợp instance mới vào `Investigation.unity` và kiểm gameplay; phía N3 (`@anvodangiu`) đồng bộ hồ sơ metadata/license và đối chiếu `Areas03` (`4` prefab + `12` `.asset` phụ trợ, không sửa `Investigation.unity`).

---

## 1. Quy chuẩn Kỹ thuật 3D bắt buộc (Blender → Unity `6000.6.2f1` URP)

| Hạng mục | Quy chuẩn bắt buộc | Lỗi bị từ chối khi nghiệm thu |
|---|---|---|
| **Scale & Đơn vị** | `1 Blender unit = 1 Unity unit = 1 mét`. Áp dụng `Apply Scale (1,1,1)` và `Apply Rotation` trước khi export FBX. Root của Prefab Unity giữ `Scale = (1, 1, 1)` và `Rotation = (0, 0, 0)`. | Prefab mang scale âm, scale lệch trục (`1.2, 0.8, 1`) hoặc sai kích thước thực tế ngoài đời (`giày`, `bàn`, `cửa`). |
| **Hệ trục (Axes)** | Blender (`Z-up`) export FBX chuẩn sang Unity (`Y-up`), mặt chính/hướng nhìn mặc định của đối tượng quay về **`+Z` (Forward)** trong Unity. | Vật thể lật ngược trục khi xoay inspect hoặc hướng mặt sai khi đặt vào scene. |
| **Pivot / Origin** | - **Kiến trúc / Props đặt sàn:** Tâm đáy tiếp đất (`Y = 0`) để đặt sát mặt phẳng.<br>- **Vật chứng xoay soi cận (`inspect`):** Trọng tâm hình học hoặc tâm xoay tự nhiên.<br>- **Cơ cấu quay / cửa (`L`, `C`, cánh cửa):** Đúng trục bản lề quay thực tế. | Pivot lệch xa khỏi mesh làm xoay văng khỏi khung camera inspect hoặc vật thể trôi lơ lửng/cắm xuống bàn. |
| **UV & Texel Density** | UV0 trải phẳng, **không chồng chéo** ở mọi bề mặt vật chứng có chữ, vết rách, đường chỉ, vết mòn; giữ padding `>= 4–8px` tránh mipmap bleed. UV1 (nếu bake lightmap) sạch, không overlap. | Co giãn UV (stretched) làm biến dạng thớ gỗ/vải/chữ; overlap UV trên bề mặt vật chứng. |
| **Material & Shader URP** | Chỉ dùng shader URP `17.6.0` hoặc các shader đã `CLEARED` trong [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md). Tối ưu số material slot (tránh 5–10 slot cho 1 prop nhỏ). Đặt đúng `sRGB` (`BaseColor`) vs `Linear` (`Normal`, `MaskMap`, `Roughness`). | Thiếu shader/material hồng, dùng shader legacy `EXCLUDED`, hoặc bake ánh sáng cứng vào `BaseColor`. |
| **Collision & Physics** | Tách mesh hiển thị khỏi collider. Dùng `BoxCollider`, `CapsuleCollider`, `SphereCollider` hoặc convex hull đơn giản; đường dốc đi bộ dùng collider mặt phẳng liên tục. Collider vật chứng đủ gọn để raycast bấm trúng mà không che vật cạnh bên. | Dùng `MeshCollider` nhiều poly trên mặt đất gồ ghề làm kẹt FP controller; không có collider tương tác hoặc collider quá to che vật khác. |
| **LOD** | Theo [PhotorealisticArtBible.md](PhotorealisticArtBible.md): **Hero (`0.2–2m`) cấm LOD drop làm mất dấu vết điều tra**; Secondary (`2–15m`) có `LOD0/LOD1/LOD2` hợp lý; Background (`>15m`) dùng proxy/LOD thấp. | Vật chứng bị sụt lưới mất nét khi lùi camera nhẹ; asset nặng ở xa không có LOD. |

---

## 2. Quy chuẩn đặt tên Asset & Prefab (`NamingConvention.md`)

- **Nguyên tắc:** Tên asset/prefab/material mô tả đúng **chức năng/đối tượng** bằng tiếng Anh hoặc quy ước nhất quán của gói; không dùng mã checkpoint (`R92`, `R104`, `R107`, `V39`), không dùng chữ thử nghiệm (`TEST_ONLY`, `PreviewLocal`, `Mau_`, `Temp`, `NewNew`, `Object001`, `Cube001`).
- **Bảo toàn ID nghiệp vụ (tuyệt đối không đổi):** `T1`–`T11`, `T5.fabric`, `T5.shoe`, `T9.return`, `R03R12`, `R-03`, `R-12`, observation/evidence ID, `GUID`/`.meta`/`fileID`.
- **Đổi tên an toàn:** Khi thực hiện đổi tên trong các Issue sản xuất (`#54`–`#69`, `#86`–`#93`), phải đổi qua **Unity Project Window** (asset) hoặc **Hierarchy** (GameObject) để giữ nguyên `GUID`.

| Nhóm đối tượng | Quy ước đặt tên đích (sản xuất) | Tên thử cần loại bỏ (xử lý ở Issue sản xuất tương ứng) |
|---|---|---|
| **Material** | Theo vật liệu/biến thể: `WoodAged`, `MetalRusted`, `ConcreteWet`, `LimewashWeathered`, `FabricIndigo` | Tên chứa mã checkpoint/thử nghiệm tạm không rõ vật liệu |
| **Prefab Vật chứng (`#56`–`#63`)** | Theo vật thể: `WoodenPuppet_R03`, `WoodenPuppet_R12`, `FabricFragment`, `CoatCuff`, `WornShoe`, `ReferenceShoe`, `NailBox_A/B/C`, `MechanismFrame` | `Mau_fabric_TEST_ONLY`, `Mau_coat_TEST_ONLY`, `Mau_shoe_TEST_ONLY`, `Mau_shoecontrol_TEST_ONLY` (`#57`, `#58`) |
| **Environment (`#54`, `#86`–`#93`)** | Theo chức năng/địa điểm: `Workshop`, `XuanHuongLake`, `DaLatNightMarket`, `DaLatSchool`, `NhaBoSlope`, `LanGarden`, `PuppetTheatre`, `Homestay`, `DaLatRailwayStation` | `*_False`, `Map_r107_reused_LOCAL` (`#86`–`#93`, `#16`) |

---

## 3. Đặc điểm vật chứng được phép thể hiện (Canon GDD v3.7)

> **Quy tắc bất biến:** Art chỉ thể hiện **dấu hiệu vật lý khách quan** giúp người chơi quan sát và tự đối chiếu. Tuyệt đối **không mã hóa đáp án bằng màu sắc**, không viết chữ gợi ý đáp án lên texture, không dịch chuyển vị trí chứng cứ có ý nghĩa gameplay (`P1`–`P3`).

| Bộ chứng cứ / Minigame | Asset liên quan | Đặc điểm vật lý ĐƯỢC PHÉP thể hiện | Giới hạn CẤM thể hiện (Canon GDD v3.7) | Gate đọc được / Nghiệm thu cận |
|---|---|---|---|---|
| **T4 (`#56`)** — Rối & Thẻ sửa | `WoodenPuppet_R03`, `WoodenPuppet_R12`, thẻ sửa, dây treo, nhãn đạo cụ | Khác biệt kích thước/tỷ lệ giữa rối tập `R-03` và rối sân khấu `R-12`; dây treo và thẻ buổi sửa gắn đúng điểm; nhãn đạo cụ đọc rõ tên mã `R-03` / `R-12` | Không gắn nhãn "hung thủ" hay "rối dàn dựng"; không sửa nội dung canon | Mã và điểm gắn dây/thẻ khớp nhau, không clip xuyên mesh |
| **T5 Vải (`#57`)** — Mảnh vải & Cổ tay áo | Mảnh vải rách, áo thật (`Khải`), các mẫu đối chứng gần giống | Mép rách tự nhiên, sợi chỉ dư, họa tiết và hướng sợi dệt khớp giữa mảnh rách và chỗ thiếu ở cổ tay áo | **Không dùng màu sắc riêng** để biến thành đáp án; các mẫu gần giống phải cùng tông màu để buộc soi mép rách/dệt/chỉ | Ít nhất **2 khác biệt hình thái** (mép rách/chỉ/dệt) đọc rõ trên nền trung tính |
| **T5 Giày (`#58`)** — Giày & Dấu giày | Đôi giày thu ở homestay, dấu giày trên sàn, mẫu giày gần giống | Hình thái đế giày, vị trí vết mòn và vết khuyết gót rõ ràng dưới ánh sáng xiên nhẹ | Không vẽ tên nhân vật lên đế giày; không biến thành "vân tay tuyệt đối" ngoài GDD | So được dấu mòn/khuyết gót giữa giày và dấu sàn ở cùng scale |
| **T6 (`#59`)** — Vệt trượt & Đinh vãi theo lớp | Lớp vệt trượt từ `P` tới mép, lớp đinh vãi, lớp dấu giày đè trên vệt trượt | Tách rõ độ dày/thứ tự các lớp tiếp xúc trên sàn (`vệt trượt → đinh → dấu giày đè lên trên`) không z-fighting | Không vẽ thêm dấu chân thừa hoặc đồng hồ thời gian | Thứ tự lớp nằm đè nhìn rõ bằng mắt thường ở góc chơi thật |
| **T7 (`#60`)** — Hộp đinh & Vòng bụi | `3` hộp đinh gần giống nhau, vòng bụi sạch trên thanh trên của `L`, đinh rơi | Hình dạng mặt đế hộp, vết bụi bám quanh đáy và dấu vòng sạch tương ứng trên thanh `L` | Không tô màu nổi bật quanh đúng 1 hộp; không đổi vị trí vòng bụi khỏi thanh trên của `L` | Cả `3` hộp đủ khác biệt ở hình đế/vết mòn để ghép đúng vòng bụi |
| **T8 (`#61`)** — Dụng cụ & Bước sửa `R-12` | Bộ dụng cụ, dây treo mắc vào dụng cụ, nút thắt dở trên `R-12`, sơ đồ tầm với `P–ĐK` | Trạng thái nút thắt dở cần hai tay thao tác, dây mắc vào dụng cụ bên thân `R-12`, tỷ lệ khoảng cách thật giữa `P` và `ĐK` | Không tự thu gọn khoảng cách làm người ở `P` có vẻ với tới `ĐK`; không thêm chuyển động giả | Tỷ lệ `P–ĐK` khớp với thước đo hiện trường |
| **T9 (`#62`, `#63`)** — Cơ cấu `L/C/D/M` | Lan can `L`, chốt `C`, lò xo hồi, dây `D`, móc `M` nguyên bụi, khe cơ cấu, sổ bảo dưỡng | Bụi phủ nguyên vẹn trên `M`, bề mặt dây `D` sạch (không vết móc/lõm), chốt `C` và lò xo hồi không nứt/cong/mòn bất thường, khe hở sạch không vật chèn | Không thêm vết xước chốt làm sai luật "lan can mới tự đóng"; không tạo dấu mòn giả trên `D` hay `M` | Móc `M` và đoạn dây `D` đọc rõ tình trạng bề mặt khi soi cận |
| **Mật thư & Tài liệu (`#56`, `#88`, `#91`, `#92`)** | Giấy mật thư, bản tập vẽ/nháp có mép xé khớp, sổ Henri, sổ ra vào, biên bản | Mép giấy xé khớp hình học, nếp gấp, vết ố, chữ tiếng Việt rõ nét không bị bóng specular che | Không chèn giải mã sẵn hoặc câu kết luận chưa mở khóa | Đọc được ở cỡ chữ/góc camera thực tế |

---

## 4. Phiếu bàn giao Metadata, License & Prefab dựng tay

Mỗi gói asset / prefab trước khi bàn giao sang `Trug-Kin` (N1) để tích hợp phải đi kèm phiếu thông tin chuẩn (trong comment Issue hoặc file manifest đi kèm):

1. **Định danh & Quyền sở hữu:** Tên sản phẩm (`Production Name`), Owner (`anvodangiu`), Issue liên quan (`#54`–`#69`, `#86`–`#93`), Commit SHA.
2. **Danh sách file & GUID/.meta:** Đường dẫn đầy đủ `.fbx`, `.prefab`, `.mat`, textures và file `.meta` tương ứng; đường dẫn source editable local (`.blend` giữ ngoài git nếu là source art nặng).
3. **Nguồn gốc & License:** Khớp một mục đã `CLEARED` trong [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md) (ghi rõ `Author`, `License`, `Attribution` nếu cần). Nếu phát sinh gói asset mới hoặc vượt `>= 50MiB` / `> 100MiB`, bắt buộc cập nhật `AssetLicenseManifest.md` và `LargeAssetManifest.csv` trước khi push.
4. **Kiểm tra kỹ thuật 3D:** Xác nhận `Scale (1,1,1)`, `Pivot`, `UV`, `Normal`, `LOD`, `Collider` đơn giản, `0` missing material/z-fighting.
5. **Bằng chứng Editor thủ công:** Xác nhận Prefab/Hierarchy/Component/Light/Collider dựng trực tiếp trong Unity Editor (`0` builder script), kèm ảnh chụp `Inspector` + ảnh vật chứng cận cảnh trên nền sáng/tối.
6. **Hợp đồng Component & Mapping tên (đã đồng bộ `#13` `5addd57` & `#18` `18e8068`):**
   - Ghi mapping `tên cũ → tên mới` (hoặc `Không phát hiện tên cần sửa`).
   - Áp dụng đúng quy chuẩn component/layer/anchor ở Mục `4.1` và `4.3`; các canonical producer `P1/P2/T7/T8/T9` giữ nguyên trạng thái `PLANNED` theo `#76`–`#79` / `#84`.

### 4.1. Contract Component, Layer & Nguồn thực đã chốt ([IntegrationGuide.md](../Technical/IntegrationGuide.md), `18e8068`)

- **`InteractionTarget` & Raycast (`3.2m`):** Prefab vật chứng dùng `ConRoi.Interaction.InteractionTarget` (`Key`, `StableId`, `LocationId`, `Label`, `Action`; `InspectionAnchor`, `InteractionPoint` tùy chọn kiểu `Transform`; `Sign` tùy chọn; `Page` khi action `Page`). Raycast bỏ qua **`layer 29`, `layer 30` và `trigger`**, nên collider trên root/mesh con phải **tắt `isTrigger`** để tương tác được; vật chứng tĩnh không thêm `Rigidbody`.
- **Phân tách Layer R-12:** `R12_Investigation` dưới `World/Map_r107_reused_LOCAL/Investigation_V36_R107/Repair_clip_illustration` giữ **`layer 30`** (visual minh họa legacy); nguồn tương tác thật `World/Xưởng/evidence.r12` giữ **`layer 0`** — tuyệt đối không đổi layer hàng loạt toàn prefab/project.
- **T4 (`PuppetComparison`):** Controller tại `GameplaySystems/PuppetComparison` giữ reference tới `R03`, `R12`, `SuspensionSource`, `PropLabelSource`; giữ nguyên `R03R12` và `RepairCard`.
- **T5 (`PhysicalEvidenceComparison`):** Board T5 hiện là `RectTransform` uGUI (view xoay/zoom mesh 3D độc lập vẫn `PLANNED` ở `#24`/`#15`); trên `InteractionTarget` nay đã có sẵn 2 field `Transform` là **`InspectionAnchor`** và **`InteractionPoint`** (`IMPLEMENTED` metadata — không có component `InspectionAnchor` riêng). Prefab nguồn hiện hành `Assets/PreviewLocal/Feedback07/Mau_fabric_TEST_ONLY.prefab` & `Mau_coat_TEST_ONLY.prefab` (cùng `Mau_shoe_TEST_ONLY` / `Mau_shoecontrol_TEST_ONLY`) giữ nguyên tên ở `#33` và đổi sang `FabricFragment` / `CoatCuff` / `WornShoe` / `ReferenceShoe` qua Editor tại `#57`/`#58`.
- **Map Prefab & Animation:** Chỉ N1 sửa `Investigation.unity`; N3 nhận lock từng file + `.meta` cho các prefab môi trường thật (`Assets/PreviewLocal/Areas03/Khu_homestay.prefab`, `Khu_garden`, `Khu_station`, `Khu_theatre`...), không nhận cả gói mixed. Chưa có animation-event callback gameplay mới ở lát này (`#69` phối hợp N1/N2 trước khi thêm event).

### 4.2. Phiếu kiểm Metadata, License & Hiện trạng Prefab dựng tay (`T4/T5` & `Areas03`)

Kiểm kê trực tiếp trên các file prefab/FBX và sổ quyền hiện hành tại `main` (`a1f7e3f`, sau `PR #143` / `0ec6a4b`):

| Prefab / Nguồn hiện có | GUID (`.meta`) | Cấu trúc & Component kiểm được | Trạng thái & Khoảng trống trước bàn giao |
|---|---|---|---|
| `Assets/PreviewLocal/Feedback07/Mau_fabric_TEST_ONLY.prefab` | `d576974b7b65b9541999631fe42612af` | `1` `InteractionTarget` (`evidence.fabric` / `fabric`, `0` null), `1` `BoxCollider` (`isTrigger = false`), `0` Trigger, `0` RB, `Layer 0` | **Đã nghiệm thu asset-prep (`PR #143` / `0ec6a4b`)**; chờ N1 tích hợp scene-instance & kiểm gameplay, đổi tên sang `FabricFragment` ở `#57` |
| `Assets/PreviewLocal/Feedback07/Mau_coat_TEST_ONLY.prefab` | `714ea55ef5003174fba035f718264480` | `1` `InteractionTarget` (`evidence.coat` / `coat`, `0` null), `1` `BoxCollider` (`isTrigger = false`), `0` Trigger, `0` RB, `Layer 0` | **Đã nghiệm thu asset-prep (`PR #143` / `0ec6a4b`)**; chờ N1 tích hợp scene-instance & kiểm gameplay, đổi tên sang `CoatCuff` ở `#57` |
| `Assets/PreviewLocal/Feedback07/Mau_shoe_TEST_ONLY.prefab` | `060caede8518b1741b2bcc7f9818d1ae` | `1` `InteractionTarget` (`evidence.shoe` / `shoe`, `0` null), `1` `BoxCollider` (`isTrigger = false`), `0` Trigger, `0` RB, `Layer 0` | **Đã nghiệm thu asset-prep (`PR #143` / `0ec6a4b`)**; chờ N1 tích hợp scene-instance & kiểm gameplay, đổi tên sang `WornShoe` ở `#58` |
| `Assets/PreviewLocal/Feedback07/Mau_shoecontrol_TEST_ONLY.prefab` | `4f9aca3440303f14f81402c7e0838658` | `1` `InteractionTarget` (`evidence.shoecontrol` / `shoecontrol`, `0` null), `1` `BoxCollider` (`isTrigger = false`), `0` Trigger, `0` RB, `Layer 0` | **Đã nghiệm thu asset-prep (`PR #143` / `0ec6a4b`)**; chờ N1 tích hợp scene-instance & kiểm gameplay, đổi tên sang `ReferenceShoe` ở `#58` |
| `Assets/Art/InvestigationV36/R104/TraceCrossing.prefab` | `7cadcd84ab344f8bba74e8049cf83e1c` | `1` GO, `0` script (`0` null), `0` Collider, `0` Trigger, `0` RB, `Layer 0` | Cần kiểm lại vai trò & gắn collider nếu dùng tương tác hoặc chốt là prop trang trí ở `#59` |
| `Assets/PreviewLocal/Areas03/Khu_garden.prefab` | `465007a6d139fc747a1a44adf3b8c78a` | `232` GO, `0` script, `12` `BoxCollider` (`isTrigger = false`), `0` `MeshCollider`, `0` Trigger, `0` RB, `1` Light, `0` LOD, `Layers [0:220, 3(Ground):12]` | Đạt chuẩn `BoxCollider` (`0 MeshCollider`), không missing script; nhận lock từng file + `.meta` khi bàn giao và kiểm naming/tách `PreviewLocal` + `LODGroup` ở `#90`/`#101` |
| `Assets/PreviewLocal/Areas03/Khu_homestay.prefab` | `7fe7527e1cedbef4e8b8a0e9faab45c6` | `122` GO, `1` script (`PreviewLocalActorPresentation` / `ActorPresentation.cs`, `guid: bc42858cd1782cb49a1ca461326bc50b`, `0` null), `19` `BoxCollider` (`isTrigger = false`), `0` `MeshCollider`, `0` Trigger, `0` RB, `3` Light, `0` LOD, `Layers [0:104, 3(Ground):18]` | Không missing script; tránh `Layer 29/30`; nhận lock từng file + `.meta` khi bàn giao và kiểm lại script `ActorPresentation` + tách `PreviewLocal` ở `#92` |
| `Assets/PreviewLocal/Areas03/Khu_station.prefab` | `14c591c15310401439691149bc4b6f3e` | `98` GO, `0` script, `14` `BoxCollider` (`isTrigger = false`), `0` `MeshCollider`, `0` Trigger, `0` RB, `2` Light, `0` LOD, `Layers [0:92, 3(Ground):6]` | Đạt chuẩn `BoxCollider`, không missing script; nhận lock từng file + `.meta` khi bàn giao và kiểm tách `PreviewLocal` + `LODGroup` ở `#93`/`#101` |
| `Assets/PreviewLocal/Areas03/Khu_theatre.prefab` | `5aee772a97ef6c441ae097ce0770aa3e` | `117` GO, `0` script, `14` `BoxCollider` (`isTrigger = false`), `0` `MeshCollider`, `0` Trigger, `0` RB, `2` Light, `0` LOD, `Layers [0:90, 3(Ground):27]` | Đạt chuẩn `BoxCollider`, không missing script; nhận lock từng file + `.meta` khi bàn giao và kiểm tách `PreviewLocal` + `LODGroup` ở `#91`/`#101` |

- **Đối chiếu Metadata / License & Dung lượng (`T4/T5` & `Areas03`):**
  - **Nhóm FBX `Assets/Art/InvestigationV36/R104/`:** `CuffComparison.fbx` (`17.1 KB`), `WORKSHOP.fbx` (`33.9 KB`), `R12Support.fbx` (`34.9 KB`), `MECHANISM.fbx` (`41.2 KB`), `R03.fbx` (`108.7 KB`), `R12.fbx` (`108.7 KB`), `EVIDENCE.fbx` (`178.9 KB`), `Khai.fbx` (`342.5 KB`), `Ha.fbx` (`344.2 KB`), `Puppet.fbx` (`391.7 KB`), `PuppetPoseLibrary.fbx` (`1172.4 KB`), `PuppetPoseLibrary104.fbx` (`2210.9 KB`) — toàn bộ dưới ngưỡng `50 MiB`, không dùng Git LFS.
  - **Nhóm `Assets/PreviewLocal/Areas03/`:** Gồm `4` `.prefab` + `12` `.asset` mesh phụ trợ (`garden_Areas03_*`, `homestay_Areas03_*`, `station_Areas03_*`, `theatre_Areas03_*`; lớn nhất `Khu_garden.prefab` `627,550 B` và `garden_Areas03_Go_cu.asset` `515,389 B`, toàn bộ dưới ngưỡng `50 MiB`, `0` Git LFS).
  - **Sổ quyền (`Docs/Production/AssetLicenseFiles.csv` & [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md)):** Có `185` bản ghi non-`.meta` thuộc `InvestigationV36` và `Areas03` (`104` ở trạng thái `OWNER_SOURCE_RECEIPT_REQUIRED`, `74` `DECLARED_PROJECT_SOURCE`, `7` `CC0_LEDGER_AND_PAYLOAD_MATCH`); riêng `Assets/PreviewLocal/Areas03/` có `32` bản ghi (`16` asset + `16` `.meta`) và `Assets/PreviewLocal/Feedback07/` có `14` bản ghi (`7` asset + `7` `.meta`). Theo xác nhận chủ dự án ở `AssetLicenseManifest.md`, nhóm `R104` và `ASSET_SOURCES` thuộc phạm vi `CLEARED project publication`, giữ nguyên GUID/.meta và giữ nguyên `OWNER_SOURCE_RECEIPT_REQUIRED` cho tới khi có receipt nguồn/gói thay vì tự gán CC0/MIT bừa bãi.
  - **Checklist kiểm prefab dựng tay bắt buộc khi thực thi `#33`, `#56`–`#58` & `#86`–`#93`:** (1) Mọi prefab mới/cập nhật author trực tiếp trong Unity Editor; (2) Root/collider tương tác đặt `isTrigger = false`, không `Layer 29/30`, không `Rigidbody` lên vật chứng tĩnh; (3) `InspectionAnchor` / `InteractionPoint` trong prefab asset **chỉ tham chiếu `Transform` nội bộ của chính prefab đó** (không kéo đối tượng ngoài scene); (4) Mọi thay đổi tên dùng `Project Window` / `Hierarchy` để giữ GUID và kiểm `InteractionTarget` / `Inspector` + Play Mode trước khi bàn giao.

### 4.3. Hợp đồng Spatial Anchor & Bảng tham số `InteractionTarget` nhận từ `#13`/`#18` (`18e8068`)

- **Bảng giá trị `InteractionTarget` chuẩn đối chiếu từ `Investigation.unity` (`294f59d`) cho 4 prefab vật chứng T5:**

| Prefab (`Assets/PreviewLocal/Feedback07/`) | `Key` | `StableId` | `LocationId` | `Label` | `Action` | Quy tắc Collider & Anchor nội bộ |
|---|---|---|---|---|---|---|
| `Mau_fabric_TEST_ONLY.prefab` | `evidence.fabric` | `fabric` | `workshop` | `Mảnh mép vải` | `Evidence` (`0`) | `Layer 0`, `BoxCollider` (`isTrigger = false`), `0 Rigidbody`; gán `Transform` nội bộ prefab vào `InspectionAnchor` / `InteractionPoint`, `Sign = None` |
| `Mau_coat_TEST_ONLY.prefab` | `evidence.coat` | `coat` | `homestay` | `Áo Khải • cổ tay rách` | `Evidence` (`0`) | `Layer 0`, `BoxCollider` (`isTrigger = false`), `0 Rigidbody`; `InspectionAnchor` / `InteractionPoint` nội bộ prefab, `Sign = None` |
| `Mau_shoe_TEST_ONLY.prefab` | `evidence.shoe` | `shoe` | `homestay` | `Giày Khải • mặt đế` | `Evidence` (`0`) | `Layer 0`, `BoxCollider` (`isTrigger = false`), `0 Rigidbody`; `InspectionAnchor` / `InteractionPoint` nội bộ prefab, `Sign = None` |
| `Mau_shoecontrol_TEST_ONLY.prefab` | `evidence.shoecontrol` | `shoecontrol` | `workshop` | `Giày mẫu B` | `Evidence` (`0`) | `Layer 0`, `BoxCollider` (`isTrigger = false`), `0 Rigidbody`; `InspectionAnchor` / `InteractionPoint` nội bộ prefab (lưu ý `shoecontrol` chỉ là mẫu đối chứng, không thay `shoe` trong cặp `shoeprint+shoe`) |

- **Các nguồn vật chứng xưởng khác đã có trong scene (`294f59d`):** `evidence.r03` (`r03`, `workshop`), `evidence.r12` (`r12`, `workshop`, `Layer 0` — tách biệt với `R12_Investigation` `Layer 30`), `evidence.shoeprint` (`shoeprint`, `workshop`), `evidence.slide` (`slide`, `workshop`), `evidence.hook` (`hook`, `workshop`), `evidence.mechanism` (`mechanism`, `workshop`), `evidence.phone` (`phone`, `workshop`, loại trừ khỏi `SyncObserved`).
- **Ranh giới các Canonical Producer còn `PLANNED` (tuyệt đối không gắn giả như đã `IMPLEMENTED` hay đổi ID sang `.obs.<index>`):**
  - `P1.open`, `P2.order`, `P2.staged` → `PLANNED` tại `#76` + catalog mapping `#84`.
  - `T7.box` → `PLANNED` tại `#77` (validator/source) + `#60` (asset hộp đinh) + `#28` (UI).
  - `T8.busy`, `T8.reach` → `PLANNED` tại `#78` + `#61`/`#62` (asset dụng cụ/lan can) + `#28` (UI).
  - `T9.Mdust`, `T9.Dmark`, `T9.nowedge` → `PLANNED` tại `#79` + `#63` (asset hiện trường cơ cấu) + `#29` (UI); không cấp từ mô hình `T9` hay ghi chú `T10`.

---

## 5. Quy chuẩn đặt tên & Giới hạn kiểm thử (`#33` / `P3-004`)

- **Phạm vi file đã chỉnh của `#33`:** Chỉ cập nhật [AssetRequirements.md](AssetRequirements.md) (chuẩn hóa tiêu đề thành **`Asset Contract — CON RỐI`**, không dùng mã `A04` làm tên production).
- **File không chỉnh tại lượt tài liệu này:** Không sửa [IntegrationGuide.md](../Technical/IntegrationGuide.md), không chạm `Assets/`, `.meta`, `Investigation.unity`, `Packages/`, `ProjectSettings/` hay `URP`.
- **Mapping đổi tên phạm vi `#33`:** **Không phát hiện tên asset/code cần sửa** trong phạm vi file `Docs/ArtDirection/AssetRequirements.md` (các ví dụ đổi tên prefab/asset thực tế ghi ở Mục 2 và Mục 4.1–4.3 chỉ là quy chuẩn định hướng cho `#54`–`#69` và `#86`–`#93`).
- **Giới hạn kiểm thử (`NOT RUN` & điều kiện đóng `#33`):**
  - **Đã hoàn tất phần hợp đồng, 4 prefab T5 asset-prep (`PR #143` / `0ec6a4b`) & kiểm tĩnh `Areas03`:** Đã đồng bộ contract `#13` (`5addd57`) và `#18` (`18e8068`); 4 prefab T5 (`Feedback07`) đã author và nghiệm thu asset-prep trong Unity Editor `6000.6.2f1` (`0` missing script / `0` broken ref / `0` Console errors); đã đối chiếu `4` prefab `Areas03` (`isTrigger = false`, `0 Rigidbody`, `0` missing script) cùng `12` `.asset` phụ trợ và `32` dòng `AssetLicenseFiles.csv`.
  - **`NOT RUN` ở lượt cập nhật tài liệu này & điều kiện đóng `#33`:** Chưa mở Unity Editor chạy Play Mode hoặc tích hợp scene-instance mới vào `Investigation.unity` (việc tích hợp scene-instance và kiểm gameplay thuộc phạm vi `@Trug-Kin`; việc cấp receipt nguồn cho `OWNER_SOURCE_RECEIPT_REQUIRED` hoặc đổi tên/LOD `Areas03` thuộc lộ trình `#90`–`#93`/`#101`). `#33` giữ `OPEN/PARTIAL` tới khi hoàn tất tích hợp và nghiệm thu gameplay.

---

## 6. Chuẩn bị PBR Material & Texture (`#98` / `P3-031` — `READY` chuẩn bị)

> **Phạm vi bước chuẩn bị (theo `NextUp.md` & `#17` commit `5275595`):** Hoàn thiện kiểm kê vật liệu/texture hiện có trong `Assets/Art/`, bảng `texel-density`, quy tắc kiểm `sRGB`/`Linear` và đề xuất mẫu tối ưu. **Chưa chỉnh sửa trực tiếp `.mat`/`.png`/`Investigation.unity` và chưa tuyên bố tối ưu** khi chưa có số đo baseline `#95`.

### 6.1. Kết quả kiểm kê thực tế trên `Assets/Art/` (`792` `.mat`, `78` `.png`)

- **Phân bố shader & kênh PBR trên `792` material (`.mat`):**
  - `577 / 792` dùng `Universal Render Pipeline/Lit` (`guid: 933532a4fcc9baf4fa0491de14d08ed7`); phần còn lại dùng shader `ConRoi/*` hoặc URP variants đã `CLEARED` trong [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md).
  - Tỷ lệ gắn texture thực tế: `_BaseMap = 107`, `_MainTex = 108`, `_BumpMap = 104`, `_MetallicGlossMap = 0`, `_OcclusionMap = 0`. Phần lớn material hiện tại là vật liệu màu phẳng theo tham số, chưa có đủ bộ `BaseColor / Normal / Mask` cho bề mặt hero.
- **Kiểm kê `78` file `.png` trong `Assets/Art/`:**
  - **Nhóm trùng lặp lớn (`SlopeR25` / `SlopeR26` / `SlopeR27`):** `13 + 18 + 18 = 49` file PNG `512x512` nhưng chỉ có **`17` SHA-256 duy nhất (`15` nhóm trùng byte hoàn toàn)** — tương đương `32` file sao chép trùng lặp. Không xóa mù quáng để tránh vỡ reference/GUID; ghi nhận để rà caller và hợp nhất material về bộ texture dùng chung sau `#95`.
  - **Nhóm đúng chuẩn kênh:** `MarketEntryR54/BrickColor.png` (`1024x1024`, `sRGB=1`, `mip=1`) và `BrickNormal.png` (`1024x1024`, `textureType=1`, `sRGB=0`, `mip=1`) đã đúng thiết lập `Linear` cho Normal Map.
  - **Nhóm kích thước nhỏ / thử nghiệm:** `JourneyV40` (`ConcretePavers.png`, `DampPlaster.png`, `TimberGrain.png` `256x256`), `BoundaryFinishR21/Cypress_Needles.png` (`128x128`), `PlaytestR21/After_2_BaseColorSmoothness.png` & `After_Yellow_BaseColorSmoothness.png` (`512x512`, `sRGB=1`), `RoadMaterialsR65/Asphalt_4m_R65.png` (`1024x1024`), `LakeGateMarketV33/GateWayfinding.png` (`2048x640`), `Class203R32` (`768x1024`), `InvestigationV36/R104/Poses` (`15` ảnh bảng tư thế).

### 6.2. Tiêu chuẩn `Texel Density`, `sRGB/Linear` & Chống vẽ sáng giả

| Tầng Asset (`Art Bible` `#17`) | Texel Density mục tiêu | Quy chuẩn Map PBR & Kênh màu | Kiểm tra chống vẽ sáng giả |
|---|---|---|---|
| **Tier 1 — Hero (`0.2–2.0m`)** | `512 – 1024 px/m` | `BaseColor` (`sRGB=1`), `Normal` (`textureType=1`, `sRGB=0`), `Metallic/Smoothness` (`sRGB=0`), `AO` (`sRGB=0`), `MipMap=1` | Không bake bóng đổ cứng, highlight specular hay màu gợi ý đáp án vào `BaseColor`; chữ/vết mòn giữ nét khi xem cận |
| **Tier 2 — Secondary (`2.0–15.0m`)** | `256 – 512 px/m` | Tái sử dụng tile/trim material giữa tường vữa, gỗ, bê tông, mặt đường; giữ `MipMap=1` | Tránh lặp hoa văn quá lộ (`tile repeat`) và không tăng normal quá gắt gây nhiễu |
| **Tier 3 — Background (`>15.0m`)** | `64 – 128 px/m` | Material đơn giản hoặc `BaseColor` + roughness nhẹ; giới hạn `maxTextureSize` theo số đo bộ nhớ `#95` | Không dùng map `2K/4K` cho nhà/đồi xa; giữ độ tương phản dịu hòa vào `WorldMist` |

### 6.3. Đề xuất mẫu & Lộ trình thực thi sau `#95` (`NOT RUN` trước baseline)

1. **Gộp trùng lặp texture cụm `SlopeR25/R26/R27`:** Rà reference trong `Assets/Art/Environment/JourneyV48/` và scene, trỏ material về 1 bộ `17` texture gốc duy nhất trước khi xóa bản dư qua Unity Project Window (chỉ thực hiện sau khi có số đo `#95`).
2. **Mẫu kiểm chứng đầu tiên (Xưởng & 1 cặp vật chứng `T5`):** Chốt cặp material gỗ/sắt/vữa cho xưởng và vải/giày cho `T5` trên nền trung tính; chụp ảnh trước/sau **cùng góc camera, exposure, resolution URP** và đo lại texture memory với N1.
3. **Chuẩn hóa tên trong phạm vi chuẩn bị `#98`:** Tài liệu `Docs/ArtDirection/AssetRequirements.md` giữ nguyên tên chức năng, **không phát hiện tên cần sửa**; các tên thử trong `Assets/Art` (`PlaytestR21/After_*`, bản trùng `SlopeR25/R26/R27`, `Class203R32/Model.png`) giữ nguyên trên disk ở bước chuẩn bị này và sẽ xử lý có kiểm reference khi thực thi `#98` sau `#95`.

---

> *(Lưu ý đánh số: Mục `6` của tài liệu thuộc gói chuẩn bị `#98` trên Draft PR `#117`; mục dưới đây dùng số `7` để không trùng khi ghép sau baseline `#95`.)*

## 7. Chuẩn bị Lighting, Atmosphere, LOD, Collision & Performance (`#99`–`#103` — `Draft` trước baseline `#95`)

> **Trạng thái cổng phụ thuộc:** Các Issue `#99`–`#103` đều đã qua hard dependency `#17` (`Photorealistic Art Bible`, `CLOSED`), nhưng vẫn **phụ thuộc đầu vào đo `#95`** (`Performance baseline greybox bước 0` của `Trug-Kin`). Mục này chỉ ghi nhận **số liệu kiểm kê tĩnh hiện có** trong repo để lập phương án sẵn; **chưa chỉnh sửa scene, light, volume, LOD, collider hay asset thật** và **không tuyên bố tối ưu / FPS `PASS`** trước `#95`.

### 7.1. `#99` (`P3-032`) Lighting có động cơ — Kiểm kê `97` đèn trong `Investigation.unity`

- **Số liệu hiện trạng đọc từ `Assets/_Game/Scenes/Investigation.unity`:**
  - Tổng cộng **`97`** `Light` component (`94 Point`, `2 Directional`, `1 Spot`, `0 Area`), `0 ReflectionProbe`.
  - Đổ bóng: **`95 / 97` đèn tắt bóng (`m_Shadows.m_Type = 0`)**, chỉ **`2 / 97` đèn bật Soft Shadows**; `RenderSettings.m_Sun = {fileID: 0}` (chưa gán `m_Sun`); `m_AmbientSkyColor = {0.45, 0.45, 0.43, 1}`.
  - Dải thông số đèn hiện có: `m_Range = 1.60m – 18.00m`, `m_Intensity = 0.22 – 10.00`.
- **Cấu hình URP được dẫn (`GraphicsSettings.asset` & `QualitySettings.asset`):**
  - `GraphicsSettings.asset` (`m_CustomRenderPipeline`) và `QualitySettings.asset` (`m_CurrentQuality: 1`, mức `PC`) đều trỏ tới `Assets/Art/Environment/JourneyV48/SceneryR22/Pipeline.asset` (`guid: 0bfa9c6aeb18980418152188539ceb0b`: `RenderScale = 1`, `HDR = 1`, `MainLightShadowmapResolution = 2048`, `AdditionalLightsPerObjectLimit = 4`, `ShadowDistance = 50`, `ShadowCascadeCount = 4`); mức `Mobile` (`0`) dùng `Assets/Settings/Mobile_RPAsset.asset` (`RenderScale = 0.8`). Lưu ý không mặc định mọi gói settings khác ngoài `PC`/`Mobile` dùng chung một asset mà phải kiểm đúng Quality active khi đo `#95`.
- **Phương án chuẩn bị sau `#95` (theo `LightingAndMaterials.md` & `SceneryR22/Pipeline.asset`):**
  - Rà nguồn chồng lấn trên từng vùng để tuân thủ cứng giới hạn URP `AdditionalLightsPerObjectLimit = 4`, `ShadowDistance = 50m`, `ShadowCascadeCount = 4`.
  - Gán đúng `m_Sun` cho ánh sáng ban ngày ngoài trời, giữ đèn thực dụng có động cơ (`đèn bàn xưởng`, `đèn sạp chợ`, `đèn tiếp tân/hậu đài`) có bóng tiếp xúc chọn lọc trong vùng điều tra thay vì bật shadow đại trà; giữ vùng soi cận vật chứng sáng đều không clipping chữ/vết mòn.

### 7.2. `#100` (`P3-033`) Atmosphere & Visual Consistency — Kiểm kê Volume Profile & `WorldMist`

- **Số liệu hiện trạng trên các cấu hình URP & Volume (`Assets/Settings/` & `Investigation.unity`):**
  - Unity built-in fog tắt (`m_Fog: 0`); hiệu ứng không gian hiện chạy qua RendererFeature `Regional atmosphere` (`WorldMist.shader`).
  - **Phân biệt Volume Profile active trên Pipeline vs Global Default:**
    - Cả `SceneryR22/Pipeline.asset` (dòng 95) và `Mobile_RPAsset.asset` (dòng 94) đang gắn `m_VolumeProfile` tới **`Assets/Settings/SampleSceneProfile.asset`** (`guid: 10fc4df2da32a41aaa32d77bc913491c`), trong đó đang bật `Tonemapping` (`active: 1`), `Bloom` (`active: 1`, `intensity: 0.25`), `Vignette` (`active: 1`, `intensity: 0.2`) và tắt `MotionBlur` (`active: 0`).
    - **`Assets/Settings/DefaultVolumeProfile.asset`** (`guid: ab09877e2e707104187f6f83e2f62510`) được gắn tại `URPDefaultVolumeProfileSettings.m_VolumeProfile` trong `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset` (dòng 216), **chưa phải profile gắn trên `SceneryR22/Pipeline.asset`**; `Investigation.unity` cũng không gắn override dùng 2 GUID này.
  - **Phân tách `5` component missing vs `TestVolume` trong `DefaultVolumeProfile.asset`:**
    - Đúng **`5` thành phần bị missing script (`m_Script: {fileID: 0}`)** thuộc URP Core tests: `CopyPasteTestComponent2` (dòng 57), `VolumeComponentSupportedEverywhere` (dòng 252), `CopyPasteTestComponent3` (dòng 427), `VolumeComponentSupportedOnAnySRP` (dòng 869), `CopyPasteTestComponent1` (dòng 978).
    - Thành phần thứ **6** là **`TestVolume`** (dòng 837, `param.m_Value: 123`) mang tên test nhưng **không** có `m_Script: {fileID: 0}` — nó giữ script ref `{fileID: 11500000, guid: 74955a4b0b4243bc87231e8b59ed9140, type: 3}` (không nằm trong `Assets/` hay `Library/PackageCache/`), cần kiểm tra riêng chứ không gộp làm `6` missing script.
- **Phương án chuẩn bị sau `#95`:**
  - Chốt khóa với N1 trước khi dọn `5` missing component + `TestVolume` trong `DefaultVolumeProfile.asset` và rà lại `SampleSceneProfile.asset` (đặc biệt `Bloom`/`Vignette` khi soi cận vật chứng); tinh chỉnh `WorldMist` tách lớp tiền–trung–hậu cảnh cho Đồi/Hồ/Chợ mà không làm mờ độ tương phản điều tra.

### 7.3. `#101` (`P3-034`) LOD & `#102` (`P3-035`) Collision — Kiểm kê trên scene & prefab

- **LOD (`#101`):** Hiện có **`0 LODGroup`** trong toàn bộ `Investigation.unity` và **`0 LODGroup`** trên cả 5 prefab đã kiểm (`TraceCrossing`, `Khu_garden`, `Khu_homestay`, `Khu_station`, `Khu_theatre`). Nhóm ưu tiên dựng `LOD0–LOD2` / cull khoảng xa sau `#95`: tán thông/cây lặp (`SlopeFoliage_1/2`), nhà xa trên đồi (`School`, `Slope`, `Garden`) và các cụm `Areas03`.
- **Collision (`#102`):** Trong `Investigation.unity` hiện có **`2,685 MeshCollider`**, `1,650 BoxCollider`, `6 CapsuleCollider`, `0 SphereCollider`, `0 Rigidbody`. Ngược lại, 4 prefab `Assets/PreviewLocal/Areas03/Khu_*.prefab` đã dùng **`59 BoxCollider` và `0 MeshCollider`**.
  - Hướng xử lý sau `#95`: thay các `MeshCollider` không cần độ chính xác hình học phức tạp (prop trang trí, tường/bệ đơn giản, vật thể nền) bằng `BoxCollider`/`CapsuleCollider`, đồng thời **giữ nguyên mặt đi bộ và toàn bộ collider tương tác `isTrigger = false`, không `Layer 29/30`** theo contract `3.2m` raycast.

### 7.4. `#103` (`P3-036`) Art Performance & Memory — Kiểm kê tải tài nguyên nặng (`Assets/Art` + `Assets/PreviewLocal`)

- **Tổng số lượng đã kiểm kê:** `4,143` `.asset`, `874` `.mat`, `78` `.png`, `62` `.prefab`, `58` `.fbx`.
- **Top file dung lượng lớn nhất (thuộc danh sách cần đối chiếu trong profiler `#95`):**
  - `Assets/Art/Environment/JourneyV48/ExportPolicyR20/RouteSurfaces.fbx` (`127.92 MB`) & `Assets/Art/Environment/LakeGateMarketV33/RouteSurfaces.fbx` (`126.39 MB`)
  - `Assets/Art/Environment/JourneyV48/MarketGroundR95/M95_P0921_BoundR95.asset` (`120.01 MB`) & `M95_P0083_BoundR95.asset` (`107.11 MB`)
  - `Assets/Art/Environment/JourneyV48/FinitePineNormals/SlopeFoliage_1.asset` (`89.83 MB`) & `SlopeFoliage_2.asset` (`67.37 MB`)
  - Nhóm đường dạo bờ hồ (`DamR99/C95_0653_*.asset` `76.61 MB`, `C95_0654_*.asset` `59.06 MB`, `DamR100/D99_FLOWERS_Red_2_BoundR100.asset` `58.09 MB`, `LakeGateMarketContext.fbx` `55.79 MB`)
- **Định hướng sau `#95`:** Kết hợp số đo Frame Timing / Memory của `#95` và bản gộp `32` PNG trùng lặp ở `#98` để quyết định cắt mesh/LOD/compression mà không làm giảm khả năng đọc dấu vết điều tra.
- **Quy chuẩn tên & Giới hạn (`#99`–`#103` Draft):** **Không phát hiện tên cần sửa** trong `Docs/ArtDirection/AssetRequirements.md`; mọi chỉnh sửa scene/material/LOD/collider/mesh thật hiện tại đều giữ trạng thái **`NOT RUN`**.

---

## 8. Phiếu bàn giao chi tiết `#33` — Prefab/Module Handoff, Phân tách `F2`/`F3` & Provenance (`15/12/2026`)

> Đối chiếu trực tiếp các `Transform` có `m_Father.fileID = 0` trên `main` (`8816661` / `fd46cb4`) theo yêu cầu review `PR #169` và bàn giao trong [Handoff.md](../Production/Handoff.md) / [ManualAuthoringAudit.md](../Technical/ManualAuthoringAudit.md). **Giữ nguyên phần đã đạt ở `PR #142`, `PR #143`, `PR #152` và finding `F2`**, không sửa prefab/`fileID` và không sửa `Investigation.unity`.

### 8.1. Bảng kiểm chi tiết từng Prefab thuộc phạm vi `#33`

| Prefab | Root GO `fileID` (`m_Father = 0`) & `GUID` (`.meta`) | Pivot / Pos / Scale / Orientation (`Root` vs `Child/Anchor`) | Collider & `InteractionTarget` / Anchors | Material, Naming, Layer & Reference |
|---|---|---|---|---|
| `Assets/PreviewLocal/Feedback07/Mau_fabric_TEST_ONLY.prefab` | **Root GO:** `fileID: 8819210450253146067`<br>**`guid: d576974b7b65b9541999631fe42612af`** | **Root:** `Pos (-0.0015, -0.5453, 0.0316)`, `Rot (0,0,0,1)`, `Scale (1.5436, 1.5436, 1.5436)`<br>**Child `InspectionAnchor` (`fileID: 5916838207095155084`):** `Pos (0,0,0)`, `Rot (0,0,0,1)`, `Scale (1,1,1)` | **`F2` (`MANUAL VERIFIED`, `PR #143`):** `1` `BoxCollider` (`isTrigger = false`), `0` RB; `InteractionTarget` (`evidence.fabric` / `fabric` / `workshop`), `InspectionAnchor` + `InteractionPoint` trỏ `InspectionAnchor` nội bộ (`Sign = None`) | `2` material slots (`R104/Materials`), mesh `EVIDENCE.fbx` (`9ce4d3d987634c7aa859bd5e47d43b62`); `Layer 0` (`2/2`); `0` missing ref; giữ tên tới `#57` |
| `Assets/PreviewLocal/Feedback07/Mau_coat_TEST_ONLY.prefab` | **Root GO:** `fileID: 185799992664775153`<br>**`guid: 714ea55ef5003174fba035f718264480`** | **Root:** `Pos (-0.0016, -0.5455, 0.0251)`, `Rot (0,0,0,1)`, `Scale (0.6285, 0.6285, 0.6285)`<br>**Child `InspectionAnchor` (`fileID: 4240370725183325193`):** `Pos (0,0,0)`, `Rot (0,0,0,1)`, `Scale (1,1,1)` | **`F2` (`MANUAL VERIFIED`, `PR #143`):** `1` `BoxCollider` (`isTrigger = false`), `0` RB; `InteractionTarget` (`evidence.coat` / `coat` / `homestay`), `InspectionAnchor` + `InteractionPoint` trỏ `InspectionAnchor` nội bộ (`Sign = None`) | `2` material slots (`R104/Materials`), mesh `EVIDENCE.fbx`; `Layer 0` (`2/2`); `0` missing ref; giữ tên tới `#57` |
| `Assets/PreviewLocal/Feedback07/Mau_shoe_TEST_ONLY.prefab` | **Root GO:** `fileID: 7643915011704212395`<br>**`guid: 060caede8518b1741b2bcc7f9818d1ae`** | **Root:** `Pos (-0.00002, -0.5443, -0.00001)`, `Rot (0,0,0,1)`, `Scale (1.0345, 1.0345, 1.0345)`<br>**Child `InspectionAnchor` (`fileID: 4511243920114543182`):** `Pos (0,0,0)`, `Rot (0,0,0,1)`, `Scale (1,1,1)` | **`F2` (`MANUAL VERIFIED`, `PR #143`):** `1` `BoxCollider` (`isTrigger = false`), `0` RB; `InteractionTarget` (`evidence.shoe` / `shoe` / `homestay`), `InspectionAnchor` + `InteractionPoint` trỏ `InspectionAnchor` nội bộ (`Sign = None`) | `2` material slots (`R104/Materials`), mesh `EVIDENCE.fbx`; `Layer 0` (`2/2`); `0` missing ref; giữ tên tới `#58` |
| `Assets/PreviewLocal/Feedback07/Mau_shoecontrol_TEST_ONLY.prefab` | **Root GO:** `fileID: 1189620189353148395`<br>**`guid: 4f9aca3440303f14f81402c7e0838658`** | **Root:** `Pos (0.00002, -0.5443, 0)`, `Rot (0,0,0,1)`, `Scale (1.0345, 1.0345, 1.0345)`<br>**Child `InspectionAnchor` (`fileID: 3460452510079942044`):** `Pos (0,0,0)`, `Rot (0,0,0,1)`, `Scale (1,1,1)` | **`F2` (`MANUAL VERIFIED`, `PR #143`):** `1` `BoxCollider` (`isTrigger = false`), `0` RB; `InteractionTarget` (`evidence.shoecontrol` / `shoecontrol` / `workshop`), `InspectionAnchor` + `InteractionPoint` trỏ `InspectionAnchor` nội bộ (`Sign = None`) | `2` material slots (`R104/Materials`), mesh `EVIDENCE.fbx`; `Layer 0` (`2/2`); `0` missing ref; giữ tên tới `#58` |
| `Assets/PreviewLocal/Areas03/Khu_garden.prefab` | **Root GO:** `fileID: 3874462915565489906`<br>**`guid: 465007a6d139fc747a1a44adf3b8c78a`** | **Root:** `Pos (0,0,0)`, `Rot (0,0,0,1)`, `Scale (1,1,1)` | `12` `BoxCollider` (`isTrigger = false`), `0` `MeshCollider`, `0` RB; không gắn `InteractionTarget` / anchor (prefab môi trường) | `276` material slots; `Layers [0:220, 3:12]`; `14` external GUID (`0` missing); tách `PreviewLocal` & `LODGroup` ở `#90`/`#101` |
| `Assets/PreviewLocal/Areas03/Khu_homestay.prefab` | **Root GO:** `fileID: 3961155643148967889`<br>**`guid: 7fe7527e1cedbef4e8b8a0e9faab45c6`** | **Root:** `Pos (0,0,0)`, `Rot (0,0,0,1)`, `Scale (1,1,1)`<br>**Child `NhanVat_chu_homestay` (`fileID: 6254704721714621134`):** `Pos (6.1953, 0.0928, 1.0163)`, `Rot (0,1,0,0)`, `Scale (0.9904, 0.9904, 0.9904)` | `19` `BoxCollider` (`isTrigger = false`), `0` `MeshCollider`, `0` RB; `1` `PreviewLocalActorPresentation` (`ActorPresentation.cs`) + `Animator` tại `NhanVat_chu_homestay` (`Host = None` theo thiết kế prefab asset) | `107` material slots; `Layers [0:104, 3:18]`; `28` external GUID (`0` missing); tách `PreviewLocal` ở `#92` |
| `Assets/PreviewLocal/Areas03/Khu_station.prefab` | **Root GO:** `fileID: 6827443273613614117`<br>**`guid: 14c591c15310401439691149bc4b6f3e`** | **Root:** `Pos (0,0,0)`, `Rot (0,0,0,1)`, `Scale (1,1,1)` | `14` `BoxCollider` (`isTrigger = false`), `0` `MeshCollider`, `0` RB; không gắn `InteractionTarget` / anchor | `108` material slots; `Layers [0:92, 3:6]`; `16` external GUID (`0` missing); tách `PreviewLocal` & `LODGroup` ở `#93`/`#101` |
| `Assets/PreviewLocal/Areas03/Khu_theatre.prefab` | **Root GO:** `fileID: 2256304247199791072`<br>**`guid: 5aee772a97ef6c441ae097ce0770aa3e`** | **Root:** `Pos (0,0,0)`, `Rot (0,0,0,1)`, `Scale (1,1,1)` | `14` `BoxCollider` (`isTrigger = false`), `0` `MeshCollider`, `0` RB; không gắn `InteractionTarget` / anchor | `102` material slots; `Layers [0:90, 3:27]`; `15` external GUID (`0` missing); tách `PreviewLocal` & `LODGroup` ở `#91`/`#101` |

### 8.2. Phân tách ranh giới `F2` (`MANUAL VERIFIED`) với `F3` (`VIOLATION`) & Provenance (`UNVERIFIED`)

- **Phân tách `F2` và `F3` (theo [ManualAuthoringAudit.md](../Technical/ManualAuthoringAudit.md)):**
  - **`F2` (`MANUAL VERIFIED`, giữ nguyên từ `PR #143` / `0ec6a4b`):** Phần `BoxCollider` (`isTrigger = false`), `InteractionTarget` và `InspectionAnchor`/`InteractionPoint` nội bộ trên 4 prefab T5 đã author thủ công bằng Unity Editor `6000.6.2f1`, kiểm Inspector & Edit Mode sạch, không gộp hay làm lại.
  - **`F3` (`VIOLATION` lineage gốc — chưa gộp thành `PASS`):** Phần root `Transform` (mang scale lệch `1.5436` / `0.6285` / `1.0345` và offset `y ~ -0.545`), `MeshFilter`/`MeshRenderer` nguyên thủy của 4 prefab T5 vốn được sinh từ script `PreviewLocalFeedback07` trước chính sách `Unity Editor First`. N3 giữ nguyên trạng thái `F3 VIOLATION` trung thực để xử lý triệt để khi dựng lại/đổi tên production ở `#57`/`#58`, không resave giả thành `PASS`.
- **Hồ sơ Provenance & License trung thực (`B2` / [AssetLicenseFiles.csv](../Production/AssetLicenseFiles.csv)):**
  - **Nhóm `R104` (`Assets/Art/InvestigationV36/R104/EVIDENCE.fbx` & `Materials/*.mat`):** Theo [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md), nhóm `R104` / `ASSET_SOURCES` thuộc phạm vi `CLEARED project publication` của chủ dự án; tuy nhiên các dòng chi tiết trong `AssetLicenseFiles.csv` vẫn giữ `OWNER_SOURCE_RECEIPT_REQUIRED` (`UNVERIFIED` cấp file) tới khi có receipt đối chiếu từng file.
  - **Nhóm `Assets/PreviewLocal/Feedback07/` (`14` dòng) & `Assets/PreviewLocal/Areas03/` (`32` dòng, gồm `4` `.prefab` + `12` `.asset` + `16` `.meta`):** Thiếu receipt nguồn cấp file nên **ghi nhận trung thực là `UNVERIFIED` / `OWNER_SOURCE_RECEIPT_REQUIRED`**, không tự gán `CC0`/`MIT` hoặc bịa lịch sử nguồn.
- **Ranh giới tích hợp (`N1` vs `N3`):** N1 (`@Trug-Kin`) nhận instance/scene integration vào `Investigation.unity` và kiểm gameplay để đóng `#33`; N3 (`@anvodangiu`) không sửa `Investigation.unity`, không tự dời điểm nguồn/đổi ID, và không tự merge/đóng `#33`.
