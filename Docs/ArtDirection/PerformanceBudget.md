## #95 — baseline đo thực tế 09/12/2026: OPEN/PARTIAL

**Chưa nghiệm thu toàn bộ #95; không giải phóng gate đồ họa #97–#103 hoặc merge Draft #117/#125.** Đã thu baseline Editor instrumented của xưởng hiện hành; thiếu viewer 3D inspection #71 và chưa có benchmark Player. Không tuyên bố1080p60 PASS hoặc suy FPS Player từ Editor.

Source đo `fc1cca3a2ba092497324c8e65b2018fcb09f4e7c`, main nền `95417af7f04783ce430507a0039ec48f2194fcf5`. Observer Editor-only `Assets/Tests/Editor/PerformanceBaselineCapture.cs`, không đổi runtime assembly inputs/scene/prefab/refs/settings/quality/camera pose. Camera endpoint được đi bằng WASD/mouse và menu travel thật, không teleport API. Không dùng legacy FPS tool vì nó tạo camera tạm. Chưa migration manual authoring hoặc đổi graphics/gameplay.

### Điều kiện và định nghĩa

Unity 6000.6.2f1, Windows 11 build 26300, Ryzen 5 7535HS (6core/12thread), RTX 2050/DX11/driver 610.91, engine GPU capacity3962MiB (nvidia-smi 4096 MiB), system-visible RAM 15573MiB. Game View 1280×720, quality PC index 0, vsync 0, targetFrameRate -1; không thay ProjectSettings. Warm-up 30 s và capture 60 s mỗi endpoint, GameView maximized/Stats OFF, cùng phiên; stationary endpoints, không benchmark đoạn đi/chuyển vùng. Background apps/thermal/power chưa được kiểm soát thành test lab; chỉ so cùng protocol, không chứng nhận máy tối thiểu hoặc universal capacity.

Frame interval: Stopwatch giữa hai callback cuối PlayerLoop liên tiếp; CSV giữ thêm unscaledDeltaTime, số frame để bắt gaps. FPS=1000/mean(frame_ms), không lấy trung bình FPS tức thời. 1%low=1000/mean(slowest ceil(N×0.01) intervals). CPU=Main Thread marker inclusive (có thể gồm chờ/Editor overhead), GPU=Render GPU Frame Time ns; counter có thể trễ 1 frame, chỉ diễn giải aggregate. Render Thread marker không có: UNAVAILABLE, không phải 0 ms.

Memory: allocated/reserved/mono là Unity Profiler bytes toàn Editor, không RSS Player; Gfx Used Memory là cấp phát đồ họa Unity, không VRAM residency. GPU capacity không phải GPUused. CSV field `batches` ở3 final là `UnityStats.drawCalls`: báo draw calls, không đồng nhất marker UI Toolkit Batches Count; exact Batches marker riêng không có. SetPass lấy Render recorder. GC Allocated In Frame gồm ứng dụng+Editor/instrumentation; không quy hết allocation cho gameplay hoặc profiler observer.

### Số đo Editor (một lượt/endpoint, không PASS hiệu năng)

| Endpoint hiện hành | Frames / giây | Mean frame ms | FPS | 1%low FPS | CPU marker ms | GPU ms | Draw calls | SetPass | GC KiB/frame | Unity allocated MiB | Gfx allocation MiB |
|---|---|---|---|---|---|---|---|---|---|---|
| Góc proxy cơ cấu | 1894/60.018 | 31.689 | 31.557 | 18.700 | 31.679 | 8.183 | 1827 | 56 | 2995.41 | 2171.55 | 1561.68 |
| Nguồn dấu đế/sàn proxy | 1822/59.983 | 32.921 | 30.375 | 18.539 | 32.915 | 11.414 | 3318 | 106 | 2997.57 | 2171.67 | 1561.38 |
| UI Inspect hiện có, không viewer 3D | 1810/60.004 | 33.152 | 30.164 | 18.018 | 33.145 | 11.562 | 3361 | 106 | 2999.25 | 2171.77 | 1561.38 |

Ba final: raw/nonce/ack/hash PASS,0 missing frame / 0 unfocused frame; OS foreground ledger cũng phải đọc cùng capture. Không loại frame chậm để tăng số; outliers giữ nguyên. Không dùng ảnh Stats làm FPS số đo.

### Route và coverage

| Endpoint | Camera world position / quaternion | Coverage |
|---|---|---|
| mechanism_final | (904.15110, 6.73000, 276.54060) / (0.07092, 0.27422, -0.02028, 0.95883) | MEASURED current primary workshop proxy; không chứng nhận canonical art/placement/readability hoặc toàn trường cơ cấu/sàn đã migration |
| floor_final | (899.90590, 6.73000, 272.96100) / (0.10401, 0.00000, 0.00000, 0.99458) | MEASURED current primary workshop proxy; không chứng nhận canonical art/placement/readability hoặc toàn trường cơ cấu/sàn đã migration |
| inspection_final | (899.90590, 6.73000, 272.96100) / (0.10505, -0.00365, 0.00039, 0.99446) | PARTIAL: chỉ UI/text hiện tại, viewer 3D read/rotate/zoom/reset/template camera/light chưa có theo71 |

Route cơ cấu: Play mới ở office → Esc/Down/Enter tới workshop spawn(897,5.13,270.2), D1.8s/W1.6s, chuột relative(533,140). Route floor trực tiếp bị collider chặn, guard từ chối đo ở(900.03,6.73,275.53)/(900.04,6.73,275.51); không sửa collider/teleport. Route hợp lệ: Esc/Enter vềoffice, Esc/Down/Enter tớiworkshop, D0.75s/W0.70s, chuột(0,200). Inspection: P từ endpoint floor, modalInspect/khôngpause; camera giữ nguyên. Thời lượng phím chỉ là recipe; máy/FPS khác phải đối chiếu tọa độ/quaternion trong metadata bằng GUI, không auto-set Transform. Input/ảnh và guard state có trong ZIP.

### Phần thiếu và blocker

- GDD §10.8/§14 yêu cầu đủ vùng cơ cấu, sàn có vệt và chế độ xem vật. Đã đo cảnh proxy hiện hành và UI Inspect thật; **không có full 3D viewer** để đo tải model/camera/light/read/rotate/zoom/reset theo #71. Không dựng fallback cho95. #71 vẫn BLOCKED artifact24/25; giữ coverage PARTIAL, không biến UI trống thành3DbenchmarkPASS.
- Build guard dừng trước BuildPipeline: C 3,948 GiB <5 GiB; D 20,972 GiB. Đầu phiên C 11,860 / D 21,275 GiB. Nguyên nhân giảm C chưa được xác định; không tự xóa project/backup/Library/dữ liệu. Build hiện tại BLOCKED, **buildInvoked=false**.
- Player benchmark mới NOT RUN: chưa có build mới đúng source vì disk guard; toàn bộ CPU/GPU/FPS/1%low/memory/batches/GC của Player trong lượt95 là NOT RUN. Burst/CodeIntegrity là giới hạn lịch sử chưa tái xác minh ởPlayer lượt này, không bypass và không dùng log cũ thành kết quả mới. Không khẳng định crash cũ đã sửa.
- Hardware min/recommended chưa chốt,720pEditor không suy1080p60PlayerPASS/FAIL. Single-session endpoint reference không là full route stress/loading/NPC/audio performance certification.

### Chất lượng bằng chứng và tái lập

[Raw package byte-preserving](../Technical/PerformanceBaseline95.zip) chứa frames.csv/metadata.json/ack.json/summary và route/ảnh,5 capture gồm3 final +2 excluded. `mechanism_proxy` bị mấtfocus/counter UI Toolkit sai, giữ INCONCLUSIVE. `mechanism_r1` có telemetry hợp lệ nhưng poseoffice(897,6.73,130.2), loại khỏi vùngcơcấu. Lỗi compile observer `UnityStats.batches` không tồn tại6000.6 đã lưu Editor.log/screenshot; sửa sangdrawCalls, compile sau sửa0errors. Không Clear Console; snapshot sau đo0errors181warnings, missing0/broken0,scene sạch. Không gọi history/pilot là PASS mới.

Giải nén bằng Python stdlib: `python -m zipfile -e Docs/Technical/PerformanceBaseline95.zip <receipt-directory-ngoài-Assets>`. Kiểm từngcapture bằng `python -B Tools/Regression/PerformanceEvidence.py <receipt-directory>/mechanism_final` (tương tự floor_final/inspection_final). Ack bảo toàn hash rawCSV và metadata chính xác kể cảCRLF. Archive roundtrip5 capture/hash PASS;6unit test numerical/missingcounter/focus/gap/tamper PASS.

Đo lại: compile trên source ghi trongmetadata, mở Investigation sạch và Game View 1280×720quaGUI, vàoPlay/đi route và kiểm pose. Publish nonce32hex duy nhất `<nonce>.command.json` vào LocalPreviewEvidence/PerformanceInbox, payload `{nonce,region,sourceSha,warmupSeconds:30,durationSeconds:60}`; file pending→rename chỉ là diagnostic request, không authoring. Không lặp nonce hoặc ghi vào thư mục receipt đã có. Observer chỉ đọc; không đổi quality/vsync/ProjectSettings, không chạy shell/Build/ảnh giữa khoảng đo. Focus/resolution/gap/reload sai phải giữ receipt và phân loạiINCONCLUSIVE. Menu CON RỐI/Diagnostics/Performance/Show capture protocol chỉ hướng dẫn, không dựng gameplay.

N3 nhận gói này để tái kiểm và chuẩn bị ngân sách/so sánh sơ bộ, **chưa được coi95Completed hoặc tự triển khai tối ưu/merge117/125**. Để nghiệm thu còn cần: điều kiệnC≥5 GiB choBuild, xác minhPlayerđúngsource riêng, moduleinspection71đủartifact/manualviewer để bổ sung coverage; giữ các hard gate khác (#97còn55). Không thay owner/order/dependency.

---

# Performance budget — mục tiêu cần đo

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

1080p/60FPS là đích thiết kế tạm, không phải kết quả đạt. Máy mục tiêu/min/recommended của ba người chưa xác minh. Không đổi ProjectSettings/URP/package để chạy benchmark; N1 #95 đo, N3 #99–103 tối ưu asset, N2 kiểm readability/UI/audio. Player hiện còn gate WDAC, Editor chỉ hỗ trợ phân tích chứ không chứng nhận Player.

| Hạng mục | Budget/đích ban đầu | Cách chốt bằng đo |
|---|---|---|
| CPU/GPU frame | 16,67ms tổng mỗi frame ở60Hz; CPU/GPU không cộng cơ học | Frame timing/Profiler trên cùng hardware/quality, median và p95 |
| RAM/VRAM | Chưa chốt; để headroom OS, GPU và scene chuyển | Ghi peak/resident và target hardware trước chọn số GB |
| Draw calls/batches | Chưa áp số chung khi chưa có scene representative | Đo xưởng/interior/exterior/UI rồi đặt cap theo bottleneck |
| Triangles/characters | Theo khoảng cách và silhouette; evidence cận ưu tiên | LOD test trước/sau trên cùng camera, không giảm mất dấu vết |
| Texture memory | Theo texel density/cận và streaming nhu cầu thật | Ghi imported format/mips/size/residency; chữ/cloth detail đọc được |
| Lighting/shadows | Nguồn có lý do, hạn chế realtime trùng phạm vi | Đo shadow cost và bake/probe lợi ích, không tắt mù |
| Animation | NPC gần ưu tiên; set cần dùng | CPU skinning/Animator cost trong scene nhiều NPC |
| Audio | Voice/ambience/oneshot có giới hạn theo đo | Count voices/DSP memory/loop; dialogue không bị cắt |
| Loading | Chưa có SLA số giây | Cold/warm tách, ghi stutter/peak memory và scene transition |

## Protocol benchmark

Ghi SHA/build hash, OS/CPU/GPU/RAM/VRAM/storage, display resolution/quality, source scene, camera route, timestamp, tool; warmup nhất quán, chạy cùng route đủ dài và ghi variability. Cảnh: xưởng nhiều evidence, nội thất, ngoại thất, nhiều NPC, UI, load. Editor và Player báo riêng; build PASS không Player PASS. Không FPS số trống hoặc suy từ screenshot.
Tối ưu theo bottleneck: LOD/occlusion/culling, compression/mips/material reuse/batching, bake/shadow, animation/audio. Mỗi thay có trước/sau và ảnh kiểm dấu vết, source/hash và rollback. Asset streaming chỉ khi đo cho thấy cần, package mới cần duyệt riêng.
