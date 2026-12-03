# NEXT UP — sau xử lý PR 03/12/2026

Chỉ bảng nhiệm vụ chưa hoàn thành. Mã P1/P2/P3 giữ nguyên; dependency đã hoàn thành chỉ được dẫn làm đầu vào, không giao lại. [TaskBreakdown](TaskBreakdown.md) chứa đủ 112 Issue và kết quả rà; [GitWorkflow](GitWorkflow.md) là quy trình chung. PR113 đã merge f339985; #2 đã đóng, #3 đóng qua PR receipt ownership và giữ lịch sử/mã tại TaskBreakdown; xem receipt Production02 trong Handoff và contract IntegrationGuide. Không thêm đợt chuẩn bị.

## Trug-Kin — Người 1

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| PAUSED theo yêu cầu chủ dự án / PARTIAL | P1-003 / [#13](https://github.com/Trug-Kin/Game/issues/13) | Đã nhận kiến trúc2/ownership3 và T4/T5 main f339985; tiếp tục module còn thiếu, không chờ mọi technical debt | T4/T5 có field/action/UnityEvent và native PASS trên branch; nhận draft #33; các module chưa có vẫn PARTIAL/PLANNED, không giả Player-ready |
| PAUSED / PARTIAL | P1-005 / [#18](https://github.com/Trug-Kin/Game/issues/18) | Module T4/T5 đã có contract trên branch; UI notes chọn từng observation ID đã PASS; còn claims/source khác và nhận version đã merge | Source→validator→registry→UI, IDs và không cấp sớm/trùng, không đổi schema/rubric |
| WAITING setup / PARTIAL | P1-004 / [#14](https://github.com/Trug-Kin/Game/issues/14) | Chỉ còn xác nhận SmartMerge trên máy thành viên; không chặn gameplay | Không cấu hình Git lại;34/35 được nhận artifact workflow đã có khi đến phạm vi kiểm |

## MeDoon33 — Người 2

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / REQUEST CHANGES | P2-001 / [#4](https://github.com/Trug-Kin/Game/issues/4) | [PR119 review](https://github.com/Trug-Kin/Game/pull/119#pullrequestreview-6172508026): sửa shortcut T4 R/Enter và folder/ownership #3 đã chốt; giữ token/màu/spacing/state/màn mẫu hợp lệ | Đồng bộ main an toàn, docs/mockup khớp runtime, checks HEAD mới; chưa merge/nghiệm thu #4 |
| PARALLEL / PARTIAL | P2-002 / [#9](https://github.com/Trug-Kin/Game/issues/9) | Có AudioDirection/cue mẫu; chốt thiết kế độc lập | Âm mô hình vs hiện trường, routing/độ rõ/license và kiểm nghe đúng scope; không tự làm Mixer #42 |
| NEXT / PARTIAL, REQUEST CHANGES | P2-003 / [#7](https://github.com/Trug-Kin/Game/issues/7) | Commit82b1140 nằm trong stack [PR121](https://github.com/Trug-Kin/Game/pull/121#pullrequestreview-6172508679); sửa Media/Phone, prototype hai claim vs canon bốn kết luận, shortcut và placeholder | Review riêng #7 trước nhập main; tách PR an toàn hoặc nghiệm thu tuần tự #4→#7→#5→#6, không force/rewrite |
| NEXT sau #7 / PARTIAL, REQUEST CHANGES | P2-004 / [#5](https://github.com/Trug-Kin/Game/issues/5) | PR121: sửa đơn vị tracking, fallback specimen/docs và bằng chứng glyph; không nhập stack trước #4/#7 | Font/OFL/specimen là phần đã làm; font asset/TMP/rendering Unity NOT RUN |
| NEXT sau #5 / PARTIAL, REQUEST CHANGES | P2-005 / [#6](https://github.com/Trug-Kin/Game/issues/6) | PR122: 14 cặp SVG/PNG và hai frame đã kiểm asset-prep; sửa caption folder/shortcut/merge owner và dependencies | Có thể nhận partial sau gate; Sprite Editor/9-slice/prefab/TMP/Play NOT RUN, giữ OPEN |
| PARALLEL tài liệu / PARTIAL, REQUEST CHANGES | P2-006 / [#8](https://github.com/Trug-Kin/Game/issues/8) | [PR126 review](https://github.com/Trug-Kin/Game/pull/126#pullrequestreview-6172802615): sửa nhầm Issue14/GDD§14, diễn giải ngày hẹn và trạng thái chuỗi D | Giữ ma trận/timeline/handoff hợp lệ; proposal tách canon, gate INCONCLUSIVE chưa được gọi đủ; chưa merge |

N2 nhận folder UI prefab thật `Assets/_Game/UI/Prefabs` (README/meta); đăng ký lock từng file, không lưu scene reference trong prefab asset. N2 chỉ sửa UI/audio/narrative đúng path Issue; không validator hoặc scene Investigation. Tạo branch theo #4/#9/#7, push PR; Trug-Kin review/merge. Báo SHA/field/event cần nhận, không giả prefab chưa tồn tại.

## anvodangiu — Người 3

#10 COMPLETED/CLOSED qua [PR123](https://github.com/Trug-Kin/Game/pull/123), merge `1faf686`: đã nhận năm ảnh greybox và phân tích/reference; không giao lại #10. Không đồng nghĩa visual/FPS toàn game PASS.

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / PARTIAL, WAITING DEPENDENCY | P3-004 / [#33](https://github.com/Trug-Kin/Game/issues/33) | PR118/b494cc0 nhận contract T4/T5, [PR124](https://github.com/Trug-Kin/Game/pull/124)/e119dbc bổ sung phiếu9prefab/185ledger đã kiểm tĩnh; giữ art/export ca31f58 | Phần module khác #13/#18 và prefab/metadata dựng tay chưa nghiệm thu; nhận artifact/lock từng file, không đóng #33 |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-031 / [#98](https://github.com/Trug-Kin/Game/issues/98) | [PR117](https://github.com/Trug-Kin/Game/pull/117) giữ Draft; đã đọc inventory PBR/texel-density/duplicate/kế hoạch, chưa tái đo toàn asset | Chờ baseline #95 trước tối ưu; không sửa material/texture/xóa bản trùng; khi đồng bộ main giữ contract mới từ #118 |
| PARALLEL chuẩn bị / DRAFT, WAITING #95 | P3-032–036 / [#99](https://github.com/Trug-Kin/Game/issues/99)–[#103](https://github.com/Trug-Kin/Game/issues/103) | [PR125](https://github.com/Trug-Kin/Game/pull/125) giữ Draft; kiểm kê/đề xuất lighting/atmosphere/LOD/collision/memory, chưa tối ưu | Làm rõ5component missing và cấu hình URP được dẫn; giữ cả phần chuẩn bị #117 khi đồng bộ file, chờ baseline trước chỉnh asset |
| WAITING DEPENDENCY | P3-006 / [#54](https://github.com/Trug-Kin/Game/issues/54) | Contract #33 chưa nghiệm thu | Chỉ nhận dựng greybox sau artifact gate, không coi READY chuẩn bị là READY tích hợp |

N3 đọc VisualDirection/EnvironmentGuide/ArtBible/AssetRequirements đã có và NamingConvention; không làm lại guide đã nghiệm thu. Blender Python/procedural/Geometry Nodes/AI được phép; vào Unity phải author scene/prefab/component/reference/collider bằng Editor. Không tự dời vật chứng, đổi ID hoặc sửa Investigation.

Trong lượt này N1 chỉ xử lý PR; #13/#18 tạm dừng cho tới yêu cầu tiếp tục, không giao thêm gameplay. #113 đã merge trước lượt này tại `f339985` (03/12/2026 13:17 UTC), không còn là Draft; không có thao tác merge #113 trong lượt review.

## Một vòng làm việc duy nhất

NEXT UP → Issue READY đúng scope → đọc dependency/ownership/naming → main sạch, fetch/đọc diff/pull ff-only → branch theo Issue → làm/kiểm thử/naming → commit/push branch → PR → Trug-Kin review/self-review và kiểm tích hợp → Quality Gate PASS → Trug-Kin merge → kiểm main/nghiệm thu/đóng Issue → đồng bộ main và nhận việc tiếp. Không ai push trực tiếp main, không force/rewrite; một người giữ mỗi scene/prefab.

Mặc định PR `Related to`; chỉ `Closes` khi đủ toàn bộ nghiệm thu trước merge. Còn cần kiểm sau tích hợp thì đóng thủ công sau kiểm main. Dùng hướng dẫn [GitWorkflow](GitWorkflow.md#nghiệm-thu-và-đóng-issue--áp-dụng-cho-mọi-issue-còn-mở), không cần đọc112 Issue mới biết việc kế tiếp. Không báo PASS cho NOT RUN, Actions không thay Unity/gameplay.
