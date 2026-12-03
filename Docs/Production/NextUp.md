# NEXT UP — sau nghiệm thu 03/12/2026

Chỉ bảng nhiệm vụ chưa hoàn thành. Mã P1/P2/P3 giữ nguyên; dependency đã hoàn thành chỉ được dẫn làm đầu vào, không giao lại. [TaskBreakdown](TaskBreakdown.md) chứa đủ 112 Issue và kết quả rà; [GitWorkflow](GitWorkflow.md) là quy trình chung. Đã tiếp tục sản xuất lát T4/T5 trên PR113; xem receipt Production02 trong Handoff và contract IntegrationGuide. Không thêm đợt chuẩn bị.

## Trug-Kin — Người 1

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / PARTIAL | P1-001 / [#2](https://github.com/Trug-Kin/Game/issues/2) | Tiếp tục nguyên WIP trên feature/2-runtime-contract / Draft PR #113; main mới nhất trước sửa, không làm hết debt #15/#16 | Đã có map/typed bridge, native T4/T5 và build mới PASS; chốt PR/diff và nghiệm thu theo scope, phần Player composition thuộc #15 |
| PARALLEL / PARTIAL | P1-002 / [#3](https://github.com/Trug-Kin/Game/issues/3) | TeamRoles/CODEOWNERS đã có; chốt path file/prefab thật cho N2/N3, một owner, thực hành bàn giao scene | Ma trận path thật/lock đã ghi; N1 giữ scene, còn walkthrough nhận prefab/receipt N2/N3, không sửa đồng thời |
| NEXT / PARTIAL | P1-003 / [#13](https://github.com/Trug-Kin/Game/issues/13) | Nhận kiến trúc tối thiểu #2 và ownership #3; không chờ mọi technical debt | T4/T5 có field/action/UnityEvent và native PASS trên branch; nhận draft #33; các module chưa có vẫn PARTIAL/PLANNED, không giả Player-ready |
| WAITING DEPENDENCY | P1-005 / [#18](https://github.com/Trug-Kin/Game/issues/18) | Module T4/T5 đã có contract trên branch; UI notes chọn từng observation ID đã PASS; còn claims/source khác và nhận version đã merge | Source→validator→registry→UI, IDs và không cấp sớm/trùng, không đổi schema/rubric |
| WAITING setup / PARTIAL | P1-004 / [#14](https://github.com/Trug-Kin/Game/issues/14) | Chỉ còn xác nhận SmartMerge trên máy thành viên; không chặn gameplay | Không cấu hình Git lại;34/35 được nhận artifact workflow đã có khi đến phạm vi kiểm |

## MeDoon33 — Người 2

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / PARTIAL | P2-001 / [#4](https://github.com/Trug-Kin/Game/issues/4) | Có UIUXGuide nền; chưa có commit/branch/PR bàn giao riêng của N2 trên remote | Typography/màu/spacing/state cụ thể, một màn điều tra mẫu; không chờ gameplay hoàn tất |
| PARALLEL / PARTIAL | P2-002 / [#9](https://github.com/Trug-Kin/Game/issues/9) | Có AudioDirection/cue mẫu; chốt thiết kế độc lập | Âm mô hình vs hiện trường, routing/độ rõ/license và kiểm nghe đúng scope; không tự làm Mixer #42 |
| NEXT / READY thiết kế | P2-003 / [#7](https://github.com/Trug-Kin/Game/issues/7) | Sau draft #4, soft #13 | Wireframe/flow normal-empty-error-back/cancel/pause, walkthrough; tích hợp prefab chờ contract #13/#18 |

N2 chỉ sửa UI/audio/narrative đúng path Issue; không validator hoặc scene Investigation. Tạo branch theo #4/#9/#7, push PR; Trug-Kin review/merge. Báo SHA/field/event cần nhận, không giả prefab chưa tồn tại.

## anvodangiu — Người 3

| Vai trò | Thứ tự / Issue | Dependency và việc cần làm | Đầu ra / nghiệm thu |
|---|---|---|---|
| FIRST / PARTIAL | P3-002 / [#10](https://github.com/Trug-Kin/Game/issues/10) | Giữ15 reference/mục tiêu URP/gap analysis đã đạt; không viết lại guide | Chỉ bổ sung ảnh greybox đối chiếu mục tiêu, cùng góc/điều kiện/camera và giới hạn; không đổi scene tích hợp |
| NEXT / PARTIAL, WAITING DEPENDENCY | P3-004 / [#33](https://github.com/Trug-Kin/Game/issues/33) | Giữ ca31f58 art/export; chờ component/Layer/anchor/event #13 và IDs #18 | Phiếu metadata/license và prefab dựng tay đã kiểm; N1 tích hợp; không đóng chỉ vì có draft |
| PARALLEL / IN PROGRESS (Draft PR117) | P3-031 / [#98](https://github.com/Trug-Kin/Game/issues/98) | Draft PR117 đã push phần chuẩn bị #98; Art Bible17 đủ bàn giao,95 là đầu vào đo chưa có | Chuẩn bị đúng gói vật liệu/nguồn/texel-density và đề xuất mẫu; chưa thay scene/material/nâng cấp hoặc tuyên bố tối ưu trước baseline #95 và gate liên quan |
| WAITING DEPENDENCY | P3-006 / [#54](https://github.com/Trug-Kin/Game/issues/54) | Contract #33 chưa nghiệm thu | Chỉ nhận dựng greybox sau artifact gate, không coi READY chuẩn bị là READY tích hợp |

N3 đọc VisualDirection/EnvironmentGuide/ArtBible/AssetRequirements đã có và NamingConvention; không làm lại guide đã nghiệm thu. Blender Python/procedural/Geometry Nodes/AI được phép; vào Unity phải author scene/prefab/component/reference/collider bằng Editor. Không tự dời vật chứng, đổi ID hoặc sửa Investigation.

## Một vòng làm việc duy nhất

NEXT UP → Issue READY đúng scope → đọc dependency/ownership/naming → main sạch, fetch/đọc diff/pull ff-only → branch theo Issue → làm/kiểm thử/naming → commit/push branch → PR → Trug-Kin review/self-review và kiểm tích hợp → Quality Gate PASS → Trug-Kin merge → kiểm main/nghiệm thu/đóng Issue → đồng bộ main và nhận việc tiếp. Không ai push trực tiếp main, không force/rewrite; một người giữ mỗi scene/prefab.

Mặc định PR `Related to`; chỉ `Closes` khi đủ toàn bộ nghiệm thu trước merge. Còn cần kiểm sau tích hợp thì đóng thủ công sau kiểm main. Dùng hướng dẫn [GitWorkflow](GitWorkflow.md#nghiệm-thu-và-đóng-issue--áp-dụng-cho-mọi-issue-còn-mở), không cần đọc112 Issue mới biết việc kế tiếp. Không báo PASS cho NOT RUN, Actions không thay Unity/gameplay.
