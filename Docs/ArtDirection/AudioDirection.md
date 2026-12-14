# Audio Direction & Specification — CON RỐI

Căn cứ: GDD v3.7 §10.6, [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md), [IntegrationGuide.md](../Technical/IntegrationGuide.md), [NamingConvention.md](../Technical/NamingConvention.md), [TaskDependencies.md](../Production/TaskDependencies.md).
Cập nhật: 04/12/2026 theo Issue `#9` (`P2-002` — bản draft `b39446b`) & xử lý review **PR `#128`** trên nền `origin/main` `294f59d`.
Owner thực hiện: **MeDoon33** (UI/UX, Narrative, Audio). Phối hợp review `/Docs/ArtDirection/`: **anvodangiu**. Người duy nhất quyết định nghiệm thu & merge `main`: **Trug-Kin** (`GitWorkflow.md`).

> **Ranh giới phạm vi & Trạng thái `#9`:** Mục 1–9 là sản phẩm định hướng thiết kế của Issue `#9` (commit nền `b39446b`, hiện giữ **OPEN/PARTIAL**, thuộc scope kiểm trong **PR `#128`** cùng `#32`). Không mô tả tính năng âm thanh chưa triển khai (`AudioMixer`, `AudioSource`, sink, Phone `S-05`, Dialogue voice) là đã hoạt động trong runtime. Mục 10–16 là sản phẩm Cue Sheet thuộc `#32`.

---

## 1. Kiểm tra hiện trạng & Phân loại baseline (`origin/main` `294f59d`)

Đối chiếu `Docs/ArtDirection/AudioDirection.md`, `AssetLicenseManifest.md`, `IntegrationGuide.md` (`#13`/`#18`), `Investigation.unity` và `13` file `.wav` đang tracked trong `Assets/` (kèm `0` `.mixer`, `0` `AudioSource`, `2` `AudioListener` tại `L210170` & `L909960`):

| Nhóm nội dung | Phân loại | Hiện trạng quan sát được & Quyết định xử lý |
|---|---|---|
| Nguyên tắc chân thực, tiết chế khoảng lặng, không horror stinger | **KEEP** | Giữ nguyên theo GDD v3.7 §10.6: âm thanh hỗ trợ cảm nhận vật liệu/không gian/thao tác, không dọa dẫm và không là nguồn đáp án |
| Nhánh bus `Master → Music / Ambience / SFX / Dialogue / UI` & cue mẫu | **KEEP** | Giữ cấu trúc bus nền làm khung mở rộng chi tiết priority, ducking và dB khởi tạo (không tự tạo `.mixer` trong `#9`) |
| Thông số kỹ thuật & kiểm kê asset hiện có | **IMPROVE** | Bổ sung kiểm kê thực tế 13 WAV trong repo (11/13 đang ở `22050 Hz 16-bit Mono`, cần nâng chuẩn GDD `48 kHz 24-bit`), đánh dấu rõ các clip cũ vi phạm GDD (`Drone.wav`, `Đồng hồ lớp.wav`) và 5 WAV `EXCLUDED` |
| Phân loại đủ 7 nhóm, phân tách âm mô hình T9 vs hiện trường, 2D/3D spatial/distance/loop/timing, license policy, danh sách callback cần N1, kiểm nghe thực tế | **MISSING** | Bổ sung đầy đủ ở các mục bên dưới để bàn giao trực tiếp sang `#32` và `#42`–`#48` |

---

## 2. Phân loại 7 nhóm âm thanh & Vai trò điều tra

| Nhóm âm thanh | Vai trò chính trong game | Kênh / Định dạng mục tiêu | Giới hạn bắt buộc theo GDD v3.7 |
|---|---|---|---|
| **1. Ambience** | Tạo bầu không khí Đà Lạt lạnh ẩm theo từng khu (`Xưởng`, `Hồ/Cầu`, `Chợ`, `Trường`, `Dốc/Nhà Tùng`, `Văn phòng`, `Homestay/Ga`), định hướng không gian | Stereo (`2D/2D+Zone`) hoặc bed 3D điểm nguồn ngoài trời, `48 kHz 24-bit` | Xưởng yên tĩnh hơn các khu ngoài trời; **không** dùng drone kinh dị (`Drone.wav`) hoặc tiếng đồng hồ tích tắc (`Đồng hồ lớp.wav`) |
| **2. Foley** | Cảm nhận chất liệu thật khi nhân vật bước trên bề mặt (`gỗ`, `xi măng`, `đất ẩm`, `đá ga`) và tiếp xúc quần áo/vật dụng | Mono `3D`, `48 kHz 24-bit` | Đồng bộ đúng vật liệu bề mặt (không phát bước gỗ trên nền bê tông); dùng làm cảm nhận hiện trường, không tiết lộ dấu vết |
| **3. Interaction SFX** | Phản hồi thao tác cầm, xoay, phóng, đặt vật chứng (`vải`, `giấy`, `giày`, `hộp đinh`, `cửa`, `điện thoại`) | Mono `3D` (tại điểm vật) hoặc `2D gần` khi ở màn Inspection | **Không** cấp observation bằng âm thanh; mọi chi tiết phải đọc được bằng hình và chữ |
| **4. Mechanism SFX** | Thể hiện trạng thái vật lý của từng bộ phận trên bàn cơ cấu `T9` (`dây D`, `chốt C`, `lan can L`, `móc M`, `vật chèn`) | Mono `2D/3D gần` gắn với góc nhìn bàn cơ cấu | Mỗi trạng thái 1 sắc thái nghe riêng phân biệt được + có chỉ báo hình tương đương; âm `L hồi` khớp đúng thời lượng hồi hữu hạn |
| **5. Music** | Tiết chế, giàu tính hoài niệm Đà Lạt xưa (guitar mộc, piano nhẹ, bộ gõ gỗ); dùng ở văn phòng, chuyển khu và kết thúc | Stereo `2D`, `48 kHz 24-bit` | **Không** phát nhạc căng/rượt đuổi ở xưởng; **không** đổi motif thưởng/phạt theo đúng-sai minigame; 3 ending giữ sắc thái trung thực (`C` nhẹ nhõm, `A-treo` lửng, `A-sai` nặng không giễu) |
| **6. Dialogue** | Thoại nhân vật khi hỏi đáp hoặc gọi điện thoại (nếu sản xuất voice ở bản sau) | Mono `3D` (gần NPC) hoặc `2D` (thoại điện thoại có filter nhẹ) | Bản đầu **bắt buộc có phụ đề tiếng Việt đầy đủ**; cụm tiếng Anh như `STAND BY` đọc rõ có chú giải; không chứa thông tin chỉ có trong âm thanh |
| **7. UI SFX** | Phản hồi thao tác mở/lật trang sổ tay, chuyển tab, focus, gắn căn cứ, xác nhận đóng/mở điện thoại | Mono/Stereo `2D`, `48 kHz 24-bit` | Âm "ghép được" và "không ghép được" phải **trung tính** (cùng họ giấy/mực/chốt nhẹ), **tuyệt đối không** làm tiếng chuông thưởng / buzzer phạt kiểu game show |

---

## 3. Phân biệt Âm thanh Mô hình (`T9`) vs Âm thanh Hiện trường thật

Theo GDD v3.7 §10.6, game **tuyệt đối không** phát lại âm thanh của cú ngã thật như chứng cứ. Mọi âm thanh ở bàn cơ cấu (`T9`) là âm thanh của **bộ mô hình kiểm giả thuyết**, phải tách biệt hoàn toàn với âm thanh kiến trúc xưởng thật:

| Tiêu chí tách biệt | Âm thanh Mô hình (`T9` Mechanism Board) | Âm thanh Hiện trường thật (Xưởng / Vật chứng) |
|---|---|---|
| **Bản chất vật lý** | Vật liệu nhỏ, gọn, cơ khí nhẹ (dây mảnh, chốt lò xo nhỏ, thanh gỗ mô hình, đòn bẩy nhẹ) | Vật liệu công trình/đạo cụ kích thước thật (gỗ xà nặng, bản lề sắt rỉ, dây thừng lớn, sàn gỗ chịu tải) |
| **Âm sắc & Reverb** | Gần tai, khô (`Dry`, không dội vang phòng lớn), dải trung–cao rõ để tách bạch từng trạng thái | Có độ vang/hấp thụ tự nhiên của không gian xưởng gỗ ẩm (`Wet nhẹ`), dải trầm ấm và tự nhiên |
| **Ý nghĩa điều tra** | Minh họa **luật nhân quả giả thuyết** do người chơi bật/tắt công tắc; không đại diện cho bản ghi âm vụ án | Phản hồi tương tác vật thể hiện có trong thế giới game khi Khang chạm/soi/di chuyển |
| **Quy tắc chống nhầm lẫn** | Luôn đi kèm chữ mô tả trạng thái trên bảng `T9`; âm báo trung tính không gợi người kéo | Không phát âm tiếng ngã, tiếng la hét hay âm tái hiện khoảnh khắc ông Tư rơi |

### Bảng 6 trạng thái âm thanh bắt buộc của Cơ cấu (`T9`)

| Trạng thái cơ cấu | Sắc thái âm mục tiêu (Mô hình) | Đồng bộ hình & thời gian |
|---|---|---|
| **D căng** | Tiếng dây kéo căng có độ rít nhẹ tăng dần ngắn | Đồng bộ khi bật công tắc giữ D / gắn móc M |
| **C nhả** | Tiếng chốt kim loại mảnh bật nhả ngắn, hơi cao | Kích hoạt đúng frame chốt `C` tách khỏi ngàm |
| **L mở** | Tiếng bản lề nhỏ và cánh mô hình xoay mở có tải | Kích hoạt khi có lực đẩy và `C` đã nhả |
| **L hồi** | Tiếng lò xo/đối trọng kéo cánh `L` hồi về từ từ | **Thời lượng clip/loop phải khớp chính xác thời gian hồi hữu hạn hiển thị** |
| **C cài** | Tiếng "cạch" thấp và đục hơn rõ rệt so với tiếng `C nhả` | Kích hoạt đúng khoảnh khắc `L` đóng hẳn và `D` chùng để `C` sập chốt |
| **Dựa khi chốt cài** | Tiếng gỗ chịu lực cọt kẹt nhẹ bị giữ lại, **không** có tiếng chốt bật | Phản hồi khi có lực dựa vào `L` nhưng `D` vẫn chùng (`C` vẫn đang cài) |

---

## 4. Kiến trúc Routing Mixer, Độ ưu tiên & Độ rõ hội thoại

Toàn bộ phần dựng `AudioMixer` asset sẽ thực hiện ở `#42` (`P2-020`), tuân theo sơ đồ bus và bảng ưu tiên dưới đây (không dùng middleware ngoài phạm vi Unity Audio trừ khi có quyết định riêng):

```text
Master (Target tổng: ~ -16 LUFS, True Peak <= -1.5 dBFS)
├── Dialogue          [Priority 1 — Cao nhất | Không bị duck]
├── UI                [Priority 2 — Hoạt động cả khi Pause]
├── SFX_Mechanism     [Priority 3 — Rõ nét trong màn T9]
├── SFX_Interaction   [Priority 3 — Foley xoay/soi/chọn vật]
├── SFX_Foley         [Priority 4 — Bước chân/vật lý world]
├── Ambience          [Priority 5 — Nền khu vực 3D/Stereo]
└── Music             [Priority 6 — Thấp nhất, tiết chế]
```

### Quy tắc Ducking & Pause (Thông số khởi tạo chờ kiểm nghe ở `#42`)

| Ngữ cảnh kích hoạt | Bus ưu tiên | Bus bị hạ (Duck) | Mức giảm khởi tạo | Attack / Release |
|---|---|---|---|---|
| **Có Dialogue / Phone Call** | `Dialogue` | `Ambience` / `Music` / `SFX_Foley` | `-6 đến -9 dB` (`Ambience`), `-8 đến -12 dB` (`Music`) | `120 ms` / `450 ms` |
| **Đang soi vật chứng (`Inspection` / `T4`–`T5`)** | `SFX_Interaction`, `UI` | `Ambience`, `Music` | `-4 đến -6 dB` | `150 ms` / `350 ms` |
| **Đang mở bàn cơ cấu (`T9`)** | `SFX_Mechanism` | `Ambience` (xưởng), `Music` | `-6 dB` (`Ambience`), Mute/hạ sâu `Music` | `150 ms` / `350 ms` |
| **Pause Game (`Esc`)** | `UI` (`0 dB`) | `SFX_Mechanism`, `SFX_Foley`, `Ambience`, `Music` | Dừng/Pause `SFX_Mechanism` & `Foley`; hạ `Ambience`/`Music` `-12 dB` hoặc pause theo setting | `80 ms` / `200 ms` |

- **Audio Settings cho người chơi (`#21` / `#42`):** Thanh trượt độc lập tối thiểu cho `Master`, `Music`, `Ambience`, `SFX` (gồm Mechanism/Interaction/Foley), `Dialogue` và `UI`; cộng thêm công tắc bật/tắt **Chú thích âm thanh (Audio Captions)** cho cả âm cơ cấu và âm vật chứng quan trọng.

---

## 5. Đặc tả 2D / 3D, Không gian, Khoảng cách, Loop & Timing

| Nhóm / Nguồn phát | Không gian (`SpatialBlend`) | Rolloff & Khoảng cách (`Min–Max`) | Loop & Crossfade | Timing & Cooldown chống spam |
|---|---|---|---|---|
| **UI SFX** (`sổ tay`, `nút`, `tab`, `gắn căn cứ`) | `0.0` (2D hoàn toàn) | N/A | One-shot | Cooldown tối thiểu `80–120 ms` cùng loại nút; phát ngay `0 ms` khi bấm |
| **Music** | `0.0` (2D hoàn toàn) | N/A | Loop sạch hoặc one-shot ending | Fade in/out chuyển khu `1.0–2.0 s`; **không** cắt cụt đột ngột |
| **Dialogue (trực tiếp NPC)** | `0.85–1.0` (3D tại đầu NPC) | `Logarithmic`, `Min 1.5 m`, `Max 10 m`, `Doppler = 0` | One-shot theo câu | Dừng ngay lập tức khi skip/đóng hội thoại |
| **Dialogue (điện thoại)** | `0.0` (2D) | N/A | One-shot | Dừng/cắt sạch khi cúp máy (`Cancel`/`Close`) |
| **Ambience Bed (khu vực)** | `0.0` (2D theo Zone) hoặc `0.3–0.6` với điểm gió/nước | Với điểm phát 3D (hồ, xe dốc xa): `Min 4 m`, `Max 35–60 m` | Loop `>= 30–60 s`, crossfade biên `300–500 ms` không click | Fade chuyển giữa các khu `1.0–1.5 s` |
| **Foley (bước chân)** | `1.0` (3D tại chân Player) | `Linear/Logarithmic`, `Min 0.5 m`, `Max 6 m`, `Doppler = 0` | One-shot đa biến thể (`>= 3` biến thể/vật liệu) | Theo nhịp bước di chuyển thực tế; không lặp dồn khi đứng sát tường |
| **Interaction SFX (xoay/đặt vật)** | `0.0` (khi soi 2D/UI) hoặc `1.0` (khi tương tác trực tiếp trong phòng) | `Min 0.5 m`, `Max 5 m` | One-shot | Cooldown `120–180 ms` khi xoay liên tục để tránh rè |
| **Mechanism SFX (`T9`)** | `0.0` (UI 2D bàn cơ cấu) hoặc `0.7` (nếu có nguồn 3D mô hình trước mặt) | `Min 0.8 m`, `Max 4 m` | One-shot trừ `L hồi` | `L hồi` chạy khớp đúng duration mô phỏng; Pause phải pause ngay tiếng đang chạy |

---

## 6. Kiểm kê tài nguyên hiện có & Chính sách License / Nguồn hợp pháp

### 6.1. Kiểm kê thực tế 13 file `.wav` đang tracked trên `origin/main` (`294f59d`)

Đọc trực tiếp header WAV + SHA-256 trong `Assets/` (`audit_wavs.py`) và đối chiếu `AssetLicenseManifest.md` (`0` `.mixer` trong repo):

| Đường dẫn hiện tại | Size (`B`) & `SHA-256` (16 đầu + đuôi) | Thông số tín hiệu đo thực tế (`0` clip) | Trạng thái License (`AssetLicenseManifest`) | Đánh giá dùng cho `#32`, `#42`–`#46` |
|---|---|---|---|---|
| `Assets/Art/Environment/JourneyV40/PageTurn.wav` | `62.444` · `be5026af9f9c5f3d...99257bcde8e` | `48000 Hz`, `16-bit`, Mono, `0.650 s`, peak `-5.0 dBFS`, rms `-22.1 dBFS` | `CLEARED` (project procedural) | Tạm dùng cho lật trang UI (`UI_03`); nâng 24-bit nếu thu lại |
| `Assets/Art/Environment/JourneyV40/Receiver.wav` | `23.084` · `7bac5b0ac5de1de9...6979cb22e9781` | `48000 Hz`, `16-bit`, Mono, `0.240 s`, peak `-12.1 dBFS`, rms `-30.8 dBFS` | `CLEARED` (project procedural) | Tạm giữ ở prototype; dùng cho UI Phone `S-05` (`PLANNED`) sau kiểm nghe |
| `Assets/Art/Gameplay/LakeR37/Close.wav` | `5.776` · `e54931663b4cdc37...b8fa440109bfb9` | `22050 Hz`, `16-bit`, Mono, `0.130 s`, peak `-26.4 dBFS`, rms `-41.4 dBFS` | `CLEARED` (project procedural) | `22.05 kHz` nhỏ/thấp; thay chuẩn `48 kHz 24-bit` ở `#42` |
| `Assets/Art/Gameplay/LakeR37/Paper.wav` | `10.186` · `5de1fdca39143ddc...84620ec8a8e28` | `22050 Hz`, `16-bit`, Mono, `0.230 s`, peak `-26.6 dBFS`, rms `-40.7 dBFS` | `CLEARED` (project procedural) | `22.05 kHz` nhỏ/thấp; thay foley giấy `48 kHz 24-bit` (`INT_01`) |
| `Assets/Art/Gameplay/LakeR37/Place.wav` | `7.100` · `5df822ddd29bb5ea...ea68edb540eb7` | `22050 Hz`, `16-bit`, Mono, `0.160 s`, peak `-25.5 dBFS`, rms `-41.9 dBFS` | `CLEARED` (project procedural) | `22.05 kHz` nhỏ/thấp; nâng cấp ở `#44` (`INT_07`) |
| `Assets/ConRoiGame/Audio/Chợ vắng.wav` | `176.444` · `0af2bf68c3fed898...bb5cfdf89acdf` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-32.1 dBFS`, rms `-38.4 dBFS` | `CLEARED` (project procedural) | Chưa đạt Stereo `>= 30 s` @ `48 kHz` — thay thế ở `#45` (`AMB_04`) |
| `Assets/ConRoiGame/Audio/Gió mặt hồ.wav` | `176.444` · `484b9d759bcad3fd...c4897db9d708eb` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-32.1 dBFS`, rms `-38.4 dBFS` | `CLEARED` (project procedural) | Như trên — thay thế ở `#45` (`AMB_03`) |
| `Assets/ConRoiGame/Audio/Gió trên dốc.wav` | `176.444` · `e47930336182caba...86372b249c012` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-32.1 dBFS`, rms `-38.4 dBFS` | `CLEARED` (project procedural) | Như trên — thay thế ở `#45` (`AMB_06`) |
| `Assets/ConRoiGame/Audio/Phòng trọ.wav` | `176.444` · `f18867b8ec5883a1...65ed1242b92` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-35.4 dBFS`, rms `-39.4 dBFS` | `CLEARED` (project procedural) | Như trên — thay thế ở `#45` (`AMB_09`) |
| `Assets/ConRoiGame/Audio/Gỗ va.wav` | `3.570` · `a0a88ad761fe2da7...2764aeb0206e8a` | `22050 Hz`, `16-bit`, Mono, `0.080 s`, peak `-17.7 dBFS`, rms `-30.3 dBFS` | `CLEARED` (project procedural) | Đổi tên không dấu (`WoodDoorInteract.wav`) & nâng `48 kHz` ở `#44` (`FOL_04`) |
| `Assets/ConRoiGame/Audio/Thông báo.wav` | `7.098` · `2eb75e627b801d3a...5b0721bec8d1416` | `22050 Hz`, `16-bit`, Mono, `0.160 s`, peak `-22.1 dBFS`, rms `-36.3 dBFS` | `CLEARED` (project procedural) | Đổi tên không dấu (`UI_SystemNotice.wav`) & nâng `48 kHz` (`UI_07`) |
| `Assets/ConRoiGame/Audio/Drone.wav` | `176.444` · `bce5a45b18bbfab0...0f63c56c76177` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-31.3 dBFS`, rms `-35.4 dBFS` | `CLEARED` (legacy) | **REJECTED CANON:** Gắn hướng siêu nhiên cũ; **CẤM dùng** ở GDD v3.7 |
| `Assets/ConRoiGame/Audio/Đồng hồ lớp.wav` | `176.444` · `52bc8ca0abc43ab1...b5e9b0a108ad` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-32.1 dBFS`, rms `-38.4 dBFS` | `CLEARED` (legacy) | **REJECTED CANON:** Tiếng tích tắc vi phạm GDD §10.6; **CẤM dùng** |

- **5 file legacy đã bị loại khỏi baseline (`EXCLUDED`, `UNKNOWN nguồn`):** `V39_Step.wav`, `V39_Wire.wav`, `PaperRustle.wav`, `ParcelCloth.wav`, `Watering.wav` không tồn tại trong repo public và **tuyệt đối không** đưa lại vào game nếu không thay thế bằng bản thu/tạo hợp pháp mới.

### 6.2. Chính sách License & Nguồn tài nguyên đề xuất cho `#32`, `#43`–`#48`

1. **Nguồn ưu tiên #1 — Tự thu hiện trường (Field Recording) & Foley nội bộ:**
   - Tự thu tại nhà/xưởng/ngoài trời (tiếng lật giấy, gấp vải, gõ gỗ, kéo dây thừng, chốt kim loại, bước chân trên gỗ/xi măng, môi trường yên tĩnh) ở `48 kHz 24-bit WAV`. Quyền sở hữu thuộc hoàn toàn về nhóm (`Project-authored`), không vướng ràng buộc chia sẻ bên thứ ba.
   - Ghi chú an toàn: Nếu có tiếng người nói rõ trong bản ghi ngoài trời hoặc lồng tiếng nhân vật, phải có sự đồng ý rõ ràng của người tham gia (không thu lén giọng người ngoài).
2. **Nguồn ưu tiên #2 — Tổng hợp âm thanh sạch nội bộ (Procedural/DAW Synthesis):**
   - Dùng cho UI SFX trung tính hoặc lớp nền thử nghiệm khi chưa thu được đủ foley cơ cấu, xuất chuẩn `48 kHz 24-bit` và lưu rõ recipe/thông số tạo.
3. **Nguồn ưu tiên #3 — Kho âm thanh miễn phí có License minh bạch (`CC0 1.0` hoặc `CC BY 4.0`):**
   - Chỉ sử dụng các clip có license **`CC0 1.0` (Public Domain)** hoặc **`CC BY 4.0`** (được phép phân phối lại trong repo public phi thương mại/game miễn phí kèm ghi attribution). Nguồn khuyến nghị kiểm lọc kỹ từng file: **Freesound.org** (bật bộ lọc riêng `CC0`), **OpenGameArt.org** (lọc `CC0`), hoặc **Sonniss GameAudioGDC** (chỉ sau khi đối chiếu kỹ điều khoản phân phối source trên GitHub public).
   - **CẤM TUYỆT ĐỐI:** Clip gắn `CC BY-NC` (nếu xung đột điều khoản repo/nhận tài nguyên), `CC BY-ND` (cấm cắt ghép/loop), `Sampling+`, âm thanh cắt từ YouTube/phim/game khác, và voice AI clone giọng người thật không phép.
4. **Quy tắc kiểm soát dung lượng & ghi sổ trước khi nhập `Assets/`:**
   - Giữ **Git LFS Budget $0**: ưu tiên giữ clip ngắn gọn (`ambience 30–60 s` loop sạch thay vì file dài hàng trăm MB), nén phù hợp trong import settings Unity (`Vorbis` cho ambience/music, `ADPCM`/`PCM` cho SFX ngắn).
   - Mọi clip mới nhập vào repo phải ghi rõ `File Path | Nguồn URL/Tự thu | Tác giả | License | Attribution | Ngày kiểm` vào `Docs/Production/AssetLicenseManifest.md` và Cue Sheet `#32`.

---

## 7. Kết quả kiểm tra tín hiệu WAV & Giới hạn `NOT RUN`

- **Kiểm tra header & phân tích tín hiệu (`PASS` — chỉ đọc file, KHÔNG thay thế nghe thử):** Quét `Assets/` tại `origin/main 294f59d` xác nhận `13` `.wav` tracked (`2` file `48000 Hz`, `11` file `22050 Hz`, `0` sample clip ở `+/-32767`), `0` `.mixer`, `0` `AudioSource` và `2` `AudioListener` trong `Investigation.unity` (`L210170`, `L909960`).
- **`AUDIO LISTENING: NOT RUN` & `UNITY AUDIO BINDING: NOT RUN`:** Môi trường hiện tại không phát/nghe âm thanh thực tế, chưa có `.mixer` (`#42`) và chưa có audio sink/consumer trong `Investigation.unity`. Tuyệt đối không suy diễn kiểm metadata hay waveform thành nghe thử đạt chuẩn.
  - **Kế hoạch kiểm nghe ở `#42`–`#48`:** Nghe đối chiếu trên cả **tai nghe** và **loa ngoài** (ghi rõ model thiết bị), kiểm indoor/outdoor/transition, gần–xa–quay đầu, dialogue khi có ambience/music, pause/modal/skip, volume `0%–100%` và tắt/bật chú thích chữ.

---

## 8. Danh sách dữ liệu & Callback thật vs Đề xuất (`#13`/`#15`/`#42`–`#45`) + Bàn giao `#9`

### 8.1. Phân loại API theo mã nguồn `origin/main` (`294f59d`, nhận `#13` `5addd571`)

> **Quy tắc minh bạch:** Phân biệt rành ròi: **`IMPLEMENTED`** (đã có trong C# `main`), **`CONTRACTED`** (đã có event/API ở `#13` nhưng chưa có audio consumer), **`PLANNED / PROPOSED`** (chưa tồn tại trong C#, tuyệt đối không gán Inspector theo tên giả).

| Hệ thống / Component | API thật có trên `origin/main` (`294f59d`) | Phân loại & Phần còn thiếu (`PLANNED` / `PROPOSED`) cho Audio |
|---|---|---|
| **Audio Listener & Scene** | `Investigation.unity`: `2` `AudioListener` (`L210170`, `L909960`), `0` `AudioSource`, `0` `.mixer` | **`PLANNED` (`#42`):** Chốt **1 `AudioListener` active**, dựng `.mixer` & prefab audio; `#15` Player build hiện còn FAIL missing scripts |
| **Khu vực, Pause, Modal (`GameplaySessionHost`)** | `Assets/_Game/Scripts/Gameplay/GameplaySessionHost.cs` (`L21–36`): **`LocationChanged`** (`UnityEvent<string>`), **`PauseChanged`** (`UnityEvent<bool>`), **`ModalChanged`** (`UnityEvent<FullCaseModal>`), **`CursorContextChanged`** (`Action<bool>`), **`InteractionCompleted`** (`Action<InteractionTarget, FullActionResult>`), và `FullInvestigationRuntime.Changed` (`event Action`, `L14`). *(Lưu ý: tên cũ viết trong bản nháp là `OnLocationChanged`/`OnPauseChanged`/`OnModalChanged` — nay chuẩn theo tên thật của `#13`)* | **`CONTRACTED` (0 persistent audio consumer):** Cần dựng audio sink/listener ở `#42`–`#45`; không tự giả định sink đang chạy |
| **Tương tác & Footstep Player** | `InteractionTarget` (`Assets/_Game/Scripts/Gameplay/InteractionTarget.cs`), `GameplaySessionHost.InteractionCompleted` | **`PLANNED` (`#44`/`#45`):** Chưa có surface material tag (`Wood`/`Concrete`/`Soil`) trên collider; chưa có callback bắt đầu/kết thúc inspect vật 3D (`#24`/`#15`) |
| **Puppet Comparison (`T4`)** | `Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs`: **`ValidatedMatch`** (`UnityEvent`, `L39`) — **`IMPLEMENTED`**; nút UI gắn persistent `OnClick` | **`CONTRACTED / PARTIAL`:** `ValidatedMatch` chưa gắn audio; callback đổi từng thẻ (`CycleCard`/`Cord`/`Label`) chưa tách event riêng (có thể nối qua `Button.OnClick` khi dựng prefab `#27`) |
| **Physical Evidence (`T5`)** | `Assets/_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs`: có **`IsFabricMode`** (`L62`), **`ToggleMode()`** (`L134`), **`Rotate()`** (`L144`), **`Zoom()`** (`L145`), **`Place()`** (`L152`), `Fabric`/`Shoe` (`L51`). **Không có `UnityEvent` audio nào** | **`PROPOSED` (`#44`/N1):** Các tên `OnModeToggled`, `OnRotated`, `OnZoomed`, `OnPlaced`, `OnComparisonAttempted` đều là **đề xuất chưa tồn tại trong C#** (`FabricMode`/`ShoeMode` chỉ là pseudocode cho `IsFabricMode`) |
| **Mechanism Board (`T9`)** | `Assets/_Game/Scripts/Investigation/Runtime/MechanismSimulation.cs`: **`FrameAdvanced`** (`event Action<T9Frame>`, `L50`) và **`ReadCurrentFrame()`** (`L51`) — **`IMPLEMENTED`**; theo `IntegrationGuide.md` L108 **không có `OnGateReturnStarted(duration)`** | **`CONTRACTED` (0 audio consumer):** Audio consumer `#44` phải đọc snapshot đầu và derive edge `rope`/`hook`/`latched`/`contact`/`angle` từ `FrameAdvanced` (không gán `OnTensionChanged` hay `OnGateReturnStarted` vì các method đó **không tồn tại**); `MechanismBoardUI` vẫn còn `UNITY_EDITOR` (`#15`) |
| **Phone (`S-05`) / `Media` / Dialogue / Journal** | `InvestigationPresentationAdapter.cs` L141: `Command("Media")` chuyển `Session.page = "T10"` ở `FullCaseModal.Reconstruction` (**không phải** điện thoại). `phone` hiện chỉ là world inspect `FullCaseModal.Inspect` tại `office`/`workshop`, đóng bằng `Esc`. `P` mở `FullCaseModal.Inspect` | **`PLANNED` (`#23`/`#44`/`#47`/`#82`):** Chưa có UI Phone `S-05` 3 chức năng (chú ý `#7` `PR #141` cũng đang OPEN), chưa có `OnPhoneOpened`/`Closed`, chưa có `OnDialogueLineStarted`/`Ended` |

### 8.2. Điều kiện bàn giao cho `#32` (`Audio Cue Sheet`) & `#42`–`#48`
- **Sang `#32` (Cue Sheet):** Bổ sung đầy đủ cột `Cue ID chuẩn hóa` (theo `NamingConvention.md`), `Nhóm bus`, `2D/3D + Min/Max Distance`, `Clip Path`, `Nguồn/License`, `Visual/Caption đi kèm`, `Callback cần nối từ N1`, `Trạng thái kiểm nghe`. Tách riêng danh sách thay thế 4 file ambience `22050 Hz` và loại bỏ `Drone.wav` / `Đồng hồ lớp.wav`.
- **Sang `#42`–`#48`:** Chỉ tạo `AudioMixer` asset và gắn `AudioSource` thủ công trong Unity Editor sau khi `#32` chốt Cue Sheet và N1 mở contract/path ở `#3`/`#13`. Không tự ý sửa `Investigation.unity` nếu chưa nhận lock hoặc điều phối từ N1.

---

## 9. Quy chuẩn đặt tên, Ownership & Trạng thái bàn giao `#9` (`P2-002`)

- **Phạm vi file đã sửa trong `#9`:** Chỉ chỉnh sửa `Docs/ArtDirection/AudioDirection.md` (đúng lock file của MeDoon33). Không chỉnh sửa `Assets/`, `.meta`, `.wav`, `Investigation.unity`, script C#, `Packages/` hay `ProjectSettings/`.
- **Naming Audit trong phạm vi `#9`:**
  - Tiêu đề tài liệu chuẩn hóa từ `Audio Direction và Cue Sheet` thành `Audio Direction & Specification — CON RỐI` (phân biệt rõ với Issue `#32` Audio Cue Sheet; không dùng mã `S01` làm tên production).
  - Ghi nhận các tên WAV tiếng Việt có dấu/khoảng trắng đang có trong `Assets/ConRoiGame/Audio/` (`Chợ vắng.wav`, `Gió mặt hồ.wav`, `Gió trên dốc.wav`, `Gỗ va.wav`, `Phòng trọ.wav`, `Thông báo.wav`, `Drone.wav`, `Đồng hồ lớp.wav`) để chuyển sang `#32`/`#43`–`#46` chuẩn hóa tên theo chức năng/nội dung thật (ví dụ `WoodKnock.wav`, `PhoneNotification.wav`, `XuanHuongLakeAmbience.wav`) khi thay bằng nguồn `48 kHz 24-bit`; **không** đổi tên `.wav` trong `#9` để bảo toàn `.meta`/GUID.
- **Trạng thái thực tế `#9` (`OPEN / PARTIAL`, `Related to #9`):** Bản định hướng nền từ commit `b39446b` được giữ và cập nhật đồng bộ API thật (`294f59d`) + kiểm kê SHA-256 WAV trong cùng **PR `#128`**; **Audio Listening & Unity Audio Binding là `NOT RUN`**. Chờ `@Trug-Kin` nghiệm thu cùng PR `#128`.

---

# PHẦN II — AUDIO CUE SHEET & PRODUCTION PLANNING (`#32` / `P2-007`)

Cập nhật: 04/12/2026 theo Issue `#32` (`P2-007`) và xử lý review **PR `#128`** (`6173526341`).
Owner thực hiện: **MeDoon33**. Review phối hợp `/Docs/ArtDirection/`: **anvodangiu**. Merge Gatekeeper duy nhất quyết định merge `main`: **Trug-Kin**.

---

## 10. Preflight `#9` / `#13` / `#18`, Liên kết `#8` & Phân loại trạng thái (Phase 0)

- **Scope PR `#128` & Soft Dependency (`#9`, `#13`):** PR `#128` chứa cả commit nền `b39446bd3b9ed54861307886ff5b771be97a526c` (`#9` — đang **OPEN/PARTIAL**, là draft/artifact tiếp nhận chứ *chưa* nghiệm thu/merge trước PR này) và phần `#32`. Theo Issue `#32`, `#9` và `#13` là **SOFT dependency** (không bắt đóng toàn bộ mới lập Cue Sheet; nhưng trên `origin/main` `294f59d` hiện đã có `#13` `5addd571`, `#18` `18e80681` và `#3` `ecaa8cd`).
- **Liên kết `#7` (`PR #141` — OPEN) & `#8` (`PR #126` — OPEN):** Các tham chiếu `S-05` Phone / UI flow kế thừa từ `#7` và bảng kiểm toán `#8` đều đang ở trạng thái **OPEN / draft chưa merge**; tuyệt đối không xem là đã nghiệm thu và không tạo thêm API/gameplay để khớp ảnh hoặc wireframe.
- **Liên kết canon GDD v3.7 (`NARR-CLIP-01`, `IO-OPEN-01`):** Không tạo cue cho đoạn quay `clip` v3.6 đã bỏ, không tạo cue cho "tiếng ngã nạn nhân" hay tín hiệu đúng/sai giả thuyết; giữ `reviewed`/`fallChainReviewed=false`.

| Hạng mục từ `#9` & `origin/main` (`294f59d`) | Phân loại | Hiện trạng thực tế & Xử lý trong PR `#128` |
|---|---|---|
| Định hướng 7 nhóm, ranh giới mô hình `T9` vs hiện trường, 7 bus & ducking (`#9` Mục 1–5) | **KEEP (Draft đã tiếp nhận)** | Giữ phần định hướng hợp lệ từ artifact `b39446b` (`#9` vẫn OPEN để nghiệm thu chung trong PR `#128`) |
| Kiểm kê `13` `.wav` (`2` @ `48 kHz`, `11` @ `22050 Hz`), `0` `.mixer`, `0` `AudioSource`, `2` `AudioListener` | **KEEP / IMPROVE** | Bổ sung `SHA-256`, `0` clipping check (`Mục 6.1`); giữ `5` WAV `EXCLUDED`; loại `Drone.wav` / `Đồng hồ lớp.wav` |
| Mapping `INT_08` Phone vs `Media`, bảng API `#13` thật vs `PLANNED`/`PROPOSED` (`T5`, `T9`, `Host`), license Kenney Foley | **FIX** | Sửa toàn bộ theo review `6173526341`: bỏ `Media/Phone toggle`, bỏ API giả `OnGateReturnStarted`/`OnRotated`, tách Kenney `Foley` sang `PENDING` |
| Cue Sheet 46 cue / 19 cột, ma trận Cue→API→Runtime, bảng `#42–#48` & Audit `Review Finding Resolution Matrix` | **FIX / PASS tĩnh** | Giữ nguyên schema 19 cột & `46` Cue ID; cập nhật cột Dependency/Status/License và ma trận kiểm toán (`Mục 12–16`) |

---

## 11. Audio Inventory theo 8 nhóm chức năng thực tế (Phase 1)

| Nhóm | Số lượng Cue quy hoạch | Phạm vi theo GDD v3.7 §4 & §10.6 | Ranh giới hiện trường vs mô hình |
|---|---|---|---|
| **1. Ambience** | **10** (`AMB_01`..`AMB_10`) | Đủ 10 khu: Văn phòng, Xưởng, Hồ/Cầu Ông Đạo, Chợ đêm, Trường/Lớp 203, Dốc/Nhà Tùng, Vườn Lan, Nhà hát, Homestay, Ga Đà Lạt. | Chỉ không khí tự nhiên; Xưởng yên hơn các khu ngoài trời, cấm `Drone.wav` & `Đồng hồ lớp.wav`. |
| **2. Foley** | **4** (`FOL_01`..`FOL_04`) | Bước chân theo 3 loại mặt sàn thật (gỗ, xi măng/gạch ẩm, đất/đá ẩm) + chạm cửa/khung gỗ. | Gắn với collider/vật liệu sàn thật trong thế giới game. |
| **3. Interaction SFX** | **8** (`INT_01`..`INT_08`) | Cầm/soi/lật giấy (`T1/T2/Đ1–Đ5`), kiểm tra vải & áo (`T5`), đặt/xoay giày (`T5`), hộp đinh & đinh (`T7`), rối `R-03`/`R-12` & dây (`T4/T8`), sổ ra vào/tủ homestay, mở/đóng điện thoại, trả/cất vật (`R`). | Âm tương tác vật thật; không phát âm báo đúng/sai khi xoay/đặt. |
| **4. Mechanism SFX (`T9`)** | **7** (`MEC_01`..`MEC_07`) | Đủ 6 trạng thái GDD §10.6 (`D căng`, `C nhả`, `L mở`, `L hồi`, `C cài`, `Dựa khi chốt cài`) + gạt công tắc/gắn `M` hoặc `chèn` trên bàn mô hình. | **100% âm mô hình (`Dry`)**, tách biệt vật liệu nhẹ với hiện trường xưởng thật. |
| **5. UI SFX** | **7** (`UI_01`..`UI_07`) | Bấm nút/focus, chuyển tab, mở/đóng/lật trang sổ (`S-07`), gắn căn cứ (`S-13`), ghi chú `T10` (`mâu thuẫn/phù hợp/chưa phân biệt`), kết quả trung tính `ghép được` / `không ghép được`, thông báo/cảnh báo khóa trung tính. | Trung tính hoàn toàn; không chuông thưởng, không buzzer phạt. |
| **6. Music** | **5** (`MUS_01`..`MUS_05`) | Văn phòng (tiết chế), chuyển khu Đà Lạt xưa, và 3 biến thể kết thúc (`C` nhẹ nhõm, `A-treo` lửng, `A-sai` nặng không giễu). | Không phát nhạc ở Xưởng điều tra hoặc giữa lúc thử cơ cấu `T9`. |
| **7. Dialogue & Captions** | **2** (`DLG_01`..`DLG_02`) | Thoại trực tiếp NPC (10 nhân vật nói theo thoại `#36/#37`) + thoại qua điện thoại (`Phương`). | **PENDING quyết định voice (`#47`)**; bản đầu bắt buộc phụ đề TV + Audio Captions. |
| **8. Audio Transitions** | **3** (`TRN_01`..`TRN_03`) | Crossfade chuyển khu, Snapshot `Inspect/T9` (ducking môi trường), Snapshot `Pause` (`Esc`). | Không cắt âm đột ngột; tạm dừng mô phỏng âm `L hồi` khi Pause. |

---

## 12. Audio Cue Sheet hoàn chỉnh (Phase 2)

> **Quy ước ký hiệu:** Các thông số dB khởi tạo, thời lượng cụ thể hoặc clip ngoài chưa chốt từng file được ghi rõ **`PROPOSED`** hoặc **`TBD`**. Tên file đề xuất tuân thủ `NamingConvention.md` (không dấu, PascalCase). Mục `Tiêu chí kiểm thử` gắn với kế hoạch nghe kiểm ở `#42`–`#48` (hiện **`NOT RUN`**).

### 12.1. Nhóm Ambience (`AMB_01` – `AMB_10`)

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `AMB_01` | Nền Văn phòng | Ambience | Văn phòng (`office`) | Nền phòng tĩnh, tiếng quạt/gió ngoài cửa sổ rất nhẹ | Tạo nhịp khởi đầu tập trung, ấm nhẹ | `Location == office` | Rời `office` | Loop | 2D (`0.0`) | Loop `>= 30 s` (`PROPOSED`) | `-18 dB` (`PROPOSED`) / `Ambience` | `1.2 s` / `1.2 s` | Low (`5`) | Field Rec / DAW nội bộ (`OfficeRoomTone.wav`) | Project-authored (`$0`) | `#13`, `#45` | Missing | Loop `>= 30 s` không click, duck `-6 dB` khi có thoại Phương |
| `AMB_02` | Nền Xưởng rối | Ambience | Xưởng (`workshop`) | Phòng gỗ rộng yên tĩnh, gỗ co nhẹ rất thưa, gió lùa khe cửa rất khẽ (Cấm drone) | Nhấn sự tĩnh nặng để nghe rõ dấu/cơ cấu | `Location == workshop` | Rời `workshop` | Loop | 2D+Zone (`0.2` `PROPOSED`) | Loop `>= 45 s` (`PROPOSED`) | `-22 dB` (`PROPOSED`) / `Ambience` | `1.5 s` / `1.5 s` | Low (`5`) | Field Rec nội bộ / CC0 Freesound (`WorkshopSilence.wav`) | Project-authored hoặc `CC0 1.0` (`TBD`) | `#13`, `#43` | Missing | Yên hơn khu ngoài trời `>= 4 dB`; không drone, không tiếng kim loại dọa |
| `AMB_03` | Nền Hồ & Cầu Ông Đạo | Ambience | Hồ/Cầu (`lake`) | Gió mặt hồ ẩm, sóng vỗ bờ nhẹ, chim xa, xe máy từ xa | Định vị không gian mở Đà Lạt sáng/chiều ẩm | `Location == lake` | Rời `lake` | Loop | 2D Bed + 3D Point (`0.4`, `4–50 m`) | Loop `>= 40 s` | `-16 dB` (`PROPOSED`) / `Ambience` | `1.2 s` / `1.2 s` | Low (`5`) | Field Rec / thay `Gió mặt hồ.wav` (`22kHz` cũ) | Project-authored hoặc `CC0 1.0` (`TBD`) | `#13`, `#45` | Improve (thay placeholder) | Nghe rõ đổi hướng nước/gió khi quay camera; không át thoại Bảo |
| `AMB_04` | Nền Chợ đêm | Ambience | Chợ (`market`) | Tiếng ồn chợ xa ở mức nền, bước chân đám đông, tiếng rao xa mờ | Tạo cảm giác đời sống quầy hàng chị Hà | `Location == market` | Rời `market` | Loop | 2D Bed (`0.2`, `4–40 m`) | Loop `>= 40 s` | `-15 dB` (`PROPOSED`) / `Ambience` | `1.2 s` / `1.2 s` | Low (`5`) | Field Rec / thay `Chợ vắng.wav` (`22kHz` cũ) | Project-authored hoặc `CC0 1.0` (`TBD`) | `#13`, `#45` | Improve (thay placeholder) | Thoại/giấy quầy Hà rõ ràng khi duck `-6 dB`; không chói dải cao |
| `AMB_05` | Nền Trường / Lớp 203 | Ambience | Trường (`school`) | Hành lang yên, gió qua cửa sổ gỗ, tiếng lá sân xa (Cấm `Đồng hồ lớp.wav`) | Không khí lớp học yên sau giờ | `Location == school` | Rời `school` | Loop | 2D (`0.0`) | Loop `>= 35 s` | `-20 dB` (`PROPOSED`) / `Ambience` | `1.2 s` / `1.2 s` | Low (`5`) | Field Rec nội bộ (`SchoolClassAmbience.wav`) | Project-authored hoặc `CC0 1.0` (`TBD`) | `#13`, `#45` | Missing (loại clip đồng hồ cũ) | Tuyệt đối không có tiếng tích tắc đồng hồ; phân biệt được với Xưởng |
| `AMB_06` | Nền Dốc / Nhà Tùng | Ambience | Dốc (`slope`) | Gió lùa hẻm dốc, xe máy leo dốc ở xa thưa thớt, tiếng sinh hoạt nhà xa | Bối cảnh khu dân cư dốc Đà Lạt | `Location == slope` | Rời `slope` | Loop | 2D+3D (`0.4`, `5–60 m`) | Loop `>= 40 s` | `-17 dB` (`PROPOSED`) / `Ambience` | `1.2 s` / `1.2 s` | Low (`5`) | Field Rec / thay `Gió trên dốc.wav` (`22kHz` cũ) | Project-authored hoặc `CC0 1.0` (`TBD`) | `#13`, `#45` | Improve (thay placeholder) | Tiếng xe xa dịu, không gắt; không gợi tâm trạng kịch tính |
| `AMB_07` | Nền Vườn Lan | Ambience | Vườn Lan (`garden`) | Lá thông/cây xào xạc nhẹ, chim nhỏ thưa, không gian kín tường | Tạo không gian khép kín, tách biệt của Lan | `Location == garden` | Rời `garden` | Loop | 2D+3D (`0.3`, `3–30 m`) | Loop `>= 35 s` | `-18 dB` (`PROPOSED`) / `Ambience` | `1.2 s` / `1.2 s` | Low (`5`) | Field Rec / `CC0` Nature (`LanGardenAmbience.wav`) | Project-authored hoặc `CC0 1.0` (`TBD`) | `#13`, `#45` | Missing | Tĩnh nhẹ đủ nghe lời khai Lan; không gió hú đáng sợ |
| `AMB_08` | Nền Hậu đài Nhà hát | Ambience | Nhà hát (`theatre`) | Phòng kín rèm vải dày, vang tự nhiên khô, gỗ sàn cũ rất nhẹ | Cảm nhận không gian hậu đài cũ nơi giữ sổ Henri | `Location == theatre` | Rời `theatre` | Loop | 2D (`0.0`) | Loop `>= 35 s` | `-21 dB` (`PROPOSED`) / `Ambience` | `1.2 s` / `1.2 s` | Low (`5`) | Field Rec nội bộ (`TheatreBackstageAmbience.wav`) | Project-authored (`$0`) | `#13`, `#45` | Missing | Tách sắc thái rèm/phòng rộng với Xưởng; không có nhạc ma mị |
| `AMB_09` | Nền Homestay | Ambience | Homestay (`homestay`) | Tiếng phòng trọ gỗ ấm nhẹ, tiếng bước/cửa ở xa mức nền | Không khí nhà nghỉ đời thường | `Location == homestay` | Rời `homestay` | Loop | 2D (`0.0`) | Loop `>= 35 s` | `-19 dB` (`PROPOSED`) / `Ambience` | `1.2 s` / `1.2 s` | Low (`5`) | Field Rec / thay `Phòng trọ.wav` (`22kHz` cũ) | Project-authored hoặc `CC0 1.0` (`TBD`) | `#13`, `#45` | Improve (thay placeholder) | Không lộ gợi ý phòng Khải; duck mượt khi mở sổ ra vào/soi áo giày |
| `AMB_10` | Nền Ga Đà Lạt | Ambience | Ga (`station`) | Sân ga tối/vắng thoáng gió, vọng xa tiếng kim loại ray nhẹ không ồn ào | Bối cảnh điểm hẹn cuối ở ga | `Location == station` | Rời `station` hoặc hết Ending | Loop | 2D+3D (`0.4`, `5–60 m`) | Loop `>= 40 s` | `-18 dB` (`PROPOSED`) / `Ambience` | `1.5 s` / `1.5 s` | Low (`5`) | Field Rec / CC0 Freesound (`StationAmbience.wav`) | Project-authored hoặc `CC0 1.0` (`TBD`) | `#13`, `#45` | Missing | Không dùng còi tàu giật mình (no jump scare); giữ đủ nền cho Ending |

### 12.2. Nhóm Foley & Audio Transitions (`FOL_01`–`FOL_04`, `TRN_01`–`TRN_03`)

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `FOL_01` | Bước chân sàn gỗ | Foley | Xưởng (gác), Trường 203, Nhà hát, Homestay | Tiếng đế giày vừa phải trên ván gỗ cũ (`>= 4` biến thể) | Cảm nhận mặt sàn gỗ thật khi Khang di chuyển | Player di chuyển trên collider tag `Wood` *(chưa có tag C# — PLANNED)* | Ngừng đi / Pause / mở Modal | One-shot | 3D (`1.0`, `0.5–6 m`) | `0.18–0.28 s`, theo nhịp bước | `-12 dB` (`PROPOSED`) / `SFX_Foley` | `0` / `20 ms` | Medium-Low (`4`) | Field Rec nội bộ (ưu tiên 1) / Clip ngoài `CC0 1.0` chưa chốt URL | Project-authored / `PENDING` kiểm URL | N1 material tag, N3 collider, `#44` | Missing | Đổi ngẫu nhiên biến thể không nghe máy; tắt ngay khi vào Inspect/Pause |
| `FOL_02` | Bước chân xi măng / gạch ẩm | Foley | Xưởng (sân khấu), Văn phòng, Chợ, Ga | Bước chân cứng gọn trên nền bê tông/gạch (`>= 4` biến thể) | Phân biệt nền sân khấu/phố với sàn gác gỗ | Player đi trên collider tag `Concrete` *(PLANNED)* | Ngừng đi / Pause / Modal | One-shot | 3D (`1.0`, `0.5–6 m`) | `0.15–0.25 s`, theo nhịp bước | `-12 dB` (`PROPOSED`) / `SFX_Foley` | `0` / `20 ms` | Medium-Low (`4`) | Field Rec nội bộ (ưu tiên 1) / Clip ngoài `CC0 1.0` chưa chốt URL | Project-authored / `PENDING` kiểm URL | N1 material tag, `#44` | Missing | Âm đanh gọn hơn gỗ; không phát khi đứng yên |
| `FOL_03` | Bước chân đất / đá ẩm | Foley | Hồ/Cầu, Dốc, Vườn Lan | Tiếng sỏi nhỏ và đất ẩm dưới đế giày (`>= 4` biến thể) | Phân biệt khu ngoài trời ẩm Đà Lạt | Player đi trên collider tag `Soil` *(PLANNED)* | Ngừng đi / Pause / Modal | One-shot | 3D (`1.0`, `0.5–6 m`) | `0.20–0.32 s`, theo nhịp bước | `-13 dB` (`PROPOSED`) / `SFX_Foley` | `0` / `20 ms` | Medium-Low (`4`) | Field Rec nội bộ (`FootstepSoil_01..04.wav`) | Project-authored (`$0`) | N1 material tag, `#45` | Missing | Khớp đúng vùng ngoài trời; không kêu xào xạc to che bước/thoại |
| `FOL_04` | Chạm gỗ / mở chốt cửa | Foley | Cửa vào khu / Bàn làm việc | Tiếng gỗ chạm nhẹ hoặc tay nắm cửa mở đóng | Phản hồi vật lý khi chuyển phòng/mở cửa | Mở cửa / đóng cửa hợp lệ (`InteractionCompleted` / scene transition `PLANNED`) | Kết thúc clip | One-shot | 3D (`1.0`, `0.8–6 m`) | `0.25–0.45 s` | `-11 dB` (`PROPOSED`) / `SFX_Foley` | `0` / `30 ms` | Medium-Low (`4`) | Tạm `Gỗ va.wav` (`22kHz`) -> thay `WoodDoorInteract.wav` (`48kHz`) | `CLEARED` (tạm) / Project-authored | N1 transition `#83`, `#44` | Fix (`22kHz` -> `48kHz`) | Chuẩn `48 kHz`; không nghe như tiếng va đập kinh dị |
| `TRN_01` | Chuyển vùng Ambience | Audio Transition | Toàn bộ 10 khu (`GameplaySessionHost`) | Crossfade mượt giữa bus `Ambience` cũ và mới | Chuyển cảnh không bị khựng âm | **`GameplaySessionHost.LocationChanged`** (`UnityEvent<string>`, `#13` có sẵn API, 0 consumer) | Hoàn tất crossfade | Transition | 2D (`0.0`) | Crossfade `1.0–1.5 s` (`PROPOSED`) | Snapshot `Ambience` | `1.2 s` / `1.2 s` | Medium (`3`) | Logic Unity AudioMixer Snapshot | N/A (Logic + Mixer) | `#13`, `#42`, `#45` | Missing (chờ sink) | Đi qua lại giữa `office` ↔ `workshop` không pop/click, không chồng 2 bed lâu |
| `TRN_02` | Ducking soi vật / Bàn T9 | Audio Transition | `Modal == Inspect / Comparison / T9` | Hạ nền `Ambience` (`-4` đến `-6 dB`) & `Music` để làm nổi âm vật chứng/cơ cấu | Tăng độ rõ khi soi vật và thử `T9` | **`GameplaySessionHost.ModalChanged`** (`UnityEvent<FullCaseModal>`) & `FullInvestigationRuntime.Changed` | `Modal == None` (`Cancel`/`Esc`) | Transition | Snapshot | Attack `150 ms`, Release `350 ms` | `-6 dB` nền (`PROPOSED`) | `150 ms` / `350 ms` | High (`2`) | AudioMixer Snapshot `InspectionDuck` | N/A (Mixer `#42`) | `#13`, `#42` | Missing (chờ sink) | Mở/đóng Inspect liên tục không bị giật volume; nhả mượt khi đóng |
| `TRN_03` | Pause Audio Snapshot | Audio Transition | Toàn game (`Runtime.Paused == true`) | Dừng simulation `SFX_Mechanism`/`SFX_Foley`, hạ `Ambience`/`Music` `-12 dB` | Ngừng thế giới khi tạm dừng, giữ rõ `UI` | **`GameplaySessionHost.PauseChanged`** (`UnityEvent<bool>`, `#13`, `Esc` khi không có modal) | `PauseChanged(false)` | Transition | Snapshot | Attack `80 ms`, Release `200 ms` | `UI 0 dB`, Nền `-12 dB` | `80 ms` / `200 ms` | High (`2`) | AudioMixer Snapshot `Paused` | N/A (Mixer `#42`) | `#13`, `#21`, `#42` | Missing (chờ sink) | Tiếng `L hồi` (`MEC_04`) đóng băng khi Pause và chạy tiếp đúng chỗ khi Resume |

### 12.3. Nhóm Interaction SFX (`INT_01` – `INT_08`) — Vật chứng & Hiện trường thật

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `INT_01` | Cầm / lật giấy & mật thư | Interaction | Thư `T1`, Nháp `T2`, Phiếu `Đ2`, Biên bản `Đ3`, Bản dịch `Đ5`, Sổ `Đ1/Đ6` | Tiếng giấy dày/cũ sột soạt nhẹ (`>= 3` biến thể) | Cảm nhận chất liệu giấy tư liệu thật | Mở xem (`TryInspect`), lật trang hoặc xoay giấy (`T2`) | Cooldown `150 ms` / hết clip | One-shot | 2D (`0.0` UI) / 3D (`0.5–4 m`) | `0.20–0.45 s` | `-10 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `30 ms` | Medium (`3`) | Tạm `Paper.wav` -> thay bằng Field Rec `PaperInspect_01..03.wav` (`48kHz`) | `CLEARED` (tạm) / Project-authored | `#24`, `#44`, `#80` | Improve (`22kHz` -> `48kHz`) | Xoay liên tục không rè do cooldown; phân biệt được với tiếng gỗ/kim loại |
| `INT_02` | Soi & xoay mảnh vải / cổ tay áo | Interaction | `T5` (`fabric`, `coat`) tại Xưởng & Homestay | Tiếng sột soạt sợi vải thô cọ nhẹ | Nhận biết chất vải khi xoay/đặt đối chiếu | `PhysicalEvidenceComparison.Rotate()`/`Place()` khi `IsFabricMode == true` *(pseudocode `FabricMode`; chưa có `UnityEvent` audio — **PROPOSED `#44`**)* | Cooldown `150 ms` / hết clip | One-shot | 2D gần (`0.0`) | `0.18–0.35 s` | `-12 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `30 ms` | Medium (`3`) | Field Rec nội bộ (`FabricHandle_01..03.wav`, `48kHz`) — *Cấm dùng `ParcelCloth.wav` legacy* | Project-authored (`$0`) | `#27`, `#44` (chưa có `T5` audio event) | Missing | Xoay/đặt vải có âm khác rõ với giày (`INT_03`); **không** phát âm đáp án đúng |
| `INT_03` | Xoay & đặt mẫu giày | Interaction | `T5` (`shoeprint`, `shoe`, `shoecontrol`) | Tiếng đế cao su/da giày đặt khẽ lên bàn soi | Cảm nhận khối lượng đế giày thật khi so gót mòn | `PhysicalEvidenceComparison.Rotate()`/`Place()` khi `IsFabricMode == false` *(pseudocode `ShoeMode`; chưa có `UnityEvent` audio — **PROPOSED `#44`**)* | Cooldown `150 ms` / hết clip | One-shot | 2D gần (`0.0`) | `0.18–0.30 s` | `-11 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `20 ms` | Medium (`3`) | Field Rec nội bộ (`ShoePlace_01..03.wav`, `48kHz`) | Project-authored (`$0`) | `#27`, `#44` (chưa có `T5` audio event) | Missing | Đặt đế mẫu khớp khung không kêu vang lớn quá mức; rõ với tai nghe & loa |
| `INT_04` | Soi & ghép hộp đinh (`T7`) | Interaction | `T7` (3 hộp đinh + vòng bụi trên thanh `L`) | Tiếng nắp hộp thiếc/gỗ nhẹ kèm tiếng đinh lắc rất khẽ | Phân biệt vật chứng hộp đinh với lan can | Mở/xoay/đặt hộp đinh ở `T7` *(PLANNED `#77`)* | Hết clip | One-shot | 2D gần (`0.0`) | `0.22–0.40 s` | `-11 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `25 ms` | Medium (`3`) | Field Rec nội bộ (`NailBoxHandle.wav`) | Project-authored (`$0`) | `#28`, `#44`, `#77` | Missing | Không dùng âm báo hộp đúng/sai khác nhau; 3 hộp có cùng chất liệu |
| `INT_05` | Kiểm tra rối `R-03`/`R-12` & dây (`T4`/`T8`) | Interaction | Xưởng (`r03`, `r12`, `T4`, `T8`) | Tiếng khớp gỗ rối cọ nhẹ và dây treo xê dịch | Truyền cảm giác rối gỗ sân khấu và dụng cụ sửa | `Button.OnClick` tại `T4` / tương tác `T8` (`PLANNED #78`) | Hết clip | One-shot | 2D/3D (`0.5–4 m`) | `0.20–0.40 s` | `-11 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `30 ms` | Medium (`3`) | Field Rec nội bộ (`WoodPuppetJoint.wav`) | Project-authored (`$0`) | `#27`, `#28`, `#44`, `#78` | Missing | Không gợi cảm giác rối "sống/cựa quậy"; rõ chất gỗ khô |
| `INT_06` | Khám hiện trường `M`, `D`, khe chèn, chốt `C` | Interaction | Xưởng thật (`hook`, `mechanism`, `D`, `C`) | Tiếng chạm tay nhẹ vào dây thừng lớn / chốt kim loại cố định tại xưởng (nền phòng có reverb tự nhiên) | Khẳng định đây là **vật thật cỡ lớn tại xưởng**, tách hẳn mô hình `T9` | `GameplaySessionHost.InteractionCompleted` trên target hiện trường (`hook`/`mechanism`, `PLANNED #79`) | Hết clip | One-shot | 3D (`1.0`, `0.5–4 m`) | `0.20–0.45 s` | `-10 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `30 ms` | Medium (`3`) | Field Rec nội bộ (`WorkshopRealRopeCheck.wav`) | Project-authored (`$0`) | `#18`, `#44`, `#79` | Missing | Nghe có độ nặng & vang xưởng thật, tách sắc thái rõ với `MEC_01`..`MEC_06` |
| `INT_07` | Cầm / cất vật vào hồ sơ (`TryStow`/`R`) | Interaction | Toàn màn chơi (`TryHold`, `TryStow`, `TryPlace`) | Tiếng đặt gọn vật dụng lên bàn hoặc cất vào túi áo gọn nhẹ | Phản hồi thao tác cầm–đặt–cất rõ ràng | `InteractionCompleted` sau `TryHold`/`TryStow`/`TryPlace` | Hết clip | One-shot | 2D (`0.0`) | `0.16–0.28 s` | `-12 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `20 ms` | Medium (`3`) | Tạm `Place.wav` (`22kHz`) -> nâng `ItemStow.wav` (`48kHz`) / Kenney Impact (`CC0`) | `CLEARED` (tạm) / `CC0 1.0` | `#13`, `#44` | Fix (`22kHz` -> `48kHz`) | Phát đúng một lần mỗi lần cất/đặt; không kẹt âm khi spam `R` |
| `INT_08` | Mở / đóng Điện thoại (`S-05` **PLANNED**) | Interaction | `Phone S-05` *(CHƯA có UI Phone; `Media` trong Adapter đi tới `T10`)* | Tiếng lẫy nhựa/khóa nắp điện thoại mở & đóng gọn | Tách nhịp mở điện thoại với mở sổ tay giấy | **Baseline:** `TryInspect("phone")` (`FullCaseModal.Inspect` tại `office`/`workshop`, đóng `Esc`). **`S-05` Phone UI 3 chức năng & `OnPhoneOpened/Closed`: PLANNED** | Hết clip / `Esc` đóng modal | One-shot | 2D (`0.0`) | `0.18–0.25 s` | `-11 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `20 ms` | Medium (`3`) | Tạm `Receiver.wav` (`48kHz 16-bit`) -> kiểm nghe nâng 24-bit | `CLEARED` (`AssetLicenseManifest`) | `#7` (`S-05`, OPEN), `#23`, `#44` | **FIX** (giữ clip, sửa mapping) | Rõ phân biệt với lật giấy sổ `UI_03`; có Audio Caption; không gắn nhầm `Media` (`T10`) |

### 12.4. Nhóm Mechanism SFX (`MEC_01` – `MEC_07`) — Mô hình bản sao `T9` (GDD v3.7 §10.6)

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `MEC_01` | Mô hình: `D` căng | Mechanism | Bàn cơ cấu `T9` (dây `D` mô hình) | Tiếng dây mảnh kéo căng có độ rít nhẹ ngắn (`Dry`) | Phân biệt trạng thái `D` đang chịu lực kéo | **`MechanismSimulation.FrameAdvanced`** (API thật `#13`): consumer derive cạnh lên `frame.rope` (`prev.rope -> next.rope` căng/giữ bởi `M` hoặc `dHolder`) | Chốt kết thúc hoặc thả `D` | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.30–0.50 s`, `0 ms` delay | `-9 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `30 ms` | High-Med (`3`) | Field Rec mô hình nhỏ / DAW (`Mech_RopeTaut.wav`) | Project-authored (`$0`) | `#13` (`FrameAdvanced`), `#29`, `#44` | Missing | Nghe tách biệt rõ với `C nhả` (`MEC_02`); kèm Audio Caption `[Dây D căng]` |
| `MEC_02` | Mô hình: `C` nhả | Mechanism | Bàn cơ cấu `T9` (chốt `C` mô hình) | Tiếng chốt kim loại mảnh bật nhả ngắn, âm sắc **hơi cao** (`Dry`) | Nhận biết ngay khoảnh khắc `C` tách ngàm | **`MechanismSimulation.FrameAdvanced`**: derive cạnh `frame.latched` `true -> false` | Hết clip | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.12–0.20 s`, đúng frame nhả | `-8 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `15 ms` | High-Med (`3`) | Field Rec / Kenney Impact (`CC0`) (`Mech_LatchRelease.wav`) | Project-authored / `CC0 1.0` | `#13` (`FrameAdvanced`), `#29`, `#44` | Missing | Nghe riêng phân biệt được với `C cài` (`MEC_05`); kèm Caption `[Chốt C nhả]` |
| `MEC_03` | Mô hình: `L` mở | Mechanism | Bàn cơ cấu `T9` (cánh `L` mô hình) | Tiếng bản lề nhỏ và thanh gỗ mô hình xoay mở dưới lực đẩy (`Dry`) | Cho biết cánh `L` vừa thắng lực hồi để mở ra | **`MechanismSimulation.FrameAdvanced`**: derive `frame.angle` bắt đầu tăng `> prev.angle` (`0 -> >0`) | Hết góc mở / hết clip | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.35–0.65 s` | `-10 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `40 ms` | High-Med (`3`) | Field Rec mô hình gỗ/bản lề (`Mech_GateOpen.wav`) | Project-authored (`$0`) | `#13` (`FrameAdvanced`), `#29`, `#44` | Missing | Khớp chuyển động góc mở; không nghe nặng như cửa lớn |
| `MEC_04` | Mô hình: `L` hồi hữu hạn | Mechanism | Bàn cơ cấu `T9` (lò xo/đối trọng `L`) | Tiếng lò xo/đối trọng giảm tốc kéo cánh `L` hồi đều (`Dry`, pitch ổn định) | Chứng minh bằng thính giác rằng `L` mất **thời gian hữu hạn** để hồi | **`MechanismSimulation.FrameAdvanced`**: derive khi `angle` giảm đều `prev.angle > next.angle > 0` *(không có callback `OnGateReturnStarted(dur)` trong `#13`)* | `frame.angle <= 0` hoặc `PauseChanged(true)` hoặc đóng `T9` | Loop / Timed | 2D / 3D gần (`0.0–0.7`) | **Khớp chính xác thời lượng hồi `T9`** từ chuỗi `T9Frame` | `-10 dB` (`PROPOSED`) / `SFX_Mechanism` | `20 ms` / `40 ms` | High-Med (`3`) | Field Rec / DAW synthesis (`Mech_GateReturnLoop.wav`) | Project-authored (`$0`) | `#13` (`FrameAdvanced`), `#44` | Missing | Dừng đúng khoảnh khắc `L` chạm `0` (cài chốt); tua nhanh không lệch hoặc rè |
| `MEC_05` | Mô hình: `C` cài | Mechanism | Bàn cơ cấu `T9` (chốt `C` mô hình) | Tiếng "cạch" **thấp và đục hơn rõ rệt** so với `MEC_02` (`Dry`) | Xác nhận chốt `C` đã bắt lại vào ngàm khi `D` chùng & `L=0` | **`MechanismSimulation.FrameAdvanced`**: derive cạnh `frame.latched` `false -> true` | Hết clip | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.15–0.22 s`, đúng frame cài | `-8 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `20 ms` | High-Med (`3`) | Field Rec / Kenney Impact (`CC0`) (`Mech_LatchLock.wav`) | Project-authored / `CC0 1.0` | `#13` (`FrameAdvanced`), `#29`, `#44` | Missing | Test nghe mù: người mới phân biệt 100% giữa `C nhả` (cao/gọn) và `C cài` (thấp/đục) |
| `MEC_06` | Mô hình: Dựa khi chốt cài | Mechanism | Bàn cơ cấu `T9` (cánh `L` bị `C` giữ) | Tiếng thanh gỗ mô hình chịu lực cọt kẹt nhẹ, **tuyệt đối không tiếng chốt bật** | Minh họa `T9-01`/`T9-08`: lực dựa không mở được `L` khi `D` chùng | **`MechanismSimulation.FrameAdvanced`**: derive cạnh khi có tác động/`contact` mà `latched == true` | Hết clip | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.25–0.40 s` | `-11 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `30 ms` | High-Med (`3`) | Field Rec mô hình gỗ (`Mech_WoodCreakLocked.wav`) | Project-authored (`$0`) | `#13` (`FrameAdvanced`), `#29`, `#44` | Missing | Không chứa âm kim loại chốt; kèm Caption `[Cánh L giữ chặt, chốt C vẫn cài]` |
| `MEC_07` | Mô hình: Gạt công tắc / gắn `M` hoặc chèn | Mechanism | Bàn cơ cấu `T9` (`UI` bảng mô hình) | Tiếng gạt chốt gỗ/công tắc cơ khí nhẹ khi chọn tình huống/gắn `M`/thả dây | Phản hồi thao tác điều khiển bàn mô hình | `Button.OnClick` trên UI `T9` (`MechanismBoardUI`, đang `UNITY_EDITOR`) / cạnh `frame.hook` | Hết clip | One-shot | 2D (`0.0`) | `0.08–0.15 s`, cooldown `100 ms` | `-12 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `15 ms` | High (`2`) | Kenney Interface/Impact (`CC0`) hoặc Field Rec | `CC0 1.0` / Project-authored | `#15`, `#29`, `#44` | Missing | Không báo đáp án; bấm liên tục không chói |

### 12.5. Nhóm UI SFX (`UI_01` – `UI_07`) — Đảm bảo tính trung tính điều tra

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `UI_01` | Di chuyển focus / hover nút | UI SFX | Toàn bộ UI `S-01`..`S-13` | Tiếng chạm nhẹ cực khẽ (`soft tick` gỗ/giấy) | Hỗ trợ điều hướng bàn phím/tay cầm rõ ràng | Khi đổi focus hoặc hover button hợp lệ | Cooldown `80 ms` | One-shot | 2D (`0.0`) | `0.04–0.08 s` | `-16 dB` (`PROPOSED`) / `UI` | `0` / `10 ms` | High (`2`) | Kenney UI/Interface Sounds (`CC0`) | `CC0 1.0` | `#20–#31`, `#42` | Missing | Không gây mỏi tai khi bấm Tab/D-pad nhanh; hoạt động cả khi Pause |
| `UI_02` | Bấm nút / chuyển Tab | UI SFX | Mọi Primary/Secondary/Tab Button | Tiếng nhấn phím cơ học nhẹ gọn, ấm | Xác nhận thao tác bấm đã nhận | Click / Submit trên Button đang active | Cooldown `90 ms` | One-shot | 2D (`0.0`) | `0.07–0.12 s` | `-12 dB` (`PROPOSED`) / `UI` | `0` / `15 ms` | High (`2`) | Kenney Interface Sounds (`CC0`) | `CC0 1.0` | `#20–#31`, `#42` | Missing | Tách rõ giữa hover (`UI_01`) và bấm (`UI_02`); hoạt động cả khi Pause |
| `UI_03` | Mở / đóng / lật trang Sổ tay (`S-07`) | UI SFX | Journal (`P`) / Inventory | Tiếng bìa sổ đóng/mở & lật trang giấy ngắn | Giữ cảm giác hồ sơ giấy cũ của GDD §10.4 | Mở `Journal`, chuyển trang, đóng (`Close.wav` cũ nâng cấp) | Cooldown `120 ms` | One-shot | 2D (`0.0`) | `0.15–0.35 s` | `-11 dB` (`PROPOSED`) / `UI` | `0` / `20 ms` | High (`2`) | Tạm `PageTurn.wav` (`48kHz`) / `Close.wav` (`22kHz` nâng cấp) | `CLEARED` (`AssetLicenseManifest`) | `#25`, `#26`, `#42` | Keep (tạm `PageTurn`) / Improve (`Close`) | Mở/đóng nhanh không chồng tiếng; vẫn hoạt động trên UI hồ sơ |
| `UI_04` | Ghi quan sát / Ghi chú `T10` / Gắn căn cứ | UI SFX | `RecordObservation`, `MarkNote` (`T10`), `ToggleGround` | Tiếng ngòi bút chấm/gạch giấy gọn trung tính | Báo đã lưu ghi nhận vào hồ sơ mà **không** xác nhận đúng sai | Bấm Ghi quan sát / Đánh dấu `T10` / Gắn-bỏ căn cứ | Hết clip | One-shot | 2D (`0.0`) | `0.10–0.18 s` | `-11 dB` (`PROPOSED`) / `UI` | `0` / `15 ms` | High (`2`) | Field Rec ngòi bút/giấy (`UI_JournalWrite.wav`) | Project-authored (`$0`) | `#26`, `#29`, `#31`, `#44` | Missing | Ba mark `mâu thuẫn/phù hợp/chưa phân biệt` dùng **cùng 1 âm trung tính** |
| `UI_05` | Phản hồi đối chiếu **"Ghép được"** (Trung tính) | UI SFX | `T2`, `T4` (`ValidatedMatch`), `T5` (`Place` khớp), `T7` | Tiếng khớp giấy/chốt mộc nhỏ gọn (cùng họ âm sắc sổ tay, **không** chuông vang) | Báo hai vật ăn khớp cơ học, không phải âm chiến thắng | `Match` tại `T2`/`T4`/`T5`/`T7` | Hết clip | One-shot | 2D (`0.0`) | `0.14–0.22 s` | `-11 dB` (`PROPOSED`) / `UI` | `0` / `20 ms` | High (`2`) | Field Rec nội bộ (`UI_CompareMatchNeutral.wav`) | Project-authored (`$0`) | `#13` (`T4/T5`), `#44` | Missing | Test nghe mù: không mang âm sắc "ting chiến thắng" game show |
| `UI_06` | Phản hồi đối chiếu **"Không ghép được"** (Trung tính) | UI SFX | `T2`, `T4` (sai), `T5` (`Place` lệch), `T7` | Tiếng đặt nhẹ trượt/khựng gỗ-giấy êm (cùng âm lượng với `UI_05`, **không** buzzer phạt) | Báo chưa khớp chi tiết để thử lại bình tĩnh | `Mismatch` tại `T2`/`T4`/`T5`/`T7` | Hết clip | One-shot | 2D (`0.0`) | `0.12–0.20 s` | `-12 dB` (`PROPOSED`) / `UI` | `0` / `20 ms` | High (`2`) | Field Rec nội bộ (`UI_CompareMismatchNeutral.wav`) | Project-authored (`$0`) | `#13` (`T4/T5`), `#44` | Missing | Nghe dịu, không gây căng thẳng hay phạt tinh thần |
| `UI_07` | Thông báo điện thoại / Nút bị khóa | UI SFX | `Phone` alert (`PLANNED #23`) / `Confirm` / `Disabled` / `Locked` | Tiếng rung nhẹ/tít trầm ngắn (hoặc gỗ cạch khẽ cho nút khóa) | Báo trạng thái hệ thống/khóa rõ ràng | Nhận tin trên Phone `S-05` (`PLANNED`) hoặc bấm nút `Disabled`/`Locked` | Cooldown `180 ms` | One-shot | 2D (`0.0`) | `0.12–0.22 s` | `-12 dB` (`PROPOSED`) / `UI` | `0` / `20 ms` | High (`2`) | Tạm `Thông báo.wav` (`22kHz`) -> nâng `UI_SystemNotice.wav` (`48kHz`) / Kenney `UI Audio` (`CC0`) | `CLEARED` (tạm) / `CC0 1.0` | `#6`, `#23`, `#42` | Fix (`22kHz` -> `48kHz`) | Không giật mình; kèm Audio Caption/icon khóa |

### 12.6. Nhóm Music (`MUS_01` – `MUS_05`) & Dialogue (`DLG_01` – `DLG_02`)

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `MUS_01` | Nhạc nền Văn phòng & Menu | Music | Main Menu (`S-01`), Văn phòng (`office`) | Guitar mộc tối giản kết hợp nốt piano thưa, nhịp chậm, hơi hoài niệm Đà Lạt xưa | Đặt tông trầm tĩnh, nhân bản trước khi vào án | Ở `S-01` hoặc `Location == office` | Vào `workshop` (fade out `2.0 s`) | Loop | 2D (`0.0`) | `60–90 s` loop sạch (`PROPOSED`) | `-18 dB` (`PROPOSED`) / `Music` | `2.0 s` / `2.0 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_OfficeReflective.wav`) | Project-authored (`$0`) | `#46`, `#20` | Missing | **Tuyệt đối tắt/về 0** khi ở `workshop`; không mang màu kinh dị |
| `MUS_02` | Nhạc chuyển khu (Đà Lạt xưa) | Music | Chuyển giữa các đầu mối ngoài trời (`lake/market/school/slope`) | Giai điệu ngắn gọn (`guitar mộc + bộ gõ gỗ` cực nhẹ), thưa nốt | Gắn kết không gian ký ức giữa các khu đầu mối | Khi chuyển giữa 4 khu đầu mối (tần suất tiết chế, có cooldown giữa các lần phát `>= 90 s`) | Khi bắt đầu `Dialogue`, vào `workshop` hoặc hết bản nhạc | One-shot / Short Loop | 2D (`0.0`) | `20–35 s` (`PROPOSED`) | `-19 dB` (`PROPOSED`) / `Music` | `1.5 s` / `2.0 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_DalatTransition.wav`) | Project-authored (`$0`) | `#46` | Missing | Không phát lặp lại liên tục gây mệt; duck `-10 dB` ngay khi thoại bật |
| `MUS_03` | Nhạc Ending `C` — Hoàn tất hồ sơ | Music | Ga Đà Lạt (`Ending == Complete`) | Piano nhẹ + guitar mộc ấm, khép hợp âm mở nhẹ nhõm nhưng giữ sự trang trọng của vụ án | Ghi nhận hoàn tất bảo vệ Lan & giữ sự thật trung thực | `EndingPlaying && state.ending == Complete` | Thoát trình diễn Ending | One-shot | 2D (`0.0`) | `45–75 s` (`PROPOSED`) | `-16 dB` (`PROPOSED`) / `Music` | `1.5 s` / `2.5 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_EndingComplete.wav`) | Project-authored (`$0`) | `#46`, `#31` | Missing | Nhẹ nhõm nhưng **không** hoành tráng kiểu ăn mừng chiến thắng |
| `MUS_04` | Nhạc Ending `A-treo` — Điều tra còn mở | Music | Ga Đà Lạt (`Ending == Open`) | Nốt piano đơn & dây đàn buông lửng ở quãng treo, trầm lắng | Thể hiện vụ án chưa khép hết câu hỏi nhưng trung thực | `EndingPlaying && state.ending == Open` | Thoát trình diễn Ending | One-shot | 2D (`0.0`) | `40–65 s` (`PROPOSED`) | `-16 dB` (`PROPOSED`) / `Music` | `1.5 s` / `2.5 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_EndingOpen.wav`) | Project-authored (`$0`) | `#46`, `#31` | Missing | Không mang cảm giác trách phạt hay thất bại đạo đức |
| `MUS_05` | Nhạc Ending `A-sai` — Khẳng định sai/vượt chứng cứ | Music | Ga Đà Lạt (`Ending == Unsupported`) | Trầm, nặng nốt thấp tiết chế bằng guitar/piano trầm, **không** giễu cợt hay chói tai | Phản ánh hệ quả nghiêm túc khi cáo buộc thiếu căn cứ | `EndingPlaying && state.ending == Unsupported` | Thoát trình diễn Ending | One-shot | 2D (`0.0`) | `40–65 s` (`PROPOSED`) | `-16 dB` (`PROPOSED`) / `Music` | `1.5 s` / `2.5 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_EndingUnsupported.wav`) | Project-authored (`$0`) | `#46`, `#31` | Missing | Nặng tâm lý nhưng không chói gắt hoặc chế giễu |
| `DLG_01` | Thoại trực tiếp NPC | Dialogue | Các điểm gặp 10 NPC (`S-04`) | Giọng tiếng Việt tự nhiên rõ ràng; cụm `STAND BY` phát âm rõ theo ngữ cảnh | Truyền đạt lời khai & thái độ bình thường | `TryAskTopic` thành công *(chỉ chạy audio nếu `#47` duyệt thu voice)* | Kết thúc câu thoại, Skip hoặc `Cancel()` | One-shot | 3D (`0.9`, `1.5–10 m`, `Doppler=0`) | Theo câu (`1.5–8.0 s` `TBD`) | `0 dB` chuẩn `-16 LUFS` / `Dialogue` | `10 ms` / `30 ms` | Highest (`1`) | Thu âm nội bộ sau quyết định (`PENDING`) | Project-authored + Văn bản đồng ý diễn viên lồng tiếng | `#36`, `#37`, `#47` | **PENDING (`#47`)** | Luôn kèm phụ đề TV đầy đủ; tắt sạch khi Skip/Cancel; không chứa hint ngoài chữ |
| `DLG_02` | Thoại Điện thoại (`Phương`, **PLANNED**) | Dialogue | Văn phòng / Phone `S-05` (`#7` OPEN, `#23` PLANNED) | Giọng Phương qua bộ lọc band-pass điện thoại nhẹ (`300 Hz–3.4 kHz`), giữ độ rõ phụ âm tiếng Việt | Phân biệt liên lạc từ xa với gặp mặt trực tiếp | Cuộc gọi từ Phương (`PENDING #47`, chưa có callback Phone) | Cúp máy / `Esc` / kết thúc câu | One-shot | 2D (`0.0`) | Theo câu (`TBD`) | `0 dB` / `Dialogue` | `10 ms` / `20 ms` | Highest (`1`) | Thu âm nội bộ + EQ nhẹ (`PENDING`) | Project-authored + Văn bản đồng ý diễn viên lồng tiếng | `#7`, `#23`, `#36`, `#37`, `#47` | **PENDING (`#47`)** | Đọc rõ trên cả loa laptop nhỏ; không rè khi EQ band-pass |

---

## 13. Kiểm toán Audio Narrative & Ma trận `Cue → Event → Mixer Group` (Phase 3 & Deliverable 4)

### 13.1. Kiểm toán Audio Narrative & Đối chiếu `#8/#36/#37/#39/#40`
1. **Không khí theo địa điểm (`AMB_01`–`AMB_10`):** Giữ độ tương phản tự nhiên giữa các khu ngoài trời Đà Lạt và sự tĩnh nặng của **Xưởng** (`AMB_02`), không dùng `Drone.wav` (gợi siêu nhiên).
2. **Phản hồi hành động trung tính (`UI_04`–`UI_06`, `INT_01`–`INT_08`):** Mọi hành động xoay/đặt ở `T2/T5/T7` và đánh dấu `T10` đều dùng âm trung tính. Âm `"Ghép được"` (`UI_05`) chỉ báo ăn khớp cơ học vật lý — không làm âm chiến thắng, không khẳng định giả thuyết chưa chứng minh (`#8`, `#40`).
3. **Tách biệt mô hình `T9` vs hiện trường (`MEC_01`–`MEC_06` vs `INT_06`):** Dùng cặp âm cao/mảnh (`C nhả`, `MEC_02`) vs thấp/đục (`C cài`, `MEC_05`), kết hợp âm kéo dài đồng bộ `angle` hồi hữu hạn (`MEC_04`, `FrameAdvanced`), nhưng **tuyệt đối không** phát tiếng ngã hay ngầm khẳng định chốt `C` vô can lúc `~20:40` (bảo toàn gate `INCONCLUSIVE` `GDD §14`).
4. **Dẫn dắt cảm xúc tiết chế (`MUS_01`–`MUS_05`):** Không phát nhạc tại Xưởng hay trong lúc gặp Khải/Tùng (`#36/#37`), tránh gợi nghi phạm trước vật chứng (`#39`); 3 ending dùng 3 biến thể mộc trung thực.
5. **Khoảng lặng có chủ đích:** Loại bỏ `Đồng hồ lớp.wav` (không có đồng hồ đếm ngược, khớp canon `GDD §5.2` về cụm *"chín giờ tối"* không là bộ đếm thời gian thực).
6. **Dialogue, Phụ đề & Audio Captions (`GDD §10.6`):** Thu lồng tiếng (`#47`) còn **PENDING**; bản đầu dùng 100% **Phụ đề tiếng Việt** khớp điều kiện thoại (`#36/#37`) + **Audio Captions** bật/tắt được, không phát cue thoại khi topic bị khóa.

### 13.2. Ma trận `Cue ID → Trigger → API / Contract (A/B/C/D) → Runtime Status → Dependency`

> **Phân loại API:** **`[A — IMPLEMENTED]`** đã có trong C# `origin/main` `294f59d`; **`[B — CONTRACTED]`** event có ở `#13` nhưng chưa có audio consumer; **`[C — DRAFT #15]`** đang tách ở Draft PR `#133`; **`[D — PLANNED/PROPOSED]`** chưa tồn tại trong C#.

| Cue ID | Trigger thiết kế | Bằng chứng API / Contract chính xác (`origin/main` `294f59d`) | Phân loại & Audio Runtime Status | Mixer Group | Audio Caption & Dependency |
|---|---|---|---|---|---|
| `AMB_01`..`AMB_10`, `TRN_01` | Đổi khu vực điều tra (`office`..`station`) | `GameplaySessionHost.LocationChanged` (`UnityEvent<string>`, `GameplaySessionHost.cs:28`, `5addd571`) + `FullInvestigationRuntime.Changed` (`L14`) | **`[B — CONTRACTED]`** · Audio sink **`PLANNED`** (`0 AudioSource`, `0 .mixer`) | `Ambience` | Tên khu tùy chọn · `#13`, `#42`, `#43`, `#45` |
| `TRN_02`, `TRN_03` | Mở/đóng Modal & Pause (`Esc`) | `GameplaySessionHost.ModalChanged` (`UnityEvent<FullCaseModal>`, `L30`), `PauseChanged` (`UnityEvent<bool>`, `L29`) | **`[B — CONTRACTED]`** · Audio Snapshot **`PLANNED`** | `Master` Snapshot | N/A · `#13`, `#21`, `#42` |
| `FOL_01`..`FOL_03` | Bước chân trên `Wood`/`Concrete`/`Soil` | `DieuKhienDiChuyen` (`#13`), **chưa có** surface material tag hoặc footstep audio hook trong C# | **`[D — PLANNED]`** · **`BLOCKED`** thiếu material tag & audio sink | `SFX_Foley` | Tắt caption bước chân mặc định · `#13`, `#44`, `#45`, N3 |
| `FOL_04`, `INT_01`, `INT_06`, `INT_07` | Tương tác vật/cửa/cầm/cất | `GameplaySessionHost.InteractionCompleted` (`Action<InteractionTarget, FullActionResult>`, `IntegrationGuide.md:104`) | **`[B — CONTRACTED]`** · `0` audio consumer | `SFX_Foley` / `SFX_Interaction` | `[Tiếng giấy sột soạt]` / `[Chạm gỗ]` · `#13`, `#18`, `#24`, `#44` |
| `INT_02`, `INT_03` | Xoay/đặt mảnh vải & giày `T5` | `PhysicalEvidenceComparison` (`L62, 134, 144, 152`: `IsFabricMode`, `Rotate()`, `Place()`) — **chưa có** `UnityEvent` audio | **`[D — PROPOSED]`** (`OnRotated`/`OnPlaced` chưa có trong C#) | `SFX_Interaction` | `[Tiếng vải cọ nhẹ]` / `[Tiếng đặt đế giày]` · `#27`, `#44` |
| `INT_04`, `INT_05` | Chọn/đặt `T7` & đổi thẻ `T4`/`T8` | `PuppetComparison` (`OnClick`), `T7`/`T8` UI & producer chưa tồn tại trên `main` | **`[D — PLANNED]`** · chờ `#77`, `#78`, `#28` | `SFX_Interaction` | `[Tiếng khớp gỗ rối]` · `#27`, `#28`, `#44` |
| `INT_08` | Mở/đóng Phone `S-05` (`PLANNED`) | `TryInspect("phone")` (`FullCaseModal.Inspect`, đóng `Esc`). *Cảnh báo: `Adapter.Command("Media")` chuyển `Session.page="T10"`, không phải Phone!* | **`[D — PLANNED]`** (chờ UI Phone `S-05` `#7`/`#23` + `OnPhoneOpened/Closed`) | `SFX_Interaction` | `[Tiếng mở điện thoại]` / `[Tiếng cúp máy]` · `#7` (OPEN), `#23`, `#44` |
| `MEC_01`..`MEC_06` | 6 trạng thái mô hình `T9` (`D/C/L`) | **`MechanismSimulation.FrameAdvanced`** (`Action<T9Frame>`, `MechanismSimulation.cs:50`) & `ReadCurrentFrame()` (`L51`) — **không có `OnGateReturnStarted`** | **`[B — CONTRACTED]`** (điều khiển từ `FrameAdvanced` derive edge `angle`/`latched`/`rope`) · **`[C — DRAFT #15]`** view UI còn `UNITY_EDITOR` | `SFX_Mechanism` | `[Dây D căng]` · `[Chốt C nhả]` · `[Cánh L mở]` · `[Cánh L đang hồi đóng]` · `[Chốt C cài]` · `[Cánh L giữ chặt]` · `#13`, `#15`, `#29`, `#44` |
| `MEC_07`, `UI_01`..`UI_04` | Click UI, Tab, Journal, `T10` Notes | `Button.OnClick` (`UnityEngine.UI`), `HypothesisBoardUI` / `ConclusionPanelUI` (`UNITY_EDITOR` UI `#15`), `EventSystem` | **`[A/C/D PARTIAL]`** (chưa nối audio clip; HUD/Journal prefab `#19`–`#31` `PLANNED`) | `SFX_Mechanism` / `UI` | `[Ghi chú vào hồ sơ]` · `#15`, `#20–#31`, `#42`, `#44` |
| `UI_05`, `UI_06` | Phản hồi khớp/chưa khớp trung tính | `PuppetComparison.ValidatedMatch` (`UnityEvent`, `L39` `[B]`); `PhysicalEvidenceComparison` attempt event (`[D — PROPOSED]`) | **`[B / D PARTIAL]`** · chưa có audio clip | `UI` | `[Hai mẫu ăn khớp vật lý]` / `[Hai mẫu chưa khớp]` · `#13`, `#27`, `#44` |
| `UI_07` | Thông báo Phone / Nút bị khóa | `Button` trạng thái `Disabled`/`Locked` (`#6`); Phone notification event (`PLANNED`) | **`[D — PLANNED]`** · `#6` (OPEN), `#23`, `#42` | `UI` | `[Thông báo điện thoại]` / `[Mục đang khóa]` |
| `MUS_01`..`MUS_05` | Nhạc Văn phòng, chuyển khu, 3 Ending | `LocationChanged` (`[B]`), `FullInvestigationRuntime.TryOpenEndingSummary` / `EndingPlaying`; event riêng cho nhạc Ending chưa có (`[D]`) | **`[B / D — PLANNED]`** · `#13`, `#31`, `#46` | `Music` | *(Tên nhạc nền kết thúc tùy chọn)* |
| `DLG_01`, `DLG_02` | Thoại trực tiếp NPC & Phone Phương | `TryAskTopic` (`FullInvestigationProducers.cs`); chưa có `OnDialogueLineStarted`/`Ended`, lồng tiếng chờ `#47` | **`[D — PENDING #47]`** · **Bắt buộc phụ đề TV đầy đủ** | `Dialogue` | Phụ đề tiếng Việt 100% · `#36`, `#37`, `#47` |

---

## 14. Asset Sourcing, Kiểm chứng License & Danh sách cần sản xuất (Phase 4)

### 14.1. Kiểm chứng nguồn & Chính sách phân phối thực tế

| Nguồn tài nguyên | Đường dẫn / URL gốc | Tác giả | License | Điều kiện Attribution | Chỉnh sửa & Phân phối GitHub public | Định dạng | Tình trạng xác minh |
|---|---|---|---|---|---|---|---|
| **11/13 WAV có sẵn** (`PageTurn`, `Receiver`, `Close`, `Paper`, `Place`, `Chợ vắng`, `Gió mặt hồ`, `Gió trên dốc`, `Gỗ va`, `Phòng trọ`, `Thông báo`) | Repo `Assets/Art/...` & `Assets/ConRoiGame/Audio/` | Project procedural (`Tone8`, `LakeR37`, `JourneyV40`) | **Project-cleared** (`AssetLicenseManifest.md`) | Không (thuộc dự án) | Được phép (phi thương mại theo xác nhận chủ) | WAV (`2` @ `48kHz`, `9` @ `22050Hz` 16-bit Mono) | **VERIFIED** (`audit_wavs.py`, `SHA-256` ở Mục 6.1) |
| **2/13 WAV vi phạm canon** (`Drone.wav`, `Đồng hồ lớp.wav`) | `Assets/ConRoiGame/Audio/` | Project procedural | Project-cleared | N/A | **CẤM DÙNG cho GDD v3.7** (`Drone` siêu nhiên cũ, `Đồng hồ` timer) | WAV `22050Hz` | **REJECTED FOR CANON** (giữ file cũ tránh vỡ `.meta` legacy) |
| **5 WAV `EXCLUDED`** (`V39_Step`, `V39_Wire`, `PaperRustle`, `ParcelCloth`, `Watering`) | Không có trong repo public | Không xác định (`UNVERIFIED`) | **UNKNOWN** | Không rõ | **CẤM NHẬP LẠI (`EXCLUDED`)** | WAV | **BLOCKED / EXCLUDED** (`AssetLicenseManifest.md`) |
| **Field Recording & DAW Synthesis nội bộ** | Thư mục sản xuất mới trong `Assets/ConRoiGame/Audio/` (`#42`–`#46`) | Nhóm CON RỐI (`MeDoon33`) | **Project-authored (`$0`)** | Không | Toàn quyền chỉnh sửa & phân phối trong repo | WAV `48 kHz 24-bit` | **PREFERRED SOURCE** |
| **Kenney Audio Packs (Đã kiểm URL cụ thể)** | • `https://kenney.nl/assets/interface-sounds`<br>• `https://kenney.nl/assets/ui-audio`<br>• `https://kenney.nl/assets/impact-sounds` | **Kenney** | **CC0 1.0 Universal (Public Domain)** | **Không bắt buộc** (khuyến khích credit) | Toàn quyền sửa & phân phối lại công khai trên GitHub | OGG / WAV | **VERIFIED LICENSE (`CC0 1.0`)** cho 3 pack nêu trên; vẫn ghi file/SHA khi nhập |
| **Kenney / Clip Foley ngoài khác chưa có URL pack cụ thể** | Chưa chốt URL pack / từng file | Chưa xác minh (`TBD`) | Chưa suy luận license (`PENDING`) | Tùy clip | Chỉ được nhập sau khi kiểm đúng URL trang pack / license từng clip | N/A | **PENDING PER-PACK / CLIP AUDIT** *(tách khỏi danh sách `VERIFIED` theo review `#128`)* |
| **Freesound.org** *(nguồn bổ trợ)* | `https://freesound.org` *(lọc riêng `CC0 1.0` hoặc `CC BY 4.0`)* | Từng tác giả cụ thể (`TBD`) | `CC0 1.0` hoặc `CC BY 4.0` | `CC0`: Không; `CC BY 4.0`: tác giả + URL clip + license + sửa đổi | Cấm `CC BY-NC`, `CC BY-ND`, `Sampling+` | WAV (`48 kHz 24-bit`) | **PENDING PER-CLIP AUDIT** |
| **Sonniss `#GameAudioGDC` Bundle** | `https://sonniss.com/gameaudiogdc` | Nhiều tác giả / Sonniss | Sonniss Royalty-Free EULA | Không bắt buộc | **KHÔNG ĐƯỢC PHÉP phân phối raw audio trên GitHub repo public/private** | WAV | **REJECTED FOR PUBLIC REPO (`NO_RAW_REDISTRIBUTION`)** |

### 14.2. Danh sách tóm tắt âm thanh cần sản xuất / nâng cấp (Deliverable 5)
- **Tạm dùng & lên lịch nâng `48 kHz 24-bit`:** `PageTurn.wav` (`UI_03`), `Receiver.wav` (`INT_08`), `Paper.wav` (`INT_01`), `Close.wav` (`UI_03`), `Place.wav` (`INT_07`), `Gỗ va.wav` (`FOL_04`), `Thông báo.wav` (`UI_07`).
- **Thay thế bắt buộc (đạt Stereo `>= 30 s` @ `48 kHz`):** `Chợ vắng.wav` (`AMB_04`), `Gió mặt hồ.wav` (`AMB_03`), `Gió trên dốc.wav` (`AMB_06`), `Phòng trọ.wav` (`AMB_09`).
- **Loại bỏ khỏi quy hoạch sử dụng:** `Drone.wav`, `Đồng hồ lớp.wav`.
- **Cần thu / tạo mới hoàn toàn (`Missing`):** `AMB_01`, `AMB_02` (ưu tiên 1), `AMB_05`, `AMB_07`, `AMB_08`, `AMB_10`; `FOL_01`–`FOL_03` (`>= 4` biến thể/vật liệu); `INT_02`–`INT_06`; **toàn bộ 7 cue mô hình `MEC_01`–`MEC_07` (ưu tiên 1)**; `UI_01`, `UI_02`, `UI_04`–`UI_06`; `MUS_01`–`MUS_05`; và `DLG_01`–`DLG_02` *(chờ phê duyệt thu voice `#47`)*.

---

## 15. Bảng bàn giao Production `#42–#48` (Phase 5) & Kiểm thử

| Issue đích | Cue cần triển khai | Asset hiện có / Còn thiếu | API đã xác minh (`#13`) & Contract còn thiếu | Dependency & Mixer Group | Tiêu chí nghiệm thu runtime (`NOT RUN`) |
|---|---|---|---|---|---|
| **`#42` — Audio Mixer & Volume Settings** *(P2-020)* | 7 bus + `TRN_02`, `TRN_03`, `UI_01`–`UI_03`, `UI_07` | Tạm `PageTurn.wav` (`48kHz`), `Close.wav` (`22kHz`), `Thông báo.wav` (`22kHz`); **thiếu `.mixer` & UI clip mới** | **Có:** `GameplaySessionHost.ModalChanged`, `PauseChanged`. **Thiếu:** Chốt 1 `AudioListener`, Settings UI `#21`, audio sink | `#9`, `#32`, `#13`, `#21` · `Master`/`UI` | `.mixer` dựng thủ công (0 lỗi Console), 6 thanh trượt `0–100%` + Captions toggle chạy thật; ducking/Pause mượt |
| **`#43` — Ambience xưởng** *(P2-021)* | `AMB_02` + `TRN_01` tại Xưởng | Thiếu `WorkshopSilence.wav` (`>= 45 s`, `48kHz` Stereo) | **Có:** `GameplaySessionHost.LocationChanged`. **Thiếu:** audio sink & scene ReverbZone (`#54`) | `#9`, `#32`, `#13`, `#42`, `#54` · `Ambience` | Loop `>= 45 s` không click, yên hơn khu ngoài trời, không drone/tích tắc trên tai nghe & loa |
| **`#44` — Mechanism & Interaction SFX** *(P2-022)* | `MEC_01`–`MEC_07`, `INT_01`–`INT_08`, `FOL_01`/`02`/`04`, `UI_04`–`UI_06` | Tạm `Paper`/`Place`/`Gỗ va` (`22kHz`), `Receiver` (`48kHz`); **thiếu toàn bộ 7 clip `MEC_01`–`07` & foley `48kHz`** | **Có:** `MechanismSimulation.FrameAdvanced`, `PuppetComparison.ValidatedMatch`, `InteractionCompleted`. **Thiếu:** `T5` audio events, Phone `S-05`, floor material tag | `#9`, `#32`, `#13`, `#15`, `#42` · `SFX_Mechanism`/`Interaction`/`Foley` | Nghe mù phân biệt 100% `C nhả` vs `C cài`; `MEC_04` khớp `L hồi`; âm `T9` khô tách hẳn hiện trường; `UI_05`/`06` trung tính |
| **`#45` — Ambience các map** *(P2-029)* | `AMB_01`, `AMB_03`–`AMB_10`, `FOL_03`, `TRN_01` | 4 bed `22kHz` `4s` cần thay (`Chợ/Hồ/Dốc/Phòng trọ`); thiếu 5 bed còn lại & `FootstepSoil` | **Có:** `GameplaySessionHost.LocationChanged`. **Thiếu:** collider tag `Soil` & audio zone scene `#86–#93` | `#9`, `#32`, `#13`, `#42`, `#86–#93` · `Ambience`/`SFX_Foley` | Crossfade `1.0–1.5 s` giữa 10 khu sạch, không lọt file `22050 Hz` cũ |
| **`#46` — Music tiết chế** *(P2-030)* | `MUS_01`–`MUS_05` | Thiếu 5 bản nhạc mộc nội bộ | **Có:** `LocationChanged`, `EndingPlaying`. **Thiếu:** callback riêng chọn `MUS_03..05` theo ending `Complete/Open/Unsupported` | `#9`, `#13`, `#42`, `#31` · `Music` | Tắt 100% ở Xưởng & `T9`; nhạc Ending khớp sắc thái `C`/`A-treo`/`A-sai`, không thưởng/phạt lộ liễu |
| **`#47` — Dialogue Audio sau quyết định** *(P2-031)* | `DLG_01`, `DLG_02` *(chờ Chủ duyệt voice)* | Thiếu bản thu (`PENDING`) | **Có:** `TryAskTopic` (`FullInvestigationProducers`). **Thiếu:** `OnDialogueLineStarted`/`Ended`, Phone `S-05`, sync Skip | `#8`, `#36`, `#37`, `#13`, `#23` · `Dialogue` | Văn bản đồng ý diễn viên lồng tiếng; `DLG_01` 3D `1.5–10m`, `DLG_02` rõ trên loa nhỏ; phụ đề TV + ducking 100% |
| **`#48` — Audio Mix & Chú thích cuối** *(P2-033)* | Toàn bộ 46 cues + Captions | Phụ thuộc hoàn thành `#42`–`#46` | **Thiếu:** hệ thống hiển thị Audio Caption overlay khớp bảng Mục 13.2 | `#42`–`#46`, `#13` · `Master` | Toàn game đọc/hiểu đủ thông tin chỉ với nhìn + Captions; loudness ~`-16 LUFS`, peak `<= -1.5 dBFS` |

### 15.1. Trạng thái kiểm tra thực tế (`#32`)
- **Kiểm tra dữ liệu file audio trong repo (`PASS`):** `audit_wavs.py` quét toàn bộ repo tại `origin/main 294f59d` (`13` WAV tracked = `2` @ `48000 Hz` + `11` @ `22050 Hz`, `SHA-256` đầy đủ tại Mục 6.1, `0` sample clip; `0` `.mixer`; `0` `AudioSource` và `2` `AudioListener` trong `Investigation.unity`; `5` WAV local `EXCLUDED` giữ ngoài Git).
- **`AUDIO LISTENING: NOT RUN` & `UNITY AUDIO BINDING: NOT RUN`:** Không suy diễn từ kiểm metadata/`pr_hygiene` PASS thành nghe thử hoặc Unity Audio PASS.

---

## 16. Review Finding Resolution Matrix (`PR #128` — Tách phạm vi `#9` & `#32`)

| Finding ID | Issue áp dụng | Yêu cầu sửa của `@Trug-Kin` (`6173526341`) | Vị trí & Cách xử lý | Trạng thái |
|---|---|---|---|---|
| **PR128-F1** | `#32` (cùng sync `#9`) | `INT_08` ghi Phone dùng `Media/Phone toggle`, trong khi `Media` đi tới `T10/Reconstruction` (`InvestigationPresentationAdapter`); đồng bộ `S-05` `#7` chưa nghiệm thu | Mục 8.1 (`#9`), Mục 12.3 `INT_08` & Mục 13.2 (`#32`): tách rõ `Command("Media")` -> `T10`, `phone` legacy chỉ là `TryInspect("phone")`, còn UI Phone `S-05` & callback mới là **`PLANNED`** | **FIXED (`PASS`)** |
| **PR128-F2** | `#9` & `#32` | Mục 10/bảng KEEP gọi định hướng `#9` (`b39446b`) là *"đã đạt"* dù `#9` vẫn OPEN và nằm trong PR `#128`; phân rõ soft dependency `#9`/`#13` và không coi `#7`/`#8` draft là đã merge | Đầu Mục 1 (`#9`) & Mục 10 (`#32`): giữ commit `b39446b`, ghi `#9` là draft/artifact tiếp nhận OPEN nằm chung review PR `#128`; giữ `Related to #9` & `Related to #32` | **FIXED (`PASS`)** |
| **PR128-F3** | `#9` & `#32` | Phân biệt API thật trên `main` vs API pseudocode/proposed (`IsFabricMode`/`Rotate`/`Place` thật vs `OnRotated`/`OnPlaced`/`FabricMode` giả; `LocationChanged`/`PauseChanged`/`ModalChanged`/`FrameAdvanced` thật trên `#13` vs `OnGateReturnStarted`/tên cũ) | Mục 8.1 (`#9`), Mục 12.2–12.6, Mục 13.2 & Mục 15 (`#32`): đối chiếu từng signature tại C# `294f59d`, phân 4 nhóm `[A]/[B]/[C]/[D]`, bỏ `OnGateReturnStarted(dur)` khỏi trigger thật `MEC_04` | **FIXED (`PASS`)** |
| **PR128-F4** | `#32` (Mục 14.1 & PR body) | Gom Kenney *"Foley Sounds"* vào `VERIFIED LICENSE` dù chưa có URL pack/file; Sonniss tiếp tục `REJECTED`; PR body ghi `@anvodangiu` làm Merge gatekeeper | Mục 14.1, `FOL_01`/`FOL_02` & PR `#128` body: tách Kenney `Interface/UI Audio/Impact` (có URL `CC0 1.0`) khỏi `Kenney Foley / clip khác (PENDING PER-PACK AUDIT)`; giữ `@Trug-Kin` là Merge Gatekeeper duy nhất | **FIXED (`PASS`)** |

---

# PHẦN III — AUDIO MIXER, VOLUME SETTINGS & UI SFX ASSET-PREP (`#42` / `P2-020`)

> **Phạm vi & Nền tích hợp (`origin/main` `7a673bf`):** Thực hiện giai đoạn **Spec kỹ thuật + Asset-Prep** cho Issue **`#42`** (`P2-020` — Audio Mixer và volume settings), kế thừa trực tiếp **`#9` & `#32` đã MERGE vào `main`** (`PR #128`, `08d9d15`), contract `#13` (`5addd571`), và chính sách **Unity Editor-First (`PR #155`, `95417af`)**.
> **Giới hạn bất biến (Trung thực tuyệt đối):**
> - **KHÔNG** dùng script/YAML giả lập file `.mixer` hay `.meta` trong `Assets/`; máy hiện tại chỉ có Unity `6000.3.26f1` (khác chuẩn repo `6000.6.2f1`), nên file `ConRoiAudioMixer.mixer` và bước import `.wav` vào `Assets/` **CHƯA tạo** và phải dựng thủ công trên đúng **Unity `6000.6.2f1`** sau khi đăng ký thư mục `/Assets/_Game/Audio/` (tương tự quy trình `#3` cho `/Assets/_Game/UI/`).
> - **KHÔNG** sửa `Assets/`, `.meta`, `Investigation.unity`, `ProjectSettings/AudioManager.asset`, `Docs/Production/AssetLicenseManifest.md` hay C# gameplay; giữ **`IO-OPEN-01` OPEN** (trạng thái volume/captions chỉ giữ trên RAM phiên, không ghi đĩa).
> - **Trạng thái Issue `#42`:** **`OPEN / PARTIAL`** (`Related to #42`, `Related to #9`, `Related to #32`) — **`UNITY AUDIO MIXER: NOT CREATED`**, **`AUDIO LISTENING: NOT RUN`**, **`UNITY PLAY MODE: NOT RUN`**.

---

## 17. Kiến trúc `ConRoiAudioMixer` (7 Bus + Tách Slider vs Snapshot Ducking)

### 17.1. Cây Bus chuẩn hóa cho Unity AudioMixer (Khớp Mục 4 & 6 Thanh trượt người chơi)

Để tránh lỗi kinh điển của Unity `AudioMixer` (*chuyển Snapshot ghi đè mất mức âm lượng người chơi đã chỉnh trên Exposed Parameter*), kiến trúc `ConRoiAudioMixer` tách rạch ròi **tầng Bus Volume người chơi (Exposed Parameters)** với **tầng Bus Ducking theo Snapshot**:

```text
Master                        [Exposed: Vol_Master | Target tổng: ~ -16 LUFS, True Peak <= -1.5 dBFS]
├── Dialogue                  [Exposed: Vol_Dialogue | Priority 1 — Cao nhất | Không bị duck]
├── UI                        [Exposed: Vol_UI       | Priority 2 — Hoạt động cả khi Pause]
├── SFX                       [Exposed: Vol_SFX      | Parent bus cho thanh trượt SFX chung của người chơi]
│   ├── SFX_Mechanism         [Snapshot Duck Layer   | Priority 3 — Rõ nét trong màn T9 (Dry)]
│   ├── SFX_Interaction       [Snapshot Duck Layer   | Priority 3 — Foley xoay/soi/chọn vật]
│   └── SFX_Foley             [Snapshot Duck Layer   | Priority 4 — Bước chân/vật lý world]
├── Ambience_User             [Exposed: Vol_Ambience | Điều khiển bởi thanh trượt Ambience]
│   └── Ambience              [Snapshot Duck Layer   | Priority 5 — Nhận ducking từ Snapshot]
└── Music_User                [Exposed: Vol_Music    | Điều khiển bởi thanh trượt Music]
    └── Music                 [Snapshot Duck Layer   | Priority 6 — Nhận ducking từ Snapshot]
```

> **Nguyên tắc chống ghi đè Snapshot (`Unity AudioMixer`):** Các Snapshot (`Snap_*`) **chỉ** thay đổi volume của các bus tầng ducking (`SFX_Mechanism`, `SFX_Interaction`, `SFX_Foley`, `Ambience`, `Music`) và giữ nguyên `0 dB` (hoặc không động tới tham số đã Expose) trên 6 bus có Exposed Parameter (`Vol_Master`, `Vol_Dialogue`, `Vol_UI`, `Vol_SFX`, `Vol_Ambience`, `Vol_Music`). Nhờ đó, chuyển giữa `Explore` ↔ `Inspect` ↔ `Pause` không làm nhảy thanh trượt âm lượng của người chơi.

### 17.2. Hợp đồng 6 Thanh trượt Volume & Audio Captions Toggle (`#21` / `#42`)

| Tham số Exposed (Tên cố định) | Bus điều khiển | Phạm vi UI | Ánh xạ dB chuẩn (Logarithmic) | Giá trị mặc định (`PROPOSED`) | Phạm vi lưu trữ (`IO-OPEN-01`) |
|---|---|---|---|---|---|
| `Vol_Master` | `Master` | `0–100%` (`0.0–1.0`) | `dB = 20 * log10(clamp(v, 0.0001, 1.0))` → `-80 dB` (`0%`) tới `0 dB` (`100%`) | `100%` (`0.0 dB`) | RAM phiên (`IO-OPEN-01` khóa lưu đĩa) |
| `Vol_Dialogue` | `Dialogue` | `0–100%` | Như trên (`-80 dB` .. `0 dB`) | `100%` (`0.0 dB`) | RAM phiên |
| `Vol_UI` | `UI` | `0–100%` | Như trên (`-80 dB` .. `0 dB`) | `85%` (`-1.4 dB`) | RAM phiên |
| `Vol_SFX` | `SFX` *(bao gồm Mechanism, Interaction, Foley)* | `0–100%` | Như trên (`-80 dB` .. `0 dB`) | `90%` (`-0.9 dB`) | RAM phiên |
| `Vol_Ambience` | `Ambience_User` | `0–100%` | Như trên (`-80 dB` .. `0 dB`) | `85%` (`-1.4 dB`) | RAM phiên |
| `Vol_Music` | `Music_User` | `0–100%` | Như trên (`-80 dB` .. `0 dB`) | `80%` (`-1.9 dB`) | RAM phiên |
| `AudioCaptionsEnabled` *(Logic flag, ngoài Mixer)* | Overlay Caption (`#48`) | `Bật / Tắt` (`bool`) | Hiển thị nhãn văn bản ngắn cho cue cơ cấu `MEC_01–07` & vật chứng/hệ thống (`INT_08`, `UI_07`) | **`true` (Bật mặc định)** | RAM phiên (`IO-OPEN-01` khóa lưu đĩa) |

---

## 18. Đặc tả 5 Mixer Snapshots (`TRN_02`, `TRN_03`) & Quy trình Dựng thủ công trên Unity `6000.6.2f1`

### 18.1. Bảng thông số khởi tạo cho 5 Snapshots (`PROPOSED` — chờ kiểm nghe thực tế)

| Snapshot Name | Cue / Ngữ cảnh kích hoạt | `Dialogue` | `UI` | `SFX_Mechanism` | `SFX_Interaction` | `SFX_Foley` | `Ambience` | `Music` | Transition Time (Attack / Release) |
|---|---|---|---|---|---|---|---|---|---|
| **`Snap_Explore`** *(Default)* | `Modal == None && !Paused` | `0 dB` | `0 dB` | `0 dB` | `0 dB` | `0 dB` | `0 dB` | `0 dB` | `350 ms` (khi thoát modal) / `200 ms` (khi bỏ Pause) |
| **`Snap_Dialogue`** | Hội thoại NPC / Phone Call (`#47` `PENDING`) | `0 dB` | `0 dB` | `-6 dB` | `-4 dB` | `-6 dB` | `-7 dB` | `-10 dB` | `120 ms` / `450 ms` |
| **`Snap_InspectionDuck`** (`TRN_02`) | `ModalChanged` → `Inspect` / `T4` / `T5` / `Journal` | `0 dB` | `0 dB` | `0 dB` | `0 dB` | `-6 dB` | `-5 dB` | `-6 dB` | `150 ms` / `350 ms` |
| **`Snap_MechanismT9`** (`TRN_02`) | `Modal == Reconstruction && page == "T9"` | `0 dB` | `0 dB` | `0 dB` | `-3 dB` | `-12 dB` | `-6 dB` | `-80 dB` *(Mute)* | `150 ms` / `350 ms` |
| **`Snap_Paused`** (`TRN_03`) | `PauseChanged(true)` (`Esc` khi `Modal == None`) | `-80 dB` *(Pause source)* | **`0 dB`** | `-80 dB` *(Pause source)* | `-80 dB` | `-80 dB` *(Pause source)* | `-12 dB` | `-12 dB` | `80 ms` / `200 ms` |

### 18.2. Checklist Dựng thủ công `ConRoiAudioMixer.mixer` trong Unity `6000.6.2f1` (Chính sách Editor-First `#155`)

*(Thực hiện khi có đúng Unity `6000.6.2f1` và đã chốt đăng ký thư mục `/Assets/_Game/Audio/` với `@Trug-Kin`; tuyệt đối không sinh file `.mixer` hay `.meta` bằng script ngoài Editor):*

1. Mở project trên đúng **`Unity 6000.6.2f1`**; xác nhận Console `0` lỗi trước khi tạo asset.
2. Tạo thư mục `Assets/_Game/Audio/Mixers/` và `Assets/_Game/Audio/SFX/UI/` trực tiếp trong cửa sổ Project của Unity Editor (để Unity tự sinh `.meta` GUID chuẩn).
3. Nhấn chuột phải trong `Assets/_Game/Audio/Mixers/` → `Create → Audio → Audio Mixer` → đặt tên chính xác **`ConRoiAudioMixer.mixer`**.
4. Mở cửa sổ `Audio Mixer`, tạo đầy đủ cây nhóm ở Mục `17.1` (`Dialogue`, `UI`, `SFX` → `SFX_Mechanism`/`SFX_Interaction`/`SFX_Foley`, `Ambience_User` → `Ambience`, `Music_User` → `Music`).
5. Chọn từng bus thuộc nhóm Volume người chơi (`Master`, `Dialogue`, `UI`, `SFX`, `Ambience_User`, `Music_User`), nhấn chuột phải vào `Attenuation → Volume` → **Expose 'Volume (of ...)' to script**, đổi tên lần lượt thành `Vol_Master`, `Vol_Dialogue`, `Vol_UI`, `Vol_SFX`, `Vol_Ambience`, `Vol_Music`.
6. Tạo `5` Snapshot đúng tên bảng `18.1` (`Snap_Explore` đặt mặc định, `Snap_Dialogue`, `Snap_InspectionDuck`, `Snap_MechanismT9`, `Snap_Paused`) và chỉnh mức Attenuation chỉ trên tầng ducking.
7. Import `5` file `.wav` từ `Docs/ArtDirection/Audio/Prep42/` vào `Assets/_Game/Audio/SFX/UI/` với AudioImporter settings: **`Force To Mono = On`**, **`Load Type = Decompress On Load`**, **`Compression Format = PCM`** *(hoặc `ADPCM` nếu cần tối ưu RAM, clip `< 0.25 s` nên ưu tiên `PCM` tránh trễ giải mã)*, **`Sample Rate Setting = Preserve Sample Rate`** (`48000 Hz`).
8. Kiểm nghe thực tế trên cả **tai nghe** và **loa ngoài** (`#42` Acceptance), chụp ảnh cây Mixer + Inspector Snapshot + log `0` Console errors để nghiệm thu.

---

## 19. Kiểm kê 5 Clip UI SFX `48 kHz 24-bit` Asset-Prep (`Docs/ArtDirection/Audio/Prep42/`)

Theo Mục `6.2` ưu tiên `#2` (*Tổng hợp âm thanh sạch nội bộ — Procedural/DAW Synthesis, xuất chuẩn `48 kHz 24-bit` và lưu rõ recipe/thông số tạo*), 5 clip UI SFX sau đã được tạo hoàn toàn bằng thuật toán DSP tất định (`Project-authored`, chi phí `$0`, không phụ thuộc bản quyền bên thứ ba) và đặt tại thư mục staging **`Docs/ArtDirection/Audio/Prep42/`** (ngoài `Assets/` để giữ sạch `.meta` trước bước import trên Unity `6000.6.2f1`):

| Cue ID | File Asset-Prep (`Docs/ArtDirection/Audio/Prep42/...`) | Thay thế / Bổ sung | Size (`B`) & `SHA-256` | Thông số đo thực tế (`0` clip, `first=0`, `last=0`) | Công thức tổng hợp tất định (`Recipe`, `SR = 48000 Hz`) |
|---|---|---|---|---|---|
| `UI_01` | `UI_01_FocusTick.wav` | Tạo mới (`Missing` ở `#32`) | `7.964` · `b59a6ef61782f9071b7cacc48262a6b6c6f1004561cee25248a995a2bd96e25a` | `48000 Hz`, `24-bit`, Mono, `0.055 s`, peak `-16.0 dBFS`, rms `-31.4 dBFS`, `0` clip | Seed `4201`: sóng gỗ ngắn `680 Hz` (`tau 7.5 ms`) + họa âm `1240 Hz` (`tau 4.5 ms`) trộn nhiễu giấy band-pass `1.4–4.2 kHz` (`tau 6 ms`), loại DC, fade-in `2.5 ms` / fade-out `10 ms`, chuẩn hóa peak `-16 dBFS`. |
| `UI_02` | `UI_02_ButtonConfirm.wav` | Tạo mới (`Missing` ở `#32`) | `13.724` · `fa635fa69214aeb197b205cb6cffe000e96e92885bbf46a72a803573d994ffc2` | `48000 Hz`, `24-bit`, Mono, `0.095 s`, peak `-12.0 dBFS`, rms `-27.6 dBFS`, `0` clip | Seed `4202`: thân nút gỗ ấm `410 Hz` (`tau 14 ms`) + `830 Hz` (`tau 8 ms`) + `1580 Hz` (`tau 5 ms`) kèm transient band-pass `0.9–3.4 kHz` (`tau 5 ms`), loại DC, fade-in `2.5 ms` / fade-out `15 ms`, chuẩn hóa peak `-12 dBFS`. |
| `UI_03` | `UI_03_JournalClose.wav` | Nâng chuẩn thay `Close.wav` (`22050 Hz` cũ); dùng cùng `PageTurn.wav` (`48 kHz`) | `30.284` · `6e7398d7eac23038b6985b5140fa60b37524cfcd0a3676dc37cdca02b91cabe7` | `48000 Hz`, `24-bit`, Mono, `0.210 s`, peak `-11.0 dBFS`, rms `-28.3 dBFS`, `0` clip | Seed `4203`: lớp sột soạt giấy band-pass `0.6–3.6 kHz` (`0–140 ms`) ghép nhịp đóng bìa mềm tại `42 ms` (`165 Hz` + `310 Hz` + low-pass `420 Hz`), loại DC, fade-in `4 ms` / fade-out `22 ms`, chuẩn hóa peak `-11 dBFS`. |
| `UI_07` | `UI_07_SystemNotice.wav` | Nâng chuẩn thay `Thông báo.wav` (`22050 Hz`, tên có dấu cũ) | `25.244` · `7bbb8850b1ca294080e4f6c61c1a17a4c40d553888cb16a92ba96150c6b04332` | `48000 Hz`, `24-bit`, Mono, `0.175 s`, peak `-12.0 dBFS`, rms `-24.6 dBFS`, `0` clip | Seed `4207`: hai nhịp gỗ/nỉ trầm tĩnh trung tính tại `0 ms` (`520/1040 Hz`, `tau 22 ms`) và `65 ms` (`620/1240 Hz`, `tau 26 ms`) kèm transient nhẹ `0.7–2.4 kHz`, loại DC, fade-in `3 ms` / fade-out `22 ms`, chuẩn hóa peak `-12 dBFS`. |
| `UI_07` *(Locked)* | `UI_07_LockedSoft.wav` | Bổ sung biến thể nút bị khóa/vô hiệu trung tính (không buzzer phạt) | `20.921` · `ff37bfe0b48a44fbcdb1bd3b6a3eda53c34fe100841c93b2283b6249bbe109c4` | `48000 Hz`, `24-bit`, Mono, `0.145 s`, peak `-13.0 dBFS`, rms `-26.4 dBFS`, `0` clip | Seed `4208`: hai nhịp gỗ đục dịu tại `0 ms` (`240/460 Hz`, `tau 14 ms`) và `55 ms` (`215/410 Hz`, `tau 16 ms`) kèm transient `0.4–1.6 kHz`, loại DC, fade-in `3 ms` / fade-out `20 ms`, chuẩn hóa peak `-13 dBFS`. |

- **Tổng dung lượng gói Prep `#42`:** `98.137 bytes` (~`95.8 KB` — `0` ảnh hưởng hạn mức Git LFS `$0`).
- **Dòng đề xuất ghi sổ `Docs/Production/AssetLicenseManifest.md` (chuyển N1/Owner duyệt khi nhập `Assets/`):**
  - `Docs/ArtDirection/Audio/Prep42/UI_01_FocusTick.wav` .. `UI_07_LockedSoft.wav` | `Project-authored (Deterministic DSP synthesis, recipe Mục 19)` | `@MeDoon33` | `Project-owned (Internal / $0)` | `Không yêu cầu attribution bên thứ ba` | `13/12/2026`.

---

## 20. Đối chiếu API thật trên `origin/main` (`7a673bf`), Trạng thái `NOT RUN` & Bàn giao `#42`

| Hạng mục tích hợp `#42` | Hiện trạng trên `origin/main` (`7a673bf`) | Owner & Việc cần làm tiếp |
|---|---|---|
| **Modal & Pause Event (`TRN_02`, `TRN_03`)** | **ĐÃ CÓ (`#13`):** `GameplaySessionHost.ModalChanged` (`UnityEvent<FullCaseModal>`), `GameplaySessionHost.PauseChanged` (`UnityEvent<bool>`), `LocationChanged` (`UnityEvent<string>`). | N1 nối Audio Sink/Mixer Controller đọc 2 event này để gọi `AudioMixerSnapshot.TransitionTo(...)` (chờ sau khi `.mixer` được N2 dựng tay trên Unity `6000.6.2f1`). |
| **Chốt 1 `AudioListener` trong `Investigation.unity`** | **CHƯA XONG (N1):** Hiện còn `2` `AudioListener` trong scene (`Mục 15.1`). | N1 gỡ `AudioListener` dư trên scene khi gắn Audio Sink (`Investigation.unity` thuộc N1). |
| **Settings UI (`#21`) & Captions Overlay (`#48`)** | **`PLANNED` (N2 + N1):** `#21` chờ `#7` (`PR #141`) merge để dựng uGUI Pause/Settings với 6 thanh trượt + công tắc Captions. | N2 dựng `#21` thủ công sau `#7`; lưu giữ giá trị volume/captions trong RAM phiên chừng nào `IO-OPEN-01` còn `OPEN`. |
| **Import `.wav` & Tạo `ConRoiAudioMixer.mixer`** | **`NOT CREATED` (N2):** Máy hiện tại chỉ có Unity `6000.3.26f1` (khác chuẩn repo `6000.6.2f1`); chưa có thư mục `/Assets/_Game/Audio/` được đăng ký. | N2 cài đúng `Unity 6000.6.2f1` + phối hợp `@Trug-Kin` đăng ký `/Assets/_Game/Audio/`, dựng tay `.mixer`, import 5 clip `Prep42` và chạy test nghe kiểm thực tế. |

- **Tình trạng kiểm định của đợt Asset-Prep `#42`:**
  - **`SIGNAL AUDIT PASS` (Programmatic):** `5/5` file `.wav` đạt `48000 Hz / 24-bit / Mono / PCM`, `0` clipping, biên đầu/cuối `first=0 / last=0` chống click, độ dài và peak khớp bảng Mục `12.5`, đầy đủ `SHA-256` & công thức tạo nguồn.
  - **`UNITY AUDIO MIXER (.mixer)`: `NOT CREATED`** (chờ đúng Unity `6000.6.2f1` dựng tay theo chính sách Editor-First `#155`).
  - **`AUDIO LISTENING`: `NOT RUN`** (chưa nghe kiểm bằng tai trên tai nghe/loa ngoài).
  - **`UNITY PLAY MODE / SETTINGS BINDING`: `NOT RUN`**.
  - **Giữ Issue `#42` ở trạng thái `OPEN / PARTIAL` (`Related to #42`, `Related to #9`, `Related to #32`).**

---

# PHẦN IV — MECHANISM & INTERACTION SFX ASSET-PREP (`#44` / `P2-022`)

> **Phạm vi & Nền tích hợp (`origin/main` `7a673bf`):** Thực hiện giai đoạn **Trigger Contract + Core SFX Asset-Prep** cho Issue **`#44`** (`P2-022` — Mechanism và interaction SFX), kế thừa **`#9` & `#32` đã MERGE trên `main`** (`PR #128`, `08d9d15`), contract `#13` (`MechanismSimulation.FrameAdvanced`, `PuppetComparison.ValidatedMatch`, `GameplaySessionHost.InteractionCompleted`) và chính sách **Unity Editor-First (`PR #155`, `95417af`)**. Nhánh độc lập từ `origin/main` (`7a673bf`), không xếp chồng commit từ PR `#159` (`#42`).
> **Giới hạn bất biến (Trung thực tuyệt đối):**
> - Toàn bộ `13` file `.wav` (`48000 Hz`, `24-bit`, Mono, `Project-authored`, `$0`) được đặt tại thư mục staging **`Docs/ArtDirection/Audio/Prep44/`** ngoài `Assets/` để không sinh `.meta` giả và tránh lệch phiên bản Unity (`6000.3.26f1` local ≠ `6000.6.2f1` repo).
> - **KHÔNG** sửa `Assets/`, `.meta`, `Investigation.unity`, C# gameplay hay `Docs/Production/AssetLicenseManifest.md`; **KHÔNG** thêm hiệu ứng tiếng ngã/giật gân hay gán màu thắng/thua cho `UI_04`–`UI_06`; bảo toàn gate `INCONCLUSIVE` (`GDD §14`).
> - **Trạng thái Issue `#44`:** **`OPEN / PARTIAL`** (`Related to #44`, `Related to #9`, `Related to #32`) — **`AUDIO LISTENING & BLIND TEST: NOT RUN`**, **`UNITY IMPORT / AUDIO SINK: NOT RUN`**, các foley thu thực tế (`INT_02`–`INT_06`, `FOL_01`–`FOL_02`) vẫn `MISSING`.

---

## 21. Hợp đồng Trigger `MechanismSimulation.FrameAdvanced` (`MEC_01`–`MEC_07`) trên Source thật

Đối chiếu trực tiếp `Assets/_Game/Scripts/Investigation/Runtime/MechanismSimulation.cs` (`L27–33`, `L50`) tại `origin/main` (`7a673bf`): `MechanismSimulation.FrameAdvanced` (`event Action<T9Frame>`) phát bản sao bất biến `T9Frame` gồm `time`, `angle`, `clearance`, `latched`, `rope`, `hook`, `contact`, `markerAcross`, `tu`, `operatorPosition`, `dHolder`. Consumer audio (do N1 nối ở bước Audio Sink) chỉ derive cạnh sự kiện từ `(T9Frame prev, T9Frame next)` — **không** cần sửa `MechTest` hay thêm callback giả:

| Cue ID | File Asset-Prep (`Prep44/...`) | Điều kiện cạnh thực tế trên `(prev, next)` (`T9Frame`) | Điều kiện dừng / Cooldown | Mixer Bus (`#42`) | Audio Caption bắt buộc (`GDD §10.6`) |
|---|---|---|---|---|---|
| `MEC_01` | `MEC_01_RopeTaut.wav` | `!prev.rope && next.rope` *(cạnh lên `rope` căng bởi `dHolder` hoặc `hook`)* | Hết clip hoặc `!next.rope` | `SFX_Mechanism` *(Dry)* | `[Dây D căng]` |
| `MEC_02` | `MEC_02_LatchRelease.wav` | `prev.latched && !next.latched` *(cạnh xuống `latched`: chốt `C` nhả ngàm)* | Hết clip (`0.150 s`) | `SFX_Mechanism` *(Dry)* | `[Chốt C nhả]` |
| `MEC_03` | `MEC_03_GateOpen.wav` | `prev.angle <= 0.01f && next.angle > prev.angle` *(cánh `L` bắt đầu mở)* | Hết clip (`0.460 s`) hoặc dừng mở | `SFX_Mechanism` *(Dry)* | `[Cánh L mở]` |
| `MEC_04` | `MEC_04_GateReturnLoop.wav` | Chạy vòng lặp **seamless** khi `next.angle < prev.angle && next.angle > 0.0f` *(cánh `L` đang hồi hữu hạn)* | Dừng ngay lập tức khi `next.angle <= 0.0f`, `PauseChanged(true)` hoặc đóng `T9` (`Cancel`) | `SFX_Mechanism` *(Dry)* | `[Cánh L đang hồi]` |
| `MEC_05` | `MEC_05_LatchLock.wav` | `!prev.latched && next.latched` *(cạnh lên `latched`: chốt `C` cài lại khi `L == 0` & `!rope`)* | Hết clip (`0.180 s`) | `SFX_Mechanism` *(Dry)* | `[Chốt C cài]` |
| `MEC_06` | `MEC_06_WoodCreakLocked.wav` | `!prev.contact && next.contact && next.latched` *(có lực dựa trong khi chốt `C` vẫn cài — `T9-01`/`T9-08`)* | Hết clip (`0.320 s`); cooldown `250 ms` | `SFX_Mechanism` *(Dry)* | `[Cánh L giữ chặt, chốt C vẫn cài]` |
| `MEC_07` | `MEC_07_SwitchToggle.wav` | `prev.hook != next.hook` hoặc `Button.OnClick` trên `MechanismBoardUI` (`Previous/Next/Start/Release/ClearHolds`) | Hết clip (`0.110 s`); cooldown `100 ms` | `SFX_Mechanism` *(Dry)* | *(Không bắt buộc — phản hồi công tắc mô hình)* |

> **Ràng buộc phân tách Mô hình vs Hiện trường (`GDD §10.6`):** Toàn bộ `MEC_01`–`MEC_07` phải phát **Dry (`SpatialBlend 0.0–0.7`, không Reverb xưởng)** trên bus `SFX_Mechanism`, tuyệt đối không mô phỏng âm thanh cú ngã nạn nhân và không tái sử dụng cho `INT_06` (chạm dây/chốt thật tại xưởng có vang phòng tự nhiên).

---

## 22. Kiểm kê 13 Clip `48 kHz 24-bit` Asset-Prep (`Docs/ArtDirection/Audio/Prep44/`) & Kiểm định DSP

Toàn bộ `13` clip dưới đây được tổng hợp sạch nội bộ bằng thuật toán DSP tất định (`Project-authored`, `$0`, chuẩn `48000 Hz`, `24-bit`, Mono PCM theo Mục `6.2` ưu tiên `#2`), đã qua kiểm định tín hiệu tự động (`0` sample clipping; `12/12` one-shot có `first = 0`, `last = 0`; `MEC_04` loop seamless có sai lệch biên `wrap_diff = 0.00008` ~ `-82 dBFS`):

| Cue ID | File Asset-Prep (`Docs/ArtDirection/Audio/Prep44/...`) | Size (`B`) & `SHA-256` | Thời lượng / Peak / RMS / Tần số chủ đạo (`ZCR`) | Đặc trưng âm sắc & Công thức tạo nguồn (`SR = 48000 Hz`) |
|---|---|---|---|---|
| `MEC_01` | `MEC_01_RopeTaut.wav` | `54.764` · `55e2994030f7721694c155d4a9f7d35080a2dbd135a2c7094ffd47f796bed74d` | `0.380 s` · `-9.0 dBFS` · `-21.0 dBFS` · `~3512 Hz` (`0` clip) | Seed `4401`: ma sát dây căng quét `320→510 Hz` (FM `24 Hz`) + nhiễu sợi `0.9–3.2 kHz`, fade `6/30 ms`. |
| `MEC_02` | `MEC_02_LatchRelease.wav` | `21.644` · `3e6c812904e5603b6dfda0878b2adcb3c76ecbcfa9439bc24906f3bc521c3e7b` | `0.150 s` · `-8.0 dBFS` · `-25.9 dBFS` · **`~2623 Hz`** (`0` clip) | Seed `4402`: chốt kim loại **cao/gọn** (`2650/4120/5890 Hz`, `tau 9–20 ms`) + snap `2.4–7.5 kHz`, fade `1.5/15 ms`. |
| `MEC_03` | `MEC_03_GateOpen.wav` | `66.284` · `4fc26609bdd2743b234fcdf3e290382c93af08bd13d347fa78b9db94b1f37d94` | `0.460 s` · `-10.0 dBFS` · `-20.2 dBFS` · `~1087 Hz` (`0` clip) | Seed `4403`: bản lề gỗ nhỏ quét `540→445 Hz` + nhiễu bản lề `0.7–2.6 kHz` + điểm chặn nhẹ `290 Hz` tại `355 ms`, fade `8/40 ms`. |
| `MEC_04` | `MEC_04_GateReturnLoop.wav` | `172.844` · `979b8a80a4e73ae62e480c82cc116d6ce282600ba358ff780983316c9df4d336` | `1.200 s` · `-10.0 dBFS` · `-22.6 dBFS` · `wrap=0.00008` (`0` clip) | Seed `4404`: **Seamless Loop** lò xo/đối trọng khô (`240/480/720 Hz` bội chu kỳ `1.2 s`, AM `5 Hz`) + nhiễu `0.55–2.2 kHz`, crossfade đuôi–đầu `120 ms` (công suất đều) & căn điểm qua 0. |
| `MEC_05` | `MEC_05_LatchLock.wav` | `25.964` · `5526fb9178bd470cca63b585d40b10dcb9aa5c83a82375ae8499f5c84ac89a0e` | `0.180 s` · `-8.0 dBFS` · `-22.0 dBFS` · **`~167 Hz`** (`0` clip) | Seed `4405`: tiếng cài ngàm **thấp/đục** (`235/420/690 Hz` + nhịp chốt vào khớp `190 Hz` tại `24 ms`) + nhiễu `180–950 Hz`, thấp hơn `MEC_02` ~4 quãng tám. |
| `MEC_06` | `MEC_06_WoodCreakLocked.wav` | `46.124` · `dec63f1dd74879ecd4e6576ab9d356bd4ded5d5c0e1a74fba81422fcf06c5fcf` | `0.320 s` · `-11.0 dBFS` · `-20.3 dBFS` · `~242 Hz` (`0` clip) | Seed `4406`: tiếng gỗ chịu lực (`185 Hz` ± `35 Hz`, FM `19 Hz`) + nhiễu `160–880 Hz`, lọc thông thấp `1100 Hz` — **0 âm kim loại chốt**. |
| `MEC_07` | `MEC_07_SwitchToggle.wav` | `15.884` · `b08dbd39f60792642a2332e2ec237a870fcad3b192c9987c7bca0cc1b83ca0d4` | `0.110 s` · `-12.0 dBFS` · `-25.4 dBFS` · `~564 Hz` (`0` clip) | Seed `4407`: công tắc gỗ/cơ khí hai nhịp gọn (`920 Hz` tại `0 ms`, `620 Hz` tại `22 ms`) + transient `0.8–3.1 kHz`, fade `2/15 ms`. |
| `UI_04` | `UI_04_JournalWrite.wav` | `20.204` · `57eb053762d0441ac6af98b2475045d1ba198b050b155356852c7ca8bd19293d` | `0.140 s` · `-11.0 dBFS` · `-23.6 dBFS` · `~7757 Hz` (`0` clip) | Seed `4408`: hai nét ngòi bút giấy trung tính (`1.2–4.8 kHz`, `0–55 ms` & `62–130 ms`), dùng chung cho cả 3 mark `T10` (`phù hợp`/`mâu thuẫn`/`chưa phân biệt`). |
| `UI_05` | `UI_05_CompareMatchNeutral.wav` | `24.524` · `4ea6bc610f7a2dba62bd474eb524dab5ffc6700ec6ae2960f67bfb2aefdcc840` | `0.170 s` · `-11.0 dBFS` · `-24.2 dBFS` · `~506 Hz` (`0` clip) | Seed `4409`: tiếng chốt mộc/giấy vào khớp trung tính (`340 Hz` + `430 Hz` tại `38 ms`) + giấy `0.7–2.8 kHz` — **không có chuông chiến thắng**. |
| `UI_06` | `UI_06_CompareMismatchNeutral.wav` | `22.364` · `4e8da99023407200fa399b3e724864e1e0c2a3e66b02dd1702b1e78a9ce121ff` | `0.155 s` · `-12.0 dBFS` · `-23.4 dBFS` · `~4761 Hz` (`0` clip) | Seed `4410`: tiếng đặt trượt nhẹ gỗ/giấy êm (`270 Hz` + giấy `0.5–2.2 kHz`), cùng họ âm lượng với `UI_05` — **không có buzzer phạt**. |
| `INT_01` | `INT_01_PaperInspect.wav` | `40.364` · `f5a35bf6caab7bab588ccb9b21cb1ddcc3d192407a9247631606297220bc8906` | `0.280 s` · `-10.0 dBFS` · `-24.3 dBFS` · `~7746 Hz` (`0` clip) | Seed `4411`: nâng chuẩn thay `22050 Hz Paper.wav`; sột soạt giấy dày hai dải (`0.9–5.2 kHz` + `280–1200 Hz`, AM `9.5 Hz`), fade `6/30 ms`. |
| `INT_07` | `INT_07_ItemStow.wav` | `30.284` · `d856f7dcda01d6c1ced754c960892bd3df04102b1245293382a0ff29cf924db7` | `0.210 s` · `-12.0 dBFS` · `-27.9 dBFS` · `~3138 Hz` (`0` clip) | Seed `4412`: nâng chuẩn thay `22050 Hz Place.wav`; tiếng đặt vật gọn (`195/380 Hz`) + vải cất túi (`0.4–2.4 kHz`), fade `3/20 ms`. |
| `FOL_04` | `FOL_04_WoodDoorInteract.wav` | `44.684` · `0835febf4e2a3e9f423b642cefb81d0b413c440420beb35206b728076b7feced` | `0.310 s` · `-11.0 dBFS` · `-28.9 dBFS` · `~258 Hz` (`0` clip) | Seed `4413`: nâng chuẩn & đổi tên không dấu thay `22050 Hz Gỗ va.wav`; chạm tay nắm `760 Hz` (`0 ms`) + gỗ chắc `155/320 Hz` (`68 ms`, phi kinh dị), fade `3/30 ms`. |

- **Tổng dung lượng gói Prep `#44`:** `585.932 bytes` (`~572.2 KB` — `0` ảnh hưởng hạn mức Git LFS `$0`).
- **Dòng đề xuất ghi sổ `Docs/Production/AssetLicenseManifest.md` (chuyển N1/Owner duyệt khi nhập `Assets/`):**
  - `Docs/ArtDirection/Audio/Prep44/MEC_01_RopeTaut.wav` .. `FOL_04_WoodDoorInteract.wav` (`13` files) | `Project-authored (Deterministic DSP synthesis, recipe Mục 22)` | `@MeDoon33` | `Project-owned (Internal / $0)` | `Không yêu cầu attribution bên thứ ba` | `13/12/2026`.

---

## 23. Phần còn thiếu của `#44`, Import Unity `6000.6.2f1` & Trạng thái `NOT RUN`

- **Các foley/thu âm thực tế còn `MISSING` (bổ sung ở đợt thu thực tế tiếp theo của `#44`):**
  - `INT_02` (sột soạt vải `T5`, `>= 3` biến thể — cấm dùng `ParcelCloth.wav` legacy), `INT_03` (đặt đế giày `T5`, `>= 3` biến thể), `INT_04` (hộp đinh `T7`), `INT_05` (khớp gỗ rối `R-03`/`R-12`), `INT_06` (chạm dây/chốt thật tại xưởng có vang phòng tự nhiên tách biệt `MEC_01`–`06`), `FOL_01` (`>= 4` bước chân gỗ), `FOL_02` (`>= 4` bước chân xi măng), và kiểm nghe nâng cấp `Receiver.wav` (`INT_08`, `48 kHz 16-bit` → `24-bit` nếu cần).
- **Yêu cầu tích hợp Unity `6000.6.2f1` & N1 (`PLANNED`):**
  - Nhập `13` file `Prep44` vào `Assets/_Game/Audio/SFX/` trên đúng **`Unity 6000.6.2f1`** (`Force To Mono = On`, `Load Type = Decompress On Load`, `PCM` cho 12 one-shot & `Vorbis`/`ADPCM` cho `MEC_04` loop, `Preserve Sample Rate 48000 Hz`), gắn đầu ra đúng bus `SFX_Mechanism` / `SFX_Interaction` / `SFX_Foley` / `UI` trên `ConRoiAudioMixer.mixer` (`#42`).
  - N1 bổ sung consumer nghe `MechanismSimulation.FrameAdvanced` (`Mục 21`), `PuppetComparison.ValidatedMatch`, `GameplaySessionHost.InteractionCompleted`, audio events cho `PhysicalEvidenceComparison` (`T5`) và floor material tag (`Wood`/`Concrete`).
- **Tình trạng kiểm định của đợt Asset-Prep `#44`:**
  - **`SIGNAL & SPECTRAL AUDIT PASS` (Programmatic):** `13/13` clip đạt `48000 Hz / 24-bit / Mono / PCM`, `0` clipping; `12/12` one-shot `first = 0 / last = 0`; `MEC_04` seamless `wrap_diff = 0.00008`; tách dải tần `MEC_02 (~2623 Hz)` vs `MEC_05 (~167 Hz)` rõ rệt.
  - **`AUDIO LISTENING & BLIND TEST (`MEC_02` vs `MEC_05`, `UI_05` vs `UI_06`): `NOT RUN`** (kiểm DSP không thay thế nghe bằng tai trên tai nghe/loa).
  - **`UNITY IMPORT / MIXER ROUTING / PLAY MODE`: `NOT RUN`**.
  - **Giữ Issue `#44` ở trạng thái `OPEN / PARTIAL` (`Related to #44`, `Related to #9`, `Related to #32`).**

---

# PHẦN V — WORKSHOP AMBIENCE & TRANSITION ASSET-PREP (`#43` / `P2-021`)

> **Phạm vi & Nền tích hợp (`origin/main` `7a673bf`):** Thực hiện giai đoạn **Spec kỹ thuật `AMB_02` + `TRN_01` & Stereo Loop Asset-Prep** cho Issue **`#43`** (`P2-021` — Ambience xưởng), kế thừa **`#9` & `#32` đã MERGE trên `main`** (`PR #128`, `08d9d15`), contract `#13` (`GameplaySessionHost.LocationChanged`) và chính sách **Unity Editor-First (`PR #155`, `95417af`)**. Nhánh độc lập từ `origin/main` (`7a673bf`), không xếp chồng commit từ PR `#159` (`#42`) hay PR `#160` (`#44`).
> **Giới hạn bất biến (Trung thực tuyệt đối):**
> - File nguồn `Docs/ArtDirection/Audio/Prep43/WorkshopSilence.wav` (`48000 Hz`, `24-bit`, Stereo, `45.000 s`, `Project-authored`, `$0`) đặt tại thư mục staging ngoài `Assets/` để không sinh `.meta` giả và tránh lệch phiên bản Unity (`6000.3.26f1` local ≠ `6000.6.2f1` repo).
> - **KHÔNG** sửa `Assets/`, `.meta`, `Investigation.unity`, C# gameplay hay `Docs/Production/AssetLicenseManifest.md`; **CẤM TUYỆT ĐỐI** tái sử dụng `Drone.wav` hoặc `Đồng hồ lớp.wav` (`GDD §10.6`).
> - **Trạng thái Issue `#43`:** **`OPEN / PARTIAL`** (`Related to #43`, `Related to #9`, `Related to #32`) — **`AUDIO LISTENING (HEADPHONES & SPEAKERS): NOT RUN`**, **`UNITY IMPORT / AUDIO SINK / REVERBZONE #54: NOT RUN`**.

---

## 24. Đặc tả `AMB_02` (Nền Xưởng rối) & `TRN_01` (`LocationChanged` Crossfade tại Xưởng)

### 24.1. Hợp đồng Trigger `TRN_01` trên `GameplaySessionHost.LocationChanged` (`origin/main 7a673bf`)

| Sự kiện chuyển khu (`LocationChanged`) | Hành vi Bus `Ambience` (`AMB_02`) | Hành vi Bus `Music` (`MUS_01` / `MUS_02`) | Thời gian Crossfade (`PROPOSED`) | Ghi chú tích hợp N1 (`#13` / `#42`) |
|---|---|---|---|---|
| **Vào `workshop`** (`nextLocation == "workshop"`) | Fade-in `AMB_02` (`WorkshopSilence.wav`, Loop = `On`, `SpatialBlend = 0.0–0.2`) lên mức đích `-22 dB` trên bus `Ambience`; fade-out bed khu cũ về `-80 dB` rồi dừng `AudioSource` cũ | **Bắt buộc fade-out `Music` về `0` (`-80 dB`)** — tuyệt đối không phát nhạc nền tại Xưởng (`Mục 12.6`) | `1.5 s` (`AMB_02` in / bed cũ out); `2.0 s` (`Music` out) | Consumer gắn listener vào `GameplaySessionHost.LocationChanged` (`UnityEvent<string>`); kiểm tra chống re-trigger nếu `next == current` (khớp quy tắc same-location reentry `#83`). |
| **Rời `workshop`** (`prevLocation == "workshop" && next != "workshop"`) | Fade-out `AMB_02` về `-80 dB` rồi dừng; fade-in bed `AMB_*` khu đích (`#45`) | Cho phép `MUS_01` (`office`) hoặc `MUS_02` (theo cooldown `>= 90 s`, `#46`) sau khi rời xưởng | `1.5 s` (`AMB_02` out) / `1.2 s` (bed khu đích in) | Không cắt cụt gây pop/click khi người chơi chuyển map liên tiếp. |
| **Mở Modal / `T9` / Pause trong `workshop`** | Nhận ducking từ Snapshot `Snap_InspectionDuck` (`-5 dB`), `Snap_MechanismT9` (`-6 dB`) hoặc `Snap_Paused` (`-12 dB`) của `ConRoiAudioMixer` (`#42`) | Đã tắt sẵn tại `workshop` | Theo Attack/Release của `#42` (`80–150 ms` / `200–350 ms`) | Bảo đảm `AMB_02` không lấn âm mô hình khô `MEC_01`–`MEC_07` (`#44`) và không giữ 2 bed chồng nhau sau `RestoreRam`. |

### 24.2. Quan hệ với Scene ReverbZone (`#54` Soft Dependency)
- `AMB_02` (`WorkshopSilence.wav`) giữ màu phòng gỗ tự nhiên nhẹ và phát 2D/Zone (`SpatialBlend 0.0–0.2`) trên bus `Ambience`; khi N3 hoàn thiện không gian Xưởng (`#54`), đặt 1 `AudioReverbZone` phòng gỗ cỡ vừa (khô–ấm, không kiểu hang động kinh dị) chỉ ảnh hưởng nguồn 3D hiện trường (`INT_06`, `FOL_01`, `FOL_02`), **tách hoàn toàn** với `MEC_01`–`MEC_07` (Dry trên `SFX_Mechanism`).

---

## 25. Kiểm kê & Kiểm định DSP `WorkshopSilence.wav` (`Docs/ArtDirection/Audio/Prep43/`)

| Thông số kiểm định (`Programmatic Audit`) | Giá trị đo thực tế trên `Docs/ArtDirection/Audio/Prep43/WorkshopSilence.wav` | So sánh chuẩn `AudioDirection.md` (`#9` / `#32`) |
|---|---|---|
| **Định dạng & Độ dài** | `48000 Hz`, `24-bit`, `2 ch` (**Stereo**), **`45.000 s`** (`2.160.000` frames) | Đạt chuẩn `>= 45 s`, `48 kHz` Stereo (`Mục 12.1`, `Mục 15`) |
| **Dung lượng & `SHA-256`** | `12.960.044 bytes` (`12.36 MiB`, `$0` LFS) · `584c8ccc59b5868cf6d8fd1c644a0cedecc1245465bbafc9fd68bd993daa3513` | Ghi sổ đầy đủ, dưới ngưỡng file Git chuẩn |
| **Peak & RMS (`L / R`)** | Peak `L = -22.0 dBFS`, `R = -22.0 dBFS` · RMS `L = -36.2 dBFS`, `R = -36.2 dBFS` | Khớp đích `-22 dB` (`PROPOSED`), yên tĩnh hơn các bed ngoài trời (`-15` đến `-18 dB`) `>= 4 dB` |
| **Độ rộng Stereo & Tương thích Mono** | Hệ số tương quan `L/R = +0.547` | Stereo phòng gỗ mở tự nhiên, không ngược pha khi gộp mono |
| **Độ liền mạch vòng lặp (`Loop Seam`)** | `wrap_diff`: `L = 0.001013` (`-59.9 dBFS`), `R = 0.000062` (`-84.1 dBFS`) *(crossfade đuôi–đầu `2.0 s` công suất đều)* | Không nhảy biên gây tiếng click ở mốc `45.000 s` |
| **Kiểm chống Drone & Tích tắc (`Anti-Drone`)** | Đỉnh phổ hẹp lớn nhất (`30–2000 Hz` so với nền trung vị cục bộ): **`+1.97 dB`** (`@ 1922 Hz`); `0` clipping | **0 drone**, **0 hum 50/60 Hz**, **0 nhịp đồng hồ tích tắc** (`GDD §10.6`) |
| **Công thức tổng hợp tất định (`Recipe`)** | Seed `4302` (`48000 Hz`): nền phòng gỗ Mid (`70–2400 Hz`, slope `-1.35`) + Side trái/phải tách tương quan (`85–2600 Hz`, slope `-1.30`) với biên độ thở siêu chậm (`±6%`, `2` & `3` chu kỳ trên `45 s`) + 2 đợt gió khe cửa rất khẽ (`200–680 Hz` tại `7.8 s` & `31.4 s`) + 3 tiếng gỗ co cực thưa không chu kỳ (`140–720 Hz` tại `12.6 s`, `25.1 s`, `38.7 s`), gập crossfade `2.0 s`, loại DC, chuẩn hóa `-22.0 dBFS`. | `Project-authored` (`$0`), tuân thủ Mục `6.2` ưu tiên `#2` |

- **Dòng đề xuất ghi sổ `Docs/Production/AssetLicenseManifest.md` (chuyển N1/Owner duyệt khi nhập `Assets/`):**
  - `Docs/ArtDirection/Audio/Prep43/WorkshopSilence.wav` | `Project-authored (Deterministic DSP synthesis, recipe Mục 25)` | `@MeDoon33` | `Project-owned (Internal / $0)` | `Không yêu cầu attribution bên thứ ba` | `13/12/2026`.
- **Cấu hình Import khuyến nghị khi đưa vào Unity `6000.6.2f1` (`Assets/_Game/Audio/Ambience/WorkshopSilence.wav`):**
  - `Force To Mono = Off` (giữ Stereo), `Load Type = Streaming` *(hoặc `Compressed In Memory`)*, `Compression Format = Vorbis`, `Quality = 70%`, `Sample Rate Setting = Preserve Sample Rate` (`48000 Hz`), gắn `Output = Ambience` trên `ConRoiAudioMixer.mixer` (`#42`).

---

## 26. Trạng thái Kiểm định & Giới hạn `NOT RUN` của `#43`
- **`SIGNAL, LOOP & ANTI-DRONE AUDIT PASS` (Programmatic):** Đạt đầy đủ chuẩn `48000 Hz / 24-bit / Stereo / 45.000 s`, `0` clip, tương quan stereo `+0.547`, đỉnh phổ hẹp tối đa `+1.97 dB` (`0` drone/hum/tick).
- **`AUDIO LISTENING (HEADPHONES & SPEAKERS)`: `NOT RUN`** (cần kiểm nghe thực tế vòng lặp `>= 2` lượt để đánh giá cảm giác phòng gỗ tự nhiên và thay/pha thêm bản field recording thật nếu cần).
- **`UNITY IMPORT / AUDIO SINK (`TRN_01`) / REVERBZONE `#54``: `NOT RUN`** (chờ cài đúng Unity `6000.6.2f1`, đăng ký `/Assets/_Game/Audio/` và phối hợp N1/N3).
- **Giữ Issue `#43` ở trạng thái `OPEN / PARTIAL` (`Related to #43`, `Related to #9`, `Related to #32`).**
