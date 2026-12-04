## Chốt sản phẩm #13/#18 — 04/12/2026

**COMPLETED/CLOSED:** #13 qua PR131 (source94af268, merge5addd571d33efc1102b7b2d8d1ac912746b9c353); #18 qua PR132 (source071a27e, merge18e80681a857d36bef772926bf7ff983907d19fc). Hai PR self-merge bằng merge commit sau exact-HEAD Lightweight checks app15368 SUCCESS, main ancestor, không conflict/conversation chưa giải quyết; API bình thường, không bypass Quality Gate. Đóng thủ công sau hậu kiểm main; không dùng closing keyword cho partial. Không giao lại #2/#3/#12/#11/#17/#105; #14 vẫn OPEN/PARTIAL setup máy thành viên, không chặn sản xuất.

Contract trên main: Player/Input/Look/host session/modal/cursor/interaction, optional InspectionAnchor/InteractionPoint, model FrameAdvanced/ReadCurrentFrame; giữ T4/T5 đã bàn giao và art/export/phiếu9prefab PR118/124. Source→component→registry→claims→UI đã map35catalog entry+receipt.channel, typed read-copy API (cả nested grounds), selected-option sync chặn finalized, lời kể và T10 notes tách dữ liệu chấm. Canonical producers P1/P2/T7/T8/T9field chưa có vẫn PLANNED theo #76–79/#84, không tự cấp hoặc đổi rubric/schema/ID/đáp án. [IntegrationGuide](../Technical/IntegrationGuide.md) chứa API/serialized refs/Inspector/owner/điều kiện test, không giả AudioSource/sink hoặc Player/3D renderer đã xong.

PASS mới đúng phạm vi: compile; T9/B4/RAM/UI30/15/4/16 cho13 và18 (API/UI biệt lập tách native); native T4 thiếu/sai/đúng/lặp/reopen, T5 thiếu nguồn/quyền/đúng fabric+shoe, ba ID→cảhai claims/T10; reader copies3obs/2claims/3notes không đổi canonical; notes không đổi grade signature; Phương locked/ask/heard/explicit recorded/repeat không observation grant; legacy selected0/dedup rồi finalized selected1 không đổi registry/grade, claims/notes/model bị khóa; T9.return/pause/Esc/P và phone/modal/W/Esc. Windows build13/18 lần lượt5770d949 (0errors/31warnings),4e106474 (0errors/30warnings). Hậu kiểm main5addd571 và18e80681 bằng Play mới T4→claims/notes/read-copy/freeze đạt; Edit sạch/missing0/broken0. Console hậu kiểm18 có1error từ probe DataBinding gọi trước live Play, đã copy stack GUI, đầu/cuối lượt đúng Play cùng1; không thêm lỗi gameplay, không Clear để che. Giữ receipt assertion ID/text và input R ban đầu chưa đạt điều kiện; R focused lượt mới PASS, không dùng receipt cũ làm kết quả mới.

Unity authoring thủ công: evidence.fabric được gán hai Transform refs bằng Object Picker rồi Save Edit. Read-only strip fields/events mới để so scene cũ trùng toàn nội dung; giữ GUID/meta/fileID/serialized data/UnityEvent. Tên bổ sung là chức năng, không phát hiện tên cần sửa trong lát này; mapping/MovedFrom/FormerlySerializedAs đã có giữ nguyên, không rename UI/model ngoài owner. Source125/1097/23/73/GDD hash giữ nguyên; feature/2-runtime-contract ecaa8cd và backup WIP giữ nguyên. Không YAML/builder/reflection authoring, schema/grader/flags/gate/disk profiles/Packages/ProjectSettings changes. Build tự serialize GraphicsSettings được lưu bản generated rồi phục hồi byte gốc đã hash; final diff Settings/Packages=0, LFS Budget$0, không tải payload LFS. Backup/hash/diff/receipt/cách hoàn tác ở LocalPreviewEvidence/ProductionContracts_20261204_112330 (ignored): before/model-before/data-before/runtime15-before và manifests. Hoàn tác qua PR source từ parent/backup; scene qua Inspector, không reset/force/rewrite.

**#15 OPEN/PARTIAL — tiếp tục đúng NEXT UP:** đã làm lát đầu, source5e7184600896d142550325aefa87271b0e945704, [Draft PR133](https://github.com/Trug-Kin/Game/pull/133). ObservationSynchronization.SynchronizeSelected tách khỏi UNITY_EDITOR adapter, không tạo component/registry mới;14 kiểm thư viện biệt lập + native T4→claims/T10→legacy sync/finalized và T9/B4/RAM/UI30/15/4/16 mới PASS. Sáu diagnostic searches vừa thêm dùng overload Unity6, compile/14check lại PASS. Build09b72af9 PASS0errors/60warnings; đã đối chiếu Console:30cảnh báo compiler legacy lặp2, không từ runtime script mới. Source15 chưa merge; class này chưa được bàn giao như API main, không tự đóng15.

**Player FAIL thực tế, gamepad NOT RUN:** đã chạy executable main18/build4e106474 và build nhánh15/09b72af9, hai lần đều báo missing scripts/serialized layout ở InvestigationData, GameplayConfiguration, ActorPresentation, MechanismView và các T9/T10/claims views còn UNITY_EDITOR. Không phải Windows Application Control chặn executable (đã khởi chạy), không suy Build/Editor PASS thành Player PASS. Log/screenshot mới ở PlayerAttempt18/PlayerAttempt15; đã đóng đúng các cửa sổ test. #15 phải tiếp tục data/composition/view/lookup theo module + Inspector thủ công và kiểm Player; giữ Draft133 tới khi đủ kiểm tích hợp. Không tẩy component bằng YAML. Các field/path legacy chưa chuyển vẫn có giới hạn, không audit rộng hoặc nhận cả project hoàn chỉnh. D/ending INCONCLUSIVE, reviewed/fallChainReviewed không bật, IO-OPEN-01 OPEN, audio nghe/gamepad phần cứng NOT RUN.

Bàn giao trên Issue13/18/33: N2 nhận read-copy/provenance/callback/modal/cursor/Inspector để phát triển UI/audio scope riêng và sửa PR theo finding đã có; không ghi dossier trực tiếp. N3 nhận T4/T5 component/ID/layer/spatial refs và9phiếu; có thể hoàn thiện prefab/metadata theo từng lock, giữ scale/pivot/orientation/feature art guide. #33 chưa đóng vì prefab/metadata/Unity receipt sản phẩm chưa đủ; module canonical chưa có giữ PLANNED. #54 chờ artifact33, #117/#125 Draft chờ95. Không review/merge PR thành viên hoặc cấu hình Git trong lượt này.

Các mục phía dưới giữ lịch sử theo phiên; trạng thái hiện hành ở receipt trên.

## #18 data contract — kiểm trước merge 04/12/2026

#13 COMPLETED/CLOSED qua PR131/5addd571 sau hậu kiểm main. #18 trên branch feature/18-observation-contract nhận cùng source; không làm lại T4/T5 hoặc phiếu9prefab PR118/124. Sản phẩm thật: InvestigationSessionBinding.ReadObservations/ReadClaims/ReadNotes trả bản sao (cả grounds); SyncObserved không nhập thêm observation sau dossier finalized. Diagnostic chỉ đọc nguồn/copy checker không inject dữ liệu, schema/grader/rubric/IDs giữ nguyên. IntegrationGuide map35catalog entry + receipt.channel, writers/permissions/UI/claims/notes và các producer canonical còn PLANNED theo Issue cụ thể.

PASS mới #18: compile0errors; T9/B4/RAM30/15/4 (e00c495a); UI16 mới riêng EngineChecks (không gameplay tự nhiên); native T4 thiếu/đúng/lặp, T5 thiếu nguồn/quyền→shoe/fabric thật→registry→cảhai claims/T10; copies trên3observations/2claims/3notes không đổi canonical, notes không đổi grade signature. Native Phương: topic khóa không nghe; hỏi hợp lệ chỉ heard, ghi riêng/repeat mới recorded, không canonical grant kể cả UI claims. Native legacy r03: viewed chưa có record; chọn0/lặp chỉ một r03.obs.0 khi sync; confirm/finalize RAM A-treo rồi chọn1 không đổi canonical/grade signature, claims/notes/model Record cũng không ghi. Không mở gate nội dung/ending.

Build Windows4e106474 PASS0errors/30warnings, Player/gamepad hardware/audio nghe NOT RUN; D/ending INCONCLUSIVE; IO-OPEN-01 OPEN. R-close một lượt input chưa đóng khiến walking check dừng, giữ receipt INCONCLUSIVE và tiếp tục bằng Esc; lượt focused mới R trước/sau Tab-Z-F đều PASS. Assertion từng kiểm nhầm ID thay text UI cũng đã giữ receipt và kiểm canonical text mới. Không che lỗi/clear Console hoặc suy toàn game PASS; build/test lifecycle có thể đổi số Console, ghi snapshot thực. Cảnh báo legacy CS0618/Burst Code Integrity/DIAG reload giữ nguyên, không bypass WDAC.

Không đổi scene/Inspector/serialized field trong #18; module metas/scene/UnityEvent/ref giữ nguyên so main5addd571. Hash nguồn125/1097/23/73 và GDD giữ nguyên từ receipt kiểm hash cùng lượt, không viết source gốc. Build tự serialize GraphicsSettings được lưu bản generated rồi phục hồi byte gốc đã hash; final Packages/ProjectSettings diff0. Branch feature/2-runtime-contract ecaa8cd giữ nguyên.

Evidence local ignored ProductionContracts_20261204_112330: data-before-manifest/data-before, native receipts mới contract18-*, frozen selected0/selected1/grade signatures, regression/UI/build/reader-copy receipts, data-source-review và diff. Không commit cache/backup/profile. Hoàn tác bằng branch/PR mới phục hồi source parent/backup đã hash; không reset/rewrite/force hoặc ghi đè local. Naming phần mới không phát hiện tên cần sửa, không đổi ID dữ liệu hoặc asset owner khác.

Bàn giao: N2 read-copy API, modal/callback/Inspector theo module13, không ghi list hoặc dùng lời kể/notes làm evidence chấm. N3 nhận T4/T5 IDs/source/layer/spatial fields và phiếu9prefab; #33 vẫn OPEN đến khi prefab/metadata/test sản phẩm đủ. Các source P1/P2/T7/T8/T9field chưa có live canonical producer ghi PLANNED, không tự cấp để đủ grader. #18 chờ PR/hậu kiểm main rồi đóng; tiếp theo N1 đọc #15 theo dependency, không tiếp tục cấu hình Git hoặc review PR thành viên. #14 OPEN/PARTIAL không chặn gameplay.

## Sản xuất component contract 04/12/2026 — #13

Branch feature/13-gameplay-module-contracts từ main5632ebf. Tận dụng contract T4/T5 PR118 và phiếu9prefab/metadata PR124; không làm lại #2/#3 hoặc art guide đã nghiệm thu. Host có state getter/UnityEvent context và InteractionCompleted; InteractionTarget có optional authored pose/point; MechanismSimulation có FrameAdvanced/ReadCurrentFrame trả bản sao. IntegrationGuide chứa module Player/Input/Interaction/Inspection/Anchor/Audio/session với API thật, field/reference, owner, Inspector và điều kiện kiểm. Player composition/3D inspection/audio sink còn ở Issue chuyên biệt, không nhận đã triển khai.

PASS mới: compile0errors; T9/B4/RAM30/15/4, UI16 (kiểm EngineChecks biệt lập); callback/copy8scenario biệt lập; native T4 thiếu/sai/đúng/lặp/reopen, T5 quyền/nguồn/vải/giày, cả3observation→cả2claims và T10 (note không đổi grade signature); native T9.return Done+Record/dedup/pause/Esc/P; phone E/modal/W/Esc/no grant. Windows build Investigation5770d949:0errors/31warnings, không chạy Player. Player/gamepad phần cứng NOT RUN; D/ending INCONCLUSIVE; IO-OPEN-01 OPEN. Console không Clear; warning legacy CS0618/Burst Code Integrity/reload DIAG được giữ, không bypass WDAC.

Unity thủ công: evidence.fabric gán hai Transform field qua Object Picker và Save. Không tạo scene/prefab bằng code/YAML. Kiểm read-only scene: bỏ riêng fields/events mới để so với bản nền thì toàn bộ nội dung cũ trùng, GUID/meta/fileID/caller/UnityEvent cũ giữ nguyên. Không rename ngoài owner; tên API bổ sung mô tả chức năng. Source125/1097/23/73 và GDD hash giữ nguyên; feature/2-runtime-contract ecaa8cd không đổi. Build tự serialize GraphicsSettings: lưu bản generated ở evidence rồi phục hồi byte gốc đã hash; diff Packages/ProjectSettings=0.

Evidence mới: LocalPreviewEvidence/ProductionContracts_20261204_112330 (ignored), before-manifest/model-before/settings-before-build/source-locks-current, receipt native/compile/regression/model-copy/WindowsBuild, scene-reference-invariant. Không commit cache/backup/log. Hoàn tác: branch/PR mới khôi phục logic từ source backup hoặc parent, bỏ fields/ref mới qua Inspector; không reset/rewrite hay ghi đè WIP.

#13 chờ PR/hậu kiểm main trước đóng; #18 tiếp theo theo module đã đủ dependency. N2 nhận getter/event/Inspector để làm view/cue riêng; N3 nhận optional anchor/point và phiếu9prefab, không đổi layer29/30 hoặc tự đặt evidence ID. #33 giữ OPEN: prefab/metadata sản phẩm chưa nghiệm thu; không giao N3 làm lại art/export. #14 PARTIAL không chặn sản xuất. Không review/merge PR thành viên trong lượt này.

# Current Status — nghiệm thu 03/12/2026

## Review PR đợt2 — 03/12/2026

8PR thành viên chưa merge, không Issue mới đóng:112Issue/105OPEN/7CLOSED. 119/121/122/126 không commit sửa mới; giữ Request changes, không review trùng. 128(9/32) và129(36/stack8) đã Request changes thật; xem [Handoff](Handoff.md), [NEXT UP](NextUp.md). 117/125 giữ Draft chờ95;125 có bổ sung tài liệu, chưa nghiệm thu tối ưu. Gameplay13/18 tạm dừng, không Rulesets/Packages/ProjectSettings đổi.

## Checkpoint trước review đợt2 (giữ lịch sử)

## Trạng thái sau xử lý PR — 03/12/2026

105 OPEN / 7 CLOSED (trước106/6). #10 COMPLETED qua PR123/1faf686; PR118/b494cc0 nhận partial T4/T5, #33 vẫn OPEN. PR124/e119dbc bổ sung inventory9prefab/metadata, #33 vẫn PARTIAL. PR119/121/122/126 đã REQUEST_CHANGES thực tế (#8 còn sửa nhầm Issue14/GDD§14 và diễn giải canon/gate); PR117/125 giữ Draft chờ #95. Xem bảng nghiệm thu và finding ở [Handoff](Handoff.md), nhiệm vụ theo người tại [NEXT UP](NextUp.md). Không giao lại #10 hoặc gọi stack #4/#7/#5/#6 đã nghiệm thu.

#13/#18 tạm dừng theo yêu cầu, không sửa gameplay trong lượt này. #113 đã merge từ trước lượt này tại f339985 (13:17 UTC), không còn Draft. #14 OPEN/PARTIAL do setup máy thành viên, không sửa Rulesets/Git workflow.

Chẩn đoán mới: Unity Edit Mode, Investigation sạch, missing0/broken0, Console0errors/212warnings trước/sau; không Clear. Hash10file gameplay/meta và nguồn125/1097/23/73 cùng GDD khớp. Compile lại/gameplay/Build/Player NOT RUN cho docs-only; Actions không thay Unity. Không thay Assets/Packages/ProjectSettings hoặc tải LFS.

## Checkpoint trước lượt xử lý PR (giữ lịch sử)

## Nghiệm thu sau merge PR113

PR113 merge commit `f33998559ee5f8c1e7c29070b617e17a305594da`, runtime `a28b3f8`, contract `784304a`; mọi lượt Lightweight checks ở đúng head cuối PASS,0conversation chưa giải quyết, merge API bình thường (không bypass Quality Gate). Main local đã fast-forward; source/config không đổi so với cây commit đã kiểm, chỉ một số file CRLF/LF được chuẩn hóa khi checkout. Hậu kiểm main bằng Play mới: E T4 thiếu/đúng/lặp → canonical UI → notes không đổi grade PASS, sau đó xác minh Edit sạch/missing0/broken0. Console cuối lúc hậu kiểm0errors/212warnings; giữ warning legacy/reload/DIAG, không nhận đã sửa hết183warning nền và không Clear thủ công. Player/gamepad phần cứng NOT RUN.

#2 COMPLETED/CLOSED sau hậu kiểm main, phạm vi kiến trúc tối thiểu đúng checklist; production composition/IMGUI tiếp tục #15/#16. #3 ma trận/lock và thực hành N1 nhận art ca31f58, giữ source N3 và hai PR113/117 khác path đã đạt; đóng qua PR docs/3-runtime-handoff. Không giả thành viên đã setup Unity/SmartMerge hoặc thử prefab. #13 và #18 vẫn OPEN/PARTIAL: T4/T5 đã có contract/source→registry→UI notes thật, module Player/anchor/audio và claims/source còn thiếu không được gọi hoàn chỉnh. #33 giữ art/export đã đạt, prefab/metadata sản phẩm và tích hợp còn chờ; #14 OPEN/PARTIAL không chặn gameplay.

Bàn giao mới: N2 đã gửi PR119 dùng contract T4, N3 đã gửi PR118 nhận contract/layer T4/T5; cả hai chỉ sửa tài liệu của mình, chưa nghiệm thu toàn Issue. Folder Assets/_Game/UI/Prefabs tạo tay, giao MeDoon33 qua README/CODEOWNERS/meta, chưa dựng prefab gameplay mới.

NEXT UP: N1 #13 theo module, #18 song song module đã có; N2 #4 và #9, draft#7 sau draft4; N3 bổ sung ảnh đối chiếu #10, nhận T4/T5 contract để chuẩn bị prefab #33 đúng lock, hoàn thiện/bàn giao Draft PR117 #98. Không giao lại #12/#11/#17/#105. Không sửa Rulesets/quy trình Git, không tải LFS hay thêm chi phí.



## Production02 — kết quả lát runtime T4/T5, 03/12/2026

Trug-Kin tiếp tục WIP trên feature/2-runtime-contract / PR113, nền b1f6f84; main đã tích hợp 7b62b28. Gameplay host/target WIP cũ được giữ, không viết lại. Đã tách logic T4/T5 khỏi UNITY_EDITOR và chuyển recording vào InvestigationSessionBinding theo source thật; binding đổi tên/di chuyển bằng Project Window, giữ GUID/MovedFrom; GameplayHost gán tay Inspector, root PuppetComparison đổi tên tay. UnityEvent/Button target fileID vẫn giữ. Architecture/IntegrationGuide/TeamRoles chứa ranh giới, API, ownership path thật và ví dụ Inspector.

- PASS mới: T9/B4/RAM 30/15/4, UI16 (biệt lập); native T4 thiếu/sai/đúng/lặp/reopen/R12; T5 nguồn thật/quyền/rotation/zoom/place/reopen và hai vòng disable/enable; không ghi sớm hoặc trùng. T9.return/record-repeat, pause giữ tick, Esc/P; T10 note không đổi grade signature/flags; source→registry→UI chọn từng R03R12/T5.shoe/T5.fabric và note đúng ID PASS; phone E/modal/khóa movement/Esc.
- Windows Build PASS: đúng Investigation, nonce 0924e5fdb18d4f2ba8546b3d90e7ce1e, 0 lỗi/31 cảnh báo, 68.6s. Player và gamepad phần cứng NOT RUN; CharacterController/WASD và chuột đã kiểm native. Không coi build PASS là gameplay Player PASS.
- Cuối lượt kiểm: Edit Mode, scene sạch, missing script0/broken reference0. Console mới nhất0errors/32warnings; trước build có diagnostic UI gọi sớm gây1error và cảnh báo lịch sử/reload (195/196); đã lưu log/receipt, không Clear Console thủ công. Các cảnh báo compiler/editor legacy không mở rộng thành audit toàn project.
- Settings: Unity build tự serialize GraphicsSettings; đã giữ bản phát sinh và trả nguyên byte b1f6f84, Packages/ProjectSettings diff rỗng. Không thay pipeline/version/package hoặc tải LFS.
- Source locks125/1097/23/73 và GDD SHA giữ nguyên. R-12 illustration layer30 giữ nguyên; evidence.r12 tương tác layer0 giữ nguyên.
- FAIL của thao tác kiểm được giữ: gọi ui-check trước adapter bound; bộ lọc Hierarchy giữ token khiến chọn không trúng component; một assertion T10 nhầm Media thay vì Reconstruction/page T10. Đã xác định nguyên nhân, dùng nonce/capture mới sau sửa điều kiện; không replay command cũ và không sửa logic để ép PASS.

Bằng chứng local: LocalPreviewEvidence/Production02_20261203_164129, ProductionBaseline/0f0ed24b910e48e78c34761ebaa57f77, WindowsBuild/0924e5fdb18d4f2ba8546b3d90e7ce1e. Backup24file/meta +6tài liệu; before/module-before/docs-before manifests, source-locks-after.json, settings-build-restoration.json. Không commit backup/log/profile/Build.

Hoàn tác: giữ scene ở Edit Mode, đối chiếu hash manifest và chỉ phục hồi nhóm file đã xác minh từ backup (bao gồm script+meta+caller+scene tương ứng); không reset/clean/restore cả tree, không xóa thay đổi người khác. Sau push/merge, sửa qua commit/PR mới, không rewrite lịch sử. Thao tác đổi asset/scene/reference vẫn qua Editor.

Phần chưa nghiệm thu: #3 đã có receipt N1 nhận artifact/lock/không ghi đè thật; máy thành viên chưa kiểm không được giả PASS; #13 các module Player/composition/inspection anchor/audio callback chưa có phải giữ PARTIAL/PLANNED; #18 source→registry→UI notes T4/T5 đã PASS; còn UI ground claims/source khác và bàn giao người nhận. #15/#16 giữ production composition/IMGUI/legacy naming ngoài lát này. #14 OPEN/PARTIAL không chặn gameplay; IO-OPEN-01 OPEN, D/ending chưa nghiệm thu.

N2 nhận API/field/Button mapping T4/T5 ở IntegrationGuide để thiết kế #4/#7 và cue #9; chưa tự sửa Investigation hoặc validator. N3 giữ nguyên ca31f58 art/export, nhận InteractionTarget/ID/layer và nguồn đã kiểm; prefab #33 vẫn cần receipt tích hợp cụ thể. Draft PR117 #98 của anvodangiu chỉ sửa AssetRequirements, không trùng N1; chưa nghiệm thu/merge ở lượt này.


## Checkpoint trước phiên Production02 (giữ lịch sử)


Nguồn kiểm main 4646a421, GitHub112 Issue/16comment/3PR và25commit trước lượt. [TaskBreakdown](TaskBreakdown.md) là bảng trạng thái đầy đủ; [NEXT UP](NextUp.md) là nhiệm vụ chưa hoàn thành. PR113 mở Draft;114/115 đã merge. Chưa có branch/PR/commit mới của MeDoon33 trên remote; không suy luận công việc local.

Nghiệm thu đủ tài liệu11/12/17;10 còn ảnh đối chiếu và33 còn contract #13/#18+prefab. Tổng dự kiến sau mergePR đóng tự động:108 OPEN / 4 CLOSED (trước111/1); giữRoadmap #1 OPEN vàbaseline #105CLOSED. #14 PARTIAL do setup thành viên, không chặn gameplay;#2/#3/#13/#18 PARTIAL. Đặc tả art đạt không đồng nghĩa hình ảnh/FPS toàn game đạt.

Gameplay WIP giữ nguyên trên feature/2-runtime-contract và Draft #113; không sửa/merge gameplay trong lượt này. QualityGate/ReviewGate/MergeOwnership giữ nguyên. Không Sources/Assets/Packages/ProjectSettings thay đổi, không phí/LFSdownload, không SaveLoad đĩa/gate/reviewedflags mới. Gameplay/Build/Player mới NOT RUN; Console/reference cuối lượt được đọc mới, khôngClear.

Quy tắc đóng Issue, metadata và giới hạn test được ghi trong [Handoff](Handoff.md), [GitWorkflow](GitWorkflow.md), [DefinitionOfDone](DefinitionOfDone.md). Không mở thêm đợt chuẩn bị; tiếp tục sản xuất theo NEXT UP khi được giao.
