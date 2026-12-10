# Player build và runtime boundary — Issue #74 / P1-025

Ngày10/12/2026; owner/receiver Trug-Kin. **Build PASS; Windows native scoped PASS; Editor PASS**. Integration qua PR liên kết tại [Issue74](https://github.com/Trug-Kin/Game/issues/74); Completed chỉ sau Quality Gate, merge và hậu kiểm main. Đây là sản phẩm build/native/boundary, không thay sản phẩm UI/art/narrative hoặc nghiệm thu toàn game.

## Selection và dependency

Không có hard dependency cho74. Đã nhận #14 workflow trênmain (setup máy thành viên còn PARTIAL), #15 runtime qua133, #34 tooling qua150. Metadata trực tiếp10/12/2026: #24/#25 không có comment/handoff/prefab mới; #71 tiếp tục BLOCKED artifact. P1-014–024 chờ hard dependency #56/#57/#58/#27;#59/#28;#60/#28;#61/#62/#28;#63/#29;#76–79;#75–79/#84;#36;#38/#30;#37/#30;#85/#31. Không tự nhận partial #33 hoặc PR143/152 là hoàn tất asset gate. #96 chờ85, #104 chờ96/74/94. Bỏ qua9PRthànhviên cũ; không reviewtrùng. GitHubSelection raw ởreceiptlocal; không đổi dependency/owner/order.

## Source, compiler và assembly boundary

- Build source: `390729fbf812ff2facb23f5f8d4181ef33f0c1b0`; branch `feature/74-player-runtime-boundary`, docs-only commit sau đó không thay build inputs. Unity `6000.6.2f1`, input fingerprint `6d27e7dc7ea1bfbe34758774e90dc09d430e08f76b0d4bfd62edf266def6a724`.
- Editor Assembly-CSharp SHA256: `2b72c51d62427cae2120108cbf85c7547a4f9c77d8c9b467ca8343a447b78f66`; Editor diagnostics assembly: `81ef39066bdc36af36fe5b0945f180ce82f523acd6ec37ab2d3e2afc14513a14`.
- Actual **Player** Assembly-CSharp SHA256: `10418431a91fd1adfbf701bfd863d100f25c830667e6c5ae6c207be71128c40c`, MVID `a538b66a-06a2-4499-bfa7-9151f3a1cb5e`. Khác Editor binary, không nhầm hai nhóm. `actual-player-assembly-inventory.json` ghi147assemblies, tất cả references/MVID/hash và307top-levelruntime types; đọc PE metadata bằng Unity-shipped Cecil, **không load/execute Player assemblies** trong công cụ inventory. Không UnityEditor/Editor-named assembly/ref; không WindowsPlayerBuildCheck,ObservationBridgeChecks,Input/Session/Transition contractcheck types. Các loại chưa triển khai không được chứng nhận.
- Runtime thật có `ConRoi.Core.GameplaySessionHost`, `ConRoi.Core.SceneTransitionContract`, `ConRoi.Investigation.InvestigationSessionState`. Host typed bindings/controller/session ở Player; Editor test/menu nằm Editor assembly. Không đổi compatibility namespace/serialized field hoặc audit lại source toàn project.
- Backend **Mono** (Managed DLLs+MonoBleedingEdge, runtime log); API DX11. BuildOptions.None của existing builder, không đổi backend/quality/settings. Native Burst plugin kiểm riêng ở dưới.

## Scene và Build thực tế

GUI **CON RỐI → Validation → Build Windows verification**, existing `Assets/Tests/Editor/WindowsPlayerBuildCheck.cs` không sửa. Guard idleEdit/savedInvestigation/Windows64 giữ nguyên. Build options explicit **chỉ `Assets/_Game/Scenes/Investigation.unity`**; không thay danh sách BuildSettings hoặc giả đã kiểm5scenekhác. Source/script hiện có ởSHA trên và Build result/các checkpoint runtime làm căn cứ. Build **`464b1ff6ffde487bb89416cdfea614b5`**, `00:00:39.8372554`, `1313644715`bytes,0errors/1warning; target StandaloneWindows64,6000.6.2f1. `build-file-manifest.json` đủ189file/hash/size; verified trước launch; actual binary giữlocal `D:\ConRoi_Game\Builds\Verification\464b1ff6ffde487bb89416cdfea614b5\ConRoi.exe`.

Trước Build C/D **27.22/18.09GiB**. Không hạ5GiBguard, đổiPackages/ProjectSettings/Unityversion/pipeline hoặc xóa cache/source/backup/receipt. Build auto line-ending rewrites nếu có được ghi trong `build74-settings-preservation.json`, giữ byte baseline; không thay settingvalue. Không dựng GO/hierarchy/camera/light/UI bằng code.

## Native mới — độc lập Build result

Launch720p/windowed/DX11 với `-conroi-acceptance-log`, logs riêng. FullPID34196 và restartPID3424; Burst DLL SHA256 **`a37502c786226ef57f116806a7059254d6d6d76f2d64ad000a86e585e0b3b606`** mapped thật trong **170+5snapshots** qua Win32 Toolhelp read-only, không injection/LoadLibrary. Full+restart **exit0**. Manifest timestamp/hash và process/input/captureledger giữ trong package.

CodeIntegrity read succeeded: **2026-12-10T05:52:56.191062+00:00 → 2026-12-10T06:02:20.440441+00:00**, đúngBuild3033/3077 **0**,audit3076 **0**. SACstate0 là môi trường người dùng đã trực tiếp xử lý trước lượt83; agent không thay security/policy/Registry/exclusion/DLL. Không đảm bảo binary này được chấp nhận trên mọi máy còn SAC enforcing. Old policy-block logs chỉ lịch sử, không dùng làm PASS/FAIL mới.

| Phạm vi | Kết quả mới |
|---|---|
| Editor compile/reference | Edit sạch,0errors,missing0/broken0,3warnings giữ nguyên |
| #34 | nonce `de84ea3917134fabbfa124c96b273ee4`; T9/B4/RAM/UI30/15/4/16+nativeattachment PASS |
| #35 | 17groups+5negative fixtures từ23nativecheckpoint PASS;90clone matrix tách biệt |
| #70 | Edit9/Play11 PASS; natural WASD/look/E/P/modal/pause/Esc/cursor/focus PASS |
| #72 | Edit15/Play24 PASS; source→registry→claims, T10isolation, RAMgeneration/currentowner/finalizedfreeze PASS |
| #83 | Edit28/Play31 PASS; actual valid/denied/permission/viewed/reentry/session/evidencecontinuity PASS |
| Restart | freshRAMdefaults, lockedhomestay, validworkshop, same-locationnoop PASS; exit0 |
| Hardware gamepad | NOT RUN, ngoài AC74; không dùng keyboard giả làm hardware |
| Crash lịch sử | NOT REPRODUCED boundedflow+restart; rootcauseINCONCLUSIVE |
| Performance/contentD/ending/fullmanual | NOT RUN/không thuộc nghiệm thu74, giữ gate95/94/audit |

Hai lần menu chưa chọn đúng item không tạo intendedreceipt được giữ bằng chứng, không tínhPASS; menu Unity đổi vị trí submenu sau reload. Sau xác minh screenshot, fresh checks đúng menu PASS. Một assertion local ban đầu dùng nhầm namespace `ConRoi.Gameplay` đã đối chiếu source+metadata thực là `ConRoi.Core`; không sửa sản phẩm hoặc checker để khớp giả định. Không replaynonce/log cũ/fixture thành gameplay; không ClearConsole. #34/#35 negative fixture riêng không phải hành động live.

## Manual authoring, Transform và preservation

Không có Unity structuralchange hoặc gameplay/source/checker change trong74; **manual GUI authoring mới N/A**, vì chỉ chạy GUI existingbuild/checks/gameplay. Không tạo Empty/Anchor/Transform mới, không auto-wire hoặc sửaInspector/ref/UnityEvent. Movement/look/travel/RAM pose runtime cũ giữ nguyên, không nhận startupscaffoldviolation là đã migrate. Tất cả tracked Assets/Packages/ProjectSettings/GDD byte-identical; GUID/meta/fileID/ref/events giữ nguyên; nguồn125/1097/23/73 và526fileWIP95 verified. 28finding giữ classification và owner; không toànmanualPASS.

Naming scope: `WindowsPlayerBuildCheck` đúng chức năng diagnostic, không phát hiện tên cần sửa trong file được dùng; report/artifact mới `PlayerRuntimeBoundary74.md`, `PlayerRuntimeEvidence74.zip` có chức năng rõ. Legacy namespaces/asset names ngoài74 không tự đổi hoặc chứng nhận đạt. Không serializedfieldmigration/renameasset/GUImigration cần thực hiện.

## Tái lập và handoff

1. Checkout đúng source và Unity6000.6.2f1; tree/source inputs sạch, đọc manifest+nonce/hash. Không replay nonce hoặc sửa receipt để nhận source khác.
2. Mở savedInvestigation trong Unity, kiểm Edit/reference/Console; ghi dung lượng C/D, giữ guard5GiB. Dùng existingmenu Build Windows verification, lưu Build result và SHA256 tất cả output. Settings/scene/reference không đổi.
3. Đọc `ConRoi_Data/Managed` bằng Unity-shipped Cecil (read PE, không execute assemblies), đối chiếu references/types/Editor exclusions và Player hash; inventoryscript và buildsource giữ receiptlocal.
4. Tạo gói `RegressionEvidence.py start`; chạy menu baselineT9/B4/RAM, UI16 đúngPlay và contractchecks, collect/seal đúngsource/compiled/nonce/ack. Full+restart native thực tế kiểm các dòng bảng; input chỉ khi đúngforeground, checkpoint/log mới; observeBurstmodule thật; đọcCodeIntegrity đúngcửa sổ/path.
5. Chạy verifier35 từ manifest23checkpoint vừa thu ởidleEdit; attachnative rồi `python -B Tools/Regression/RegressionEvidence.py verify --project <project> --run <extracted RegressionPackage>`; verifier cần đúng source/compiledinputs. PublicZIP không chứa Build1.3GB hoặc desktopPNG/continuousEditorlog. `archive-index.json` kiểmhashentry; originalfullraw local `D:\ConRoi_Game\LocalPreviewEvidence\PlayerBoundary74_20261210_123608`.
6. PR/requiredchecks/QualityGate, mergecommit, ff-onlymain, postcheck mới đúngsame-input build. Chỉ lúc đó đóng74Completed; báo riêng technicalboundary, không releasecandidate104PASS.

N1 là owner/receiver của build/report; #104 nhận phầndependency74 sau integration, còn96/94. #71 giữBLOCKED24/25, #95OPEN/PARTIAL/#156Draft0691d5d+sourcePlayer/raw giữnguyên, #117/#125Draft. IO-OPEN-01OPEN; khôngschema/rubric/reviewed/fallChainReviewed/contentgate/security/fee changes. Rollback: revert riêng docs74 quaPR nếu cần, giữbinary/evidence/history, không reset/clean/force.
