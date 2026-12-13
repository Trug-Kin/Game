## Issue liên quan
<!-- Mặc định Related to #<issue-number>. Chỉ Closes #<issue-number> khi toàn bộ AC áp dụng đã đạt trước merge; mỗi Issue một dòng. Còn hậu kiểm dùng Related to. -->
Related to #<issue-number>

## Mục tiêu

## Phạm vi thay đổi

## File/scene/prefab đã chỉnh
<!-- Đường dẫn thật, gồm .meta nếu liên quan -->

## Ownership
<!-- Owner, lock comment và người tích hợp -->

## Dependency
<!-- Hard / soft / parallel, sản phẩm đã nhận, điều kiện còn chờ -->

## SHA nền

## Mapping tên cũ → tên mới
<!-- Mapping hoặc “Không phát hiện tên cần sửa” kèm phạm vi -->

## Manual authoring
<!-- Unity: cấu trúc cố định author thủ công; script chỉ logic. Blender Python/procedural/Geometry Nodes/AI được phép. Docs-only ghi không áp dụng. -->


## Unity Editor First / Script Logic Only — bằng chứng áp dụng

Theo [IntegrationGuide](https://github.com/Trug-Kin/Game/blob/main/Docs/Technical/IntegrationGuide.md#unity-editor-first--script-logic-only--quy-định-hiện-hành-09122026), áp dụng cả ba owner. Fixed structure/Transform-RectTransform pose ban đầu/camera/light/material/layout/placement/reference/UnityEvent phải author trực tiếp GUI Unity; cấm script/YAML/auto-wire/reflection/SerializedObject author thay GUI hoặc generate rồi save. Logic-only/ngoài Unity ghi N/A với lý do; Blender procedural/AI/export được phép, Unity integration vẫn thủ công.

- [ ] Transform usage: path/caller, đọc/ghi, runtime purpose; không Empty/Anchor/reference mirror dư hoặc fixed startup/OnValidate setup; giữ Transform/Anchor/serialized fields còn cần và compatibility13/18.
- [ ] Cấu trúc đổi: Hierarchy/Inspector/GUI/component/ref/UnityEvent/prefab linkage/scene diff trước-sau; kiểm Edit/startup/tương tác/post-Play, phân loại fixed vs dynamic/package. Dynamic dùng manual prefab/template và lifecycle thật.
- [ ] Finding ID → Issue → owner → scope/trạng thái/evidence; UNVERIFIED không thành PASS, chưa triển khai ghi NOT IMPLEMENTED, không đóng toàn audit vì một Issue.
- [ ] AC chức năng+manual đạt; required checks không thay manual/native acceptance; không tạo bằng chứng lịch sử hoặc Clear Console/bypass security/fee/content gate.


## Kết quả kiểm thử
<!-- PASS / FAIL / BLOCKED / NOT RUN / INCONCLUSIVE, bằng chứng và SHA -->

## Phần NOT RUN

## Screenshot nếu cần

## Rủi ro

## Backup

## Cách hoàn tác
<!-- Không reset/clean/rewrite; giữ backup có hash; thay đổi sau merge qua PR được review -->

## Người nhận bàn giao

## Checklist trước khi merge
- [ ] Đúng phạm vi Issue.
- [ ] Không sửa file ngoài ownership; scene/prefab không bị chỉnh đồng thời.
- [ ] Đã tích hợp main mới nhất và kiểm bản tích hợp.
- [ ] Không conflict chưa xử lý; conversation đã giải quyết.
- [ ] Naming đúng quy chuẩn; file và nội dung nhất quán.
- [ ] GUID/.meta được bảo toàn.
- [ ] Unity compile không lỗi liên quan — hoặc N/A có lý do cho docs-only.
- [ ] Không missing script — hoặc N/A có lý do.
- [ ] Không broken reference — hoặc N/A có lý do.
- [ ] Gameplay liên quan đạt kiểm thử — hoặc N/A có lý do.
- [ ] Build/Player ghi riêng khi áp dụng; không suy từ Editor/Actions.
- [ ] Không commit cache/profile/backup/secret.
- [ ] PR thành viên: Trug-Kin đã review/Approve; PR Trug-Kin: đã tự kiểm diff/kiểm thử đúng phạm vi. Chỉ Trug-Kin merge, required checks PASS.

Áp dụng theo loại nhiệm vụ; PR tài liệu không giả lập gameplay PASS. Chưa đủ nghiệm thu giữ Draft.


## Nghiệm thu và đóng Issue
- [ ] Trug-Kin đã kiểm từng Issue, phạm vi và closing keyword trước merge.
- [ ] Partial/WIP/Draft hoặc còn nghiệm thu sau tích hợp: Related to; không Closes/Fixes/Resolves.
- [ ] Closes chỉ cho Issue đạt toàn bộ AC áp dụng trước merge, không suy từ Actions.
- [ ] Sau merge main: kiểm đúng phạm vi, xác minh Issue CLOSED/Completed hoặc đóng thủ công sau nghiệm thu, cập nhật NEXT UP.

Không closing keyword trong commit WIP/Draft. Hồi quy thì mở lại hoặc tạo bug có bằng chứng; không xóa lịch sử. Quy tắc tại Docs/Production/GitWorkflow.md.
