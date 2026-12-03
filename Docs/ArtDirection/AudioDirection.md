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

---

# PHẦN II — AUDIO CUE SHEET & PRODUCTION PLANNING (`#32` / `P2-007`)

Cập nhật: 03/12/2026 theo Issue `#32` (`P2-007` — Audio Cue Sheet & Production Planning).
Owner: **MeDoon33**. Phối hợp: **Trug-Kin** (N1 — callback, event runtime, scene integration), **anvodangiu** (N3 — chất liệu bề mặt & tiếp xúc animation).

---

## 10. Preflight kế thừa `#9`, Liên kết `#8` & Phân loại `KEEP / IMPROVE / MISSING` (Phase 0)

- **Artifact thực nhận từ `#9` (`P2-002`):** Nhánh `docs/9-audio-direction`, commit `b39446bd3b9ed54861307886ff5b771be97a526c`, file `Docs/ArtDirection/AudioDirection.md` (Mục 1–9), đã hợp nhất sạch với `origin/main` (`b494cc00aa2af7e78105d8f83538ddb0b7bfa694`).
- **Liên kết kiểm toán cốt truyện `#8` (`P2-006`):**
  - Tuân thủ phát hiện `NARR-CLIP-01`: **không** tạo cue âm thanh cho đoạn quay `clip` v3.6 đã loại bỏ; **không** tạo cue cho "tiếng ngã nạn nhân" hay tín hiệu đúng/sai giả thuyết.
  - Giữ ranh giới `IO-OPEN-01 OPEN` (Save/Load đĩa khóa) và không đổi evidence/observation ID (`R03R12`, `T5.fabric`, `T5.shoe`, `T9.return`).

| Hạng mục kiểm tra từ `#9` & Baseline | Phân loại | Hiện trạng thực tế & Xử lý trong `#32` |
|---|---|---|
| Định hướng 7 nhóm, ranh giới `T9` vs hiện trường, kiến trúc 7 bus & ducking (`Mục 1–5` của `#9`) | **KEEP** | Giữ nguyên làm nền; **không** viết lại định hướng đã đạt ở `#9`. |
| Kiểm kê 13 `.wav` (`2` file `48 kHz`, `11` file `22050 Hz`), `0` `.mixer`, `0` `AudioSource` trong scene | **IMPROVE** | Bổ sung quy hoạch thay thế/nâng cấp chuẩn `48 kHz 24-bit`, chuẩn hóa tên không dấu và loại bỏ `Drone.wav` / `Đồng hồ lớp.wav`. |
| Kiểm chứng license nguồn ngoài cụ thể | **IMPROVE** | Xác minh thực tế **Kenney Audio (`CC0 1.0`)** hợp lệ và **từ chối Sonniss `#GameAudioGDC`** trên GitHub public (`NO_RAW_REDISTRIBUTION`). |
| Danh mục Audio Cue Sheet 19 trường, Audio Narrative audit, Ma trận `Cue → Event → Mixer Group` & Bảng bàn giao `#42–#48` | **MISSING** | Bổ sung đầy đủ tại Mục `11–16` bên dưới. |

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
| `FOL_01` | Bước chân sàn gỗ | Foley | Xưởng (gác), Trường 203, Nhà hát, Homestay | Tiếng đế giày vừa phải trên ván gỗ cũ (`>= 4` biến thể) | Cảm nhận mặt sàn gỗ thật khi Khang di chuyển | Player di chuyển trên collider tag `Wood` | Ngừng đi / Pause / mở Modal | One-shot | 3D (`1.0`, `0.5–6 m`) | `0.18–0.28 s`, theo nhịp bước | `-12 dB` (`PROPOSED`) / `SFX_Foley` | `0` / `20 ms` | Medium-Low (`4`) | Field Rec nội bộ / Kenney Foley (`TBD`) | Project-authored / `CC0 1.0` | N1 material tag, N3 collider, `#44` | Missing | Đổi ngẫu nhiên biến thể không nghe máy; tắt ngay khi vào Inspect/Pause |
| `FOL_02` | Bước chân xi măng / gạch ẩm | Foley | Xưởng (sân khấu), Văn phòng, Chợ, Ga | Bước chân cứng gọn trên nền bê tông/gạch (`>= 4` biến thể) | Phân biệt nền sân khấu/phố với sàn gác gỗ | Player đi trên collider tag `Concrete` | Ngừng đi / Pause / Modal | One-shot | 3D (`1.0`, `0.5–6 m`) | `0.15–0.25 s`, theo nhịp bước | `-12 dB` (`PROPOSED`) / `SFX_Foley` | `0` / `20 ms` | Medium-Low (`4`) | Field Rec nội bộ / Kenney Foley (`TBD`) | Project-authored / `CC0 1.0` | N1 material tag, `#44` | Missing | Âm đanh gọn hơn gỗ; không phát khi đứng yên |
| `FOL_03` | Bước chân đất / đá ẩm | Foley | Hồ/Cầu, Dốc, Vườn Lan | Tiếng sỏi nhỏ và đất ẩm dưới đế giày (`>= 4` biến thể) | Phân biệt khu ngoài trời ẩm Đà Lạt | Player đi trên collider tag `Soil` | Ngừng đi / Pause / Modal | One-shot | 3D (`1.0`, `0.5–6 m`) | `0.20–0.32 s`, theo nhịp bước | `-13 dB` (`PROPOSED`) / `SFX_Foley` | `0` / `20 ms` | Medium-Low (`4`) | Field Rec nội bộ (`FootstepSoil_01..04.wav`) | Project-authored (`$0`) | N1 material tag, `#45` | Missing | Khớp đúng vùng ngoài trời; không kêu xào xạc to che bước/thoại |
| `FOL_04` | Chạm gỗ / mở chốt cửa | Foley | Cửa vào khu / Bàn làm việc | Tiếng gỗ chạm nhẹ hoặc tay nắm cửa mở đóng | Phản hồi vật lý khi chuyển phòng/mở cửa | Mở cửa / đóng cửa hợp lệ | Kết thúc clip | One-shot | 3D (`1.0`, `0.8–6 m`) | `0.25–0.45 s` | `-11 dB` (`PROPOSED`) / `SFX_Foley` | `0` / `30 ms` | Medium-Low (`4`) | Tái dùng tạm `Gỗ va.wav` -> thay `WoodDoorInteract.wav` (`48kHz`) | `CLEARED` (tạm) / Project-authored | N1 cửa/transition, `#44` | Improve (`22kHz` -> `48kHz`) | Chuẩn `48 kHz`; không nghe như tiếng va đập kinh dị |
| `TRN_01` | Chuyển vùng Ambience | Audio Transition | Toàn bộ 10 khu (`GameplaySessionHost`) | Crossfade mượt giữa bus `Ambience` cũ và mới | Chuyển cảnh không bị khựng âm | Event `OnLocationChanged` | Hoàn tất crossfade | Transition | 2D (`0.0`) | Crossfade `1.0–1.5 s` (`PROPOSED`) | Snapshot `Ambience` | `1.2 s` / `1.2 s` | Medium (`3`) | Logic Unity AudioMixer Snapshot | N/A (Logic + Mixer) | `#13`, `#42`, `#45` | Missing | Đi qua lại giữa `office` ↔ `workshop` không pop/click, không chồng 2 bed lâu |
| `TRN_02` | Ducking soi vật / Bàn T9 | Audio Transition | `Modal == Inspect / Comparison / T9` | Hạ nền `Ambience` (`-4` đến `-6 dB`) & `Music` để làm nổi âm vật chứng/cơ cấu | Tăng độ rõ khi soi vật và thử `T9` | Vào `Inspect`/`Comparison`/`T9` | `Modal == None` (`Cancel`/`Close`) | Transition | Snapshot | Attack `150 ms`, Release `350 ms` | `-6 dB` nền (`PROPOSED`) | `150 ms` / `350 ms` | High (`2`) | AudioMixer Snapshot `InspectionDuck` | N/A (Mixer `#42`) | `#13`, `#42` | Missing | Mở/đóng Inspect liên tục không bị giật volume; nhả mượt khi đóng |
| `TRN_03` | Pause Audio Snapshot | Audio Transition | Toàn game (`Runtime.Paused == true`) | Dừng simulation `SFX_Mechanism`/`SFX_Foley`, hạ `Ambience`/`Music` `-12 dB` | Ngừng thế giới khi tạm dừng, giữ rõ `UI` | `Runtime.Paused = true` (`Esc`) | `Runtime.Paused = false` | Transition | Snapshot | Attack `80 ms`, Release `200 ms` | `UI 0 dB`, Nền `-12 dB` | `80 ms` / `200 ms` | High (`2`) | AudioMixer Snapshot `Paused` | N/A (Mixer `#42`) | `#13`, `#21`, `#42` | Missing | Tiếng `L hồi` (`MEC_04`) đóng băng khi Pause và chạy tiếp đúng chỗ khi Resume |

### 12.3. Nhóm Interaction SFX (`INT_01` – `INT_08`) — Vật chứng & Hiện trường thật

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `INT_01` | Cầm / lật giấy & mật thư | Interaction | Thư `T1`, Nháp `T2`, Phiếu `Đ2`, Biên bản `Đ3`, Bản dịch `Đ5`, Sổ `Đ1/Đ6` | Tiếng giấy dày/cũ sột soạt nhẹ (`>= 3` biến thể) | Cảm nhận chất liệu giấy tư liệu thật | Mở xem (`TryInspect`), lật trang hoặc xoay giấy (`T2`) | Cooldown `150 ms` / hết clip | One-shot | 2D (`0.0` UI) / 3D (`0.5–4 m`) | `0.20–0.45 s` | `-10 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `30 ms` | Medium (`3`) | Tạm `Paper.wav` -> thay bằng Field Rec `PaperInspect_01..03.wav` (`48kHz`) | `CLEARED` (tạm) / Project-authored | `#24`, `#44`, `#80` | Improve (`22kHz` -> `48kHz`) | Xoay liên tục không rè do cooldown; phân biệt được với tiếng gỗ/kim loại |
| `INT_02` | Soi & xoay mảnh vải / cổ tay áo | Interaction | `T5` (`fabric`, `coat`) tại Xưởng & Homestay | Tiếng sột soạt sợi vải thô cọ nhẹ | Nhận biết chất vải khi xoay/đặt đối chiếu | `PhysicalEvidenceComparison` ở `FabricMode` (`Rotate`/`Place`) | Cooldown `150 ms` / hết clip | One-shot | 2D gần (`0.0`) | `0.18–0.35 s` | `-12 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `30 ms` | Medium (`3`) | Field Rec nội bộ (`FabricHandle_01..03.wav`, `48kHz`) — *Cấm dùng `ParcelCloth.wav` legacy* | Project-authored (`$0`) | `#13` (`T5` event), `#27`, `#44` | Missing | Xoay/đặt vải có âm khác rõ với giày (`INT_03`); **không** phát âm đáp án đúng |
| `INT_03` | Xoay & đặt mẫu giày | Interaction | `T5` (`shoeprint`, `shoe`, `shoecontrol`) | Tiếng đế cao su/da giày đặt khẽ lên bàn soi | Cảm nhận khối lượng đế giày thật khi so gót mòn | `PhysicalEvidenceComparison` ở `ShoeMode` (`Rotate`/`Place`) | Cooldown `150 ms` / hết clip | One-shot | 2D gần (`0.0`) | `0.18–0.30 s` | `-11 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `20 ms` | Medium (`3`) | Field Rec nội bộ (`ShoePlace_01..03.wav`, `48kHz`) | Project-authored (`$0`) | `#13` (`T5` event), `#27`, `#44` | Missing | Đặt đế mẫu khớp khung không kêu vang lớn quá mức; rõ với tai nghe & loa |
| `INT_04` | Soi & ghép hộp đinh (`T7`) | Interaction | `T7` (3 hộp đinh + vòng bụi trên thanh `L`) | Tiếng nắp hộp thiếc/gỗ nhẹ kèm tiếng đinh lắc rất khẽ | Phân biệt vật chứng hộp đinh với lan can | Chọn/xoay/đặt thử hộp đinh ở `T7` | Hết clip | One-shot | 2D gần (`0.0`) | `0.22–0.40 s` | `-11 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `25 ms` | Medium (`3`) | Field Rec nội bộ (`NailBoxHandle.wav`) | Project-authored (`$0`) | `#28`, `#44`, `#76` | Missing | Không dùng âm báo hộp đúng/sai khác nhau; 3 hộp có cùng chất liệu |
| `INT_05` | Kiểm tra rối `R-03`/`R-12` & dây (`T4`/`T8`) | Interaction | Xưởng (`r03`, `r12`, `T4`, `T8`) | Tiếng khớp gỗ rối cọ nhẹ và dây treo xê dịch | Truyền cảm giác rối gỗ sân khấu và dụng cụ sửa | Cầm/xoay `R-03`/`R-12` hoặc đổi thẻ sửa `T4`/`T8` | Hết clip | One-shot | 2D/3D (`0.5–4 m`) | `0.20–0.40 s` | `-11 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `30 ms` | Medium (`3`) | Field Rec nội bộ (`WoodPuppetJoint.wav`) | Project-authored (`$0`) | `#27`, `#28`, `#44` | Missing | Không gợi cảm giác rối "sống/cựa quậy"; rõ chất gỗ khô |
| `INT_06` | Khám hiện trường `M`, `D`, khe chèn, chốt `C` | Interaction | Xưởng thật (`hook`, `mechanism`, `D`, `C`) | Tiếng chạm tay nhẹ vào dây thừng lớn / chốt kim loại cố định tại xưởng (nền phòng có reverb tự nhiên) | Khẳng định đây là **vật thật cỡ lớn tại xưởng**, tách hẳn mô hình `T9` | Khám (`E`) vào `M`, đoạn dây `D`, khe `L`, chốt `C` hoặc sổ `~18:00` | Hết clip | One-shot | 3D (`1.0`, `0.5–4 m`) | `0.20–0.45 s` | `-10 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `30 ms` | Medium (`3`) | Field Rec nội bộ (`WorkshopRealRopeCheck.wav`) | Project-authored (`$0`) | `#18`, `#44` | Missing | Nghe có độ nặng & vang xưởng thật, tách sắc thái rõ với `MEC_01`..`MEC_06` |
| `INT_07` | Cầm / cất vật vào hồ sơ (`TryStow`/`R`) | Interaction | Toàn màn chơi (`TryHold`, `TryStow`, `TryPlace`) | Tiếng đặt gọn vật dụng lên bàn hoặc cất vào túi áo gọn nhẹ | Phản hồi thao tác cầm–đặt–cất rõ ràng | `TryHold` / `TryStow` / `TryPlace` thành công | Hết clip | One-shot | 2D (`0.0`) | `0.16–0.28 s` | `-12 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `20 ms` | Medium (`3`) | Tạm `Place.wav` (`22kHz`) -> nâng `ItemStow.wav` (`48kHz`) / Kenney Impact | Project-authored / `CC0 1.0` | `#13`, `#44` | Improve (`22kHz` -> `48kHz`) | Phát đúng một lần mỗi lần cất/đặt; không kẹt âm khi spam `R` |
| `INT_08` | Mở / đóng Điện thoại (`S-05`) | Interaction | UI Phone (`Media`/Phone toggle) | Tiếng lẫy nhựa/khóa nắp điện thoại mở & đóng gọn | Tách nhịp rút điện thoại với mở sổ tay giấy | Mở Phone / Đóng Phone (`Cancel`) | Hết clip | One-shot | 2D (`0.0`) | `0.18–0.25 s` | `-11 dB` (`PROPOSED`) / `SFX_Interaction` | `0` / `20 ms` | Medium (`3`) | Tạm `Receiver.wav` (`48kHz 16-bit`) -> kiểm nghe nâng 24-bit | `CLEARED` (`AssetLicenseManifest`) | `#23`, `#44` | Keep (tạm) / Kiểm nghe | Rõ phân biệt với lật giấy sổ `UI_03`; có Audio Caption |

### 12.4. Nhóm Mechanism SFX (`MEC_01` – `MEC_07`) — Mô hình bản sao `T9` (GDD v3.7 §10.6)

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `MEC_01` | Mô hình: `D` căng | Mechanism | Bàn cơ cấu `T9` (dây `D` mô hình) | Tiếng dây mảnh kéo căng có độ rít nhẹ ngắn (`Dry`) | Phân biệt trạng thái `D` đang chịu lực kéo | Simulation `T9`: `pull` bật hoặc gắn `M` làm `ropeTaut = true` | Chốt kết thúc hoặc thả `D` | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.30–0.50 s`, `0 ms` delay | `-9 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `30 ms` | High-Med (`3`) | Field Rec mô hình nhỏ / DAW (`Mech_RopeTaut.wav`) | Project-authored (`$0`) | `#13`, `#29`, `#44` | Missing | Nghe tách biệt rõ với `C nhả` (`MEC_02`); kèm Audio Caption `[Dây D căng]` |
| `MEC_02` | Mô hình: `C` nhả | Mechanism | Bàn cơ cấu `T9` (chốt `C` mô hình) | Tiếng chốt kim loại mảnh bật nhả ngắn, âm sắc **hơi cao** (`Dry`) | Nhận biết ngay khoảnh khắc `C` tách ngàm | Simulation `T9`: `latched` chuyển `true -> false` | Hết clip | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.12–0.20 s`, đúng frame nhả | `-8 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `15 ms` | High-Med (`3`) | Field Rec / Kenney Impact (`Mech_LatchRelease.wav`) | Project-authored / `CC0 1.0` | `#13`, `#29`, `#44` | Missing | Nghe riêng phân biệt được với `C cài` (`MEC_05`); kèm Caption `[Chốt C nhả]` |
| `MEC_03` | Mô hình: `L` mở | Mechanism | Bàn cơ cấu `T9` (cánh `L` mô hình) | Tiếng bản lề nhỏ và thanh gỗ mô hình xoay mở dưới lực đẩy (`Dry`) | Cho biết cánh `L` vừa thắng lực hồi để mở ra | Simulation `T9`: `angle` bắt đầu tăng `> 0` khi có lực giữ/đẩy | Hết góc mở / hết clip | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.35–0.65 s` | `-10 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `40 ms` | High-Med (`3`) | Field Rec mô hình gỗ/bản lề (`Mech_GateOpen.wav`) | Project-authored (`$0`) | `#13`, `#29`, `#44` | Missing | Khớp chuyển động góc mở; không nghe nặng như cửa lớn |
| `MEC_04` | Mô hình: `L` hồi hữu hạn | Mechanism | Bàn cơ cấu `T9` (lò xo/đối trọng `L`) | Tiếng lò xo/đối trọng giảm tốc kéo cánh `L` hồi đều (`Dry`, pitch ổn định) | Chứng minh bằng thính giác rằng `L` mất **thời gian hữu hạn** để hồi | `OnGateReturnStarted(duration)`: từ lúc `angle` giảm đều về `0` | `angle == 0` hoặc `Paused` hoặc đóng bảng `T9` | Loop / Timed | 2D / 3D gần (`0.0–0.7`) | **Khớp chính xác thời lượng hồi `T9`** (tua nhanh chỉnh speed/cutoff sạch) | `-10 dB` (`PROPOSED`) / `SFX_Mechanism` | `20 ms` / `40 ms` | High-Med (`3`) | Field Rec / DAW synthesis (`Mech_GateReturnLoop.wav`) | Project-authored (`$0`) | `#13` (`duration` callback), `#44` | Missing | Dừng đúng khoảnh khắc `L` chạm `0` (cài chốt); tua nhanh không lệch hoặc rè |
| `MEC_05` | Mô hình: `C` cài | Mechanism | Bàn cơ cấu `T9` (chốt `C` mô hình) | Tiếng "cạch" **thấp và đục hơn rõ rệt** so với `MEC_02` (`Dry`) | Xác nhận chốt `C` đã bắt lại vào ngàm khi `D` chùng & `L=0` | Simulation `T9`: `latched` chuyển `false -> true` | Hết clip | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.15–0.22 s`, đúng frame cài | `-8 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `20 ms` | High-Med (`3`) | Field Rec / Kenney Impact (`Mech_LatchLock.wav`) | Project-authored / `CC0 1.0` | `#13`, `#29`, `#44` | Missing | Test nghe mù: người mới phân biệt 100% giữa `C nhả` (cao/gọn) và `C cài` (thấp/đục) |
| `MEC_06` | Mô hình: Dựa khi chốt cài | Mechanism | Bàn cơ cấu `T9` (cánh `L` bị `C` giữ) | Tiếng thanh gỗ mô hình chịu lực cọt kẹt nhẹ, **tuyệt đối không tiếng chốt bật** | Minh họa `T9-01`/`T9-08`: lực dựa không mở được `L` khi `D` chùng | Simulation `T9`: `lean == true && latched == true` | Hết clip | One-shot | 2D / 3D gần (`0.0–0.7`) | `0.25–0.40 s` | `-11 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `30 ms` | High-Med (`3`) | Field Rec mô hình gỗ (`Mech_WoodCreakLocked.wav`) | Project-authored (`$0`) | `#13`, `#29`, `#44` | Missing | Không chứa âm kim loại chốt; kèm Caption `[Cánh L giữ chặt, chốt C vẫn cài]` |
| `MEC_07` | Mô hình: Gạt công tắc / gắn `M` hoặc chèn | Mechanism | Bàn cơ cấu `T9` (`UI` bảng mô hình) | Tiếng gạt chốt gỗ/công tắc cơ khí nhẹ khi chọn tình huống/gắn `M`/thả dây | Phản hồi thao tác điều khiển bàn mô hình | Bấm nút tình huống, `Thả dây`, `Ghi quan sát` trên `T9` | Hết clip | One-shot | 2D (`0.0`) | `0.08–0.15 s`, cooldown `100 ms` | `-12 dB` (`PROPOSED`) / `SFX_Mechanism` | `0` / `15 ms` | High (`2`) | Kenney Interface/Impact (`CC0`) hoặc Field Rec | `CC0 1.0` / Project-authored | `#29`, `#44` | Missing | Không báo đáp án; bấm liên tục không chói |

### 12.5. Nhóm UI SFX (`UI_01` – `UI_07`) — Đảm bảo tính trung tính điều tra

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `UI_01` | Di chuyển focus / hover nút | UI SFX | Toàn bộ UI `S-01`..`S-13` | Tiếng chạm nhẹ cực khẽ (`soft tick` gỗ/giấy) | Hỗ trợ điều hướng bàn phím/tay cầm rõ ràng | Khi đổi focus hoặc hover button hợp lệ | Cooldown `80 ms` | One-shot | 2D (`0.0`) | `0.04–0.08 s` | `-16 dB` (`PROPOSED`) / `UI` | `0` / `10 ms` | High (`2`) | Kenney UI/Interface Sounds (`CC0`) | `CC0 1.0` | `#20–#31`, `#42` | Missing | Không gây mỏi tai khi bấm Tab/D-pad nhanh; hoạt động cả khi Pause |
| `UI_02` | Bấm nút / chuyển Tab | UI SFX | Mọi Primary/Secondary/Tab Button | Tiếng nhấn phím cơ học nhẹ gọn, ấm | Xác nhận thao tác bấm đã nhận | Click / Submit trên Button đang active | Cooldown `90 ms` | One-shot | 2D (`0.0`) | `0.07–0.12 s` | `-12 dB` (`PROPOSED`) / `UI` | `0` / `15 ms` | High (`2`) | Kenney Interface Sounds (`CC0`) | `CC0 1.0` | `#20–#31`, `#42` | Missing | Tách rõ giữa hover (`UI_01`) và bấm (`UI_02`); hoạt động cả khi Pause |
| `UI_03` | Mở / đóng / lật trang Sổ tay (`S-07`) | UI SFX | Journal (`P`) / Inventory | Tiếng bìa sổ đóng/mở & lật trang giấy ngắn | Giữ cảm giác hồ sơ giấy cũ của GDD §10.4 | Mở `Journal`, chuyển trang, đóng (`Close.wav` cũ nâng cấp) | Cooldown `120 ms` | One-shot | 2D (`0.0`) | `0.15–0.35 s` | `-11 dB` (`PROPOSED`) / `UI` | `0` / `20 ms` | High (`2`) | Tạm `PageTurn.wav` (`48kHz`) / `Close.wav` (`22kHz` nâng cấp) | `CLEARED` (`AssetLicenseManifest`) | `#25`, `#26`, `#42` | Keep (tạm `PageTurn`) / Improve (`Close`) | Mở/đóng nhanh không chồng tiếng; vẫn hoạt động trên UI hồ sơ |
| `UI_04` | Ghi quan sát / Ghi chú `T10` / Gắn căn cứ | UI SFX | `RecordObservation`, `MarkNote` (`T10`), `ToggleGround` | Tiếng ngòi bút chấm/gạch giấy gọn trung tính | Báo đã lưu ghi nhận vào hồ sơ mà **không** xác nhận đúng sai | Bấm Ghi quan sát / Đánh dấu `T10` / Gắn-bỏ căn cứ | Hết clip | One-shot | 2D (`0.0`) | `0.10–0.18 s` | `-11 dB` (`PROPOSED`) / `UI` | `0` / `15 ms` | High (`2`) | Field Rec ngòi bút/giấy (`UI_JournalWrite.wav`) | Project-authored (`$0`) | `#26`, `#29`, `#31`, `#44` | Missing | Ba mark `mâu thuẫn/phù hợp/chưa phân biệt` dùng **cùng 1 âm trung tính** |
| `UI_05` | Phản hồi đối chiếu **"Ghép được"** (Trung tính) | UI SFX | `T2`, `T4` (`ValidatedMatch`), `T5` (`Place` khớp), `T7` | Tiếng khớp giấy/chốt mộc nhỏ gọn (cùng họ âm sắc sổ tay, **không** chuông vang) | Báo hai vật ăn khớp cơ học, không phải âm chiến thắng | `Match` tại `T2`/`T4`/`T5`/`T7` | Hết clip | One-shot | 2D (`0.0`) | `0.14–0.22 s` | `-11 dB` (`PROPOSED`) / `UI` | `0` / `20 ms` | High (`2`) | Field Rec nội bộ (`UI_CompareMatchNeutral.wav`) | Project-authored (`$0`) | `#13` (`T4/T5`), `#44` | Missing | Test nghe mù: không mang âm sắc "ting chiến thắng" game show |
| `UI_06` | Phản hồi đối chiếu **"Không ghép được"** (Trung tính) | UI SFX | `T2`, `T4` (sai), `T5` (`Place` lệch), `T7` | Tiếng đặt nhẹ trượt/khựng gỗ-giấy êm (cùng âm lượng với `UI_05`, **không** buzzer phạt) | Báo chưa khớp chi tiết để thử lại bình tĩnh | `Mismatch` tại `T2`/`T4`/`T5`/`T7` | Hết clip | One-shot | 2D (`0.0`) | `0.12–0.20 s` | `-12 dB` (`PROPOSED`) / `UI` | `0` / `20 ms` | High (`2`) | Field Rec nội bộ (`UI_CompareMismatchNeutral.wav`) | Project-authored (`$0`) | `#13` (`T4/T5`), `#44` | Missing | Nghe dịu, không gây căng thẳng hay phạt tinh thần |
| `UI_07` | Thông báo điện thoại / Nút bị khóa | UI SFX | `Phone` alert / `Confirm` / `Disabled` / `Locked` | Tiếng rung nhẹ/tít trầm ngắn (hoặc gỗ cạch khẽ cho nút khóa) | Báo trạng thái hệ thống/khóa rõ ràng | Nhận tin mới trên Phone hoặc bấm vào vùng chưa mở khóa | Cooldown `180 ms` | One-shot | 2D (`0.0`) | `0.12–0.22 s` | `-12 dB` (`PROPOSED`) / `UI` | `0` / `20 ms` | High (`2`) | Tạm `Thông báo.wav` (`22kHz`) -> nâng `UI_SystemNotice.wav` (`48kHz`) / Kenney UI (`CC0`) | `CLEARED` (tạm) / `CC0 1.0` | `#23`, `#42` | Improve (`22kHz` -> `48kHz`) | Không giật mình; kèm Audio Caption/icon khóa |

### 12.6. Nhóm Music (`MUS_01` – `MUS_05`) & Dialogue (`DLG_01` – `DLG_02`)

| Cue ID | Tên chức năng | Nhóm âm | Địa điểm / Đối tượng | Mô tả âm thanh | Mục đích thiết kế | Điều kiện kích hoạt | Điều kiện dừng | Loại phát | Không gian | Timing & Thời lượng | Volume & Mixer Group | Fade In / Out | Priority | Nguồn asset | License & Attribution | Dependency | Trạng thái SX | Tiêu chí kiểm thử |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `MUS_01` | Nhạc nền Văn phòng & Menu | Music | Main Menu (`S-01`), Văn phòng (`office`) | Guitar mộc tối giản kết hợp nốt piano thưa, nhịp chậm, hơi hoài niệm Đà Lạt xưa | Đặt tông trầm tĩnh, nhân bản trước khi vào án | Ở `S-01` hoặc `Location == office` | Vào `workshop` (fade out `2.0 s`) | Loop | 2D (`0.0`) | `60–90 s` loop sạch (`PROPOSED`) | `-18 dB` (`PROPOSED`) / `Music` | `2.0 s` / `2.0 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_OfficeReflective.wav`) | Project-authored (`$0`) | `#46`, `#20` | Missing | **Tuyệt đối tắt/về 0** khi ở `workshop`; không mang màu kinh dị |
| `MUS_02` | Nhạc chuyển khu (Đà Lạt xưa) | Music | Chuyển giữa các đầu mối ngoài trời (`lake/market/school/slope`) | Giai điệu ngắn gọn (`guitar mộc + bộ gõ gỗ` cực nhẹ), thưa nốt | Gắn kết không gian ký ức giữa các khu đầu mối | Khi chuyển giữa 4 khu đầu mối (tần suất tiết chế, có cooldown giữa các lần phát `>= 90 s`) | Khi bắt đầu `Dialogue`, vào `workshop` hoặc hết bản nhạc | One-shot / Short Loop | 2D (`0.0`) | `20–35 s` (`PROPOSED`) | `-19 dB` (`PROPOSED`) / `Music` | `1.5 s` / `2.0 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_DalatTransition.wav`) | Project-authored (`$0`) | `#46` | Missing | Không phát lặp lại liên tục gây mệt; duck `-10 dB` ngay khi thoại bật |
| `MUS_03` | Nhạc Ending `C` — Hoàn tất hồ sơ | Music | Ga Đà Lạt (`Ending == Complete`) | Piano nhẹ + guitar mộc ấm, khép hợp âm mở nhẹ nhõm nhưng giữ sự trang trọng của vụ án | Ghi nhận hoàn tất bảo vệ Lan & giữ sự thật trung thực | `EndingPlaying && state.ending == Complete` | Thoát trình diễn Ending | One-shot | 2D (`0.0`) | `45–75 s` (`PROPOSED`) | `-16 dB` (`PROPOSED`) / `Music` | `1.5 s` / `2.5 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_EndingComplete.wav`) | Project-authored (`$0`) | `#46`, `#31` | Missing | Nhẹ nhõm nhưng **không** hoành tráng kiểu ăn mừng chiến thắng |
| `MUS_04` | Nhạc Ending `A-treo` — Điều tra còn mở | Music | Ga Đà Lạt (`Ending == Open`) | Nốt piano đơn & dây đàn buông lửng ở quãng treo, trầm lắng | Thể hiện vụ án chưa khép hết câu hỏi nhưng trung thực | `EndingPlaying && state.ending == Open` | Thoát trình diễn Ending | One-shot | 2D (`0.0`) | `40–65 s` (`PROPOSED`) | `-16 dB` (`PROPOSED`) / `Music` | `1.5 s` / `2.5 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_EndingOpen.wav`) | Project-authored (`$0`) | `#46`, `#31` | Missing | Không mang cảm giác trách phạt hay thất bại đạo đức |
| `MUS_05` | Nhạc Ending `A-sai` — Khẳng định sai/vượt chứng cứ | Music | Ga Đà Lạt (`Ending == Unsupported`) | Trầm, nặng nốt thấp tiết chế bằng guitar/piano trầm, **không** giễu cợt hay chói tai | Phản ánh hệ quả nghiêm túc khi cáo buộc thiếu căn cứ | `EndingPlaying && state.ending == Unsupported` | Thoát trình diễn Ending | One-shot | 2D (`0.0`) | `40–65 s` (`PROPOSED`) | `-16 dB` (`PROPOSED`) / `Music` | `1.5 s` / `2.5 s` | Lowest (`6`) | Sáng tác nội bộ (`Music_EndingUnsupported.wav`) | Project-authored (`$0`) | `#46`, `#31` | Missing | Nặng tâm lý nhưng không chói gắt hoặc chế giễu |
| `DLG_01` | Thoại trực tiếp NPC | Dialogue | Các điểm gặp 10 NPC (`S-04`) | Giọng tiếng Việt tự nhiên rõ ràng; cụm `STAND BY` phát âm rõ theo ngữ cảnh | Truyền đạt lời khai & thái độ bình thường | `TryAskTopic` thành công *(chỉ chạy audio nếu `#47` duyệt thu voice)* | Kết thúc câu thoại, Skip hoặc `Cancel()` | One-shot | 3D (`0.9`, `1.5–10 m`, `Doppler=0`) | Theo câu (`1.5–8.0 s` `TBD`) | `0 dB` chuẩn `-16 LUFS` / `Dialogue` | `10 ms` / `30 ms` | Highest (`1`) | Thu âm nội bộ sau quyết định (`PENDING`) | Project-authored + Văn bản đồng ý diễn viên lồng tiếng | `#36`, `#37`, `#47` | **PENDING (`#47`)** | Luôn kèm phụ đề TV đầy đủ; tắt sạch khi Skip/Cancel; không chứa hint ngoài chữ |
| `DLG_02` | Thoại Điện thoại (`Phương`) | Dialogue | Văn phòng / Gọi di động (`S-05`) | Giọng Phương qua bộ lọc band-pass điện thoại nhẹ (`300 Hz–3.4 kHz`), giữ độ rõ phụ âm tiếng Việt | Phân biệt liên lạc từ xa với gặp mặt trực tiếp | Cuộc gọi từ Phương (`PENDING #47`) | Cúp máy / đóng Phone / kết thúc câu | One-shot | 2D (`0.0`) | Theo câu (`TBD`) | `0 dB` / `Dialogue` | `10 ms` / `20 ms` | Highest (`1`) | Thu âm nội bộ + EQ nhẹ (`PENDING`) | Project-authored + Văn bản đồng ý diễn viên lồng tiếng | `#23`, `#36`, `#37`, `#47` | **PENDING (`#47`)** | Đọc rõ trên cả loa laptop nhỏ; không rè khi EQ band-pass |

---

## 13. Kiểm toán Audio Narrative & Ma trận `Cue → Event → Mixer Group` (Phase 3 & Deliverable 4)

### 13.1. Kiểm toán 6 nguyên tắc Audio Narrative
1. **Không khí theo địa điểm (`AMB_01`–`AMB_10`):** Giữ độ tương phản tự nhiên giữa các khu ngoài trời Đà Lạt (hồ, chợ, dốc, ga) và sự tĩnh nặng của **Xưởng** (`AMB_02`), giúp người chơi tập trung quan sát hiện trường mà không dùng âm kinh dị (`Drone.wav` loại bỏ).
2. **Phản hồi hành động không định hướng (`UI_04`–`UI_06`, `INT_01`–`INT_08`):** Mọi hành động xoay/đặt ở `T2/T5/T7` và đánh dấu `T10` đều dùng âm trung tính. Âm `"Ghép được"` (`UI_05`) chỉ báo hai mép vật lý ăn khớp như tiếng sập khóa gỗ/giấy nhỏ — tuyệt đối không mang âm hưởng *"Ting! Đúng hung thủ!"*.
3. **Nhận biết cơ cấu `T9` qua âm thanh độc lập nhưng đồng bộ hình (`MEC_01`–`MEC_06`):** Dùng cặp âm cao/mảnh (`C nhả`, `MEC_02`) vs thấp/đục (`C cài`, `MEC_05`), kết hợp âm kéo dài đồng bộ thời lượng thật của `L hồi` (`MEC_04`) và tiếng gỗ chịu lực không có tiếng chốt (`MEC_06`) để củng cố nhận thức luật hồi hữu hạn. Tất cả đều **Dry** (gần tai), đối lập với độ vang ẩm của hiện trường (`INT_06`).
4. **Dẫn dắt cảm xúc tiết chế (`MUS_01`–`MUS_05`):** Không dùng nhạc ở Xưởng và không dùng nhạc kịch tính khi gặp Khải hay Tùng (tránh ngầm buộc tội nhân vật qua âm nhạc). Ba ending dùng 3 biến thể mộc để phản chiếu trọng lượng hồ sơ một cách nhân bản.
5. **Khoảng lặng có chủ đích:** Giữ im lặng phần nhạc trong suốt toàn bộ quá trình khám xưởng, thử `T9` và suy ngẫm tại bảng `T10`. Không có tiếng tích tắc (`Đồng hồ lớp.wav` loại bỏ) để bảo đảm không tạo áp lực thời gian giả.
6. **Dialogue, Phụ đề & Audio Captions (`GDD §10.6`):** Vì quyết định thu lồng tiếng (`#47`) còn **PENDING**, bản đầu game dựa 100% vào **Phụ đề tiếng Việt** và **Audio Captions** bật/tắt được cho mọi cue có giá trị thông tin cơ cấu/vật chứng (`MEC_01`–`MEC_06`, `INT_08`, `DLG_01`–`DLG_02`).

### 13.2. Ma trận `Audio Cue ID → Event / Trạng thái → Mixer Group → Chú thích chữ (Captions)`

| Cue ID | Nhóm | Mixer Group | Event / Nguồn kích hoạt hiện có hoặc cần N1 bổ sung | Audio Caption (khi bật tùy chọn Chú thích âm thanh) |
|---|---|---|---|---|
| `AMB_01`..`AMB_10` | Ambience | `Ambience` | `[Cần N1 #13]` `GameplaySessionHost.OnLocationChanged(locationId)` | *(Tuỳ chọn hiển thị tên nền khu vực nhẹ ở chuyển khu hoặc không bật spam)* |
| `TRN_02`, `TRN_03` | Transition | `Master` (Snapshot) | `[Cần N1 #13]` `Runtime.OnModalChanged`, `Runtime.OnPauseChanged` | N/A |
| `FOL_01`..`FOL_03` | Foley | `SFX_Foley` | `[Cần N1 #13/#44]` Player movement controller + surface material tag (`Wood`/`Concrete`/`Soil`) | *(Không hiện caption bước chân mặc định để tránh nhiễu chữ)* |
| `INT_01`..`INT_05`, `INT_07` | Interaction | `SFX_Interaction` | `[Cần N1 #13]` `TryInspect`, `TryHold/Stow/Place`, `PhysicalEvidenceComparison.OnRotated/OnPlaced` | `[Tiếng giấy sột soạt]` / `[Tiếng vải cọ nhẹ]` / `[Tiếng đặt đế giày]` / `[Tiếng khớp gỗ rối]` |
| `INT_08` | Interaction | `SFX_Interaction` | `[Cần N1 #13]` Phone Open/Close callback | `[Tiếng mở điện thoại]` / `[Tiếng cúp máy]` |
| `MEC_01`..`MEC_06` | Mechanism `T9` | `SFX_Mechanism` | `[Cần N1 #13/#29]` `MechanismSimulation` events (`OnTensionChanged`, `OnLatchReleased`, `OnGateOpened`, `OnGateReturnStarted(dur)`, `OnLatchLocked`, `OnBlockedByLatch`) | `[Dây D căng]` · `[Chốt C nhả]` · `[Cánh L mở]` · `[Cánh L đang hồi đóng]` · `[Chốt C cài]` · `[Cánh L giữ chặt, chốt C vẫn cài]` |
| `UI_01`..`UI_04`, `UI_07` | UI SFX | `UI` | `[Đã có phần UI]` `Button.OnClick` / EventSystem `OnSelect` / `HypothesisBoardUI` / `ConclusionPanelUI` | `[Ghi chú vào hồ sơ]` · `[Thông báo điện thoại]` · `[Mục đang khóa]` |
| `UI_05`, `UI_06` | UI SFX | `UI` | `[Có một phần]` `PuppetComparison.ValidatedMatch` (khớp T4); `[Cần N1 #13]` `PhysicalEvidenceComparison.OnComparisonAttempted(bool)` | `[Hai mẫu ăn khớp vật lý]` / `[Hai mẫu chưa khớp]` |
| `MUS_01`..`MUS_05` | Music | `Music` | `[Cần N1 #13/#46]` `OnLocationChanged`, `FullInvestigationRuntime.TryStartEndingPresentation` + `state.ending` | *(Tên đoạn nhạc/không khí tùy chọn ở ending nếu cần)* |
| `DLG_01`..`DLG_02` | Dialogue | `Dialogue` | `[Cần N1 #13/#47]` `TryAskTopic` / `OnDialogueLineStarted` | **Bắt buộc phụ đề tiếng Việt đầy đủ toàn bộ câu thoại** |

---

## 14. Asset Sourcing, Kiểm chứng License & Danh sách cần sản xuất (Phase 4)

### 14.1. Kiểm chứng nguồn & Chính sách phân phối thực tế

| Nguồn tài nguyên | Đường dẫn / URL gốc | Tác giả | License | Điều kiện Attribution | Chỉnh sửa & Phân phối GitHub public | Định dạng | Tình trạng xác minh |
|---|---|---|---|---|---|---|---|
| **11/13 WAV có sẵn** (`PageTurn`, `Receiver`, `Close`, `Paper`, `Place`, `Chợ vắng`, `Gió mặt hồ`, `Gió trên dốc`, `Gỗ va`, `Phòng trọ`, `Thông báo`) | Repo `Assets/Art/...` & `Assets/ConRoiGame/Audio/` | Project procedural (`Tone8`, `LakeR37`, `JourneyV40`) | **Project-cleared** (`AssetLicenseManifest.md`) | Không (thuộc dự án) | Được phép (phi thương mại theo xác nhận chủ) | WAV (`2` file `48kHz`, `9` file `22050Hz` 16-bit Mono) | **VERIFIED** (`inspect_audio.py`: dùng tạm hoặc nâng chuẩn `48 kHz 24-bit`; đổi tên không dấu khi thay) |
| **2/13 WAV vi phạm canon** (`Drone.wav`, `Đồng hồ lớp.wav`) | `Assets/ConRoiGame/Audio/` | Project procedural | Project-cleared | N/A | **CẤM DÙNG cho GDD v3.7** (`Drone` siêu nhiên cũ, `Đồng hồ` timer) | WAV `22050Hz` | **REJECTED FOR CANON** (chỉ giữ file cũ không phá `.meta` nếu legacy còn trỏ tới) |
| **5 WAV `EXCLUDED`** (`V39_Step`, `V39_Wire`, `PaperRustle`, `ParcelCloth`, `Watering`) | Không có trong repo public | Không xác định | **UNKNOWN** | Không rõ | **CẤM NHẬP LẠI (`EXCLUDED`)** | WAV | **BLOCKED / EXCLUDED** (`AssetLicenseManifest.md`) |
| **Field Recording & DAW Synthesis nội bộ** | Thư mục sản xuất mới trong `Assets/ConRoiGame/Audio/` (theo Issue `#42–#46`) | Nhóm CON RỐI (`MeDoon33`) | **Project-authored (`$0`)** | Không | Toàn quyền chỉnh sửa & phân phối trong repo | WAV `48 kHz 24-bit` | **PREFERRED SOURCE** (ưu tiên số 1 cho Xưởng, `T9`, Music, Foley) |
| **Kenney Audio Packs** (*Interface Sounds*, *UI Audio*, *Impact Sounds*, *Foley Sounds*) | `https://kenney.nl/assets` (ví dụ `https://kenney.nl/assets/impact-sounds`) | **Kenney** | **CC0 1.0 Universal (Public Domain)** | **Không bắt buộc** (khuyến khích ghi credit tự nguyện) | Toàn quyền sửa, cắt ghép và phân phối lại công khai trên GitHub | OGG / WAV | **VERIFIED LICENSE (`CC0 1.0`)** — đủ điều kiện cho repo public; vẫn ghi tên file/hash từng clip khi nhập |
| **Freesound.org** *(chỉ dùng làm nguồn bổ trợ khi thiếu)* | `https://freesound.org` *(lọc riêng `CC0 1.0` hoặc `CC BY 4.0`)* | Từng tác giả cụ thể (`TBD` theo clip) | `CC0 1.0` hoặc `CC BY 4.0` | `CC0`: Không; `CC BY 4.0`: **Bắt buộc** tên tác giả + URL clip + URL license + ghi rõ nếu đã chỉnh sửa | Được phép nếu tuân thủ đúng `CC0` / `CC BY 4.0`. **Cấm** `CC BY-NC`, `CC BY-ND`, `Sampling+` | WAV (`48 kHz 24-bit` ưu tiên) | **PENDING PER-CLIP AUDIT** (mỗi clip chọn ở `#43–#45` phải kiểm & ghi vào `AssetLicenseManifest.md`) |
| **Sonniss `#GameAudioGDC` Bundle** | `https://sonniss.com/gameaudiogdc` | Nhiều tác giả / Sonniss | Sonniss Royalty-Free EULA | Không bắt buộc | **KHÔNG ĐƯỢC PHÉP phân phối raw audio trên GitHub repo public/private** | WAV | **REJECTED FOR PUBLIC REPO (`NO_RAW_REDISTRIBUTION`)** — không đưa vào repo |

### 14.2. Danh sách tóm tắt âm thanh cần sản xuất / nâng cấp (Deliverable 5)
- **Tạm dùng & lên lịch nâng `48 kHz 24-bit`:** `PageTurn.wav` (`UI_03`), `Receiver.wav` (`INT_08`), `Paper.wav` (`INT_01`), `Close.wav` (`UI_03`), `Place.wav` (`INT_07`), `Gỗ va.wav` (`FOL_04`), `Thông báo.wav` (`UI_07`).
- **Thay thế bắt buộc (đạt Stereo `>= 30 s` @ `48 kHz`):** `Chợ vắng.wav` (`AMB_04`), `Gió mặt hồ.wav` (`AMB_03`), `Gió trên dốc.wav` (`AMB_06`), `Phòng trọ.wav` (`AMB_09`).
- **Loại bỏ khỏi quy hoạch sử dụng:** `Drone.wav`, `Đồng hồ lớp.wav`.
- **Cần thu / tạo mới hoàn toàn (`Missing`):** `AMB_01`, `AMB_02` (ưu tiên 1), `AMB_05`, `AMB_07`, `AMB_08`, `AMB_10`; `FOL_01`–`FOL_03` (`>= 4` biến thể/vật liệu); `INT_02`–`INT_06`; **toàn bộ 7 cue mô hình `MEC_01`–`MEC_07` (ưu tiên 1)**; `UI_01`, `UI_02`, `UI_04`–`UI_06`; `MUS_01`–`MUS_05`; và `DLG_01`–`DLG_02` *(chờ phê duyệt thu voice `#47`)*.

---

## 15. Bảng bàn giao Production `#42–#48` (Phase 5) & Kiểm thử

| Issue đích | Cue cần triển khai | Artifact đầu vào | Dependency | Dữ liệu & Callback cần N1 cung cấp | Tiêu chí nghiệm thu (Bắt buộc nghe kiểm thực tế) |
|---|---|---|---|---|---|
| **`#42` — Audio Mixer & Volume Settings** *(P2-020)* | Cấu trúc 7 bus + `TRN_02`, `TRN_03`, `UI_01`–`UI_03`, `UI_07` | `AudioDirection.md` (`#9` Mục 4 + `#32` Mục 12.2/12.5) | `#9`, `#32`, `#13`, `#21` (Settings UI) | Chốt 1 `AudioListener` active trong `Investigation.unity`; `OnModalChanged`, `OnPauseChanged`; expose mixer parameters cho `Settings` (`Master/Music/Ambience/SFX/Dialogue/UI`) | File `.mixer` dựng thủ công (không lỗi console); 6 thanh trượt `0%–100%` + nút tắt/bật Captions chạy thật; ducking & Pause không pop/rè. |
| **`#43` — Ambience xưởng** *(P2-021)* | `AMB_02` (`workshop`) + `TRN_01` tại Xưởng | `#32` Mục 12.1 (`AMB_02`), `Locations.md` (`Workshop`) | `#9`, `#32`, `#13`, `#42`, `#54` (N3 scene Xưởng) | `OnLocationChanged("workshop")`, vùng reverb/zone nếu có trong `Investigation.unity` | `AMB_02` loop `>= 45 s` @ `48kHz` không click, yên hơn khu ngoài trời, không drone/tích tắc, nghe rõ trên tai nghe & loa ngoài. |
| **`#44` — Mechanism & Interaction SFX** *(P2-022)* | `MEC_01`–`MEC_07` (`T9`) + `INT_01`–`INT_08` + `FOL_01`, `FOL_02`, `FOL_04` + `UI_04`–`UI_06` | `#32` Mục 12.2–12.5 & Ma trận Mục 13.2 | `#9`, `#32`, `#13` (`T4/T5/T9` events), `#42` | **Mở rộng contract N1:** `MechanismSimulation` 6 event (`MEC_01`–`06`, kèm `duration` cho `L hồi`), `PhysicalEvidenceComparison` 5 event (`T5`), tag vật liệu bước chân (`Wood/Concrete`), giữ `PuppetComparison.ValidatedMatch` | Nghe mù phân biệt 100% `C nhả` vs `C cài`; `MEC_04` khớp đúng thời gian `L hồi`; âm mô hình `T9` tách hẳn hiện trường; `UI_05`/`UI_06` trung tính hoàn toàn. |
| **`#45` — Ambience các map** *(P2-029)* | `AMB_01`, `AMB_03`–`AMB_10` + `FOL_03` (`Soil`) + `TRN_01` toàn map | `#32` Mục 12.1 (`AMB_01..10`) | `#9`, `#32`, `#13`, `#42`, `#86–#93` (N3 maps) | `OnLocationChanged` cho đủ 10 khu; collider tag `Soil`; các `AudioSource` 3D (hồ, dốc) được N1 gắn ở scene tích hợp | Crossfade `1.0–1.5 s` giữa các khu không chói/cắt cụt; kiểm nghe 10 khu đủ bản sắc Đà Lạt đời thường, không file `22050 Hz` cũ lọt vào bản final. |
| **`#46` — Music tiết chế** *(P2-030)* | `MUS_01`–`MUS_05` | `#9` Mục 2 & `#32` Mục 12.6 | `#9`, `#13`, `#42`, `#31` (Ending) | Callback `OnLocationChanged` & `TryStartEndingPresentation` + trạng thái `FullEnding` (`Complete`/`Open`/`Unsupported`) | Không có nhạc ở Xưởng & `T9`; nhạc Ending khớp sắc thái `C / A-treo / A-sai` không giễu/thưởng-phạt; target mix tổng ~ `-16 LUFS`. |
| **`#47` — Dialogue Audio sau quyết định** *(P2-031)* | `DLG_01`, `DLG_02` *(chỉ SX sau khi Chủ duyệt voice)* | `#8` (`#36`, `#37` kịch bản thoại), `#32` Mục 12.6 & 14.1 | `#8`, `#36`, `#37`, `#13`, quyết định thu voice từ Chủ dự án | Callback `OnDialogueLineStarted/Ended` & Phone; đồng bộ độ dài thoại với phụ đề tiếng Việt & Skip | Có văn bản đồng ý diễn viên lồng tiếng; `DLG_01` 3D rõ trong `1.5–10 m`, `DLG_02` rõ trên loa nhỏ; phụ đề & ducking hoạt động đúng 100%. |
| **`#48` — Audio Mix & Chú thích cuối** *(P2-033)* | Toàn bộ 46 cues (`AMB`..`TRN`) + Audio Captions | `#32`, kết quả nghe kiểm `#42`–`#46` | `#42`–`#46`, `#13` | API hiển thị chuỗi Caption theo bảng Mục 13.2 trên HUD/Accessibility overlay | Kiểm toàn bộ game không thoại (hoặc có thoại nếu `#47` mở) chỉ bằng nhìn + Captions đều hiểu đủ thông tin cơ cấu/vật chứng; đo loudness tổng ~ `-16 LUFS`, không clip peak > `-1.5 dBFS`. |

### 15.1. Trạng thái kiểm tra thực tế (`#32`)
- **Kiểm tra dữ liệu file audio trong repo (`PASS`):** Đã đọc header 13 `.wav` bằng Python (`2` file `48000 Hz`, `11` file `22050 Hz`, tổng `13` file `CLEARED` trong `AssetLicenseManifest.md`), xác nhận `0` file `.mixer`, và kiểm tra chính sách phân phối `CC0 1.0` (Kenney) / `NO_RAW_REDISTRIBUTION` (Sonniss).
- **Kiểm nghe mẫu & Unity Editor / Play Mode Audio (`NOT RUN`):** Chưa thực hiện vì phạm vi `#32` là lập Cue Sheet & quy hoạch sản xuất tài liệu, hiện chưa có `AudioMixer` (`#42`) hoặc `AudioSource` trên `Investigation.unity`. Tuyệt đối không suy diễn từ `pr_hygiene` PASS sang Audio PASS.
