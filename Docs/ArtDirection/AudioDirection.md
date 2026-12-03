# Audio Direction & Specification — CON RỐI

Căn cứ: GDD v3.7 §10.6, [AssetLicenseManifest.md](../Production/AssetLicenseManifest.md), [IntegrationGuide.md](../Technical/IntegrationGuide.md), [NamingConvention.md](../Technical/NamingConvention.md), [TaskDependencies.md](../Production/TaskDependencies.md).
Cập nhật: 03/12/2026 theo Issue `#9` (`P2-002` — Audio Direction).
Owner: **MeDoon33** (UI/UX, Narrative, Audio). Phối hợp: **Trug-Kin** (logic trigger/mixer/callback trong scene), **anvodangiu** (chất liệu vật lý bề mặt & tiếp xúc animation).

Tài liệu này chốt định hướng âm thanh, phân loại 7 nhóm âm thanh, ranh giới âm mô hình vs hiện trường, kiến trúc routing/priority/ducking, đặc tả không gian 2D/3D và chính sách license. Phạm vi `#9` dừng ở định hướng thiết kế; lập danh sách Cue ID chi tiết thuộc `#32` (`P2-007`), dựng `.mixer` & triển khai trong Unity thuộc `#42`–`#48`.

---

## 1. Kiểm tra hiện trạng & Phân loại baseline (`main` `f3399855`)

Đối chiếu `Docs/ArtDirection/AudioDirection.md` (02/12/2026), `AssetLicenseManifest.md`, `Investigation.unity` và 13 file `.wav` hiện có trong `Assets/`:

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

### 6.1. Kiểm kê thực tế 13 file `.wav` đang có trên `main` (`f3399855`)

Đọc trực tiếp từ header WAV trong `Assets/` và đối chiếu `AssetLicenseManifest.md`:

| Đường dẫn hiện tại | Thông số đo thực tế | Trạng thái License (`AssetLicenseManifest`) | Đánh giá dùng cho Production (`#32`, `#42`–`#46`) |
|---|---|---|---|
| `Assets/Art/Environment/JourneyV40/PageTurn.wav` | `48000 Hz`, `16-bit`, Mono, `0.650 s`, peak `-5.0 dBFS`, rms `-22.1 dBFS` | `CLEARED` (procedural project) | Có thể dùng tạm cho UI lật trang ở giai đoạn đầu; nên nâng lên 24-bit nếu làm lại bản thu sạch |
| `Assets/Art/Environment/JourneyV40/Receiver.wav` | `48000 Hz`, `16-bit`, Mono, `0.240 s`, peak `-12.1 dBFS`, rms `-30.8 dBFS` | `CLEARED` (procedural project) | Tạm dùng cho mở/nhận điện thoại ở prototype; cần kiểm nghe lại độ tự nhiên |
| `Assets/Art/Gameplay/LakeR37/Close.wav` | `22050 Hz`, `16-bit`, Mono, `0.130 s`, peak `-26.4 dBFS`, rms `-41.4 dBFS` | `CLEARED` (procedural project) | Tần số `22050 Hz` thấp, mức nhỏ; cần thay hoặc nâng lên `48 kHz 24-bit` ở `#32`/`#42` |
| `Assets/Art/Gameplay/LakeR37/Paper.wav` | `22050 Hz`, `16-bit`, Mono, `0.230 s`, peak `-26.6 dBFS`, rms `-40.7 dBFS` | `CLEARED` (procedural project) | Tần số `22050 Hz` thấp; đề xuất thay bằng bản foley giấy `48 kHz 24-bit` |
| `Assets/Art/Gameplay/LakeR37/Place.wav` | `22050 Hz`, `16-bit`, Mono, `0.160 s`, peak `-25.5 dBFS`, rms `-41.9 dBFS` | `CLEARED` (procedural project) | Tần số `22050 Hz` thấp; thay/nâng cấp ở `#44` |
| `Assets/ConRoiGame/Audio/Gỗ va.wav` | `22050 Hz`, `16-bit`, Mono, `0.080 s`, peak `-17.7 dBFS`, rms `-30.3 dBFS` | `CLEARED` (procedural project) | Cần chuẩn hóa tên không dấu (`WoodKnock.wav`) khi vào `#32`/`#44` và nâng `48 kHz` |
| `Assets/ConRoiGame/Audio/Thông báo.wav` | `22050 Hz`, `16-bit`, Mono, `0.160 s`, peak `-22.1 dBFS`, rms `-36.3 dBFS` | `CLEARED` (procedural project) | Cần chuẩn hóa tên (`PhoneNotification.wav`) và kiểm nghe trung tính |
| `Assets/ConRoiGame/Audio/Chợ vắng.wav` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-32.1 dBFS`, rms `-38.4 dBFS` | `CLEARED` (procedural project) | Ambience đang là **Mono `4.0 s` @ `22050 Hz`** — chưa đạt chuẩn Stereo `48 kHz` dài `>= 30 s`, cần thay ở `#45` |
| `Assets/ConRoiGame/Audio/Gió mặt hồ.wav` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-32.1 dBFS`, rms `-38.4 dBFS` | `CLEARED` (procedural project) | Như trên — cần thay ở `#45` |
| `Assets/ConRoiGame/Audio/Gió trên dốc.wav` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-32.1 dBFS`, rms `-38.4 dBFS` | `CLEARED` (procedural project) | Như trên — cần thay ở `#45` |
| `Assets/ConRoiGame/Audio/Phòng trọ.wav` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-35.4 dBFS`, rms `-39.4 dBFS` | `CLEARED` (procedural project) | Như trên — cần thay ở `#45` |
| `Assets/ConRoiGame/Audio/Drone.wav` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-31.3 dBFS`, rms `-35.4 dBFS` | `CLEARED` (procedural project) | **CẢNH BÁO CANON:** Gắn với hướng trạng thái mơ hồ/siêu nhiên cũ (`HinhAnhTrangThaiMo.cs`). **Không dùng cho xưởng/music GDD v3.7** |
| `Assets/ConRoiGame/Audio/Đồng hồ lớp.wav` | `22050 Hz`, `16-bit`, Mono, `4.000 s`, peak `-32.1 dBFS`, rms `-38.4 dBFS` | `CLEARED` (procedural project) | **CẢNH BÁO CANON:** Âm đồng hồ tích tắc vi phạm GDD v3.7 §10.6 (*không tiếng tích tắc gợi áp lực thời gian*). **Không dùng cho production** |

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

## 7. Kết quả kiểm nghe mẫu & Tình trạng thực tế (`NOT RUN`)

- **Kiểm tra kỹ thuật file audio đã thực hiện (`PASS` phần đọc metadata):** Đã quét toàn bộ thư mục `Assets/` tại commit `f3399855`: xác nhận có `13` file `.wav` (`2` file `48 kHz`, `11` file `22050 Hz`), `0` file `.mixer`, và `Investigation.unity` hiện có `0` `AudioSource` (đồng thời đang tồn tại `2` `AudioListener` cần N1 rà lại khi gắn audio).
- **Kiểm nghe thực tế (`Human Listening Test` & Unity Play Mode Audio): `NOT RUN`.**
  - **Lý do cụ thể:** (1) Issue `#9` là tác vụ tài liệu định hướng ở môi trường không chạy Unity Editor playback/thiết bị nghe thử tai nghe & loa của người kiểm; (2) repo hiện chưa có `AudioMixer` asset (`#42`) và chưa gắn `AudioSource` vào `Investigation.unity`; (3) 11/13 WAV hiện có là clip placeholder `22050 Hz` ngắn chưa đại diện cho chất lượng audio sản phẩm.
  - **Kế hoạch kiểm nghe ở `#42`–`#48`:** Nghe đối chiếu trên cả **tai nghe** và **loa ngoài** (ghi rõ model thiết bị phần cứng), kiểm indoor/outdoor/transition, gần–xa–quay đầu, dialogue khi có ambience/music, pause/modal/skip, volume `0%–100%` và tắt/bật chú thích chữ.

---

## 8. Danh sách dữ liệu & Callback cần N1 (`Trug-Kin`) cung cấp + Bàn giao sang `#32`

### 8.1. Dữ liệu & Callback cần N1 phối hợp ở `#13` / `#15` / `#42`–`#45`

| Hệ thống / Component | Hiện trạng trên `main` (`f3399855`) | Dữ liệu & Callback / Event N1 cần cung cấp để nối audio |
|---|---|---|
| **Audio Listener & Scene** | `Investigation.unity` hiện có `2` `AudioListener` và `0` `AudioSource` | N1 xác nhận giữ đúng **1 `AudioListener` active** trên camera chính của Player và chốt đường dẫn prefab audio/mixer (`#3`, `#13`) |
| **Khu vực & Pause (`GameplaySessionHost`)** | Có `Runtime.Location`, `Runtime.Paused`, `Runtime.Modal` | Event `OnLocationChanged(string locationId)`, `OnPauseChanged(bool paused)`, `OnModalChanged(modal)` để kích hoạt transition Ambience và Mixer Snapshot (`Ducking` / `Pause`) |
| **Tương tác & Footstep Player** | Có `InteractionTarget` (chưa gắn material tag bề mặt) | Thuộc tính chất liệu bề mặt sàn (`Wood`, `Concrete`, `Soil`, `Stone`) hoặc collider tag/material để phát đúng Foley bước chân; event bắt đầu/kết thúc inspect vật chứng |
| **Puppet Comparison (`T4`)** | Đã có `PuppetComparison.ValidatedMatch` (`UnityEvent`, hiện trống) | Giữ nguyên `ValidatedMatch` cho âm xác nhận trung tính (không cấp observation từ event này); cân nhắc thêm `UnityEvent` khi đổi thẻ (`CycleCard`/`Cord`/`Label`) hoặc cho `Button.OnClick` nối UI SFX |
| **Physical Evidence Comparison (`T5`)** | `PhysicalEvidenceComparison.cs` **chưa có `UnityEvent` audio nào** | Cung cấp event trung tính `OnModeToggled`, `OnRotated`, `OnZoomed`, `OnPlaced`, `OnComparisonAttempted(bool matched)` để nối SFX xoay/đặt vải & giày |
| **Mechanism Board (`T9`)** | `MechanismBoardUI.cs` + `MechanismSimulation.cs` (đang thuộc `UNITY_EDITOR` UI) | Cung cấp event từ simulation: `OnTensionChanged(D)`, `OnPinStateChanged(C)`, `OnGateOpened()`, `OnGateReturnStarted(float duration)`, `OnGateReturnCompleted()`, `OnBlockedByWeight()` để phát đúng 6 trạng thái âm mô hình và đồng bộ thời gian `L hồi` |
| **Phone / Dialogue / Journal** | Legacy IMGUI / chưa tách component standalone | Callback `OnDialogueLineStarted`, `OnDialogueEnded`, `OnPhoneOpened/Closed`, `OnJournalPageChanged` |

### 8.2. Điều kiện bàn giao cho `#32` (`Audio Cue Sheet`) & `#42`–`#48`
- **Sang `#32` (Cue Sheet):** Bổ sung đầy đủ cột `Cue ID chuẩn hóa` (theo `NamingConvention.md`), `Nhóm bus`, `2D/3D + Min/Max Distance`, `Clip Path`, `Nguồn/License`, `Visual/Caption đi kèm`, `Callback cần nối từ N1`, `Trạng thái kiểm nghe`. Tách riêng danh sách thay thế 4 file ambience `22050 Hz` và loại bỏ `Drone.wav` / `Đồng hồ lớp.wav`.
- **Sang `#42`–`#48`:** Chỉ tạo `AudioMixer` asset và gắn `AudioSource` thủ công trong Unity Editor sau khi `#32` chốt Cue Sheet và N1 mở contract/path ở `#3`/`#13`. Không tự ý sửa `Investigation.unity` nếu chưa nhận lock hoặc điều phối từ N1.

---

## 9. Quy chuẩn đặt tên, Ownership & Trạng thái bàn giao `#9` (`P2-002`)

- **Phạm vi file đã sửa trong `#9`:** Chỉ chỉnh sửa `Docs/ArtDirection/AudioDirection.md` (đúng lock file của MeDoon33). Không chỉnh sửa `Assets/`, `.meta`, `.wav`, `Investigation.unity`, script C#, `Packages/` hay `ProjectSettings/`.
- **Naming Audit trong phạm vi `#9`:**
  - Tiêu đề tài liệu chuẩn hóa từ `Audio Direction và Cue Sheet` thành `Audio Direction & Specification — CON RỐI` (phân biệt rõ với Issue `#32` Audio Cue Sheet; không dùng mã `S01` làm tên production).
  - Ghi nhận các tên WAV tiếng Việt có dấu/khoảng trắng đang có trong `Assets/ConRoiGame/Audio/` (`Chợ vắng.wav`, `Gió mặt hồ.wav`, `Gió trên dốc.wav`, `Gỗ va.wav`, `Phòng trọ.wav`, `Thông báo.wav`, `Drone.wav`, `Đồng hồ lớp.wav`) để chuyển sang `#32`/`#43`–`#46` chuẩn hóa tên theo chức năng/nội dung thật (ví dụ `WoodKnock.wav`, `PhoneNotification.wav`, `XuanHuongLakeAmbience.wav`) khi thay bằng nguồn `48 kHz 24-bit`; **không** đổi tên `.wav` trong `#9` để bảo toàn `.meta`/GUID.
- **Trạng thái thực tế:** Tài liệu định hướng thiết kế hoàn chỉnh phần văn bản và kiểm kê header WAV; **chưa tích hợp audio, chưa tạo `.mixer` và phần kiểm nghe thực tế là `NOT RUN`**.
