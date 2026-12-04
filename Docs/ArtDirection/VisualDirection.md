# Visual Direction — CON RỐI

Căn cứ: GDD v3.7 §10.1–10.8. Cập nhật 03/12/2026 theo `#10` (`P3-002`, bổ sung đối chiếu ảnh chụp Unity Editor thực tế ở mục 3.1).

Owner: **anvodangiu** (Environment / 3D Artist). Phối hợp: **MeDoon33** (độ đọc UI/nội dung), **Trug-Kin** (tích hợp & hiệu năng URP).  
Tài liệu liên quan: [PhotorealisticArtBible.md](PhotorealisticArtBible.md), [EnvironmentGuide.md](EnvironmentGuide.md), [LightingAndMaterials.md](LightingAndMaterials.md), [EvidenceArtGuide.md](EvidenceArtGuide.md), [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md).

---

## 1. Định hướng hình ảnh & Mục tiêu Photorealistic khả thi

Phong cách cốt lõi là **Cinematic Realism / Atmospheric Investigation** lấy bối cảnh Đà Lạt lạnh, ẩm, trầm và có chiều sâu đời thật:
- **Không siêu nhiên / không hù dọa:** Không jump scare, không nhòe mặt, không hiệu ứng tạo cảm giác rối có ý thức.
- **Bảng màu nền & điểm nhấn:** Nền xanh–xám lạnh ẩm và nâu/gỗ tối; điểm ấm xuất phát từ nguồn đèn thực dụng (đèn bàn xưởng, đèn sạp chợ đêm, đèn hành lang/tiếp tân). Tuyệt đối **không dùng màu sắc để mã hóa hoặc tiết lộ đáp án** vật chứng.
- **Mục tiêu khả thi trong URP hiện hành (Unity `6000.6.2f1`, không đổi sang HDRP hay sửa package):**
  - Bám theo cấu hình đã khóa tại `Assets/Art/Environment/JourneyV48/SceneryR22/Pipeline.asset` và `Renderer.asset`: `RenderScale = 1`, `HDR = 1`, `ShadowDistance = 50m`, `ShadowCascadeCount = 4`, `MainLightShadowmapResolution = 2048`, `AdditionalLightsPerObjectLimit = 4`, `AdditionalLightsShadowmapResolution = 2048`, kèm RendererFeature `Regional atmosphere` (`TinhNangSuongKhongGianR22` / `WorldMist.shader`).
  - **Ưu tiên độ chi tiết theo khoảng nhìn:** (1) Vật chứng cận cảnh → (2) Vùng dừng xem & NPC gần → (3) Tuyến đi chính → (4) Khung cảnh nền xa.
  - **Khả năng đọc khi điều tra:** Camera góc nhìn thứ nhất giữ nguyên controller; chế độ xem cận (inspection) dùng nền trung tính và ánh sáng đều, **không bật DOF hoặc motion blur** che mờ chữ, vết mòn, mép vải hay đường chỉ. Người mới phải đọc được dấu vết ở cấu hình sáng mặc định mà không cần kéo gamma.

### Tiêu chuẩn vật liệu đại diện
- **Gỗ & đạo cụ nghề rối:** Vân gỗ đúng tỷ lệ cấu tạo, có endgrain và độ mòn roughness tại điểm cầm nắm; không phóng thớ hoặc dập normal quá sâu.
- **Sơn & vữa tường Đà Lạt:** Sơn bong và vữa ẩm phân bố theo chân tường, gờ cửa sổ, mái hắt; tránh noise/decal ngẫu nhiên lặp rõ.
- **Kim loại (đinh, chốt, cơ cấu lan can):** Sắt xỉn có cạnh mòn hợp lý, giữ rõ hình khối chốt/rãnh để quan sát cơ cấu.
- **Vải & giấy/nhãn:** Vải thấy hướng dệt, mép rách và đường chỉ (hai mẫu cùng màu vẫn phân biệt được bằng cấu trúc dệt/mép rách khi soi cận); giấy ố giữ rõ nếp gấp, mép xé và chữ tiếng Việt.

---

## 2. Ledger Reference hợp pháp (Đà Lạt)

> **Quy tắc bắt buộc (theo `AssetLicenseManifest.md`):** Toàn bộ ảnh dưới đây **chỉ dùng để tham khảo tỷ lệ, vật liệu và ánh sáng ngoài project**; **tuyệt đối không** tải về pack/import làm texture trong `Assets/`. Đã kiểm tra nguồn & license trực tiếp trên Wikimedia Commons ngày `03/12/2026`.

| Khu vực / Chủ đề GDD | Tỷ lệ, vật liệu & ánh sáng cần học | Nguồn hợp pháp (URL Wikimedia Commons) | Tác giả | License | Quyền trong repo |
|---|---|---|---|---|---|
| **Hồ Xuân Hương** (mặt nước, đồi thông, sương nhẹ) | Tỷ lệ không gian mở, chuyển độ sâu đồi thông trong sương lạnh, phản xạ mặt nước trầm | [Ho Xuan Huong - Huy Phuong 1.jpg](https://commons.wikimedia.org/wiki/File:Ho_Xuan_Huong_-_Huy_Phuong_1.jpg) | Trần Huy Phương | `CC BY-SA 3.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Hồ Xuân Hương** (bờ hồ & nền trời khuếch tán) | Ánh sáng khuếch tán lạnh tự nhiên của cao nguyên, tách lớp tiền cảnh–trung cảnh–nền xa | [Ho Xuan Huong 02.JPG](https://commons.wikimedia.org/wiki/File:Ho_Xuan_Huong_02.JPG) | Diane Selwyn | `Public domain` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Cầu Ông Đạo** (kết cấu cầu, lan can, mặt đường giáp hồ) | Tỷ lệ lan can, độ dày bê tông mặt cầu, vết ẩm sát mép nước cho khu vực đầu mối | [Cầu Ông Đạo 2011 - 1.jpg](https://commons.wikimedia.org/wiki/File:C%E1%BA%A7u_%C3%94ng_%C4%90%E1%BA%A1o,_th%C3%A1ng_11_n%C4%83m_2011_-_1.jpg) | ℍmoong | `CC BY 2.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Cầu Ông Đạo** (góc tiếp cận & chiều rộng tuyến đi) | Tầm nhìn người đi bộ từ cầu sang khu chợ, tỷ lệ vỉa hè và cột đèn đường | [Cầu Ông Đạo 2011 - 2.jpg](https://commons.wikimedia.org/wiki/File:C%E1%BA%A7u_%C3%94ng_%C4%90%E1%BA%A1o,_th%C3%A1ng_11_n%C4%83m_2011_-_2.jpg) | ℍmoong | `CC BY 2.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Chợ Đà Lạt** (kiến trúc chính, bậc thang, mái che) | Bố cục mặt đứng khối chợ bê tông, bậc thang nối dốc và tỷ lệ biển hiệu/mái che | [Chợ Đà Lạt toàn cảnh.jpg](https://commons.wikimedia.org/wiki/File:Ch%E1%BB%A3_%C4%90%C3%A0_L%E1%BA%A1t_to%C3%A0n_c%E1%BA%A3nh.jpg) | DHN | `CC BY-SA 3.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Chợ đêm Đà Lạt** (sạp hàng, bạt, đèn ấm ban đêm) | Tương phản giữa ánh đèn sạp ấm (~3000K) với bầu trời/sương đêm lạnh; tỷ lệ sạp vừa tuyến đi | [Dalat night market - panoramio.jpg](https://commons.wikimedia.org/wiki/File:Dalat_night_market_-_panoramio.jpg) | The Erica Chang | `CC BY 3.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Chợ đêm Đà Lạt** (nhịp mật độ tuyến đi) | Mật độ bảng hiệu, bạt che và khoảng thở lối đi tránh bít tuyến điều tra | [Dalat night market - panoramio (1).jpg](https://commons.wikimedia.org/wiki/File:Dalat_night_market_-_panoramio_(1).jpg) | The Erica Chang | `CC BY 3.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Trường Đà Lạt / Lớp 203** (Cao đẳng Sư phạm Đà Lạt) | Tỷ lệ dãy hành lang cong, nhịp cửa sổ cao, tường gạch/vữa cũ và ngói | [Pedagogical College of Da Lat 2025.jpg](https://commons.wikimedia.org/wiki/File:Pedagogical_College_of_Da_Lat_2025.jpg) | MinhVN123 | `CC BY-SA 4.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Trường Đà Lạt** (cận vật liệu tường & cửa) | Bề mặt vữa, gạch trần, khung cửa gỗ/sơn cũ ở khoảng cách người đi bộ | [Pedagogical College Entrance Upclose.jpg](https://commons.wikimedia.org/wiki/File:Pedagogical_College_of_Da_Lat_Entrance_Upclose.jpg) | MinhVN123 | `CC BY-SA 4.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Trường Đà Lạt** (tổng thể sân & mảng cây) | Ánh sáng ban ngày dịu trên sân trường và độ cao tầng thực tế | [Pedagogical College of Da Lat 22.jpg](https://commons.wikimedia.org/wiki/File:Pedagogical_College_of_Da_Lat_22.jpg) | Diane Selwyn | `Public domain` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Dốc / Phố & Nhà Đà Lạt** (cảm hứng tuyến dốc, nhà Tùng) | Độ dốc mặt đường nhựa/bê tông, tường chắn đất, mái ngói/tôn sát lề dốc | [Da Lat 01.jpg](https://commons.wikimedia.org/wiki/File:Da_Lat_01.jpg) | Diane Selwyn | `Public domain` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Kiến trúc biệt thự/gỗ–vữa & vườn** (vườn Lan / homestay) | Tỷ lệ mái dốc, tường vữa vàng nhạt/trắng ngà, cửa chớp gỗ và hàng rào cây | [Tran Hung Dao Street, Da Lat 01.jpg](https://commons.wikimedia.org/wiki/File:Tran_Hung_Dao_Street,_Da_Lat_01.jpg) | Diane Selwyn | `Public domain` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Kiến trúc nội–ngoại thất gỗ/vữa cũ & sân vườn** | Tỷ lệ bậc thềm, bồn hoa, tường sơn phai và chất liệu gỗ cửa sổ thời kỳ cũ | [Bao Dai's Summer Palace - Garden.jpg](https://commons.wikimedia.org/wiki/File:Bao_Dai%27s_Summer_Palace_-_Garden.jpg) | hiyori13 | `CC BY-SA 2.0` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Ga Đà Lạt** (khu hẹn cuối, kiến trúc Art Deco) | Mái tam giác cao đặc trưng, kính màu/ô cửa sảnh và tỷ lệ mái hiên ga | [Da Lat Railway Station-1.JPG](https://commons.wikimedia.org/wiki/File:Da_Lat_Railway_Station-1.JPG) | Lars Curfs | `CC BY-SA 3.0 nl` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |
| **Ga Đà Lạt** (sân ga & luồng vào/ra) | Không gian chờ ngoài trời/bán lộ thiên, kết cấu thép–gỗ và sàn gạch/đá | [Da Lat train station 02.JPG](https://commons.wikimedia.org/wiki/File:Da_Lat_train_station_02.JPG) | Diane Selwyn | `Public domain` | Tham khảo ngoài (`EXCLUDED` khỏi `Assets/`) |

---

## 3. Đối chiếu mục tiêu với Greybox hiện có (`Investigation.unity`)

Số liệu dưới đây đọc trực tiếp từ [Investigation.unity](../../Assets/_Game/Scenes/Investigation.unity), [DefaultVolumeProfile.asset](../../Assets/Settings/DefaultVolumeProfile.asset) và `SceneryR22/Pipeline.asset` + `Renderer.asset` ở baseline `03/12/2026`.

### Hiện trạng thực tế của scene baseline
- **RenderSettings & Atmosphere:**
  - `m_Fog: 0` (Unity built-in fog đang tắt; dùng `m_AmbientMode: 1` với `m_AmbientSkyColor = {0.45, 0.45, 0.43}`, `m_Sun = null`).
  - Hiệu ứng không gian đang chạy qua URP RendererFeature `Regional atmosphere` (`TinhNangSuongKhongGianR22` sử dụng `WorldMist.shader`) trên `SceneryR22/Renderer.asset`.
  - [DefaultVolumeProfile.asset](../../Assets/Settings/DefaultVolumeProfile.asset) đang giữ các giá trị trung tính (`LiftGammaGain = 1,1,1,0`; `SplitToning = 0.5,0.5,0.5`) và còn chứa thành phần test của URP Core (`CopyPasteTestComponent2`).
- **Hệ thống đèn (`97` `Light` component trong scene):**
  - Đa số đèn đang là `Point` (`m_Type: 2`, cường độ `~0.55–3.0`, bán kính `~2.1–18m`) với màu ấm (`{1, 0.75–0.90, 0.46–0.73}`) và một số fill lạnh (`{0.63–0.80, 0.74–0.87, 1}`).
  - **Chỉ có `2 / 97` đèn có shadow (`m_Shadows.m_Type != 0`)**; phần lớn đèn phụ tắt bóng đổ hoàn toàn (`m_Shadows.m_Type = 0`).
- **Greybox & vật chứng hiện tại:**
  - Đã có phân khu cơ bản trong scene (`Workshop`, `SchoolArchitecture2/4`, `R27_ContinuousSlope`, `MarketAwning_6`, `Garden_*`, `NoiThat_homestay`, `NoiThat_theatre`, `table.office`) và cụm vật chứng/mesh ứng viên (`Assets/Art/InvestigationV36/R104/*.fbx`, `Mau_coat_TEST_ONLY`).
  - Vẫn còn vật liệu đơn sắc/khối thô và tên thử nghiệm (`Mau_*_TEST_ONLY`, `*_False`).

### Bảng phân tích khoảng cách (Mục tiêu Đà Lạt vs Greybox hiện tại)

| Trục đánh giá | Mục tiêu Photorealistic khả thi | Thực tế đang có ở `Investigation.unity` | Hạng mục còn thiếu & Issue tiếp nhận |
|---|---|---|---|
| **1. Ánh sáng & Bóng đổ** | Nguồn sáng có động cơ thực dụng (đèn làm việc xưởng chiếu xiên, đèn sạp chợ, ánh cửa sổ lạnh); đủ contact shadow để vật thể không "trôi" | `97` đèn nhưng chỉ `2` đèn bật shadow; `m_Sun` chưa gán; ánh sáng ambient phẳng (`m_AmbientMode: 1`) | Bổ sung đèn có động cơ rõ và chọn lọc nguồn cast shadow hợp budget (`#97`, `#99`) sau `#95` |
| **2. Bề mặt PBR & Độ đọc vật chứng** | Phân biệt rõ gỗ/vải/kim loại/giấy bằng Roughness, Normal, phản xạ; hai mẫu vải/giày so sánh thấy khác biệt cấu trúc khi soi cận | Nhiều khối môi trường và `Mau_coat_TEST_ONLY` còn dạng mesh/material cơ bản, thiếu texture wear/roughness theo điểm chạm | Chốt contract `#33` + `#13`, sau đó nâng cấp mesh/material xưởng & vật chứng (`#55`–`#63`, `#98`) |
| **3. Tỷ lệ kiến trúc & Mốc Đà Lạt** | Mỗi khu vực mang dấu ấn kiến trúc Đà Lạt nhận diện được (lan can cầu, sạp chợ, hành lang trường, nhà dốc, ga) thay vì khối lặp | Tuyến đi và khối tham chiếu (`R24_Reference_slope`, `R27_ContinuousSlope`, `SchoolArchitecture*`) mới ở mức khung/placeholder | Chuẩn hóa quy tắc kiến trúc ở `#11` (`Environment Guide`) và hoàn thiện từng khu (`#54`, `#86`–`#93`) |
| **4. Atmosphere & Volume Profile** | Sương và tone màu điều chỉnh theo từng khu vực nhưng vẫn giữ độ tương phản đọc chữ/dấu vết | `DefaultVolumeProfile.asset` đang neutral và còn entry test; chỉ có lớp mist chung qua `WorldMist` | Chuẩn hóa post-processing nhẹ và profile theo khu vực (`#100`), không lạm dụng vignette/DOF/bloom |
| **5. Chụp đối chiếu hình ảnh (Greybox baseline vs Mục tiêu)** | Ảnh trước/sau cùng góc camera, exposure và resolution URP giữa greybox và mẫu nâng cấp | Đã chụp `5` ảnh greybox đại diện thực tế trên Unity `6000.6.2f1` (`4 Scene View` + `1 Game View` Play Mode ở cấu hình mặc định, xem mục 3.1); **chưa có ảnh sau nâng cấp art** (`NOT RUN` với vertical slice) | Dùng 5 góc baseline ở mục 3.1 làm mốc đối chiếu trước/sau khi triển khai `#54`/`#55`/`#88`–`#91`/`#97`–`#100` |

---

## 3.1. Ảnh chụp Greybox thực tế & Phân tích đối chiếu mục tiêu (03/12/2026)

Bộ 5 ảnh dưới đây chụp trực tiếp từ cửa sổ Unity `6000.6.2f1` (`URP` theo `SceneryR22/Pipeline.asset` + `Renderer.asset`) trên scene [Investigation.unity](../../Assets/_Game/Scenes/Investigation.unity) ở `main` hiện hành (`0` lỗi compile trong `Logs/Editor.log`), giữ nguyên toàn bộ đèn, vật liệu, camera và `Regional atmosphere` mặc định, **không chỉnh sửa hay lưu lại scene**. Bộ ảnh chọn 5 góc sạch đầy đủ màu sắc (`4 Scene View` Edit Mode + `1 Game View` Play Mode `PREVIEW LOCAL 1080p`) bao quát đủ: kiến trúc, địa hình dốc, không gian ngoài trời/mật độ môi trường, nội thất và góc nhìn người chơi thực tế.

> **Đánh giá trung thực:** Toàn bộ scene hiện tại đang ở mức **greybox / blockout phối hợp tài nguyên dựng khung**, **chưa đạt** chất lượng Photorealistic hoàn chỉnh; mục 3.1 ghi nhận khoảng cách cụ thể theo 8 trục để chuyển tiếp sang các Issue sản xuất sau, **không tuyên bố visual hay FPS `PASS`** (đo hiệu năng baseline thuộc `#95`).

### Bảng tổng hợp đối chiếu Greybox / Reference Đà Lạt

| # | Khu vực & Ảnh chụp | Chế độ & Góc nhìn | Reference Đà Lạt đối chiếu (Mục 2) | Khoảng cách nổi bật so với mục tiêu | Issue cải thiện tiếp theo |
|---|---|---|---|---|---|
| 1 | **Trường Đà Lạt** — [SchoolCourtyard_Greybox_SceneView.jpg](VisualDirectionComparison/SchoolCourtyard_Greybox_SceneView.jpg) | `Scene View` (Edit Mode), toàn cảnh sân nhìn chính diện dãy 2 tầng | `Pedagogical College of Da Lat 2025.jpg`, `Entrance Upclose.jpg`, `22.jpg` | Tường/ngói còn phẳng màu; sân đặt trên bệ xám nhô cao tách nền đồi; cây sân cầu low-poly; thiếu chi tiết vữa ẩm/gạch/ngói cũ | `#88`, `#98`, `#99`, `#100` |
| 2 | **Khu Dốc Đà Lạt** — [DaLatSlope_Greybox_SceneView.jpg](VisualDirectionComparison/DaLatSlope_Greybox_SceneView.jpg) | `Scene View` (Edit Mode), góc cao 3/4 dọc sườn dốc (`R27_ContinuousSlope`) | `Da Lat 01.jpg`, `Tran Hung Dao Street, Da Lat 01.jpg` | Hai dãy nhà hộp lặp module; chân dốc chuyển gắt sang nền phẳng; thiếu tường chắn đá, biến thể mái/ban công và bề mặt nhựa ẩm | `#89`, `#98`, `#99`, `#100` |
| 3 | **Khu vườn nhà Lan** — [LanGarden_Greybox_SceneView.jpg](VisualDirectionComparison/LanGarden_Greybox_SceneView.jpg) | `Scene View` (Edit Mode), góc 3/4 trên cao bao quát sân vườn & đồi hậu cảnh | `Tran Hung Dao Street, Da Lat 01.jpg`, `Bao Dai's Summer Palace - Garden.jpg` | Cỏ/đồi xanh trơn; cây thông hình chóp đơn giản; cụm nhà xa lặp form; thiếu thảm thực vật tầng thấp và sương tách lớp tiền–trung–hậu cảnh | `#90`, `#98`, `#100`, `#101` |
| 4 | **Hậu đài Nhà hát** — [TheatreBackstage_Greybox_SceneView.jpg](VisualDirectionComparison/TheatreBackstage_Greybox_SceneView.jpg) | `Scene View` (Edit Mode), góc rộng bên trong phòng `NoiThat_theatre` | Quy chuẩn nội thất/vật liệu gỗ–vải & ánh sáng thực dụng (Mục 1) | Không gian hộp rộng và thưa đạo cụ hậu đài; đường chia ván sàn lặp đều; tương phản đèn công tác vs vùng tối cánh gà còn phẳng | `#91`, `#98`, `#99` |
| 5 | **Văn phòng (điểm vào)** — [Office_Greybox_GameView.jpg](VisualDirectionComparison/Office_Greybox_GameView.jpg) | `Game View` (Play Mode, `PREVIEW LOCAL 1080p`), góc nhìn thứ nhất mặc định | Mục tiêu URP & khả năng đọc chữ/dấu vết (Mục 1) | Phòng rất rộng/trống ở tiền cảnh; tường–sàn phẳng màu; NPC còn dạng khối giản lược; **đạt** độ sáng mặc định & khả năng đọc bảng/HUD tiếng Việt | `#54`/`#55`, `#65`–`#69`, `#98`, `#99` |

---

### Ảnh 1 — Trường Đà Lạt (`SchoolCourtyard_Greybox_SceneView.jpg`)

![Trường Đà Lạt — Greybox Scene View](VisualDirectionComparison/SchoolCourtyard_Greybox_SceneView.jpg)

- **Khu vực:** Trường Đà Lạt (`World > Trường` / `SchoolArchitecture*`).
- **Scene:** `Assets/_Game/Scenes/Investigation.unity`.
- **Góc nhìn:** Toàn cảnh từ ngoài rìa sân hướng chếch nhẹ vào mặt đứng chính dãy phòng học 2 tầng, thấy rõ sân nâng, bậc thang chính giữa, hàng rào, cây sân trường và sườn đồi nền sau (góc trên phải có mép bảng nổi khu kế cận lọt vào khung `Scene View`).
- **Scene View hay Game View:** `Scene View` (Edit Mode).
- **Điều kiện ánh sáng:** Cấu hình mặc định ban ngày (`m_Fog: 0`, `Regional atmosphere`, không sửa light/skybox); có bóng đổ sắc nghiêng trái trên sân bê tông.
- **Đặc điểm greybox hiện tại:** Khối tòa nhà 2 tầng tường hồng đào nhạt/be với mái ngói đỏ và sảnh tam giác trục giữa; sân trường đặt trên bệ xám nâng cao có 4 bậc tam cấp, bàn ghế/bảng đặt giữa sân và hàng rào thanh dọc hai bên; hai cây tán tròn xanh đậm ở góc sân; nền đồi xung quanh phủ xanh trơn.
- **Reference Đà Lạt tương ứng:** `Pedagogical College of Da Lat 2025.jpg`, `Pedagogical College Entrance Upclose.jpg`, `Pedagogical College of Da Lat 22.jpg` (Mục 2).
- **Khoảng cách so với mục tiêu:** Chưa thể hiện được tỷ lệ cửa sổ/hành lang có chiều sâu, phào chỉ, bậc đá, chân tường vữa ẩm/rêu mốc như ảnh Cao đẳng Sư phạm Đà Lạt; sân bê tông nâng cao dạng khối hộp tách rời địa hình thay vì ăn khớp vào sườn dốc tự nhiên.
- **Hướng cải thiện ở Issue sau:** `#88` (`Trường Đà Lạt lớp 203` — nâng cấp mặt đứng, vật liệu vữa/gạch/ngói, xử lý tên biến thể `*_False`), `#98` (PBR vật liệu), `#99`/`#100` (ánh sáng ban ngày cao nguyên và sương tách nền đồi).
- **Phân tích theo 8 trục:**
  - *Hình khối:* Đọc rõ bố cục đối xứng dãy trường + sân trước; còn nhiều khối hộp đơn giản ở bệ sân, hàng rào và tán cây cầu.
  - *Tỷ lệ:* Bề ngang tòa nhà và chiều rộng sân tương đối hợp lý, nhưng độ dày/cao bệ sân nâng tách hẳn mặt đất trông như mô hình trưng bày; chiều cao hàng rào và kích thước bàn ghế giữa sân cần đối chiếu lại theo chuẩn người chơi 1.7m.
  - *Địa hình:* Mặt đồi nền phía sau là bề mặt trơn đơn sắc, chưa có chuyển tiếp tự nhiên giữa sân trường với triền đồi.
  - *Kiến trúc:* Có ý đồ mái ngói, hiên sảnh tam giác và nhịp cửa sổ hai tầng, song thiếu cột hiên, lan can hành lang có độ sâu, khung cửa gỗ/kính và mái hiên thực tế.
  - *Material:* Màu tường, ngói, sân xám và cỏ còn bệt/đồng nhất, chưa thấy độ nhám bê tông, vân vữa bong hay sờn cũ theo thời tiết ẩm Đà Lạt.
  - *Lighting:* Ánh sáng ngoài trời đủ rõ hình khối ban ngày nhưng bóng đổ trên sân hơi gắt, phần gầm hiên và mặt sau thiếu độ nảy ánh sáng bầu trời lạnh.
  - *Mật độ chi tiết:* Sân trường và hành lang còn rất trống, cây xanh và bối cảnh phụ ít.
  - *Khả năng đọc môi trường:* Người chơi nhận diện ngay đây là khu trường học với lối bậc thang vào sân; chữ trên bảng lớn trong sân hơi nhỏ ở cự ly xa nhưng hình khối kiến trúc dễ định hướng.

### Ảnh 2 — Khu Dốc Đà Lạt (`DaLatSlope_Greybox_SceneView.jpg`)

![Khu Dốc Đà Lạt — Greybox Scene View](VisualDirectionComparison/DaLatSlope_Greybox_SceneView.jpg)

- **Khu vực:** Khu Dốc (`World > Dốc` / `R27_ContinuousSlope`).
- **Scene:** `Assets/_Game/Scenes/Investigation.unity`.
- **Góc nhìn:** Góc cao 3/4 từ phía chân dốc nhìn bao quát toàn bộ con hẻm dốc và hai dãy nhà bám triền đi lên.
- **Scene View hay Game View:** `Scene View` (Edit Mode — đối tượng `Dốc` đang được chọn nên có viền chọn mảnh ở nền).
- **Điều kiện ánh sáng:** Cấu hình mặc định ban ngày ngoài trời; bóng đổ xuống mặt nền xám ở chân nhà bên trái, các mặt tường trong hẻm tối vừa phải.
- **Đặc điểm greybox hiện tại:** Hai dãy nhà hộp nhỏ xếp giật cấp đều nhau dọc hai bên con hẻm dốc thẳng tắp; tường vàng nâu phẳng, mái tôn/lệch nâu sậm, ô cửa sổ tối bệt; chân dốc đặt trên khoảng sân xám phẳng rộng cùng bảng `DỐC • ĐỊA ĐIỂM`, ghế dài và chậu cây; xung quanh rải vài cây thông chóp nón trên triền đồi xanh trơn.
- **Reference Đà Lạt tương ứng:** `Da Lat 01.jpg` và `Tran Hung Dao Street, Da Lat 01.jpg` (Mục 2).
- **Khoảng cách so với mục tiêu:** Dễ nhận ra sự lặp lại nguyên khối giữa các căn nhà dọc dốc (thiếu độ lệch mái, tường chắn đất, bậc thang lề đường, ống thoát nước, dây điện/biển số nhà); chân dốc cắt thẳng xuống mặt sân phẳng thay vì nối vào mặt phố dốc thật.
- **Hướng cải thiện ở Issue sau:** `#89` (`Dốc và nhà Tùng` — tách biến thể nhà dân Đà Lạt, làm tường chắn/lề dốc, dọn biến thể `*_False`), `#98` (PBR tường vữa, mái tôn cũ, mặt đường nhựa/đá ướt), `#99`/`#100`.
- **Phân tích theo 8 trục:**
  - *Hình khối:* Thể hiện rõ được trục hẻm dốc giật cấp và hành lang không gian hẹp ở giữa, nhưng từng căn nhà còn là khối hộp giống hệt nhau.
  - *Tỷ lệ:* Chiều rộng hẻm tạo cảm giác dốc phố nhỏ hợp lý; khoảng sân phẳng trước chân dốc lại quá rộng và vuông vức so với bối cảnh phố dốc thật.
  - *Địa hình:* Độ dốc bậc thềm đọc được ngay từ góc 3/4, song rìa dốc kết thúc đột ngột trên tấm nền chữ nhật tách biệt với mặt đồi xanh xung quanh.
  - *Kiến trúc:* Mái lệch và bố cục nhà liền dốc bám tinh thần hẻm Đà Lạt, nhưng thiếu bậc tam cấp, lan can sắt/bê tông, tường chắn đất và chi tiết cửa chớp/hiên che mưa.
  - *Material:* Tường vàng nâu, mái nâu và nền xám còn là shader/màu phẳng đồng nhất, chưa có vết ố nước mưa, rêu chân tường hay độ bóng ẩm mặt đường dốc.
  - *Lighting:* Ánh sáng ngoài trời nhìn rõ hình khối; trong khe hẻm sâu cần kiểm tra lại ánh sáng gián tiếp và đèn hẻm ở chế độ tối/ẩm.
  - *Mật độ chi tiết:* Rất ít prop lề đường (chậu cây, thùng rác, cột đèn, hàng rào, xe/vật dụng sinh hoạt); sườn đồi xung quanh còn thưa.
  - *Khả năng đọc môi trường:* Dễ nhận diện trục đi thẳng lên dốc và bảng `DỐC • ĐỊA ĐIỂM` ở tiền cảnh.

### Ảnh 3 — Khu vườn nhà Lan (`LanGarden_Greybox_SceneView.jpg`)

![Khu vườn nhà Lan — Greybox Scene View](VisualDirectionComparison/LanGarden_Greybox_SceneView.jpg)

- **Khu vực:** Khu vườn (`World > Khu vườn`).
- **Scene:** `Assets/_Game/Scenes/Investigation.unity`.
- **Góc nhìn:** Góc 3/4 trên cao bao quát sân vườn có hàng rào gỗ, nhà kế cận bên phải và cụm nhà/đồi thông phía hậu cảnh xa.
- **Scene View hay Game View:** `Scene View` (Edit Mode — đang chọn `Khu vườn`).
- **Điều kiện ánh sáng:** Mặc định ban ngày ngoài trời; bóng đổ mảnh dưới hàng rào, cây thông và bảng địa điểm.
- **Đặc điểm greybox hiện tại:** Khoảnh sân chữ nhật quây hàng rào gỗ cọc đều, lối sân xi măng xám chính giữa có bàn ghế, mái hiên mảnh đỏ, 2 bồn hoa đỏ đối xứng và bảng thông tin; bên phải là ngôi nhà tường kem mái ngói đỏ; xung quanh rải cây thông chóp nón đơn giản, xa trên đồi có dãy nhà nhỏ lặp form.
- **Reference Đà Lạt tương ứng:** `Tran Hung Dao Street, Da Lat 01.jpg` và `Bao Dai's Summer Palace - Garden.jpg` (Mục 2).
- **Khoảng cách so với mục tiêu:** So với reference biệt thự–vườn Đà Lạt có cây tán đa tầng, đá viền bồn hoa và sương chiều cao nguyên tách lớp khoảng xa, greybox hiện tại còn mặt cỏ/đồi phẳng màu, tán cây thông hình nón đồng dạng và nhà ở nền xa bị lộ rõ tính lặp khối.
- **Hướng cải thiện ở Issue sau:** `#90` (`Vườn nhà Lan` — làm lại thảm thực vật, hàng rào, bồn hoa/đất ẩm và kiến trúc hiên), `#98` (PBR gỗ mục nhẹ, đất ẩm, ngói), `#100` (sương tách lớp tiền–trung–hậu cảnh), `#101` (LOD tán cây và cụm xa).
- **Phân tích theo 8 trục:**
  - *Hình khối:* Phân tách rõ khu vườn khép kín, lối đi vào, nhà bên cạnh và đồi hậu cảnh; khối cây thông và nhà phụ còn thô.
  - *Tỷ lệ:* Kích thước sân vườn, ghế băng, bồn hoa và nhà bên cạnh tương đối cân đối với nhân vật đứng giữa sân.
  - *Địa hình:* Mặt đồi nền rộng nhưng độ nhấp nhô mượt quá phẳng, không có tiểu địa hình hay bụi cỏ/đá chuyển tiếp quanh hàng rào.
  - *Kiến trúc:* Hàng rào gỗ và mái ngói nhà bên phải gợi đúng mô-típ nhà vườn cũ, nhưng thiếu cửa chớp gỗ, bậc tam cấp đá, máng xối và tường rào kết hợp trụ gạch/gỗ.
  - *Material:* Mặt cỏ xanh rêu, nền sân xám, tường kem và lá cây đều thiếu variation roughness/normal; nhìn gần sẽ phẳng.
  - *Lighting:* Đủ sáng để định hình khu vực, chưa có tán bóng cây mềm và không khí sương lạnh tách lớp đồi xa.
  - *Mật độ chi tiết:* Mức greybox vừa đủ nhận diện công năng khu vườn; vùng rìa ngoài hàng rào và cụm nhà trên đồi xa vẫn thưa và lặp.
  - *Khả năng đọc môi trường:* Lối đi xám dẫn thẳng vào khu vườn và bảng địa điểm giúp người chơi định vị nhanh ngay từ góc nhìn tổng thể.

### Ảnh 4 — Hậu đài Nhà hát (`TheatreBackstage_Greybox_SceneView.jpg`)

![Hậu đài Nhà hát — Greybox Scene View](VisualDirectionComparison/TheatreBackstage_Greybox_SceneView.jpg)

- **Khu vực:** Hậu đài Nhà hát (`World > Nhà hát` / `NoiThat_theatre`).
- **Scene:** `Assets/_Game/Scenes/Investigation.unity`.
- **Góc nhìn:** Góc rộng bên trong không gian hậu đài nhìn về phía bục sân khấu khung đỏ, dãy ghế, giá treo đạo cụ, cửa sổ bên trái và mảng rèm tối bên phải.
- **Scene View hay Game View:** `Scene View` (Edit Mode — nhìn từ bên trong phòng sau khi chọn `NoiThat_theatre`).
- **Điều kiện ánh sáng:** Nội thất kín mái ở thiết lập mặc định; có 2 nguồn sáng điểm ấm (`Point` light) chiếu hắt xuống vùng bục sân khấu khung đỏ, phần phòng còn lại sáng trung tính trầm.
- **Đặc điểm greybox hiện tại:** Căn phòng rộng dạng hộp với trần phẳng tối, sàn ván gỗ lớn kẻ đường khe lặp đều, chân tường nâu đậm, cửa sổ khung chữ thập ánh xanh tối bên trái, vài bộ bàn ghế xếp thưa ở giữa/góc phải và bục sân khấu nhỏ khung đỏ kèm thanh treo đạo cụ bên phải.
- **Reference Đà Lạt tương ứng:** Áp dụng quy chuẩn vật liệu gỗ–vải và chiếu sáng nội thất có động cơ tại Mục 1 (`VisualDirection.md`, kết hợp `CharacterAndPropGuide.md` và `LightingAndMaterials.md`).
- **Khoảng cách so với mục tiêu:** Mật độ đạo cụ hậu đài còn rất thưa so với không gian rộng (giống phòng họp lớn hơn là hậu đài nhà hát có rèm cánh gà nhiều lớp, giá treo phục trang/rối, thùng đồ nghề, dây kéo); sàn gỗ và tường còn phẳng, ánh sáng phòng khá đều dù đã có 2 bóng đèn trần ấm.
- **Hướng cải thiện ở Issue sau:** `#91` (`Nhà hát hậu đài` — thu gọn nhịp không gian/tăng mật độ prop cánh gà và màn vải có nếp rủ), `#98` (PBR sàn gỗ mòn, vải rèm, kim loại giá treo), `#99` (chiếu sáng sân khấu–hậu đài tương phản rõ hơn).
- **Phân tích theo 8 trục:**
  - *Hình khối:* Đọc được phòng lớn có bục biểu diễn/cánh gà, cửa sổ và cụm bàn ghế; tổng thể còn dạng hộp phẳng.
  - *Tỷ lệ:* Diện tích sàn hơi quá rộng so với kích thước nhỏ gọn của các bộ bàn ghế và bục sân khấu ở góc phải.
  - *Địa hình:* Nội thất sàn phẳng (có nâng bục sân khấu tách cao độ rõ).
  - *Kiến trúc:* Có cửa sổ, phào chân tường và khung vòm sân khấu đơn giản; thiếu dầm trần, khe cánh gà, hốc tường và khung cửa có độ dày nổi khối.
  - *Material:* Sàn gỗ chia khe lặp đều và thiếu độ xước/bóng mờ theo lối đi; tường trơn và phông tối chưa thể hiện rõ chất liệu vải dệt/vữa sơn cũ.
  - *Lighting:* Hai đốm đèn ấm phía bục sân khấu tạo điểm nhấn tốt về hướng nhìn, nhưng phần sàn giữa phòng chưa có bóng đổ tiếp xúc rõ và độ tương phản ánh sáng cửa sổ lạnh vs đèn ấm còn yếu.
  - *Mật độ chi tiết:* Thưa (nhiều khoảng sàn trống rộng).
  - *Khả năng đọc môi trường:* Dễ nhận ra khu vực bục sân khấu nhỏ bên phải và các điểm ghế ngồi, nhưng chưa rõ đặc trưng hậu đài rối nếu chưa có cụm prop/rối treo cụ thể.

### Ảnh 5 — Văn phòng điểm vào (`Office_Greybox_GameView.jpg`)

![Văn phòng — Game View Play Mode](VisualDirectionComparison/Office_Greybox_GameView.jpg)

- **Khu vực:** Văn phòng (`World > Văn phòng` — vị trí spawn mở đầu).
- **Scene:** `Assets/_Game/Scenes/Investigation.unity`.
- **Góc nhìn:** Góc nhìn thứ nhất ngang tầm mắt trong Play Mode hướng về NPC Phương đứng gần bàn ở giữa phòng và bảng điều hướng `VĂN PHÒNG • ĐỊA ĐIỂM` bên phải.
- **Scene View hay Game View:** `Game View` (Play Mode — `Display 1`, `PREVIEW LOCAL 1080p`, scale `0.56x`, có HUD).
- **Điều kiện ánh sáng:** Cấu hình mặc định trong Play Mode (không bật DOF/motion blur, ánh sáng nội thất trầm trung tính).
- **Đặc điểm greybox hiện tại:** Phòng kín tường phẳng màu vàng xám nhạt, chân tường nâu, sàn xám trơn không hoa văn, bàn ghế ở xa cuối phòng, bảng địa điểm `VĂN PHÒNG • ĐỊA ĐIỂM` bên phải; NPC Phương đứng giữa phòng đang ở mức khối nhân vật giản lược. Giao diện HUD trên/dưới hiển thị chữ tiếng Việt sắc nét.
- **Reference Đà Lạt tương ứng:** Mục tiêu URP & Khả năng đọc khi điều tra ở Mục 1 (`VisualDirection.md`).
- **Khoảng cách so với mục tiêu:** Phòng trống rất rộng ở tiền cảnh so với một văn phòng làm việc/tiếp khách thực tế; bề mặt tường–sàn thiếu texture và ánh sáng thực dụng có động cơ (đèn bàn, ánh cửa sổ); NPC hiện mới ở dạng placeholder, chưa phản ánh định hướng nhân vật photorealistic. Bù lại, góc `Game View` xác nhận cấu hình sáng mặc định đủ sáng để đọc rõ NPC, chữ trên bảng 3D và toàn bộ HUD.
- **Hướng cải thiện ở Issue sau:** `#54`/`#55` (điều chỉnh mật độ nội thất/tỷ lệ phòng hợp lý), `#65`–`#69` (model/rig/trang phục nhân vật), `#98` (PBR tường/sàn/bàn gỗ), `#99` (chiếu sáng nội thất có bóng đổ tiếp xúc).
- **Phân tích theo 8 trục:**
  - *Hình khối:* Phòng chữ nhật trơn, đồ nội thất đặt sát nửa sau phòng khiến phần trước trống trải.
  - *Tỷ lệ:* Trần hơi thấp so với chiều rộng mở ngang của phòng; khoảng cách từ vị trí spawn tới bàn làm việc khá xa.
  - *Địa hình:* Sàn nội thất phẳng hoàn toàn.
  - *Kiến trúc:* Thiếu khung cửa đi, cửa sổ có ánh sáng tự nhiên, hộc tủ hồ sơ hay vách ngăn đặc trưng văn phòng.
  - *Material:* Sàn xám và tường be phẳng mịn, chưa có chi tiết vữa/gỗ/sơn tường; bảng địa điểm đọc chữ rõ trên nền nâu tối.
  - *Lighting:* Độ sáng đồng đều đủ đọc ở gamma mặc định nhưng phẳng, hầu như chưa thấy contact shadow dưới chân bàn/chân NPC.
  - *Mật độ chi tiết:* Tiền cảnh trống; hầu hết vật dụng dồn ở nền giữa/sau.
  - *Khả năng đọc môi trường:* Rất tốt ở khía cạnh UI/UX và định hướng ban đầu — người chơi nhìn thấy ngay NPC Phương, tâm ngắm ở giữa màn hình, bảng chọn địa điểm `VĂN PHÒNG • ĐỊA ĐIỂM` và dòng nhắc nhiệm vụ tiếng Việt rõ nét.

---

## 4. Quy chuẩn đặt tên & Phạm vi nghiệm thu (`#10` / `P3-002`)

- **Phạm vi file của `#10`:** Chỉ chỉnh sửa [VisualDirection.md](VisualDirection.md) và bổ sung 5 ảnh chụp thực tế tại `Docs/ArtDirection/VisualDirectionComparison/` (`SchoolCourtyard_Greybox_SceneView.jpg`, `DaLatSlope_Greybox_SceneView.jpg`, `LanGarden_Greybox_SceneView.jpg`, `TheatreBackstage_Greybox_SceneView.jpg`, `Office_Greybox_GameView.jpg` — đặt tên theo địa điểm và chế độ chụp, tuân thủ [NamingConvention.md](../Technical/NamingConvention.md)). Tiêu đề tài liệu đã được chuẩn hóa về **`Visual Direction — CON RỐI`** (thay cho tiêu đề cũ `# Art Bible — Cinematic Realism` dễ nhầm với [PhotorealisticArtBible.md](PhotorealisticArtBible.md) thuộc `#17`; không dùng mã `A01` làm tên production).
- **Mapping đổi tên trong phạm vi `#10`:** **Không phát hiện tên asset/code cần sửa** trong phạm vi tài liệu này (`Docs/ArtDirection/VisualDirection.md` và 5 ảnh tại `Docs/ArtDirection/VisualDirectionComparison/`); không chạm `Assets/`, `.meta`, `Investigation.unity`, `Packages/`, `ProjectSettings/` hay `URP`.
- **Tên thử nghiệm phát hiện khi đọc `Investigation.unity`** (chỉ ghi nhận để chuyển đúng owner, **không** tự ý đổi tên trong `#10`): `Mau_coat_TEST_ONLY` (chuyển `#57`/`#58`), `school_Peach_Plaster_False`, `slope_Rust_Fence_False` (chuyển `#88`/`#89` & `#16`).
- **Giới hạn kiểm thử (`NOT RUN`):** Phần chụp ảnh greybox đối chiếu baseline từ Unity `6000.6.2f1` đã thực hiện (`4 Scene View` + `1 Game View` Play Mode ở cấu hình mặc định); phần **chụp ảnh đối chiếu sau nâng cấp art**, **đo FPS/GPU/memory** (`#95`) và **kiểm tra Edit/Play/missing reference sau khi chỉnh prefab/scene** vẫn giữ trạng thái **`NOT RUN`** và thực hiện ở các Issue tương ứng (`#54`, `#55`, `#88`–`#91`, `#95`, `#97`–`#100`).

### Tiêu chuẩn nghiệm thu chuyển tiếp sang `#11`, `#17`, `#33`
- Ảnh so sánh trước/sau cùng góc camera và exposure (khi bắt đầu dựng mẫu `#54`/`#55`).
- Phân biệt rõ silhouette các mẫu vật chứng ở cỡ nhỏ và có ít nhất 2 khác biệt nhìn thấy được giữa các cặp mẫu gần giống khi xem cận.
- Không tăng độ tối hoặc thêm sương dày để che khuyết điểm greybox; giữ nguyên canon GDD v3.7, rubric, observation ID và các khóa hiện hành.
