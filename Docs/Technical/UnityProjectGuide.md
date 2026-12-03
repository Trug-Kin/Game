# Hướng dẫn nhóm mở project và nhận việc

Baseline đã có trên main tại584ba8a0f943f514e600a129f42d871bcfd6866c, #105 đóng. Theo README clone+Git LFS, mở Unity6000.6.2f1/URP và Assets/_Game/Scenes/Investigation.unity. Không cần source Model.blend cho baseline Editor đã kiểm. Không copyLibrary/asset để chữa clone; không đổi package/pipeline. Player không được nhận PASS từ Editor.

Sau clone: đọc [NEXT UP](../Production/NextUp.md), mở FIRST của mình, đọc owner/dependency/naming; chỉ nhận file lock đúng role. [TaskBreakdown](../Production/TaskBreakdown.md) là danh sách đầy đủ; [NamingConvention](NamingConvention.md) là nguồn tên chung. Tên path đề xuất mới phải ghi “chưa tồn tại”, không giả đã có prefab.

Chuyển workflow không phát triển thêm gameplay. Năm file WIP #2/#13 đã được commit/push trên `feature/2-runtime-contract`, giữ [Draft PR #113](https://github.com/Trug-Kin/Game/pull/113), chưa đủ nghiệm thu và không merge. Không cần clone lại. Kết quả kiểm trong PR phân biệt compile, reference, gameplay và Player.

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

Script Unity chỉ dùng cho logic/chức năng: controller, interaction, validator, state/data/event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không tự dựng cấu trúc gameplay cố định.

GameObject, Hierarchy, parent/child, Transform, Prefab, Add/Remove Component, gắn script, serialized reference, Inspector, UnityEvent/Button OnClick, Canvas/Panel/Button/Text/Image, Camera, Collider/Rigidbody, Animator, AudioSource, Lighting/Material/Volume phải tạo và cấu hình trực tiếp bằng Unity Editor. Reference thiết kế có trước Play và sản phẩm chỉnh sửa được trong Edit Mode.

Không Editor Script dựng scene/gameplay, runtime bootstrap dựng cả hệ thống, AddComponent/gán reference thiết kế hàng loạt, sinh UI cố định bằng code, YAML editing, reflection/SerializedObject hoặc tool tạm để né thao tác thủ công. Runtime object động thật sự cần thiết, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán chỉ đọc được phép; không dùng ngoại lệ dựng sẵn cả gameplay.

**Blender:** được dùng thao tác thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ và tự động export/xử lý mesh. Sau import Unity, bố trí scene/gameplay, component, collider và reference vẫn cấu hình thủ công.

Nhiệm vụ tài liệu/audio/Blender chỉ áp dụng phần liên quan; không yêu cầu Unity evidence nếu không dùng Unity. Kiểm Play, thoát Play, missing/broken reference theo phạm vi; không nhận screenshot/fixture là gameplay tự nhiên. Lượt tổ chức Issue này không thực hiện bất kỳ migration hoặc đổi tên asset/script thực tế nào.

Main ổn định; branch theo Issue (`feature/<issue-number>-<functional-name>`, `fix/<issue-number>-<functional-name>`, `docs/<issue-number>-<functional-name>`). Nhận ownership/lock có path, owner, SHA nền, phạm vi và điều kiện bàn giao; tree sạch mới cập nhật main bằng `pull --ff-only`, sau đó tạo branch. Kiểm thử, stage đúng file/.meta, xem staged diff, commit/push branch và mở PR; Trug-Kin kiểm soát merge: PR thành viên cần Trug-Kin review/Approve; PR của Trug-Kin được tự merge sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần approval của người khác, PR thành viên phải được Trug-Kin duyệt lại khi diff thay đổi, giải quyết conversation/conflict, kiểm bản tích hợp trước merge và kiểm lại main sau merge. Không push trực tiếp main, force push, rewrite lịch sử, bypass Quality Gate hay xóa main; không reset/clean/restore làm mất local. Không hai người sửa cùng scene/prefab; N1 tích hợp Investigation.unity. Giữ naming, Unity authoring thủ công và ngoại lệ Blender Python/procedural/Geometry Nodes/AI. Chi tiết tại [GitWorkflow](https://github.com/Trug-Kin/Game/blob/main/Docs/Production/GitWorkflow.md).

## Kiểm tích hợp branch/PR

Đọc [GitWorkflow](../Production/GitWorkflow.md) để cập nhật main, tạo branch, review và cài SmartMerge đúng Unity6000.6.2f1. Lock scene/prefab bằng path/owner/SHA nền/phạm vi/điều kiện bàn giao. Kiểm bản tích hợp trước merge và kiểm main sau merge; Actions không thay compile/Inspector/UnityEvent/reference/gameplay. Giữ LFS và metadata, không sửa ProjectSettings/Packages trong chuyển đổi.
