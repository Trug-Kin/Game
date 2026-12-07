## #35 — Observation bridge và T10 isolation, 07/12/2026

Sản phẩm: `Assets/_Game/Scripts/Investigation/Editor/ObservationBridgeChecks.cs` (namespace ConRoi.Tests.Editor, Editor-only, meta do Unity importer). Không sửa bridge/runtime/validator/schema/ID. Bộ kiểm đọc checkpoint gameplay tự nhiên T4/T5 → registry → claims, finite-return và T10; phần kiểm evaluator chỉ sửa bản sao dossier từ observation thật. Không cấp observation, dựng/cấu hình scene hoặc gọi profile IO. Không phát hiện tên cần sửa trong file mới; không rename/migration serialized fields.

Quy trình dùng lại:

1. Main/source sạch và Unity đã compile. Dùng RegressionEvidence.py `start`, chạy baseline qua menu GUI, `baseline`, vào Play để `request-ui`/`collect-ui` rồi `seal`, thoát Play. Giữ run mới/nonce/compiled hashes; không dùng log cũ hay replay.
2. Phiên native RAM sạch riêng trên source tương ứng. Thu input GUI có guard foreground, ảnh, Player.log hoặc Editor capture và các snapshot JSON. Chơi thiếu/sai/đúng/lặp T4/T5 từ nguồn thật; gắn T5 vào claims; T9-04 chưa Done/Done chưa Record/Record/lặp. Trong T10, cập nhật **cùng một note** lần lượt mâu thuẫn → phù hợp → chưa phân biệt. Giữ nguyên claims/signature/ending/registry sau từng mark. Không dùng fixture cấp ID.
3. Tạo `bridge-cases.json` trong LocalPreviewEvidence: schema `conroi-observation-bridge-cases/v1`, packageNonce, startedUtc/source từ start.json của run, `cases` ánh xạ đủ23 stage trong `ObservationBridgeChecks.Stages` sang `{path,sha256,utc}`. Path tương đối dưới thư mục manifest, hash bytes thật sau capture; utc không trước run. Stage được định nghĩa ở source, không tự suy stage từ title/copy log cũ. Dùng capture ledger và xác minh thứ tự trước tạo manifest. Khi producer tạo snapshot, không overwrite checkpoint hoặc tiếp tục input khi mất foreground.
4. Ở idle Edit Mode, chọn **CON RỐI → Validation → Investigation → Verify observation bridge evidence** và chọn manifest bằng GUI. Menu kiểm hash từng capture, compiled assembly hashes hiện tại, freshness, đủ stage và các assertion. Receipt mới tại LocalPreviewEvidence/ObservationBridgeChecks/<nonce> gồm result.json + ack hash. Giữ nguyên receipt FAIL nếu có; sửa lỗi và tạo run/input mới, không overwrite.
5. Đọc receipt cùng source/ảnh/input/log. Đính kèm manifest/captures/receipt vào `native-report.json` theo schema #34, rồi `attach-native` và `verify`. Attachment giữ ATTACHED_UNREVIEWED: công cụ không thay nghiệm thu người chơi, scene/art, vật lý, rubric hoặc gate D/ending. VerifyStates public là hàm kiểm dữ liệu/fixture; chỉ gọi nó riêng không chứng minh source/freshness hoặc thao tác gameplay.

17 nhóm assertion gồm source/provenance, không grant sớm/trùng, claims có observation, Record chủ động và ba mark cùng note không đổi claims/signature/ending. Trên clone dossier của nguồn thật, ma trận3mark ×6hypothesis ×5observation (90 tổ hợp ở lượt này) giữ ClaimSignature, kết quả ConclusionEvaluator và ending. Đây là kiểm logic biệt lập, không phải 90 thao tác native. Clone finalized từ chối Note. Năm fixture âm tính xác nhận detector bắt missing-stage/early-grant/duplicate-ID/grade-leak/ending-leak; không ghi fixture vào phiên live.

Lượt #35: code source `eb3e02f6aad1d7b41d397af2fa9850b25ab2f0c8`, gói nonce `cabb4dffbb5348a8a26d4e1f0d33c006`;17 nhóm +5 âm tính PASS. Native23 checkpoint mới và input thực PASS trong phạm vi managed keyboard/mouse; ba mark cùng một note không đổi claims/signature/ending. Windows Build2f12db8a7dd242109295238f81766c3c PASS0errors0warnings, đúng Investigation/Unity6000.6.2f1. Native flow thoát0, log mới không missing script/layout mismatch/exception/crash. **Windows Player tổng thể PARTIAL**: CodeIntegrity3033/3077 chặn lib_burst_generated.dll; không bypass. Gamepad NOT RUN; restart/performance/contentD/ending NOT RUN trong35; crash cũ NOT REPRODUCED ở một flow mới, root cause INCONCLUSIVE. Không nhận ending kỹ thuật RAM là ending sản phẩm đã duyệt.

Regression mới T9/B4/RAM/UI30/15/4/16 PASS; không dùng kết quả34 làm PASS35. Editor sau verifier Edit sạch,0errors1warning/missing0broken0. Cảnh báo cũ do compilation/DIAG_IO được giữ trong log; không Clear Console. Menu Build thêm submenu Investigation nên batch đầu chỉ mở submenu (Build NOT RUN), lần chọn đúng mới tạo artifact. Guard foreground từng dừng ở cửa homestay, phục hồi/xác minh rồi tiếp tục; receipt bị dừng được giữ riêng.

Evidence `ObservationBridge35_20261207_164354`: verifier-result.json, case-manifest-pointer.json, package-verified.json, preservation.json; NativePlayer/bridge-cases.json, Full/Player.log, capture-ledger.jsonl, input/screenshots, BridgeChecks/ và policy-events.json. Gói RegressionRuns/cabb4dffbb5348a8a26d4e1f0d33c006 có manifest/ack và287 file native đính kèm/hash. Không commit log/build/profile. Backup/source source125/1097/23/73/GDD giữ nguyên; scene/GUID/meta/fileID/reference/UnityEvent cũ không đổi. Không thay Packages/Settings/pipeline/automation; .meta mới là MonoScript import, không sửa YAML. IO-OPEN-01 OPEN; #33 vẫn OPEN/PARTIAL, không nhận prefab143 thành scene integration.

## #34 — Gói regression gắn source, 07/12/2026

`Tools/Regression/RegressionEvidence.py` là CLI Python standard library, không import vào Unity, không dựng scene/Hierarchy hay cấp observation. Nó nhận producer hiện có: menu CON RỐI/Validation chạy ProductionBaseline T9/B4/RAM và EngineChecks UI16 qua DIAG-IO-01. Không đổi validator hoặc Lightweight checks. Các mục lịch sử bên dưới chỉ đúng phiên cũ.

Chạy từ project với working tree source sạch và Unity đã compile. `start` trả run directory có nonce mới; thay `<run>` và `<producer>` bằng đường dẫn thật vừa tạo, không phát lại nonce cũ:

```powershell
python -B Tools/Regression/test_regression_evidence.py -v
python -B Tools/Regression/RegressionEvidence.py start --project D:/ConRoi_Game
# Trong Unity GUI: CON RỐI/Validation → production baseline; nhận thư mục ProductionBaseline mới.
python -B Tools/Regression/RegressionEvidence.py baseline --project D:/ConRoi_Game --run <run> --artifact <producer>
# Vào Play bằng Unity GUI, chờ adapter sẵn sàng. Đây là fixture biệt lập, không natural gameplay.
python -B Tools/Regression/RegressionEvidence.py request-ui --project D:/ConRoi_Game --run <run>
# Sau ack mới của producer:
python -B Tools/Regression/RegressionEvidence.py collect-ui --project D:/ConRoi_Game --run <run>
python -B Tools/Regression/RegressionEvidence.py seal --project D:/ConRoi_Game --run <run>
python -B Tools/Regression/RegressionEvidence.py verify --project D:/ConRoi_Game --run <run>
```

Thoát Play bằng GUI sau fixture. Gói lưu HEAD, fingerprint Git blobs Assets/Packages/ProjectSettings/Tools/Regression, hash hai compiled assemblies và Unity version; manifest/ack, nonce producer, số assertion/ID, hash/byte gốc. T9/B4/RAM/UI yêu cầu30/15/4/16, RAM XML4passed0failed0skipped. Không chấp nhận dirty input, producer có trước start, UI nonce/hash sai, thiếu assertion, tamper, path escape hoặc replay. Biên nhận chỉ ghi mới; FAIL được lưu riêng, không overwrite. Docs-only commit có thể verify `SAME_INPUTS_AND_COMPILED_ASSEMBLIES`, ghi rõ HEAD gốc/hiện tại; không gọi đó là exact HEAD. Hash bảo toàn dữ liệu, không phải chữ ký chống người cố tình giả toàn bộ receipt. Công cụ không tự chạy build hoặc coi fixture là nghiệm thu native.

Native phải dùng phiên RAM sạch riêng và build đúng source, input thật, kiểm foreground; không seed/teleport/inject ID. Người kiểm lưu log, ảnh, trạng thái, exit/restart, build anchor và giới hạn vào thư mục mới trong LocalPreviewEvidence. Tạo JSON `conroi-native-evidence/v1` gồm `packageNonce`, `source` (cùng cấu trúc git_source), `status` PASS/PARTIAL/FAIL/BLOCKED/NOT RUN/INCONCLUSIVE, `checks` và `files: [{path, sha256}]`. Path tương đối dưới thư mục report; hash file ổn định sau đóng Player, không gồm chính report. Sau đó:

```powershell
python -B Tools/Regression/RegressionEvidence.py attach-native --project D:/ConRoi_Game --run <run> --artifact <native-report.json>
python -B Tools/Regression/RegressionEvidence.py verify --project D:/ConRoi_Game --run <run>
```

Attachment luôn `ATTACHED_UNREVIEWED`, chỉ kiểm hash/provenance, không tự nghiệm thu nội dung/gameplay. Trug-Kin phải đọc case/log/giới hạn trước nhận bàn giao. Không tự mở gate D/ending, reviewed/fallChainReviewed, không profile IO; IO-OPEN-01 OPEN. Gamepad cần phần cứng thật. Nếu process bị WDAC/Burst block: ghi riêng BLOCKED/PARTIAL, không bypass hoặc suy Player PASS từ Build.

Lượt nhận #34: source `992e7a0f8233d69e13fd8a9879d4030cc434ee3f`, nonce `35d408a76f7741a3a97b95b936c2024e`, package verify PASS30/15/4/16;15 unit tests. Build ba8eb1f8385d409585a9d9083da0274c PASS0errors/1warning. Native managed keyboard/mouse: T4/T5 nguồn thật→registry→Claims/UI, T9.return, notes isolation, finalized, phone/modal/pause và full-flow/restart exit0; RAM reset đúng. Native tổng thể PARTIAL vì CodeIntegrity3033/3077 chặn lib_burst_generated.dll, gamepad NOT RUN. Crash cũ NOT REPRODUCED trong full-flow+1restart, không có kết luận root cause. Log không thấy missing script/layout mismatch/managed exception. Editor cuối Edit sạch,0errors/2warnings, missing/broken0/0. Không Clear Console.

Evidence: `LocalPreviewEvidence/RegressionRuns/35d408a76f7741a3a97b95b936c2024e/{manifest,ack}.json`, native/ack và210 file native có hash; `LocalPreviewEvidence/NextUp_20261207_113620/{regression34-final-verify,preservation34,build34-result}.json`, NativePlayer/Full/Player.log và Restart/Player.log. Backup trước thay đổi cùng thư mục. Không đổi runtime/scene/prefab/.meta/Packages/Settings/workflow; GUID/fileID/reference/UnityEvent và nguồn125/1097/23/73/GDD giữ nguyên. Không phát hiện tên cần sửa trong hai file công cụ; tên chức năng RegressionEvidence/test_regression_evidence. Các import Python thử chưa publish đã xóa bằng Unity GUI, không sửa YAML/meta để vượt checker.

# Kiểm thử

> Trạng thái mới 29/11: các nhóm Investigation/Core/presentation đã kiểm; nhóm nhãn cuối native/UI BLOCKED vì đọc ack chẩn đoán lỗi JSON, chưa rõ nguyên nhân; namespace world runtime chưa áp dụng. Xem CurrentStatus/Handoff/NamingMigration. Các kết quả cũ bên dưới chỉ đúng phiên/phạm vi.

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Mỗi migration có backup/hash trước, mapping GUID/caller/serialized refs, compile/Console và chạy mới T9 30/B4 (kiểm định)15/B5 RAM4/UI16. B5 XML đúng lượt,4passed0failed0skipped; không ProfileStore đĩa. Fixture/API chỉ chứng minh logic, không thay native UI.
DIAG-IO-01: inbox mới trong working copy, nonce duy nhất; đóng .pending rồi rename cùng filesystem, không overwrite/replay receipt hoặc command lỗi. UI check chỉ khi adapter sẵn sàng. IO lỗi giữ command/log/state và dừng, không retry. Không gộp IO-OPEN-01.
Native: RAM sạch sau fixture, không seed/teleport/injectID; E nguồn thật; sai/thiếu khôngID, đúng đúngID,lặp dedupe,RAM đóng/mở,inputlock,E/P/pause/Esc; T4/T5 độc lập,T9.return chủ động ghi,T10 marks không đổi grade input. GameView/Hierarchy/Inspector+snapshot trước/sau.
Player build và gamepad thật kiểm riêng, không kế thừa Editor PASS. Performance§10.8 cùng máy/camera/settings/phiên, meanframetime/1%low/VRAM; chưa minhardware không tự ngưỡng. Người mới/D/rubric/thẩm mỹ do chủ tổ chức/review. Chỉ PASS bằng engine evidence đúng bản; đọc code/hash/ảnh không gameplayPASS. Không dùng log/XML nguồn làm bản chính thức.

## Bản kiểm 29/11/2026

Mở scene Assets/_Game/Scenes/Investigation.unity. Lượt cuối T9/B4/RAM ở ProductionBaseline/4835b87ff6dc4aca83df1f4848c05942, UI16 nonce ui29_6d902ba0d6ac44f48d959e7e6a4e690c; native riêng ui-migration-native-result.json và ui-t9-t10-result.json. Không phát lại các inbox này. Windows BuildPipeline Succeeded 0 lỗi/31 cảnh báo, Player launch BLOCKED bởi Windows Application Control; chưa nghiệm thu Player gameplay. Build output không Git; không tắt chính sách.
