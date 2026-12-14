## Team review / NEXT UP — 14/12/2026

Rà soát lại **17 PR mở**, trên main nền `fd46cb454d1df1be0b4546d8c14a3555c3acb6a7`: chỉ **#169 mới**, toàn bộ16HEAD cũ giữ nguyên so receipt review trước. Phân trang đủ112Issue, **91OPEN/21CLOSED**, không body/state Issue thay đổi; **không Issue mới Completed và không PR thành viên merge trong vòng này**. #141/#129/#137 là các merge đã nhận ở vòng trước; không làm lại sản phẩm hoặc coi partial36/39 là Completed. Giữ assignee/order/dependency/milestone, GDD3.7/6000.6.2f1/URP/Cinematic Realism và IO-OPEN-01OPEN.

### Kết quả đủ 17 PR — đối chiếu HEAD/review/checks/gate

| PR | Owner | HEAD cũ → hiện tại | Kết quả | Finding / việc còn thiếu | Issue |
|---|---|---|---|---|---|
| #169 | anvodangiu | NEW → `8badfef` | REQUEST CHANGES mới | 6/8 RootGO fileID là anchor/child; F2 giữ, F3 VIOLATION; không integration PASS | #33 |
| #167 | MeDoon33 | ed8a727 → `ed8a727` | SKIPPED_UNCHANGED / RC giữ | T6 thiếu lớp đinh vãi độc lập; finding chưa sửa | #26–31 |
| #166 | MeDoon33 | d1c57cd → `d1c57cd` | SKIPPED_UNCHANGED / RC giữ | Tên volume parameter chưa thống nhất Vol_* với159 | #19–23 |
| #165 | MeDoon33 | 8c74ed4 → `8c74ed4` | SKIPPED_UNCHANGED / RC giữ | Field collected không tồn tại trong FullEvidenceRecord; chưa sửa | #25 |
| #164 | MeDoon33 | fc03c5a → `fc03c5a` | SKIPPED_UNCHANGED / RC giữ | Finding first inspection collected/unviewed chưa sửa | #24 |
| #163 | MeDoon33 | e156b28 → `e156b28` | SKIPPED_UNCHANGED / RC giữ | Modal/page và EndingPlaying property/event chưa sửa | #46 |
| #162 | MeDoon33 | d0b1183 → `d0b1183` | SKIPPED_UNCHANGED / RC giữ | Hash FootstepSoil_03.wav trong spec vẫn sai | #45 |
| #161 | MeDoon33 | c0fcd0f → `c0fcd0f` | WAITING DEPENDENCY / partial đã nhận | Chờ #32, ambience mới chỉ prep | #43 |
| #160 | MeDoon33 | 238a3ae → `238a3ae` | WAITING DEPENDENCY / partial đã nhận | Chờ #32, không auditory/playback/Unity PASS | #44 |
| #159 | MeDoon33 | f9b113c → `f9b113c` | WAITING DEPENDENCY / partial đã nhận | Chờ #32 clip/source/license còn thiếu; strict base behind | #42 |
| #156 | Trug-Kin | 0691d5d → `0691d5d` | SKIPPED_UNCHANGED / DRAFT + conflict | 95 PARTIAL, viewer3D chưa đo; không nhận UI Inspect thay viewer | #95 |
| #138 | MeDoon33 | 21711d0 → `21711d0` | SKIPPED_UNCHANGED / APPROVED content, BLOCKED | Content đã đạt trước; EvidenceAndInvestigation.md còn conflict | #40 |
| #135 | MeDoon33 | b4861b0 → `b4861b0` | SKIPPED_UNCHANGED / APPROVED content, BLOCKED | Content đã đạt trước; Story.md chưa hòa giải main | #37 |
| #125 | anvodangiu | 7f4d062 → `7f4d062` | SKIPPED_UNCHANGED / DRAFT | Chờ gate95; behind, không nghiệm thu lighting/LOD/memory | #99–103 |
| #122 | MeDoon33 | 1a1a783 → `1a1a783` | SKIPPED_UNCHANGED / RC + conflict | Finding specimen cũ còn nguyên; nhận121 sau hòa giải main | #6 |
| #121 | MeDoon33 | 45e87cb → `45e87cb` | SKIPPED_UNCHANGED / BLOCKED | Conflict main/stack; typography phần đạt giữ nguyên | #5 |
| #117 | anvodangiu | ae7dcbc → `ae7dcbc` | SKIPPED_UNCHANGED / DRAFT | Chờ gate95; behind, không tối ưu trước baseline | #98 |

Cả17HEAD có Lightweight checks PASS tại snapshot; điều này không xóa conflict/strict-base/dependency hoặc thay content/manual acceptance. #169 Request changes mới vì6RootGOIDs sai (cả8GUID đúng); không yêu cầu GUI evidence mới cho docs-only, không sửa sản phẩm thay thành viên. Các review cũ được giữ, không gửi review/comment lặp khi HEAD/finding/dependency không đổi. PR Triage reconciliation đã dispatch theo workflow hiện hành; trạng thái automation là metadata, Lead quyết định theo AC/check bảo vệ.

**#33 chưa Completed:** phiếu169 cần sửa identity, F3 vẫn VIOLATION; scene-instance/gameplay/manual acceptance chưa đủ. N3 giữ F2/PR142/143/152 đã nhận, không làm lại. **#71 chưa được giải phóng:**164/165 giữ nguyên HEAD/finding, chưa có agreed artifact ACK mới. Đường spec-only N2→N1 vẫn hợp lệ khi module/version/SHA/flow/component/ref/event và lock được nhận, không yêu cầu đóng toàn24/25 hoặc prefab production trước mọi bước71. #32 không thay body/state/comment nghiệm thu, clip/source/license còn TBD/PENDING;159–161 vẫn chờ. #95/#117/#125/#156 không có phép đo viewer3D mới.

### Ba việc ưu tiên của mỗi người

Thứ tự dưới đây giữ execution order gốc. Trạng thái conditional không phải lệnh bỏ qua dependency; nhóm ưu tiên kỹ thuật không sửa metadata Issue.

| Người | Ưu tiên / execution order | Hiện trạng và đầu vào | Sản phẩm / acceptance / người chờ |
|---|---|---|---|
| Trug-Kin | 1. #71 / P1-012 | BLOCKED artifact #24/#25; soft #13/#18 đã nhận, không hard dependency | Nhận spec đúng module/version/SHA và lock N2→N1; GUI camera/light/uGUI/refs/events, logic-only và test scope. Không cần đóng toàn #24/#25. N2/N3 và #95 chờ viewer |
| Trug-Kin | 2. #75 / P1-014, sau gate | WAITING hard #56/#57/#58/#27; soft #13/#18 đã nhận | T4/T5 tích hợp art/UI thật, source→validator→registry, thiếu/sai/đúng/lặp không sớm/trùng; N2/N3/#85 chờ. Chưa READY implementation |
| Trug-Kin | 3. #95 / SHARED-002, song song đúng scope | OPEN/PARTIAL/#156 Draft; không hard dependency nhưng viewer3D chưa có | Đo viewer read/rotate/zoom/reset sau #71, giữ ba endpoint 720p tham khảo; không 1080p60 blanket PASS. N3 #97–103/#117/#125 chờ gate |
| MeDoon33 | 1. #5 / P2-004, PR121 | PARTIAL; #7 đã Completed, soft #4 đã nhận | Merge main thường giữ typography đã đạt, glyph/fallback/license/specimen và Unity font/render khi áp dụng; #6/#50 chờ |
| MeDoon33 | 2. #6 / P2-005, PR122 | PARTIAL; soft #4/#5, stacked artifact chưa nhận đủ | Nhận đúng TypographySpecimen từ #121, giữ icon/frame đã đạt; state không chỉ màu, import/9-slice/prefab/Play theo scope; UI production chờ |
| MeDoon33 | 3. #32 / P2-007 | PARTIAL; soft #9/#13 đã nhận, 46-cue planning giữ | Hoàn tất clip/source/license/spatial/subtitle còn TBD/PENDING, version/SHA/giới hạn rõ; #42–45/#159–162 chờ, không đóng từ WAV staging rời |
| anvodangiu | 1. #33 / P3-004 | PARTIAL, không hard; soft #13/#12/#10 đã nhận | Giữ PR142/143/152 và F2; hoàn tất metadata/license/provenance+prefab handoff và instance đúng contract với N1. F3 VIOLATION gốc, phần thiếu UNVERIFIED không tự PASS. #54–63/#65–67/#86–93 chờ phần tương ứng |
| anvodangiu | 2. #54 / P3-006 | WAITING hard #33; soft #12/#13 đã nhận | Greybox tuyến đi/điểm nhìn/collision đúng tỷ lệ, test controller thật, prefab/scene riêng theo lock; N1 giữ Investigation scene. #55/#64 chờ |
| anvodangiu | 3. #55 / P3-007 | WAITING hard #54/#33 | Môi trường xưởng có tỷ lệ/lối đi/điểm nhận diện; #97 lighting polish chờ geometry và baseline. Không coi greybox là production art |

**Gate nóng #24/#25:** sau #32, tiếp tục đúng chuỗi P2-008/#19 → P2-009/#22 → P2-010/#24 → P2-011/#27 → P2-012/#23 → P2-013/#25. Sửa finding spec #164/#165 có thể xử lý trong phạm vi docs đã mở, không tạo thêm hard edge hoặc đổi execution order. Giao spec inspection read/rotate/zoom/reset/transcript, focus/modal/cursor/control và camera/light/model/material/missing-ref; inventory collected/viewed/empty/filter/page/return/legal data. Chốt path/module/version/SHA/lock với N1 theo IntegrationGuide rồi mới mở phần integration #71. Chưa có consumer là PLANNED, không invent prefab/API. Unity local sai 6000.3.26f1 trong handoff audio không thay phiên bản bắt buộc 6000.6.2f1; docs/WAV prep vẫn độc lập.

**UI #27/#29/#28:** hard #4/#7 đã nhận; #167 còn finding T6 đinh vãi. Chuỗi gốc P2-011/#27 → P2-015/#29 → P2-016/#28; giữ các công việc #23/#25/#26 xen giữa theo bảng gốc. Không coi bản spec đã có là prefab/Play PASS. Narrative #36/#39 partial đã nhận; #37/#40 được nhận content nhưng cần hòa giải main, #38/#41 partial giữ các phần đạt; dialogue/Journal integration và thử người mới chưa được nhận từ docs.

**Asset #56–63:** sau #33 và theo thứ tự #54→#55→#56→#57→#58→#59→#60→#61→#62→#63. #56 rối/thẻ/dây/nhãn, #57 vải/cổ tay áo (ít nhất hai dấu phi màu), #58 giày/dấu giày giữ scale/hướng; #59 lớp sàn/đinh vãi, #60 hộp/vòng bụi, #61 dụng cụ, #62 cơ cấu/tầm với, #63 nguồn hiện trường. Mỗi gói có license/provenance/GUID/meta/contract, GUI integration, không tự grant observation. N1 #75 chờ #56/#57/#58/#27; #76 chờ #59/#28, #77 chờ #60/#28, #78 chờ #61/#62/#28, #79 chờ #63/#29.

**Graphics #97–103:** hard #97 là #55, hard #98–103 là #17 (đã Completed); #95 là soft input nhưng art-upgrade performance gate theo GDD vẫn chưa giải phóng. Không tự biến nó thành hard edge hoặc tối ưu trước đo. #117/#125 tiếp tục Draft, không làm lại guide #10/#11/#17 đã nhận.

**Dự phòng:** N1 xác nhận setup máy/SmartMerge của thành viên còn thiếu trong #14 hoặc tiếp tục review artifact mới; chưa tìm được gameplay implementation READY không vi phạm gate hiện hành. N2 sửa sáu finding docs #162–167 hoặc hòa giải #135/#138, không chờ Unity để sửa spec. N3 chuẩn bị metadata/provenance và Blender theo phạm vi #33; giữ prep #117/#125, không nâng đồ họa. #82 chưa nhận runtime-complete từ partial #36; #104 vẫn chờ #96/#94, #73 DEFERRED/IO-OPEN-01 OPEN, #106–112 chưa được duyệt implementation.

**NEXT UP Trug-Kin:** nhận bản sửa #164/#165 đúng HEAD và chốt artifact gate #71 trước triển khai. Lượt này dừng ở review/merge/handoff; không mở Unity/Build, không thay gameplay hoặc dùng evidence Solo.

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
