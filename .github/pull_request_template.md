## Issue liên quan
<!-- #số Issue; không tự đóng Issue chưa nghiệm thu -->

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
