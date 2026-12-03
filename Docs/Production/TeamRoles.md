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

Hai file GameplaySessionHost.cs và InteractionTarget.cs đang có thay đổi local từ đợt01, tạm dừng và tiếp tục thuộc Trug-Kin; không overwrite, revert hoặc commit lẫn tài liệu. Không ai được coi diff này đã có trên remote.

## NEXT UP — mở Issue nào đầu tiên

| Thành viên | FIRST | NEXT | PARALLEL | WAITING |
|---|---|---|---|---|
| Trug-Kin | [P1-001/#2](https://github.com/Trug-Kin/Game/issues/2): khi được tiếp tục, đọc diff đang dở, chốt runtime map/API tối thiểu | [P1-003/#13](https://github.com/Trug-Kin/Game/issues/13): chốt contract từng module ngay sau bản nền tảng, không chờ mọi debt #2 | [P1-002/#3](https://github.com/Trug-Kin/Game/issues/3): chốt owner/path/lock trước sửa scene | Refactor và gameplay đang tạm dừng; hai file core local không được ghi đè/commit lẫn docs |
| MeDoon33 | [P2-001/#4](https://github.com/Trug-Kin/Game/issues/4): typography/màu/state và một màn mẫu | [P2-003/#7](https://github.com/Trug-Kin/Game/issues/7): wireframe sau draft style guide; gửi yêu cầu field/event cho N1 | [P2-002/#9](https://github.com/Trug-Kin/Game/issues/9): audio direction/cue/routing nháp, không đợi #13 | Prefab/callback tích hợp chờ contract module #13, dữ liệu #18; không sửa Investigation hoặc validator |
| anvodangiu | [P3-001/#12](https://github.com/Trug-Kin/Game/issues/12): đọc ledger đã có, chỉ bổ sung gói thật sự sẽ dùng, không audit lại baseline | [P3-003/#11](https://github.com/Trug-Kin/Game/issues/11) sau draft reference; #33 là bước chốt prefab contract tiếp theo | [P3-002/#10](https://github.com/Trug-Kin/Game/issues/10): reference board/photorealistic target | Bản nháp #33 làm được; field/ID/interaction cần N1 chốt #13 trước prefab tích hợp. Không sửa scene chung |

Mỗi người chỉ có ba Issue ưu tiên ở bảng này. Các hàng tiếp theo trong danh sách đầy đủ không tự thành IN PROGRESS. Thứ tự là ưu tiên nhận việc, không phải khóa tuần tự tuyệt đối; chỉ HARD và artifact gate đã ghi mới chặn đầu ra tương ứng.
