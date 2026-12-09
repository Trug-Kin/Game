## #95 — bổ sung Player và phân tích blocker, 10/12/2026 (Asia/Saigon)

**OPEN/PARTIAL; #156 Draft.** Build Windows PASS, ba capture Player khả dụng có integrity/focus/duration PASS. Viewer 3D #71/#24/#25 vẫn thiếu; UI Inspect không thay thế đọc/xoay/zoom/reset. Không giải phóng gate #97–#103 hoặc #117/#125; không nghiệm thu 1080p60.

Main `95417af7f04783ce430507a0039ec48f2194fcf5`; source Player `6bdce5b13dbe3f3a1d789eaaedd843ae62717b54`; runtime Assembly-CSharp SHA256 `046cb945e1606fdf6f632023d7425efee486a1ba76021378cc7845c0d0326dbc`. SHA báo cáo sau này khác source đo: chỉ docs/archive, không gọi log cũ là đo mới. Editor cũ ở source `fc1cca3a2ba092497324c8e65b2018fcb09f4e7c` giữ riêng phần lịch sử phía dưới.

### Build và protocol Player mới

Unity6000.6.2f1, Ryzen5 7535HS/RTX2050, Windows11, DX11. BuildOptions.None (không Development), 0 errors/32 warnings, khoảng1.224GiB. Resolution1280×720, qualityPC, vsync0, targetFrameRate-1; 30s warmup+60s đo mỗi endpoint. Observer chỉ đọc opt-in bằng CLI; không tạo GO/component/UI/camera/light, không gán ref/pose/settings. Transform chỉ đọc camera hiện hữu để ghi provenance. Meta do Unity importer. Không tối ưu hoặc vô hiệu hóa diagnostics/gameplay.

Unity Editor vẫn mở Edit Mode, Profiler đã đóng/không recording, diagnostics Editor không đổi. Ứng dụng nền có browser/YouTube và công cụ phát triển; power/thermal/background không khóa thành lab. Acceptance telemetry Player bật nhất quán cả3lượt (1Hz), có overhead; FPS không so trực tiếp với Editor như benchmark cùng môi trường. Route native travel menu+WASD/mouse, stationary endpoint; không teleport.

| Player endpoint | Frames / seconds | Mean ms | FPS | 1% low | CPU inclusive ms | GPU ms (valid/total) | FT main / present-wait / render ms | SetPass | Unity allocated MiB | RSS before / after MiB |
|---|---|---|---|---|---|---|---|---|---|---|
| mechanism | 20109 / 60.000 | 2.984 | 335.150 | 184.544 | 2.982 | 1.890 (12426/20109) | 2.412 / 0.567 / 0.999 | 62 | 1641.22 | UNAVAILABLE (API returned0) |
| floor | 8291 / 59.999 | 7.237 | 138.187 | 100.954 | 7.234 | 7.182 (8287/8291) | 2.859 / 4.366 / 1.434 | 101 | 1642.53 | UNAVAILABLE (API returned0) |
| inspectui | 8255 / 59.994 | 7.268 | 137.598 | 99.911 | 7.265 | 7.213 (8251/8255) | 2.851 / 4.405 / 1.453 | 101 | 1642.51 | UNAVAILABLE (API returned0) |

FPS=1000/mean wall intervals; 1%low=1000/mean slowest ceil(N×1%) intervals, giữ mọi outlier. Ba capture không gap/focusloss, ledger OS poll200ms không mất foreground, nonce/ack/hash độc lập. Camera mechanism `(904.274,6.730,276.655)`, floor/UI `(900.036,6.730,273.081)`; pose chính xác trong metadata/state. Raw nằm `resume-player/Player/Captures/<nonce>` trong ZIP.

### Diễn giải và chỉ số thiếu

CPU inclusive MainThread/FrameTiming CPU gồm chờ, không phải CPU active. FT main và FT present-wait được báo riêng, không lấy hai marker có thể overlap để suy active. FT render có, Profiler RenderThread marker không có. WaitForTargetFPS=0; Gfx.WaitForPresentOnGfxThread nhỏ (~0.002–0.008ms), khác FT present-wait (~0.567/4.366/4.405ms), không đồng nhất hai định nghĩa. GPU góc mechanism chỉ12426/20109sample dương, có missing; GPU floor/UI gần đủ. FT timestamp/count có trong CSV, latest sample có thể lặp/trễ; không coi timing per-row chắc chắn đồng bộ cùng frame. Dữ liệu sàn/UI tương thích GPU/present pacing đáng điều tra, chưa chứng minh bottleneck hoặc so sánh GPU/CPU độc lập trong lab.

Non-development Player không cung cấp Draw Calls Count, GC Allocated In Frame, Gfx Used Memory, RenderThread; ghi **UNAVAILABLE**, không dùng counter Editor thay Player hoặc điền0. SetPass62/101/101 có. Unity allocated/reserved/mono là allocator bytes toàn Player gồm diagnostics, không VRAM residency. Process.WorkingSet64 trả0 trong Player này: RSS UNAVAILABLE, không phải0MiB. Nếu có số hợp lệ thì chỉ là snapshot đầu/cuối, không peak hoặc average; VRAM residency **UNAVAILABLE**. GC Player chưa có phép đo định lượng, không kết luận0GC.

### Nguồn GC Editor khoảng2.93MiB/frame

Profiler GUI Edit Mode97frames, frame97: EditorLoop3.4MB, `EditorApplication.update: ConRoi.Investigation.InvestigationDiagnostics.Poll`2.9MB inclusive. Capture `.data`, `.highlights`, screenshot và hash nằm ZIP `resume-profiler/`; bản gốc giữ nguyên ở ProfilerCaptures, không xóa. Call path EditorApplication.update→Poll tại `Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs:199`→Directory.GetFiles/OrderBy/ToArray rồi Path.GetFileName/Replace/Regex trước stopped.Contains mỗi update. Đây là nguồn allocation lớn đã xác minh ở Editor, khớp quy mô baseline cũ; chưa tách allocation của từng lệnh hoặc tái gán chính xác toàn2.93MiB cũ. Timing24.71ms ở frame Edit instrumented không thay timing Play baseline. Không quy cho Player, không kết luận CPU bottleneck chỉ từ Editor; chưa tối ưu/throttle/đổi inbox.

### Dung lượng và đề xuất không xóa

Lần quét read-only đầu lượt C19.33GiB/D20.96GiB, trước Build C~19.28GiB đã vượt guard5GiB; sau Player C7.73GiB/D19.58GiB. **Không xóa dữ liệu.** C trước Build nằm vùng15–20GiB nên phép đo đã đủ guard, nhưng cuối phiên7.73GiB chưa đạt mục tiêu dự phòng15–20GiB; cần xử lý dung lượng trước Build tiếp theo. Không có bằng chứng ai/điều gì làm C tăng từ3.94GiB. Size dưới đây là logical bytes thời điểm quét, không bảo đảm dung lượng reclaimable; errors/reparse có trong raw JSON.

| Path | GiB logical | Mục đích | Tái tạo? | Rủi ro nếu xóa / đề xuất |
|---|---|---|---|---|
| `C:\Windows\Temp` | UNKNOWN (Access denied) | Windows temp | Không xác định | Không đề xuất xóa trực tiếp; dùng Windows Storage/Temporary files sau khi xem danh mục. |
| `C:\Windows\SoftwareDistribution\Download` | 0.054 | Windows Update downloads | Windows quản lý | Chỉ Windows Storage cleanup; không xóa thủ công khi update. |
| `C:\Users\kaito\AppData\Local\Temp` | 11.673 | User temp | Không phải toàn bộ | Không xóa cả Temp. 11.673 GiB có mục chưa rõ mục đích; cần kiểm từng mục/tuổi/tiến trình. Không xóa receipt/backup/dữ liệu cá nhân. |
| `C:\Users\kaito\AppData\Local\Unity\cache` | 0.510 | Unity package cache | Có điều kiện, cần tải/compile lại | Không đụng Library đang dùng. Có thể mất package offline; Hub downloads hiện trống. Cân nhắc sau khi đóng Unity/Hub. |
| `C:\Users\kaito\AppData\Local\Unity\Caches` | 0.250 | Unity caches | Có điều kiện, cần tải/compile lại | Không đụng Library đang dùng. Có thể mất package offline; Hub downloads hiện trống. Cân nhắc sau khi đóng Unity/Hub. |
| `C:\Users\kaito\AppData\Local\Unity\Editor` | 0.000 | Unity Editor logs | Không tái tạo lịch sử | Giữ log phiên hiện tại/bằng chứng; chỉ log cũ không liên quan có thể cân nhắc sau khi duyệt. |
| `C:\Users\kaito\AppData\Roaming\UnityHub\downloads` | 0.000 | Unity Hub downloads | Có điều kiện, cần tải/compile lại | Không đụng Library đang dùng. Có thể mất package offline; Hub downloads hiện trống. Cân nhắc sau khi đóng Unity/Hub. |
| `C:\Users\kaito\AppData\Roaming\UnityHub\Cache` | 0.045 | Unity Hub cache | Có điều kiện, cần tải/compile lại | Không đụng Library đang dùng. Có thể mất package offline; Hub downloads hiện trống. Cân nhắc sau khi đóng Unity/Hub. |
| `C:\Users\kaito\AppData\Roaming\UnityHub\Code Cache` | 0.000 | Unity Hub code cache | Có điều kiện, cần tải/compile lại | Không đụng Library đang dùng. Có thể mất package offline; Hub downloads hiện trống. Cân nhắc sau khi đóng Unity/Hub. |
| `C:\Users\kaito\AppData\Roaming\UnityHub\GPUCache` | 0.001 | Unity Hub GPU cache | Có điều kiện, cần tải/compile lại | Không đụng Library đang dùng. Có thể mất package offline; Hub downloads hiện trống. Cân nhắc sau khi đóng Unity/Hub. |
| `C:\Users\kaito\AppData\Roaming\UnityHub\logs` | 0.009 | Unity Hub logs | Không tái tạo lịch sử | Giữ log phiên hiện tại/bằng chứng; chỉ log cũ không liên quan có thể cân nhắc sau khi duyệt. |
| `C:\Users\kaito\AppData\Local\pip\Cache` | 0.552 | pip cache | Có, cần tải lại | Ứng viên ưu tiên nếu sau này được duyệt; mất offline cache, tốn thời gian/mạng tải lại; không phải source. |
| `C:\Users\kaito\AppData\Local\npm-cache` | 4.828 | npm cache | Có, cần tải lại | Ứng viên ưu tiên nếu sau này được duyệt; mất offline cache, tốn thời gian/mạng tải lại; không phải source. |
| `C:\Users\kaito\.nuget\packages` | 1.718 | NuGet packages | Có nếu feed/version còn | Mất restore offline, dependency cũ có thể không tải lại được. Ưu tiên sau npm/pip. |
| `C:\Users\kaito\AppData\Local\D3DSCache` | 0.005 | Direct3D shader cache | Có, compile lại | Không dọn trước benchmark: thay đổi warm/cold shader và gây stutter. |
| `C:\Users\kaito\AppData\Local\NVIDIA\DXCache` | 1.696 | NVIDIA shader cache | Có, compile lại | Không dọn trước benchmark: thay đổi warm/cold shader và gây stutter. |
| `D:\ConRoi_Game\Builds` | 17.119 | Project build output — protected receipts may refer here | Chỉ nếu đúng source/toolchain | GIỮ. Receipt có thể trỏ tới build; DLL trùng hash không chứng minh whole build trùng. Không đề xuất xóa lượt này. |
| `D:\ConRoi_Game\LocalPreviewEvidence` | 6.210 | Local test receipts — PROTECTED, no cleanup recommendation | Không tái tạo bằng chứng lịch sử | BẢO VỆ, không dọn. |

Để tăng C trở lại15–20GiB cần thêm khoảng7.27–12.27GiB ở mốc7.73GiB. Cache npm+pip chỉ khoảng5.38GiB, chưa đủ bảo đảm đạt15GiB; không đề xuất xóa Temp chưa rõ nguồn. Cân nhắc theo thứ tự: cân nhắc npm4.828GiB và pip0.552GiB trước, chỉ sau khi được duyệt dọn; không cộng Temp11.673GiB như toàn bộ an toàn. `Temp/ao5l1ap3`2.073GiB và nhiều flutter_tools dirs chưa được xác minh là disposable. Builds17.119GiB là số trước Build mới, không phải currenttotal; nhiều UnityPlayer.dll trùng hash chỉ là thành phần engine chung. Không đụng source/project/Library/LFS/backup/receipt/cá nhân; shader cache giữ để tránh thay điều kiện đo.

### Bảo toàn, trạng thái và NEXT UP

12051 file tracked Assets/Packages/ProjectSettings cũ giữ nguyên bytes; GDD/nguồn125/1097/23/73/GUID/meta/fileID/ref/UnityEvent không sửa. Unity kết thúc Edit sạch, missing0/broken0/errors0; không Clear Console. Build tự phát sinh một số line-ending settings đã được kiểm chỉ khác newline và trả đúng byte trước Build (receipt preservation). Player thoát bằng Alt+F4, exit0, log mới không Crash!!!/exception/load-failure; không phải xác định hoặc sửa root cause crash/Burst/CodeIntegrity lịch sử. Không bypass hoặc thay security/settings; không chứng nhận toàn native pipeline hoặc gamepad.

N3/anvodangiu nhận số đo tham khảo qua ZIP/báo cáo hiện có, chưa giải phóng gate95/117/125. #71 vẫn chờ artifact #24/#25 từ MeDoon33; không cần chờ đóng toàn Issue nếu agreed artifact đủ. #83/P1-013 có hard deps #3/#70 và soft #13/#18 đã Completed; đề xuất làm scope transition contract độc lập sau khi nhận/lock đúng artifact, runtime validation vẫn theo môi trường. **#83 chưa triển khai lượt này**. Không thay assignee/dependency/order, không review9PR chưa sửa, không phát sinh phí.

Receipt mới: `D:/ConRoi/.tmp/Performance95Blockers_20261209_233123/final-checkpoint-summary.json`; Player.log mới tại `D:/ConRoi/.tmp/Performance95Blockers_20261209_233123/Player/Player.log`. Dữ liệu gốc/định nghĩa/nonce/hash/camera route có thể tái kiểm từ ZIP; VALID_CAPTURE không phải acceptance toàn95.

---

## Lịch sử Editor checkpoint09/12 — không phải Player mới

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

Quét bổ sung cuối phiên: UserTemp11.710GiB (tăng khoảng0.037GiB); BuildsD18.343GiB (tăng1.224GiB đúng Build mới); receipt6.213GiB. Các cache npm/pip/Unity/NuGet/shader gần như không đổi. Pagefile hiện được Windows cấp22635MiB; số hiện tại không giải thích đầy đủ biến động C và không chứng minh rootcause. Không thay pagefile hoặc dọn cache. Xem disk-directory-sizes-post.json; nguyên nhân phần giảm C còn INCONCLUSIVE.
