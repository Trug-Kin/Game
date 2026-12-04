# NEXT UP — Người 1 sản xuất contract, 04/12/2026

Chỉ bảng nhiệm vụ chưa hoàn thành. Mã P1/P2/P3 giữ nguyên; dependency đã hoàn thành chỉ được dẫn làm đầu vào, không giao lại. [TaskBreakdown](TaskBreakdown.md) chứa đủ 112 Issue và kết quả rà; [GitWorkflow](GitWorkflow.md) là quy trình chung. PR113 đã merge f339985; #2 đã đóng, #3 đóng qua PR receipt ownership và giữ lịch sử/mã tại TaskBreakdown; xem receipt Production02 trong Handoff và contract IntegrationGuide. Không thêm đợt chuẩn bị.

## Trug-Kin — Người 1

#13 và #18 COMPLETED/CLOSED: PR131/5addd571 và PR132/18e80681, đã hậu kiểm main; không giao lại. Contract thật trong IntegrationGuide. Player/audio sink/view3D còn Issue chuyên biệt, không nhận Player-ready.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / IN PROGRESS, Draft | P1-006 / [#15](https://github.com/Trug-Kin/Game/issues/15) | Nhận #2/#13/#18. Lát observation sync đã tách khỏi Editor trên [Draft PR133](https://github.com/Trug-Kin/Game/pull/133), source5e71846; không có source15 trên main | Tiếp tục data/composition/view/lookup và reference Inspector thủ công. 14/API/UI/native PASS cho lát sync; Build0errors, Player thật FAIL missing/layout vì classes Editor-only. Giữ Draft/OPEN đến kiểm tích hợp và Player đạt; không dùng YAML để xóa triệu chứng |
| WAITING setup / PARTIAL | P1-004 / [#14](https://github.com/Trug-Kin/Game/issues/14) | Chỉ còn xác nhận SmartMerge trên máy thành viên; không chặn gameplay | Không cấu hình Git lại;34/35 được nhận artifact workflow đã có khi đến phạm vi kiểm |

## MeDoon33 — Người 2

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / REQUEST CHANGES | P2-001 / [#4](https://github.com/Trug-Kin/Game/issues/4) | [PR119 review](https://github.com/Trug-Kin/Game/pull/119#pullrequestreview-6172508026): sửa shortcut T4 R/Enter và folder/ownership #3 đã chốt; giữ token/màu/spacing/state/màn mẫu hợp lệ | Đồng bộ main an toàn, docs/mockup khớp runtime, checks HEAD mới; chưa merge/nghiệm thu #4 |
| PARALLEL tài liệu / PARTIAL, REQUEST CHANGES PR128 | P2-002 / [#9](https://github.com/Trug-Kin/Game/issues/9) | Draft b39446b nằm trong PR128, đã đọc cùng cue sheet; chưa merge/nghiệm thu | Sửa mapping/API và trạng thái draft theo review128; giữ direction hợp lệ, nghe/Unity NOT RUN |
| NEXT / PARTIAL, REQUEST CHANGES | P2-003 / [#7](https://github.com/Trug-Kin/Game/issues/7) | Commit82b1140 nằm trong stack [PR121](https://github.com/Trug-Kin/Game/pull/121#pullrequestreview-6172508679); sửa Media/Phone, prototype hai claim vs canon bốn kết luận, shortcut và placeholder | Review riêng #7 trước nhập main; tách PR an toàn hoặc nghiệm thu tuần tự #4→#7→#5→#6, không force/rewrite |
| NEXT sau #7 / PARTIAL, REQUEST CHANGES | P2-004 / [#5](https://github.com/Trug-Kin/Game/issues/5) | PR121: sửa đơn vị tracking, fallback specimen/docs và bằng chứng glyph; không nhập stack trước #4/#7 | Font/OFL/specimen là phần đã làm; font asset/TMP/rendering Unity NOT RUN |
| NEXT sau #5 / PARTIAL, REQUEST CHANGES | P2-005 / [#6](https://github.com/Trug-Kin/Game/issues/6) | PR122: 14 cặp SVG/PNG và hai frame đã kiểm asset-prep; sửa caption folder/shortcut/merge owner và dependencies | Có thể nhận partial sau gate; Sprite Editor/9-slice/prefab/TMP/Play NOT RUN, giữ OPEN |
| PARALLEL tài liệu / PARTIAL, REQUEST CHANGES | P2-006 / [#8](https://github.com/Trug-Kin/Game/issues/8) | [PR126 review](https://github.com/Trug-Kin/Game/pull/126#pullrequestreview-6172802615): sửa nhầm Issue14/GDD§14, diễn giải ngày hẹn và trạng thái chuỗi D | Giữ ma trận/timeline/handoff hợp lệ; proposal tách canon, gate INCONCLUSIVE chưa được gọi đủ; chưa merge |
| PARALLEL tài liệu / PARTIAL, REQUEST CHANGES | P2-007 / [#32](https://github.com/Trug-Kin/Game/issues/32) | [PR128 review](https://github.com/Trug-Kin/Game/pull/128#pullrequestreview-6173526341):46cue/19trường; sửa Phone/Media, API thật vs PLANNED, scope draft9 và source/license | Whole diff gồm #9 cần nghiệm thu; nghe/audio binding Unity NOT RUN, Related to32/9 |
| CHỜ SỬA PARENT / PARTIAL, REQUEST CHANGES | P2-017 / [#36](https://github.com/Trug-Kin/Game/issues/36) | [PR129 review](https://github.com/Trug-Kin/Game/pull/129#pullrequestreview-6173527095):parent126 chưa sửa; sửa thoại T5 OR nhưng nói cả2, nguồn chưa khám, giới hạn T4, canon/proposal và QA/path | Sửa/nhận parent hoặc tách PR sạch an toàn. #8/#18 là soft, không tự đổi hard dependency; runtime NOT RUN |

N2 nhận folder UI prefab thật `Assets/_Game/UI/Prefabs` (README/meta); đăng ký lock từng file, không lưu scene reference trong prefab asset. N2 chỉ sửa UI/audio/narrative đúng path Issue; không validator hoặc scene Investigation. Tạo branch theo #4/#9/#7, push PR; Trug-Kin review/merge. Báo SHA/field/event cần nhận, không giả prefab chưa tồn tại.

## anvodangiu — Người 3

#10 COMPLETED/CLOSED qua [PR123](https://github.com/Trug-Kin/Game/pull/123), merge `1faf686`: đã nhận năm ảnh greybox và phân tích/reference; không giao lại #10. Không đồng nghĩa visual/FPS toàn game PASS.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / IN PROGRESS, PARTIAL | P3-004 / [#33](https://github.com/Trug-Kin/Game/issues/33) | PR118/b494cc0 nhận contract T4/T5, [PR124](https://github.com/Trug-Kin/Game/pull/124)/e119dbc bổ sung phiếu9prefab/185ledger đã kiểm tĩnh; giữ art/export ca31f58 | Nhận module13/18 đã merge18e80681: T4/T5 component/IDs/layer/spatial fields +phiếu9prefab. Hoàn thiện prefab/metadata bằng Editor theo từng lock; canonical producers khác PLANNED theo76–79/84, không đợi mọi module mới làm phần độc lập; #33 vẫn OPEN |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-031 / [#98](https://github.com/Trug-Kin/Game/issues/98) | [PR117](https://github.com/Trug-Kin/Game/pull/117) giữ Draft; đã đọc inventory PBR/texel-density/duplicate/kế hoạch, chưa tái đo toàn asset | Chờ baseline #95 trước tối ưu; không sửa material/texture/xóa bản trùng; khi đồng bộ main giữ contract mới từ #118 |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-032–036 / [#99](https://github.com/Trug-Kin/Game/issues/99)–[#103](https://github.com/Trug-Kin/Game/issues/103) | PR125/a29df4c bổ sung5null/TestVolume, pipeline và mục7 tránh #117; giữ Draft | Chỉ tài liệu chuẩn bị, không nghiệm thu asset/hiệu năng hoặc tối ưu trước #95 |
| WAITING DEPENDENCY | P3-006 / [#54](https://github.com/Trug-Kin/Game/issues/54) | Contract #33 chưa nghiệm thu | Chỉ nhận dựng greybox sau artifact gate, không coi READY chuẩn bị là READY tích hợp |

N3 đọc VisualDirection/EnvironmentGuide/ArtBible/AssetRequirements đã có và NamingConvention; không làm lại guide đã nghiệm thu. Blender Python/procedural/Geometry Nodes/AI được phép; vào Unity phải author scene/prefab/component/reference/collider bằng Editor. Không tự dời vật chứng, đổi ID hoặc sửa Investigation.

N1 đã được duyệt tiếp tục #13/#18; không review/merge PR thành viên trong lượt sản xuất này. #113 đã merge trước lượt này tại `f339985` (03/12/2026 13:17 UTC), không còn là Draft; không có thao tác merge #113 trong lượt review.

Đợt2: #119/#121/#122/#126 không có commit mới, giữ Request changes, không review trùng. Không PR thành viên merge/Issue mới đóng. Branch BEHIND cần đồng bộ main sau sửa, không đồng nghĩa conflict.

## Một vòng làm việc duy nhất

NEXT UP → Issue READY đúng scope → đọc dependency/ownership/naming → main sạch, fetch/đọc diff/pull ff-only → branch theo Issue → làm/kiểm thử/naming → commit/push branch → PR → Trug-Kin review/self-review và kiểm tích hợp → Quality Gate PASS → Trug-Kin merge → kiểm main/nghiệm thu/đóng Issue → đồng bộ main và nhận việc tiếp. Không ai push trực tiếp main, không force/rewrite; một người giữ mỗi scene/prefab.

Mặc định PR `Related to`; chỉ `Closes` khi đủ toàn bộ nghiệm thu trước merge. Còn cần kiểm sau tích hợp thì đóng thủ công sau kiểm main. Dùng hướng dẫn [GitWorkflow](GitWorkflow.md#nghiệm-thu-và-đóng-issue--áp-dụng-cho-mọi-issue-còn-mở), không cần đọc112 Issue mới biết việc kế tiếp. Không báo PASS cho NOT RUN, Actions không thay Unity/gameplay.
