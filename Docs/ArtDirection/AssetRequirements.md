# Asset Contract — CON RỐI

Cập nhật `03/12/2026` theo `#33` (`P3-004`). Canon hiện hành: **GDD v3.7**.  
Owner: **anvodangiu** (Environment / 3D Artist). Phối hợp: **Trug-Kin** (N1 — chốt component/Inspector contract `#13` và tích hợp `Investigation.unity`), **MeDoon33** (N2 — nhu cầu trình bày/mô tả vật chứng).  
Đầu vào liên quan: [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md) (`#12`, commit `f22fc07`), [VisualDirection.md](VisualDirection.md) (`#10`, commit `d88ca00`), [EnvironmentGuide.md](EnvironmentGuide.md) (`#11`, commit `6145613`), [PhotorealisticArtBible.md](PhotorealisticArtBible.md) (`#17`, commit `5275595`), [NamingConvention.md](../Technical/NamingConvention.md), [EvidenceArtGuide.md](EvidenceArtGuide.md).

> **Trạng thái cổng phụ thuộc (`Artifact Gate` với `#13`):**  
> - **Đã hoàn thiện trong tài liệu này:** Toàn bộ quy chuẩn art/export 3D (`scale`, `pivot`, `axes`, `UV`, `material`, `collision`, `LOD`, quy ước đặt tên, đặc điểm vật chứng được phép thể hiện, và phiếu bàn giao metadata/license/prefab).  
> - **Đang `WAITING` từ `#13` (`@Trug-Kin`):** Chốt cấu hình component/Inspector cụ thể (`InteractionTarget`, `PuppetComparison`, `PhysicalEvidenceComparison`, `GameplaySessionHost`, `UnityEvent`/callback) trước khi đóng gói prefab tích hợp. File `Docs/Technical/IntegrationGuide.md` hiện thuộc lock `#13` của `Trug-Kin` nên không chỉnh sửa trong lượt này.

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
6. **Hợp đồng Component & Mapping tên (`WAITING #13`):**
   - Ghi mapping `tên cũ → tên mới` (hoặc `Không phát hiện tên cần sửa`).
   - Danh sách `SerializedField` / `InteractionTarget` / `UnityEvent` / `Bounds` cần nối với script của N1 — **phần tên field/script/callback chính thức sẽ khóa theo contract của `#13` ngay khi `@Trug-Kin` bàn giao**.

---

## 5. Quy chuẩn đặt tên & Giới hạn kiểm thử (`#33` / `P3-004`)

- **Phạm vi file đã chỉnh của `#33`:** Chỉ cập nhật [AssetRequirements.md](AssetRequirements.md) (chuẩn hóa tiêu đề thành **`Asset Contract — CON RỐI`**, không dùng mã `A04` làm tên production).
- **File không chỉnh tại lượt này:** Không sửa [IntegrationGuide.md](../Technical/IntegrationGuide.md) (đang thuộc lock `#13` của `@Trug-Kin`), không chạm `Assets/`, `.meta`, `Investigation.unity`, `Packages/`, `ProjectSettings/` hay `URP`.
- **Mapping đổi tên phạm vi `#33`:** **Không phát hiện tên asset/code cần sửa** trong phạm vi file `Docs/ArtDirection/AssetRequirements.md` (các ví dụ đổi tên prefab/asset thực tế ghi ở Mục 2 chỉ là quy chuẩn định hướng cho `#54`–`#69` và `#86`–`#93`).
- **Giới hạn kiểm thử (`NOT RUN` & `WAITING`):**
  - **`NOT RUN`:** Tạo prefab tay, gắn component/Inspector reference, kiểm Edit/Play Mode trên Unity (thuộc các Issue sản xuất `#54`–`#69` và `#86`–`#93`).
  - **`WAITING #13`:** Chốt phần `InteractionTarget` / `PuppetComparison` / `PhysicalEvidenceComparison` serialized field contract từ `@Trug-Kin` trước khi đóng gói prefab tích hợp chính thức.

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
