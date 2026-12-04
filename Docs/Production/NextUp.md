# NEXT UP — Bàn giao sau review PR thành viên, 04/12/2026

Chỉ bảng nhiệm vụ chưa hoàn thành. Mã P1/P2/P3 giữ nguyên; dependency đã hoàn thành chỉ được dẫn làm đầu vào, không giao lại. [TaskBreakdown](TaskBreakdown.md) chứa đủ 112 Issue và kết quả rà; [GitWorkflow](GitWorkflow.md) là quy trình chung. PR113 đã merge f339985; #2 đã đóng, #3 đóng qua PR receipt ownership và giữ lịch sử/mã tại TaskBreakdown; xem receipt Production02 trong Handoff và contract IntegrationGuide. Không thêm đợt chuẩn bị.

## Trug-Kin — Người 1

#13 và #18 COMPLETED/CLOSED: PR131/5addd571 và PR132/18e80681, đã hậu kiểm main; không giao lại. Contract thật trong IntegrationGuide. Player/audio sink/view3D còn Issue chuyên biệt, không nhận Player-ready.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / IN PROGRESS, PARTIAL; kiểm native BLOCKED, Draft | P1-006 / [#15](https://github.com/Trug-Kin/Game/issues/15) | Resume f3eb2da: ổ C đã đủ (>5GiB); không chờ PR thành viên. Cần foreground ổn định và xử lý exception Inspector khi chuyển Play | UI16=16; T9/B4/RAM=30/15/4; sync14/model8 mới PASS. Ba startup/restart Player mới thoát0, không thấy missing/layout; không chứng minh crash cũ đã sửa. Còn T5 positive→claims/UI, T9.return/T10/finalized/full native; xem checkpoint mới Handoff. Giữ Draft/OPEN, #16 chưa làm |
| WAITING setup / PARTIAL | P1-004 / [#14](https://github.com/Trug-Kin/Game/issues/14) | Chỉ còn xác nhận SmartMerge trên máy thành viên; không chặn gameplay | Không cấu hình Git lại;34/35 được nhận artifact workflow đã có khi đến phạm vi kiểm |

## MeDoon33 — Người 2

#4 COMPLETED/CLOSED: [PR119](https://github.com/Trug-Kin/Game/pull/119), head `8ba0c967`, merge `a3ccea9`. Nhận style tokens, typography/spacing/states, mockup và quy chuẩn uGUI thủ công; không giao lại #4. Prefab production, font/glyph và Play/Player chưa được nghiệm thu từ tài liệu này.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| PARALLEL tài liệu / PARTIAL, REQUEST CHANGES PR128 | P2-002 / [#9](https://github.com/Trug-Kin/Game/issues/9) | Draft b39446b nằm trong PR128, đã đọc cùng cue sheet; chưa merge/nghiệm thu | Sửa mapping/API và trạng thái draft theo review128; giữ direction hợp lệ, nghe/Unity NOT RUN |
| FIRST / PARTIAL, REQUEST CHANGES | P2-003 / [#7](https://github.com/Trug-Kin/Game/issues/7) | Commit82b1140 nằm trong stack [PR121](https://github.com/Trug-Kin/Game/pull/121#pullrequestreview-6172508679); sửa Media/Phone, prototype hai claim vs canon bốn kết luận, shortcut và placeholder | Review riêng #7 trước nhập main; tách PR an toàn hoặc nhận bản sửa #4 đã merge rồi nghiệm thu tuần tự #7→#5→#6, không force/rewrite |
| NEXT sau #7 / PARTIAL, REQUEST CHANGES | P2-004 / [#5](https://github.com/Trug-Kin/Game/issues/5) | PR121: sửa đơn vị tracking, fallback specimen/docs và bằng chứng glyph; #4 đã nhận; không nhập stack trước nghiệm thu #7 | Font/OFL/specimen là phần đã làm; font asset/TMP/rendering Unity NOT RUN |
| NEXT sau #5 / PARTIAL, REQUEST CHANGES | P2-005 / [#6](https://github.com/Trug-Kin/Game/issues/6) | PR122: 14 cặp SVG/PNG và hai frame đã kiểm asset-prep; sửa caption folder/shortcut/merge owner và dependencies | Có thể nhận partial sau gate; Sprite Editor/9-slice/prefab/TMP/Play NOT RUN, giữ OPEN |
| PARALLEL tài liệu / PARTIAL, REQUEST CHANGES | P2-006 / [#8](https://github.com/Trug-Kin/Game/issues/8) | [PR126 review](https://github.com/Trug-Kin/Game/pull/126#pullrequestreview-6172802615): sửa nhầm Issue14/GDD§14, diễn giải ngày hẹn và trạng thái chuỗi D | Giữ ma trận/timeline/handoff hợp lệ; proposal tách canon, gate INCONCLUSIVE chưa được gọi đủ; chưa merge |
| PARALLEL tài liệu / PARTIAL, REQUEST CHANGES | P2-007 / [#32](https://github.com/Trug-Kin/Game/issues/32) | [PR128 review](https://github.com/Trug-Kin/Game/pull/128#pullrequestreview-6173526341):46cue/19trường; sửa Phone/Media, API thật vs PLANNED, scope draft9 và source/license | Whole diff gồm #9 cần nghiệm thu; nghe/audio binding Unity NOT RUN, Related to32/9 |
| CHỜ SỬA PARENT / PARTIAL, REQUEST CHANGES | P2-017 / [#36](https://github.com/Trug-Kin/Game/issues/36) | [PR129 review](https://github.com/Trug-Kin/Game/pull/129#pullrequestreview-6173527095):parent126 chưa sửa; sửa thoại T5 OR nhưng nói cả2, nguồn chưa khám, giới hạn T4, canon/proposal và QA/path | Sửa/nhận parent hoặc tách PR sạch an toàn. #8/#18 là soft, không tự đổi hard dependency; runtime NOT RUN |

Các PR mới từ main `63a1f148` là các branch độc lập, không kéo lịch sử #126/#129. Tham chiếu nội dung chưa được review vẫn phải sửa theo GDD; không coi soft dependency là hard gate.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| PARTIAL đã nhận tài liệu | P2-026 / [#38](https://github.com/Trug-Kin/Game/issues/38) | [PR136](https://github.com/Trug-Kin/Game/pull/136) merge `83d5f12`; không viết lại 5 bản rõ/glossary/hints đã khớp GDD/source | Nhận inventory/fairness/UI handoff; readability/render/tích hợp T1–T3 chưa nghiệm thu; Related to, giữ OPEN |
| PARALLEL sửa tài liệu | P2-028 / [#37](https://github.com/Trug-Kin/Game/issues/37) | [PR135 review](https://github.com/Trug-Kin/Game/pull/135#pullrequestreview-6188486897): lời Hà cần nguồn receipt/M2 thật; bỏ hướng dẫn load save đang khóa | Giữ 6 topic bounded, sửa 2 finding còn áp dụng; review đã đính chính không có lỗi khoảng cách trong #135; topic mới Play NOT RUN |
| PARALLEL sửa tài liệu | P2-018 / [#39](https://github.com/Trug-Kin/Game/issues/39) | [PR137 review](https://github.com/Trug-Kin/Game/pull/137#pullrequestreview-6188487370): sửa 4 transcript, Đ1/Đ3/Đ4/Đ5, P–ĐK khoảng6m, không nâng copy thành observation thật | Chờ model/material tương ứng #56–#58 khi tích hợp, không làm lại phần non-color/limits hợp lệ |
| PARALLEL sửa tài liệu | P2-019 / [#40](https://github.com/Trug-Kin/Game/issues/40) | [PR138 review](https://github.com/Trug-Kin/Game/pull/138#pullrequestreview-6188487848): tách copy ban đầu/cập nhật, khóa từng đoạn theo đúng Inspected/Decoded/Recorded; không gộp lời khai chưa nghe | T10 chỉ ghi chú, không đổi claims/grader; Journal #26 Play NOT RUN, giữ OPEN |
| PARALLEL sửa tài liệu | P2-023 / [#41](https://github.com/Trug-Kin/Game/issues/41) | [PR139 review](https://github.com/Trug-Kin/Game/pull/139#pullrequestreview-6188488312): phân biệt R riêng T5, focus/modal/settings/phone layout đã có vs PLANNED | Giữ spoiler-safe/glossary; human onboarding/hiểu sai/sửa wording chưa chạy, giữ OPEN/PARTIAL |

#121/#122/#126/#128/#129 không có commit mới so với review trước ở lượt này: giữ Request changes, không gửi review trùng. #121 chứa #4 bản cũ + #7 + #5; #122 kế thừa #121; #129 chứa #126; #128 còn chứa draft #9. Merge main bình thường, nhận bản sửa #119 và giải quyết conflict/section append sau #136; không force/rewrite, không nhập commit chưa nghiệm thu.

N2 nhận folder UI prefab thật `Assets/_Game/UI/Prefabs` (README/meta); đăng ký lock từng file, không lưu scene reference trong prefab asset. N2 chỉ sửa UI/audio/narrative đúng path Issue; không validator hoặc scene Investigation. Tiếp tục branch #7/#5/#6 đã có và #9 theo review; công việc mới tạo branch theo Issue, push PR; Trug-Kin review/merge. Báo SHA/field/event cần nhận, không giả prefab chưa tồn tại.

## anvodangiu — Người 3

#10 COMPLETED/CLOSED qua [PR123](https://github.com/Trug-Kin/Game/pull/123), merge `1faf686`: đã nhận năm ảnh greybox và phân tích/reference; không giao lại #10. Không đồng nghĩa visual/FPS toàn game PASS.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / IN PROGRESS, PARTIAL | P3-004 / [#33](https://github.com/Trug-Kin/Game/issues/33) | PR118/b494cc0 nhận contract T4/T5, [PR124](https://github.com/Trug-Kin/Game/pull/124)/e119dbc bổ sung phiếu9prefab/185ledger đã kiểm tĩnh; giữ art/export ca31f58 | Nhận module13/18 đã merge18e80681: T4/T5 component/IDs/layer/spatial fields +phiếu9prefab. Hoàn thiện prefab/metadata bằng Editor theo từng lock; canonical producers khác PLANNED theo76–79/84, không đợi mọi module mới làm phần độc lập; #33 vẫn OPEN |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-031 / [#98](https://github.com/Trug-Kin/Game/issues/98) | [PR117](https://github.com/Trug-Kin/Game/pull/117) giữ Draft; đã đọc inventory PBR/texel-density/duplicate/kế hoạch, chưa tái đo toàn asset | Chờ baseline #95 trước tối ưu; không sửa material/texture/xóa bản trùng; khi đồng bộ main giữ contract mới từ #118 |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-032–036 / [#99](https://github.com/Trug-Kin/Game/issues/99)–[#103](https://github.com/Trug-Kin/Game/issues/103) | PR125/a29df4c bổ sung5null/TestVolume, pipeline và mục7 tránh #117; giữ Draft | Chỉ tài liệu chuẩn bị, không nghiệm thu asset/hiệu năng hoặc tối ưu trước #95 |
| WAITING DEPENDENCY | P3-006 / [#54](https://github.com/Trug-Kin/Game/issues/54) | Contract #33 chưa nghiệm thu | Chỉ nhận dựng greybox sau artifact gate, không coi READY chuẩn bị là READY tích hợp |

N3 đọc VisualDirection/EnvironmentGuide/ArtBible/AssetRequirements đã có và NamingConvention; không làm lại guide đã nghiệm thu. Blender Python/procedural/Geometry Nodes/AI được phép; vào Unity phải author scene/prefab/component/reference/collider bằng Editor. Không tự dời vật chứng, đổi ID hoặc sửa Investigation.

#13/#18 đã đóng, không làm lại. Lượt review đã kết thúc; N1 đã được duyệt tiếp tục #15. Ổ C đã đủ dung lượng trong lượt resume; kiểm native hiện BLOCKED vì Player mất foreground, gate Editor còn exception Inspector; xem checkpoint mới nhất trong Handoff. WIP #15 được giữ nguyên byte tại `d79ef5c` trên Draft133; còn thiếu nghiệm thu đầy đủ Editor/regression/Windows Build/Windows Player mới. Không suy Player PASS từ smoke/Actions. N1 tiếp tục phần kiểm native #15 còn thiếu khi có desktop dành riêng và xử lý exception Inspector; chưa sang #16. #113 đã merge trước lượt này tại `f339985` (03/12/2026 13:17 UTC), không còn là Draft; không có thao tác merge #113 trong lượt review.

Đợt2: #119/#121/#122/#126 không có commit mới, giữ Request changes, không review trùng. Không PR thành viên merge/Issue mới đóng. Branch BEHIND cần đồng bộ main sau sửa, không đồng nghĩa conflict.

## Một vòng làm việc duy nhất

NEXT UP → Issue READY đúng scope → đọc dependency/ownership/naming → main sạch, fetch/đọc diff/pull ff-only → branch theo Issue → làm/kiểm thử/naming → commit/push branch → PR → Trug-Kin review/self-review và kiểm tích hợp → Quality Gate PASS → Trug-Kin merge → kiểm main/nghiệm thu/đóng Issue → đồng bộ main và nhận việc tiếp. Không ai push trực tiếp main, không force/rewrite; một người giữ mỗi scene/prefab.

Mặc định PR `Related to`; chỉ `Closes` khi đủ toàn bộ nghiệm thu trước merge. Còn cần kiểm sau tích hợp thì đóng thủ công sau kiểm main. Dùng hướng dẫn [GitWorkflow](GitWorkflow.md#nghiệm-thu-và-đóng-issue--áp-dụng-cho-mọi-issue-còn-mở), không cần đọc112 Issue mới biết việc kế tiếp. Không báo PASS cho NOT RUN, Actions không thay Unity/gameplay.
