## P1-025/#74 — Player build/runtime boundary: AC PASS, 10/12/2026

Chọn #74 sau khi kiểm GitHub: không có PR thành viên mới cần review;9 PR cũ chưa có thay đổi cần nghiệm thu. #24/#25 chưa artifact module/version/SHA, nên #71 vẫn BLOCKED. P1-014–024 còn hard dependency chưa đạt; không đổi execution order/dependency/owner. #74 không hard dependency, nhận workflow #14 (setup máy thành viên còn PARTIAL), runtime #15 và tool #34; blocker native lịch sử đã được kiểm lại #83. #83 CLOSED/Completed qua PR157/main390729f, không làm lại Issue đó.

**Sản phẩm thực:** Build Windows mới `464b1ff6ffde487bb89416cdfea614b5` từ source `390729fbf812ff2facb23f5f8d4181ef33f0c1b0`, Unity6000.6.2f1/Windows64/Investigation, **0errors/1warning**, 00:00:39.8372554, 1313644715bytes. Build chứ không dùng Build83 cũ; manifest **189file SHA256** trước launch. Native full flow+restart mới đều exit0. Burst DLL map thật **170+5snapshots**; CodeIntegrity3033/3077/3076 đúngBuild **0** trong cửa sổ mới. Agent không thay security/settings hoặc tắt Burst.

Actual PE metadata: **147managed assemblies**, Assembly-CSharp có307top-leveltypes; **0UnityEditor/Editor assembly reference leaks**,0Editor fixture types trong bộ loại đã kiểm. Runtime host/transition có đúng namespace `ConRoi.Core`, session `ConRoi.Investigation`; không đổi Namespace92 hoặc tên legacy ngoài scope. Không coi Editor assembly/hash là Player assembly/hash.

Fresh #34 `de84ea3917134fabbfa124c96b273ee4` **30/15/4/16 +native attachment PASS**; #35 **17groups+5negative fixtures** từ23checkpoint mới,90clone matrix riêng. Input70 Edit9/Play11,session72 Edit15/Play24,transition83 Edit28/Play31 PASS. Natural keyboard/mouse: T4/T5→registry→claims, missing/wrong/early/repeat; T9.return/T10isolation/RAM/finalized; transition permission/viewed/valid/denied/reentry/continuity/input/modal/pause/focus PASS. Editor cuối Edit sạch,0errors/missing0/broken0,3warnings giữ nguyên; không ClearConsole. Gamepad hardware NOT RUN (ngoàiAC74); crash lịch sử NOT REPRODUCED bounded run/rootcauseINCONCLUSIVE, không tuyên bố đã sửa. Không performance/1080p60/contentD/ending/manualtoànprojectPASS.

Không sửa gameplay/test checker/scene/prefab/Assets/Packages/ProjectSettings; build menu hiện có giữ nguyên. Không author GUI cấu trúc mới, không Transform/Anchor/reference/UnityEvent mới hoặc dư; manual authoring evidence mới N/A vì không structuralchange. 28finding giữ phân loại/owner. Hash GDD/GUID/meta/fileID/reference/UnityEvent/nguồn125/1097/23/73 và526file95 PASS; không nhập WIP95.

[Báo cáo và protocol](../Technical/PlayerRuntimeBoundary74.md), [gói hash/raw mới](../Technical/PlayerRuntimeEvidence74.zip), [Issue74](https://github.com/Trug-Kin/Game/issues/74) ghi PR/merge/hậu kiểm cuối. Chỉ Completed sau Quality Gate/merge/hậu kiểm. Raw local `LocalPreviewEvidence/PlayerBoundary74_20261210_123608/`; Build binary1.3GB giữlocal, không đưa lênLFS. Không chia sẻ full-desktopPNG/continuousEditorlog. C/D trước Build 27.22/18.09GiB, giữ guard5GiB; không xóa dữ liệu.

**NEXT UP:** chờ đúng artifact24/25 để tiếp tục71; N2/N3 giữ ownership sản phẩm. #95 OPEN/PARTIAL/#156Draft0691d5d, viewer3D chưa đo; #117/#125Draft/gatekhôngđổi. #104 chỉ nhận phần boundary74 khi merge/hậukiểm, vẫn chờ96/94, không releasecandidatePASS. IO-OPEN-01OPEN. Dừng sau74, không chọn Issue mới hoặc phát sinh phí.

---

## P1-013/#83 — native reacceptance PASS, 10/12/2026

Nghiệm thu lại bằng **exact Build `00d130e7c9954ddd8f577f30c6dd5589`**, source `8586c7a8a8b4d08744659764571d364e8bee9ebe`; không Build lại hoặc sửa runtime/settings. SHA256 manifest 14 file checkpoint khớp trước kiểm. Người dùng đã trực tiếp xử lý SAC; read-only thấy SAC state 0. Agent không thay policy/security. Burst DLL SHA256 `a37502c786226ef57f116806a7059254d6d6d6d76f2d64ad000a86e585e0b3b606` được map thật trong Player: 176 snapshot full flow và 5 snapshot restart. CodeIntegrity 3033/3077/3076 đúng Build: **0** trong cửa sổ mới 04:28:05–04:56:57 UTC. Không dùng log cũ làm PASS.

Native keyboard/mouse: valid/denied transitions, permission/viewed, same-location reentry không reset pose, session/evidence/observation/claims/notes/generation continuity, input/cursor/focus/modal/pause, T4/T5 nguồn thật, T9.return, T10 isolation, RAM restore/finalized guard **PASS**. Full và restart exit **0**, hai Player.log mới. Restart kiểm fresh RAM defaults, locked homestay, valid workshop và reentry. Gamepad hardware **NOT RUN**. Crash lịch sử **NOT REPRODUCED** trong luồng hữu hạn, root cause vẫn **INCONCLUSIVE**; không tuyên bố đã sửa.

Fresh #34 nonce `3906dfc4d7514289a797698cc2af9a7e`: T9/B4/RAM/UI **30/15/4/16 PASS**, native attachment PASS; source/compiled/nonce/ack/hash verified. #83 Edit28/Play31, input70 9/11, session72 15/24 PASS. #35:17 groups +5 negative fixtures từ23 checkpoint mới PASS;90 clone matrix riêng. Editor premerge: Edit sạch,0 errors,missing0/broken0 (2 warnings). Một lần verifier từ chối đúng guard khi còn Play được giữ trong log phiên trước; không Clear Console/hạ checker.

Scope **LOGIC ONLY**, không cấu trúc GUI mới, scene/prefab/serialized refs/UnityEvent/GUID/meta/GDD/nguồn125/1097/23/73 thay đổi trong lượt nghiệm thu. Transform giữ mục đích travel/RAM restore thực sự; không startup fixed pose/auto-wire/Anchor mới. 28 finding manual audit giữ nguyên phân loại và owner. Không chứng nhận toàn game/manual provenance/performance/content/1080p60.

Tích hợp qua [PR #157](https://github.com/Trug-Kin/Game/pull/157), [Issue #83](https://github.com/Trug-Kin/Game/issues/83); chỉ Completed sau Quality Gate, merge và hậu kiểm main. Evidence mới trong `SceneTransitionEvidence83.zip` namespace `NativeReacceptance/`; raw local `LocalPreviewEvidence/Native83Acceptance_20261210_112556/`, logs `NativePlayer/Full/Player.log` và `NativePlayer/Restart/Player.log`. Bằng chứng SAC block trước đây là lịch sử, không còn là kết quả phiên mới.

**NEXT UP:** #71 vẫn BLOCKED artifact #24/#25; #95 OPEN/PARTIAL, #156 Draft checkpoint `0691d5de27dcb52733ad80e62c950a45dbd936f3`, không nhập WIP95; #117/#125 giữ Draft/gate. IO-OPEN-01 OPEN. Không triển khai Issue tiếp theo trong lượt này; không phí.

### Lịch sử lần kiểm trước — không dùng làm PASS mới

## #83 — fresh transition/session evidence10/12/2026

Source thực đo8586c7a8a8b4d08744659764571d364e8bee9ebe. Menu CON RỐI/Validation/Check Scene transition contract:28Edit/31Play PASS; Input9/11, Session15/24, #3430/15/4/16, #3517+5 PASS. Fixture private không grant live source hoặc thay gameplay. ZIP [SceneTransitionEvidence83.zip](SceneTransitionEvidence83.zip) có REPORT.md/index hash và bản sao package34; verify bằng `python -B Tools/Regression/RegressionEvidence.py verify --project <project> --run <extracted-package>`, cần đúng source/assemblies. Source khác phải báo quan hệ hoặc chạy lại, không replay nonce hoặc đổi byte raw.

Player Build00d130e7c9954ddd8f577f30c6dd5589,720p/DX11, raw NativePlayer/Full và Restart. Kiểm natural valid office/workshop/homestay, same-location không pose reset, denied theatre/homestay giữpause, permission thiếu/đủ, viewed/evidence/observations/claims/notes/generation continuity, input/cursor/modal/pause/focus. #70/#72/T4/T5/phone/T9/T10/RAM/finalized cases PASS theo scope keyboard/mouse. Full+restart exit0 và log sạch exception/crash **không thành Windows Player tổng thể PASS**: policy-events.json có3033/3077 chặn lib_burst_generated.dll đúngBuild ở cảhai lần. Native overallPARTIAL/BLOCKED; gamepad hardware NOT RUN; crash cũ root causeINCONCLUSIVE. Không bypass; cần môi trường/policy hợp lệ để kiểm lại trước merge83.

Receipt FAIL đầu của fixture phone sai vùng và Editor-before-restart.log được giữ local. Fixture đã sửa dùng r03 đúngnguồn, sau đó28/31PASS. #34 đã chặn UI khi Consolecũ còn1error; không sửa guard/ClearConsole. Phiên Editor83 mới sau khi bảo toàn log có0errors; UI nonce mới và compiled hashes khớp. Test này không Save/Load profile đĩa, không mở gate nội dung. ZIP public không chứa full-desktop PNG/continuous Editor logs; raw gốc giữ nguyên local và có hash/pointer.

---

## #72 — Session registry acceptance, 09/12/2026

Code `fe4761adcc15426712d33d22babc5f72dd5fdb7f`, fresh package34 `614f1646b0244076b8fb2727cede20bd`: T9/B4/RAM/UI **30/15/4/16 PASS**, source/compiled assemblies/nonce/ack/hash đúng. Menu **CON RỐI → Validation → Check Session registry contract**:15 isolated Edit checks và24 Play API checks PASS. Private DTO/runtime fixture không bind vào scene hoặc cấp live observation; temporary adapter là plain logic object, không tạo/cấu hình Unity object. Menu input70 có9 Edit checks PASS. Không dùng API fixture làm natural gameplay.

Windows Build `3ae610091efc4bfbb369ee9e40492a63` đúng source/Investigation/6000.6.2f1 PASS0errors30warnings. Player mới: keyboard/mouse/controller movement/camera/E/P/modal/pause/Esc/cursor/focus restore; T4/T5 nguồn thật → registry → claims/UI, permission/missing/wrong/early/repeat, layer30 R-12, phone, T9.return và ba mark cùng note T10 PASS theo scope managed. RAM UI: chụp5record, thay note và Record thật model.T9-03 thành6record, Load trở lại5record/notes/claims/signature cũ; Load lần2 generation2 không trùng; selection hợp lệ và note sau restore ghi owner mới. Confirm/finalize chỉ kiểm technical RAM guard (không nghiệm thu ending/D); notes và source sync sau finalized bị chặn, dữ liệu cũ giữ nguyên. Không bật reviewed/fallChainReviewed.

ObservationBridgeChecks35 trên23 checkpoint fresh:17groups+5negatives PASS;90clone matrix riêng, không phải90nativeactions. Full flow+1restart: exit0, session/RAM defaults/generation0 và interaction thật PASS; hai Player.log mới không missing script/layout mismatch/exception/crash. Crash cũ NOT REPRODUCED, root cause INCONCLUSIVE. **Windows Player overall PARTIAL**, Burst DLL bị CodeIntegrity3033/3077 chặn, không bypass; không coi managed PASS là tổng thể PASS. Gamepad phần cứng/background-tick/performance/contentD/ending NOT RUN. IO-OPEN-01 OPEN, không profile disk IO.

Evidence LocalPreviewEvidence/SessionRegistry72_20261208_232138: session-edit/live-contract.json và pointer/result/ack, input-contract, build72-result, live72-run, verifier-result, preservation, package-verified; NativePlayer/Full/Player.log, Restart/Player.log, session-registry-native, bridge-cases, policy-events, screenshots/input/capture ledger. Package RegressionRuns/614f1646b0244076b8fb2727cede20bd có manifest/ack và 378 nativefiles với hash; native ATTACHED_UNREVIEWED là trạng thái công cụ, người nhận phải duyệt scope riêng. Các log cũ giữ nguyên; Editor log chạy liên tục có pointer và bản sao bảo toàn, chỉ nhận probe/khoảng mới. Không Clear Console. Editor Edit clean/errors0/warnings31/missing0/broken0 theo snapshot mới; kiểm cuối sau merge ghi ở Issue.

Backup/hash before/before-build72 giữ scene/meta/GUID/fileID/ref/UnityEvent cũ, nguồn125/1097/23/73 và GDD. Không scene/prefab/Packages/Settings/Tools/.github changes; hai meta mới từ Unity importer. Không compiler warning mới trong ba runtime file/test mới. Sau docs-only/merge chỉ dùng bằng chứng khi verify SAME_INPUTS_AND_COMPILED_ASSEMBLIES; source gốc vẫn là SHA trên, không nhận log thành run mới trên SHA merge. Rollback qua PR revert đúng runtime/test/guide, không reset/clean hoặc xóa evidence. Không phát sinh phí.

## #70 — Player input/reference lifecycle, 08/12/2026

Sản phẩm runtime: reference identity guards trong DieuKhienDiChuyen/DieuKhienGocNhin, host lifecycle/focus thu hồi controls/cursor, configuration camera identity; acceptance-log thêm inputContext chỉ đọc. Không đổi serialized fields/types/ID/schema/rubric, không Unity authoring hoặc runtime fallback dựng cấu trúc. Tên class Việt mô tả chức năng giữ nguyên (không đổi chỉ để Anh hóa); API mới IsConfigured/IsConfiguredFor theo chức năng. Marker profiling legacy giữ để tương thích receipt, không nhận migration toàn namespace/profiling hoặc asset owner khác.

Chạy **CON RỐI → Validation → Check Player input contract** trên Investigation. Bộ kiểm chỉ đọc ref hiện có, negative inputs cho helper, kiểm target keys/test-hook và ghi result+ack mới tại LocalPreviewEvidence/PlayerInputContract/<nonce>. Edit9 kiểm; Play thêm2 kiểm owner/controls. Không tự assign Inspector hoặc tạo test hierarchy. Ở Play, tắt checkbox GameplaySessionHost bằng GUI: world input, Movement/Look/action map phải false và W không di chuyển; bật lại, refocus Game View rồi thử W. Thoát Play, xác minh Edit và scene sạch. Không nhận `inputApplied=true` của OS helper thành gameplay PASS; kiểm snapshot/receipt sau thao tác. Callback/predicate Inspector wiring trong IntegrationGuide.

Lượt này code `0983dd4f2ed4dd6bb4a833be3d4a8945b9b37fcf`, package `5a00bbe023b54138b2c610e0621acbb6` qua RegressionEvidence.py: T9/B4/RAM/UI30/15/4/16 mới PASS;9 Edit +11 disabled-live contract PASS. Lifecycle GUI: disabled0m, bật lại đi1.60m, Editor Edit sạch/missing0broken0. Baseline tắt host qua Inspector **INCONCLUSIVE** cho chuyển động ngoài ý muốn, giữ riêng; không tuyên bố lỗi đã tái hiện hay fixed bằng phép thử baseline đó. Một số input Stop/shortcut chưa thoát Play đã giữ receipt; chỉ công nhận Edit sau snapshot xác nhận, không Clear Console.

Windows Build86cdc4d2cedd46a084dd63993df35716 đúng source/Investigation/Unity6000.6.2f1: PASS0errors31warnings; không có compiler warning ở các file70 đã thay. Player native keyboard/mouse mới: WASD/camera, P mở/đóng, E không grant khi modal/pause, movement/look lock, Esc resume, cursor và focus restore PASS. Không gửi input gameplay khi app khác foreground; background-tick NOT RUN. Một foreground-stop trong đường tới vải đã nhả phím, kiểm checkpoint rồi tiếp tục, không replay các required cases đã đạt.

Nguồn thật T4/T5 → registry → Claims, T9.return explicit Record và ba mark cùng note T10 PASS. ObservationBridgeChecks #35 mới trên23 checkpoint:17 nhóm +5 ca âm tính PASS, matrix90 chỉ trên clone dossier, không là90 native thao tác. Full flow+1restart exit0/RAM defaults/control/interaction PASS; hai log mới không missing script/layout mismatch/exception/crash. Crash cũ NOT REPRODUCED, root cause INCONCLUSIVE. **Player overall PARTIAL**: CodeIntegrity3033/3077 chặn lib_burst_generated.dll của đúng Build; không bypass Burst/WDAC. Gamepad/performance/contentD/ending NOT RUN; IO-OPEN-01 OPEN, không profile disk IO hoặc reviewed flags.

Evidence `PlayerInteraction70_20261208_213346`: reference-checks.json, disabled-host-contract.json, fixed-lifecycle.json, baseline-lifecycle-defect.json, verifier-result.json, package-verified.json, preservation.json; NativePlayer/Full/Player.log, Restart/Player.log, input-contract-native.json, bridge-cases.json, BridgeChecks/, policy-events.json và ảnh/input/capture ledger. Package RegressionRuns/5a00bbe023b54138b2c610e0621acbb6 giữ manifest/ack và351 native files có hash; native attachment luôn ATTACHED_UNREVIEWED (người nhận phải đọc/duyệt scope), không tự coi Actions/hash là gameplay. Sau docs-only/merge, chỉ dùng lại khi verify SAME_INPUTS_AND_COMPILED_ASSEMBLIES và ghi source gốc; không gọi đó là Player run mới trên SHA merge.

Backup trước sửa/build trong before/before-build70. Scene/prefab/GUID/meta/fileID/UnityEvent cũ không đổi; nguồn125/1097/23/73/GDD giữ nguyên. Một meta MonoScript mới do importer, không sửa YAML. Packages/ProjectSettings/automation/Rulesets không đổi. Không phát sinh phí. Kiểm lại đúng scope khi thay source; không audit warning cũ hoặc nhận33 full từ các kiểm này.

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
