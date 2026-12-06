# NEXT UP — Bàn giao sau review PR thành viên, 06/12/2026

Chỉ bảng nhiệm vụ chưa hoàn thành. Mã P1/P2/P3 giữ nguyên; dependency đã hoàn thành chỉ được dẫn làm đầu vào, không giao lại. [TaskBreakdown](TaskBreakdown.md) chứa đủ 112 Issue và kết quả rà; [GitWorkflow](GitWorkflow.md) là quy trình chung. PR113 đã merge f339985; #2 đã đóng, #3 đóng qua PR receipt ownership và giữ lịch sử/mã tại TaskBreakdown; xem receipt Production02 trong Handoff và contract IntegrationGuide. Không thêm đợt chuẩn bị.

## Trug-Kin — Người 1

#13 và #18 COMPLETED/CLOSED: PR131/5addd571 và PR132/18e80681, đã hậu kiểm main; không giao lại. Contract thật trong IntegrationGuide. Player/audio sink/view3D còn Issue chuyên biệt, không nhận Player-ready.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| TẠM DỪNG LƯỢT REVIEW / IN PROGRESS, Draft | P1-006 / [#15](https://github.com/Trug-Kin/Game/issues/15) | Nhận #2/#13/#18. Lát observation sync đã tách khỏi Editor trên [Draft PR133](https://github.com/Trug-Kin/Game/pull/133), source5e71846; không có source15 trên main | Tiếp tục data/composition/view/lookup và reference Inspector thủ công. 14/API/UI/native PASS cho lát sync; Build0errors, Player thật FAIL missing/layout vì classes Editor-only. Giữ Draft/OPEN đến kiểm tích hợp và Player đạt; không dùng YAML để xóa triệu chứng |
| WAITING setup / PARTIAL | P1-004 / [#14](https://github.com/Trug-Kin/Game/issues/14) | Chỉ còn xác nhận SmartMerge trên máy thành viên; không chặn gameplay | Không cấu hình Git lại;34/35 được nhận artifact workflow đã có khi đến phạm vi kiểm |

## MeDoon33 — Người 2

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
| FIRST / IN PROGRESS, PARTIAL | P3-004 / [#33](https://github.com/Trug-Kin/Game/issues/33) | [PR142](https://github.com/Trug-Kin/Game/pull/142) merge `19a4cb6`: nhận AssetRequirements field/anchor/T5 mapping. [PR143 review](https://github.com/Trug-Kin/Game/pull/143#pullrequestreview-6208927074): resave prefab thủ công, không trim YAML; đính kèm Inspector/log đã báo | Giữ collider/anchor hợp lệ, GUID/meta; checker Unity whitespace còn WIP #133 thì báo blocker Lead, không sửa asset né check. Chưa nghiệm thu Unity prefab mới; #33 OPEN; producer khác PLANNED |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-031 / [#98](https://github.com/Trug-Kin/Game/issues/98) | [PR117](https://github.com/Trug-Kin/Game/pull/117) giữ Draft; đã đọc inventory PBR/texel-density/duplicate/kế hoạch, chưa tái đo toàn asset | Chờ baseline #95 trước tối ưu; không sửa material/texture/xóa bản trùng; khi đồng bộ main giữ contract mới từ #118 |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-032–036 / [#99](https://github.com/Trug-Kin/Game/issues/99)–[#103](https://github.com/Trug-Kin/Game/issues/103) | PR125/a29df4c bổ sung5null/TestVolume, pipeline và mục7 tránh #117; giữ Draft | Chỉ tài liệu chuẩn bị, không nghiệm thu asset/hiệu năng hoặc tối ưu trước #95 |
| WAITING DEPENDENCY | P3-006 / [#54](https://github.com/Trug-Kin/Game/issues/54) | Contract #33 chưa nghiệm thu | Chỉ nhận dựng greybox sau artifact gate, không coi READY chuẩn bị là READY tích hợp |

N3 đọc VisualDirection/EnvironmentGuide/ArtBible/AssetRequirements đã có và NamingConvention; không làm lại guide đã nghiệm thu. Blender Python/procedural/Geometry Nodes/AI được phép; vào Unity phải author scene/prefab/component/reference/collider bằng Editor. Không tự dời vật chứng, đổi ID hoặc sửa Investigation.

#13/#18 đã đóng, không làm lại. Lượt này chỉ review/merge/pull; #15 tạm dừng theo yêu cầu, không sửa thêm runtime. WIP #15 được giữ nguyên byte tại `d79ef5c` trên Draft133; còn thiếu nghiệm thu đầy đủ Editor/regression/Windows Build/Windows Player mới. Không suy Player PASS từ smoke/Actions. Kết thúc lượt này, nhiệm vụ sản xuất tiếp của N1 vẫn là #15 khi tiếp tục được cho phép; chưa sang #16. #113 đã merge trước lượt này tại `f339985` (03/12/2026 13:17 UTC), không còn là Draft; không có thao tác merge #113 trong lượt review.


## Một vòng làm việc duy nhất

NEXT UP → Issue READY đúng scope → đọc dependency/ownership/naming → main sạch, fetch/đọc diff/pull ff-only → branch theo Issue → làm/kiểm thử/naming → commit/push branch → PR → Trug-Kin review/self-review và kiểm tích hợp → Quality Gate PASS → Trug-Kin merge → kiểm main/nghiệm thu/đóng Issue → đồng bộ main và nhận việc tiếp. Không ai push trực tiếp main, không force/rewrite; một người giữ mỗi scene/prefab.

Mặc định PR `Related to`; chỉ `Closes` khi đủ toàn bộ nghiệm thu trước merge. Còn cần kiểm sau tích hợp thì đóng thủ công sau kiểm main. Dùng hướng dẫn [GitWorkflow](GitWorkflow.md#nghiệm-thu-và-đóng-issue--áp-dụng-cho-mọi-issue-còn-mở), không cần đọc112 Issue mới biết việc kế tiếp. Không báo PASS cho NOT RUN, Actions không thay Unity/gameplay.
