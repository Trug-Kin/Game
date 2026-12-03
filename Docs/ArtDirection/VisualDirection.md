# Visual Direction — CON RỐI

Căn cứ: GDD v3.7 §10.1–10.8. Cập nhật 03/12/2026 theo `#10` (`P3-002`).  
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
| **5. Chụp đối chiếu hình ảnh (`Screenshot` Play Mode)** | Ảnh trước/sau cùng góc camera, exposure và resolution URP giữa greybox và mẫu nâng cấp | Đã mở kiểm compile trên Editor `6000.6.2f1`, **chưa chụp bộ ảnh đối chiếu góc camera runtime** (`NOT RUN` ở bước tài liệu) | Thực hiện khi bắt đầu mẫu vertical slice (`#54`/`#55`/`#97`) trên cùng camera chuẩn |

---

## 4. Quy chuẩn đặt tên & Phạm vi nghiệm thu (`#10` / `P3-002`)

- **Phạm vi file của `#10`:** Chỉ chỉnh sửa [VisualDirection.md](VisualDirection.md). Tiêu đề tài liệu đã được chuẩn hóa về **`Visual Direction — CON RỐI`** (thay cho tiêu đề cũ `# Art Bible — Cinematic Realism` dễ nhầm với [PhotorealisticArtBible.md](PhotorealisticArtBible.md) thuộc `#17`; không dùng mã `A01` làm tên production).
- **Mapping đổi tên trong phạm vi `#10`:** **Không phát hiện tên asset/code cần sửa** trong phạm vi tài liệu này (`Docs/ArtDirection/VisualDirection.md`); không chạm `Assets/`, `.meta`, `Investigation.unity`, `Packages/`, `ProjectSettings/` hay `URP`.
- **Tên thử nghiệm phát hiện khi đọc `Investigation.unity`** (chỉ ghi nhận để chuyển đúng owner, **không** tự ý đổi tên trong `#10`): `Mau_coat_TEST_ONLY` (chuyển `#57`/`#58`), `school_Peach_Plaster_False`, `slope_Rust_Fence_False` (chuyển `#88`/`#89` & `#16`).
- **Giới hạn kiểm thử (`NOT RUN`):** Đây là nhiệm vụ tài liệu & đối chiếu reference (`Visual Direction`); phần chụp screenshot đối chiếu runtime trong Play Mode, kiểm Edit/Play/missing reference khi thay đổi prefab/scene được ghi nhận là **`NOT RUN`** và sẽ chạy ở các Issue dựng môi trường/lighting tương ứng (`#54`, `#55`, `#97`–`#100`).

### Tiêu chuẩn nghiệm thu chuyển tiếp sang `#11`, `#17`, `#33`
- Ảnh so sánh trước/sau cùng góc camera và exposure (khi bắt đầu dựng mẫu `#54`/`#55`).
- Phân biệt rõ silhouette các mẫu vật chứng ở cỡ nhỏ và có ít nhất 2 khác biệt nhìn thấy được giữa các cặp mẫu gần giống khi xem cận.
- Không tăng độ tối hoặc thêm sương dày để che khuyết điểm greybox; giữ nguyên canon GDD v3.7, rubric, observation ID và các khóa hiện hành.
