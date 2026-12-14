## Giảm backlog bằng nghiệm thu partial — 15/12/2026

Đã nhận **8 PR partial độc lập**, giảm PR thành viên mở **17 → 9**. Không Issue mới Completed: vẫn **112 Issue, 91 OPEN / 21 CLOSED**. Merge PR là nhận đúng phần bàn giao; không thay nghiệm thu toàn Issue, không xóa dependency hoặc sửa metadata để làm gate xanh.

| PR | Phần bàn giao đã nhận | Merge commit | Issue |
|---|---|---|---|
| #159 | Mixer/volume design và 5 WAV staging | `f47d2a1` | #42 OPEN / PARTIAL |
| #160 | Trigger/SFX design và 13 WAV staging | `35e2d7a` | #44 OPEN / PARTIAL |
| #161 | Ambience xưởng design và 1 WAV staging | `c9adee9` | #43 OPEN / PARTIAL |
| #117 | Kiểm kê PBR, texel density và kế hoạch | `74bb4e2` | #98 OPEN / PARTIAL |
| #125 | Kiểm kê lighting/volume/LOD/collision/memory và kế hoạch | `fa62cda` | #99–103 OPEN / PARTIAL |
| #121 | Typography Phần III và specimen đúng phiên bản | `89e3fb9` | #5 OPEN / PARTIAL |
| #135 | Nội dung thoại địa điểm, điều kiện nguồn và QA | `3ba5ee7` | #37 OPEN / PARTIAL |
| #138 | Nội dung hồ sơ, source guards và QA | `3417125` | #40 OPEN / PARTIAL |

### Giới hạn nghiệm thu và conflict

- #159/#160/#161: nhận thiết kế và WAV **staging ngoài Assets** dựa trên Audio Direction #9 và cue planning #32 đã được nghiệm thu partial qua PR128. Việc lưu prep độc lập không cần đóng toàn #32. **#32 và hard gate của phần audio runtime giữ nguyên**: clip/source/license còn thiếu ở cue sheet, mixer/import/routing/playback/nghe thử/Unity/Player chưa nghiệm thu. Không gọi PCM/hash hoặc Markdown là perceptual/runtime PASS.
- #117/#125: hard #17 đã Completed; kiểm kê tĩnh được đối chiếu lại với source hiện tại. Chuyển khỏi Draft để nhận phần tài liệu đã đạt, không nhận material/texture/light/volume/LOD/collider hoặc tối ưu performance. **#95 vẫn chặn triển khai nâng cấp đồ họa**. Các chữ Draft/NOT RUN trong snapshot tác giả là bối cảnh prep, không phải trạng thái PR hiện tại.
- #121: giữ nguyên byte typography Phần III và PNG của tác giả. Phần flow #7/Controls cũ trong stack đã được **superseded ở cấp nội dung** bằng bản main đã nghiệm thu qua #141; không đưa lại FinalizeDraft/T9.return cũ. Không đóng #121 vì superseded: PR đã merge phần typography hợp lệ. #5 còn font/TMP/rendering theo AC; #122 nhận đúng specimen trên main, finding cũ chưa tự sửa.
- #135/#138: conflict chỉ là các phần append độc lập ở cuối file. Lead ghép nguyên văn main và phần thêm riêng tác giả, không sửa thoại/condition/Journal guards. Không voice/topic/Journal UI/runtime mới PASS.

Mỗi nhánh cập nhật main bằng merge commit thường, không rewrite/force. Receipt ghi common base/source/main SHA, SHA256 phần riêng và toàn diff so latest main. Approve đúng HEAD sau integration, required Lightweight checks/strict base/review conversations được kiểm; merge qua endpoint bảo vệ GitHub. Sau mỗi merge: pull --ff-only, đối chiếu sản phẩm/main, xác minh Issue OPEN và dispatch reconciliation. Scalar dependency của triage có thể vẫn báo chờ #32 ở PR prep trước merge; nhận partial bằng receipt scoped không sửa graph/bot/ruleset hoặc giải phóng runtime gate.

### Queue còn lại — 9 PR

| PR | Trạng thái | Finding / blocker giữ nguyên | Issue |
|---|---|---|---|
| #122 | REQUEST CHANGES; cần đồng bộ main | Specimen/stack cũ, nhận đúng #121 đã merge; không ghi đè flow #7 hoặc asset hợp lệ | #6 |
| #162 | REQUEST CHANGES | Sửa hash FootstepSoil_03.wav trong spec; WAV tốt không thay theo hash sai | #45 |
| #163 | REQUEST CHANGES | Reconstruction + page T9/T10; EndingPlaying là property, callback mới phải PLANNED | #46 |
| #164 | REQUEST CHANGES | Lượt inspection đầu của vật collected nhưng chưa viewed; thống nhất với #165 | #24 |
| #165 | REQUEST CHANGES | FullEvidenceRecord không có field collected; dùng contract membership/GetRecords/HasEvidence | #25 |
| #166 | REQUEST CHANGES | Đồng bộ volume parameter Vol_* với #159 đã nhận trên main | #19–23 |
| #167 | REQUEST CHANGES | Bổ sung lớp đinh vãi T6 độc lập, giữ quan hệ thứ tự và fairness | #26–31 |
| #169 | REQUEST CHANGES | 6/8 Root GO fileID sai; F2 giữ, F3 VIOLATION; metadata không thay authoring | #33 |
| #156 | DRAFT / BLOCKED | #95 PARTIAL, thiếu phép đo viewer 3D và còn conflict main | #95 |

**MERGED / COMPLETED: 0. MERGED / PARTIAL: 8 PR thành viên. SUPERSEDED: chỉ phần #7 cũ trong stack121; không đóng PR để giảm số lượng.** Không lặp review/comment các finding cũ, không tự sửa sản phẩm có finding. Nếu một PR có thêm conflict do main tiến, owner hòa giải sau khi sửa đúng finding; không coi conflict là lý do nhận lỗi nội dung.

### NEXT UP và phân công

| Người | Việc tiếp theo | Đầu ra / gate |
|---|---|---|
| Trug-Kin | Nhận bản sửa #164/#165 để chốt artifact #24/#25 rồi mới #71 | Module/version/SHA, flow lần đầu và return, source data thật, component/ref/event/naming/path lock và ACK N2→N1. Không cần đóng toàn #24/#25 |
| Trug-Kin | #95 sau viewer 3D; #75 khi đủ input | #95 không thay viewer bằng UI Inspect; #75 còn chờ #56/#57/#58/#27. Không triển khai gameplay trong lượt review này |
| MeDoon33 | Ưu tiên sửa artifact #164/#165; giữ execution order gốc | Giải phóng phần tích hợp #71 bằng spec hợp lệ. Không dựng viewer bằng script hoặc invent API |
| MeDoon33 | Tiếp tục #5/#6/#32 và finding còn lại | #5 typography đã nhận partial, cần Unity font/render; #6 sửa specimen/stack122; #32 hoàn tất clip/source/license/spatial/subtitle. #135/#138 không còn cần hòa giải lại |
| anvodangiu | Sửa phiếu #169 và hoàn tất #33 | Root/anchor identity đúng, metadata/license/provenance/manual handoff; giữ F2, không bịa F3 hoặc resave thành PASS |
| anvodangiu | #54/#55 khi đúng đầu ra #33 được nhận | #117/#125 prep đã có trên main, không làm lại; execution graphics vẫn chờ #95 |

**#33 vẫn OPEN / PARTIAL. #71 chưa được giải phóng** vì #164/#165 chưa sửa/ACK; #95 và graphics gate giữ nguyên. Không đổi assignee, execution order, hard/soft edge, milestone hoặc labels nghiệp vụ. GDD v3.7, Unity6000.6.2f1/URP, Cinematic Realism, Unity Editor First, Script Logic Only và IO-OPEN-01 OPEN giữ nguyên.

Lượt này chỉ docs/audio staging ngoài Assets: không mở Unity, không Build/native mới, không author Transform/scene/prefab/ref/UnityEvent. Bảo toàn source/GUID/meta/fileID, WIP95 và evidence; không thao tác Solo hoặc bật dịch vụ trả phí.

---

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

---

# NEXT UP — UNITY EDITOR FIRST / gate71, 09/12/2026

Chỉ bảng nhiệm vụ chưa hoàn thành. Mã P1/P2/P3 giữ nguyên; dependency đã hoàn thành chỉ được dẫn làm đầu vào, không giao lại. [TaskBreakdown](TaskBreakdown.md) chứa đủ 112 Issue và kết quả rà; [GitWorkflow](GitWorkflow.md) là quy trình chung. PR113 đã merge f339985; #2 đã đóng, #3 đóng qua PR receipt ownership và giữ lịch sử/mã tại TaskBreakdown; xem receipt Production02 trong Handoff và contract IntegrationGuide. Không thêm đợt chuẩn bị.

## Quy định chung cả ba thành viên

**UNITY EDITOR FIRST / SCRIPT LOGIC ONLY**, gồm Transform purpose/minimality, cấm fixed startup/OnValidate setup/auto-wire, giữ runtime movement/look/animation/minigame/restore hợp lệ; [canonical](../Technical/IntegrationGuide.md#unity-editor-first--script-logic-only--quy-định-hiện-hành-09122026). Mapping28finding/owner/Issue ở [ManualAuthoringAudit](../Technical/ManualAuthoringAudit.md); chưa manual toàn sản phẩm,0finding migration mới đã xử lý. Không dựng GUI bằng code hoặc thay owner. Giữ phần verified, UNVERIFIED/NOT IMPLEMENTED không nâng PASS; Quality Gate không thay manual/native evidence.

## Trug-Kin — Người 1

#13 và #18 COMPLETED/CLOSED: PR131/5addd571 và PR132/18e80681, đã hậu kiểm main; không giao lại. Contract thật trong IntegrationGuide. Player/audio sink/view3D còn Issue chuyên biệt, không nhận Player-ready.

#15/#16/#34/#35 đã CLOSED/Completed;35 qua151/maina1f7e3f/hậu kiểm PASS, không giao lại.70 CLOSED/Completed qua PR153/main9d9f081, không giao lại.72 CLOSED/Completed qua PR154/main e3f6482, không giao lại. Giữ Player overall PARTIAL/Burst policy block, gamepad NOT RUN. Lượt này policy/mapping đã chuẩn bị; migration71 BLOCKED tại artifact gate24/25, chưa author cấu trúc hoặc sửa runtime; chưa triển khai83.



| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / BLOCKED integration | P1-012 / [#71](https://github.com/Trug-Kin/Game/issues/71) | Không hard dependency;13/18 đã nhận.24/25 chưa handoff module/version; main style4 không thay spec inspection/inventory,7/PR141 còn Request changes đúng HEAD. Không đòi đóng toàn24/25 | Nhận artifact owner→N1 rồi mới logic+GUI camera/light/UI/refs/events; không nối legacy viewer fallback. Policy/mapping độc lập không là migration PASS; xem IntegrationGuide/Handoff |
| WAITING setup / PARTIAL | P1-004 / [#14](https://github.com/Trug-Kin/Game/issues/14) | Chỉ còn xác nhận SmartMerge trên máy thành viên; không chặn gameplay | Không cấu hình Git lại;34/35 được nhận artifact workflow đã có khi đến phạm vi kiểm |

## MeDoon33 — Người 2

Gate bàn giao71 cần artifact module24/25 đúng scope/version/SHA và giới hạn được N1 nhận; không yêu cầu đóng toàn Issue hoặc đổi execution order P2. Không nhận style4/PR141 chưa đạt làm inspection/inventory production. Giữ ownership UI, N1 không sửa thay.


#8 COMPLETED/CLOSED qua [PR126](https://github.com/Trug-Kin/Game/pull/126), merge `353168c`; #9 COMPLETED/CLOSED qua [PR128](https://github.com/Trug-Kin/Game/pull/128), merge `08d9d15`. Đã hậu kiểm sản phẩm tài liệu trên main; không giao lại audit narrative hoặc audio direction. Gate D/ending vẫn INCONCLUSIVE; mixer/audio playback chưa nghiệm thu.

#4 COMPLETED/CLOSED: [PR119](https://github.com/Trug-Kin/Game/pull/119), head `8ba0c967`, merge `a3ccea9`. Nhận style tokens, typography/spacing/states, mockup và quy chuẩn uGUI thủ công; không giao lại #4. Prefab production, font/glyph và Play/Player chưa được nghiệm thu từ tài liệu này.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / PARTIAL, REQUEST CHANGES | P2-003 / [#7](https://github.com/Trug-Kin/Game/issues/7) | [PR141 review mới](https://github.com/Trug-Kin/Game/pull/141#pullrequestreview-6208926917): tách FinalizeDraft RAM khỏi gate ending/IO; T9.return chỉ T9-04 sau đủ guard | Giữ Media/Phone, T4/T5 và prototype2/canon4 đã sửa; hoàn tất #141 trước #121, không thêm gameplay |
| NEXT sau #7 / PARTIAL, WAITING | P2-004 / [#5](https://github.com/Trug-Kin/Game/issues/5) | [PR121](https://github.com/Trug-Kin/Game/pull/121#pullrequestreview-6209037926): tracking/fallback/specimen mới đã kiểm đạt phần sửa; chờ #141, merge main thường để loại #7 cũ | Không làm lại phần typography đã đạt; Unity font asset/TMP/rendering NOT RUN; giữ OPEN |
| NEXT sau #5 / PARTIAL, REQUEST CHANGES | P2-005 / [#6](https://github.com/Trug-Kin/Game/issues/6) | [PR122 review mới](https://github.com/Trug-Kin/Game/pull/122#pullrequestreview-6209036974): sheet component đã sửa, nhưng TypographySpecimen.png kế thừa còn bản cũ; nhận bản #121 sau #141 | Giữ icon/frame hợp lệ, không redo; Sprite Editor/9-slice/prefab/TMP/Play NOT RUN; OPEN |
| PARTIAL đã nhận cue planning | P2-007 / [#32](https://github.com/Trug-Kin/Game/issues/32) | [PR128](https://github.com/Trug-Kin/Game/pull/128) merge `08d9d15`: nhận 46 cue/19 trường, API thật vs proposal và Phone/Media đã sửa | Chốt clip/source/license còn TBD/PENDING trước nhập asset; ưu tiên ambience xưởng/cơ cấu theo #42–#48, giữ #32 OPEN; nghe/audio binding NOT RUN |
| PARTIAL, BLOCKED conflict | P2-017 / [#36](https://github.com/Trug-Kin/Game/issues/36) | [PR129](https://github.com/Trug-Kin/Game/pull/129#pullrequestreview-6209038154): năm finding nội dung đã sửa; #126 đã merge nhưng Story.md conflict | MeDoon33 merge main thường, giữ audit #8 + thoại #36 rồi checks/review HEAD mới; không redo finding đã đạt, không force; runtime NOT RUN |

Các PR mới từ main `63a1f148` là các branch độc lập, không kéo lịch sử #126/#129. Tham chiếu nội dung chưa được review vẫn phải sửa theo GDD; không coi soft dependency là hard gate.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| PARTIAL đã nhận tài liệu | P2-026 / [#38](https://github.com/Trug-Kin/Game/issues/38) | [PR136](https://github.com/Trug-Kin/Game/pull/136) merge `83d5f12`; không viết lại 5 bản rõ/glossary/hints đã khớp GDD/source | Nhận inventory/fairness/UI handoff; readability/render/tích hợp T1–T3 chưa nghiệm thu; Related to, giữ OPEN |
| PARALLEL sửa tài liệu / PARTIAL | P2-028 / [#37](https://github.com/Trug-Kin/Game/issues/37) | [PR135 review mới](https://github.com/Trug-Kin/Game/pull/135#pullrequestreview-6209037669): hai finding cũ đã sửa; tung.slope.revisit_delivery nhắc lời Hà nhưng chưa Heard nguồn | Thêm Heard(ha.receipt.facts) hoặc hỏi chỉ theo phiếu; đồng bộ matrix/QA và main sau #126, giữ phần hợp lệ; topic mới Play NOT RUN |
| PARALLEL sửa tài liệu / PARTIAL | P2-018 / [#39](https://github.com/Trug-Kin/Game/issues/39) | [PR137 review mới](https://github.com/Trug-Kin/Game/pull/137#pullrequestreview-6209037202): canon/transcript/~6m đã sửa; mô tả ngắn thư vẫn lộ nghĩa trước Decoded, Replay shoe suy sau ngã chỉ từ T5 | Gate cả inventory/card theo Decoded; P2.order độc lập T5.shoe; merge main thường giữ phần #41; model/material thực tế chờ N3, OPEN |
| PARALLEL sửa tài liệu / PARTIAL | P2-019 / [#40](https://github.com/Trug-Kin/Game/issues/40) | [PR138 review mới](https://github.com/Trug-Kin/Game/pull/138#pullrequestreview-6209037437): đã tách Heard/Recorded/copy nguồn; còn nhầm FinalizeDraft RAM, điều kiện M3 AND M5 và CHAR-01 kể trước nguồn | Đồng bộ matrix/QA theo API thật; giữ T10 notes-only; merge main thường giữ #41; Journal UI/Play NOT RUN, OPEN |
| PARTIAL đã nhận tài liệu | P2-023 / [#41](https://github.com/Trug-Kin/Game/issues/41) | [PR139](https://github.com/Trug-Kin/Game/pull/139) merge `d62df7c`: nhận guide không spoiler, shortcut T4/T5 và Settings/Phone/Journal PLANNED đã sửa | Không viết lại guide; còn onboarding người chưa biết vụ án và ghi hiểu sai/sửa wording (#53 phối hợp); OPEN/PARTIAL, không nhận code inspection là Play PASS |


N2 nhận folder UI prefab thật `Assets/_Game/UI/Prefabs` (README/meta); đăng ký lock từng file, không lưu scene reference trong prefab asset. N2 chỉ sửa UI/audio/narrative đúng path Issue; không validator hoặc scene Investigation. Tiếp tục #141 → #121 → #122 theo review mới; #8/#9 đã hoàn thành, không làm lại; công việc mới tạo branch theo Issue, push PR; Trug-Kin review/merge. Báo SHA/field/event cần nhận, không giả prefab chưa tồn tại.

## anvodangiu — Người 3

#10 COMPLETED/CLOSED qua [PR123](https://github.com/Trug-Kin/Game/pull/123), merge `1faf686`: đã nhận năm ảnh greybox và phân tích/reference; không giao lại #10. Không đồng nghĩa visual/FPS toàn game PASS.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / IN PROGRESS, PARTIAL | P3-004 / [#33](https://github.com/Trug-Kin/Game/issues/33) | PR142 contract + PR143 merge0ec6a4b + PR152 metadata/ảnh Areas03: bốn prefab asset-prep đã nhận bằng ảnh/Inspector mới, Collider/anchor/GUID/meta/fileID giữ nguyên | Không redo phần đạt; còn scene-instance integration/metadata/Areas03 và gameplay đúng artifact;33 OPEN/PARTIAL, không nhận toàn asset từ Inspector |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-031 / [#98](https://github.com/Trug-Kin/Game/issues/98) | [PR117](https://github.com/Trug-Kin/Game/pull/117) giữ Draft; đã đọc inventory PBR/texel-density/duplicate/kế hoạch, chưa tái đo toàn asset | Chờ baseline #95 trước tối ưu; không sửa material/texture/xóa bản trùng; khi đồng bộ main giữ contract mới từ #118 |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-032–036 / [#99](https://github.com/Trug-Kin/Game/issues/99)–[#103](https://github.com/Trug-Kin/Game/issues/103) | PR125/a29df4c bổ sung5null/TestVolume, pipeline và mục7 tránh #117; giữ Draft | Chỉ tài liệu chuẩn bị, không nghiệm thu asset/hiệu năng hoặc tối ưu trước #95 |
| WAITING DEPENDENCY | P3-006 / [#54](https://github.com/Trug-Kin/Game/issues/54) | Contract #33 chưa nghiệm thu | Chỉ nhận dựng greybox sau artifact gate, không coi READY chuẩn bị là READY tích hợp |

N3 đọc VisualDirection/EnvironmentGuide/ArtBible/AssetRequirements đã có và NamingConvention; không làm lại guide đã nghiệm thu. Blender Python/procedural/Geometry Nodes/AI được phép; vào Unity phải author scene/prefab/component/reference/collider bằng Editor. Không tự dời vật chứng, đổi ID hoặc sửa Investigation.

#13/#18 đã đóng; #15 dùng receipt nghiệm thu06/12 trong Handoff, thay checkpoint PARTIAL cũ. N2/N3 giữ bàn giao riêng ở trên; không suy nghiệm thu prefab/audio từ Player runtime. N1 hoàn tất PR/gate/hậu kiểm70 rồi dừng; không triển khai công việc runtime72 hoặc nhiệm vụ owner khác.


## Một vòng làm việc duy nhất

NEXT UP → Issue READY đúng scope → đọc dependency/ownership/naming → main sạch, fetch/đọc diff/pull ff-only → branch theo Issue → làm/kiểm thử/naming → commit/push branch → PR → Trug-Kin review/self-review và kiểm tích hợp → Quality Gate PASS → Trug-Kin merge → kiểm main/nghiệm thu/đóng Issue → đồng bộ main và nhận việc tiếp. Không ai push trực tiếp main, không force/rewrite; một người giữ mỗi scene/prefab.

Mặc định PR `Related to`; chỉ `Closes` khi đủ toàn bộ nghiệm thu trước merge. Còn cần kiểm sau tích hợp thì đóng thủ công sau kiểm main. Dùng hướng dẫn [GitWorkflow](GitWorkflow.md#nghiệm-thu-và-đóng-issue--áp-dụng-cho-mọi-issue-còn-mở), không cần đọc112 Issue mới biết việc kế tiếp. Không báo PASS cho NOT RUN, Actions không thay Unity/gameplay.
