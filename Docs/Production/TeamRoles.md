# Ownership ba thành viên

## Technical Lead merge control — quy định hiện hành

Trug-Kin là người duy nhất merge main; được tự merge PR của mình sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần người khác Approve. PR MeDoon33/anvodangiu cần Trug-Kin review/Approve và merge. Không ai push trực tiếp main; Quality Gate không bypass. Review/Update gate chỉ miễn cho admin đã xác minh, chế độ For pull requests only; không force/delete/rewrite. Các ghi nhận review #114 trước đây là lịch sử, không phải yêu cầu mọi PR hiện tại cần người khác Approve.

#14 còn PARTIAL nếu setup máy thành viên chưa xác nhận, nhưng không chặn tiếp tục gameplay ở lượt được giao riêng. Lượt cấu hình này vẫn dừng gameplay, #113 giữ Draft. Naming/ownership/Unity thủ công và ngoại lệ Blender không đổi.

## Chuyển Git workflow — 03/12/2026

[PR #114](https://github.com/Trug-Kin/Game/pull/114), merge1236e945, đã đưa branch theo Issue/PR và cấu hình nền tảng vào main; approval của anvodangiu ở #114 được giữ làm bằng chứng lịch sử. Quyền review/merge hiện hành đã được thay bằng ba Ruleset Technical Lead nêu trên; required check Lightweight checks vẫn bắt buộc, Quality Gate không bypass. Xem [GitWorkflow](GitWorkflow.md) và [#14](https://github.com/Trug-Kin/Game/issues/14).

Gameplay đang tạm dừng. Năm file WIP #2/#13 đã được backup/hash và commit trên `feature/2-runtime-contract`, [Draft PR #113](https://github.com/Trug-Kin/Game/pull/113); không merge khi chưa nghiệm thu. Remote main ca31f584a9a16c73dbe7bb9dd4cb7800a309ee99 giữ nguyên năm commit của anvodangiu. Các ghi chú “hai file core chưa commit” bên dưới phản ánh thời điểm tổ chức Issue trước chuyển đổi, không phải trạng thái WIP hiện tại.

Giữ assignment, Execution Order, milestone, dependency, trạng thái Issue, naming và ownership. Unity cấu trúc cố định vẫn author thủ công; Blender Python/procedural/Geometry Nodes/AI được phép. Trug-Kin chỉ tiếp tục gameplay khi được phép; MeDoon33 dùng branch #4/#9, anvodangiu dùng branch theo công việc mới; không push trực tiếp main hoặc clone lại.

| Owner | Được sửa khi nhận lock | Không tự sửa |
|---|---|---|
| Trug-Kin — Người1 | Assets/_Game/Scripts; Assets/Scripts; Assets/Tests; logic trong Assets/PreviewLocal; Assets/ConRoi/Modules/Gameplay; scene Assets/_Game/Scenes/Investigation.unity; Docs/Technical và Docs/Production | Không làm toàn bộ UI/art/audio; không sửa nguồn gốc, schema/rubric/ID hoặc package/pipeline |
| MeDoon33 — Người2 | UI prefab/visual sau khi chốt folder mới trong#3; Assets/ConRoiGame/Audio; Docs/ArtDirection/UIUXGuide.md, AudioDirection.md; Docs/GameDesign nội dung được duyệt; Docs/UserGuide | Không đổi validator/logic gameplay, ProjectSettings, scene Investigation; prefab UI production chưa tách đầy đủ không được giả có path |
| anvodangiu — Người3 | Gói asset được giao trong Assets/Art; prefab art thật trong Assets/PreviewLocal/ArtPass02, Feedback07, Areas03 và gói môi trường được ghi trên Issue; Docs/ArtDirection trừ UI/audio; source Blender local thuộc phạm vi được giao | Không đổi observation/evidence ID, vị trí vật chứng có nghĩa điều tra, scene chung hoặc validator |

Không cấp quyền sửa toàn bộ thư mục mixed chỉ từ bảng này: Issue phải ghi path/file/prefab cụ thể trước nhận lock. File và .meta cùng owner. N1 là người duy nhất sửa/tích hợp Investigation; scene ConRoi_Chinh và scene checkpoint là asset khác, không tự xóa/đổi tên. Scene môi trường riêng mới phải có người sở hữu và scope trước tạo, không bịa path đã có.

N2 đổi tên UI/audio và nhãn; N3 đổi tên model/material/prefab/animation; N1 đổi field/callback/namespace và reference tích hợp. Không đẩy mọi rename cho#16. ProjectSettings/Packages không sửa ngoài quyền riêng; N1 điều phối. Tài liệu chung N1 giữ lock đợt tổ chức này; sau push owner tương ứng nhận phần của mình.

## Lock và bàn giao

Ghi Issue, owner, file+meta/scene/prefab, mục đích, SHA bắt đầu, người nhận và thời điểm chuyển lock. Chỉ một người sửa một file/prefab/scene tại một thời điểm. Người khác gửi yêu cầu, không sửa trực tiếp cùng file. N2/N3 giao prefab/art/cue; N1 kéo reference, nối UnityEvent và kiểm trong scene. Đầu ra kèm mapping tên cũ→mới, dependency, kiểm và giới hạn, commit SHA. Đọc [GitWorkflow](GitWorkflow.md) và [NamingConvention](../Technical/NamingConvention.md).

Năm file WIP thuộc Trug-Kin đã commit/push trên feature/2-runtime-contract, Draft PR #113 chưa merge. Không ghi đè hoặc commit lẫn tài liệu; vẫn cần nghiệm thu runtime/gameplay.

## NEXT UP

Đọc [NEXT UP hiện hành](NextUp.md), không giao lại ledger12/guide11/ArtBible17 đã nghiệm thu. Ownership và lock ở trên giữ nguyên.
