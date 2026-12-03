# Hướng dẫn nhóm mở project và nhận việc

Baseline đã có trên main tại584ba8a0f943f514e600a129f42d871bcfd6866c, #105 đóng. Theo README clone+Git LFS, mở Unity6000.6.2f1/URP và Assets/_Game/Scenes/Investigation.unity. Không cần source Model.blend cho baseline Editor đã kiểm. Không copyLibrary/asset để chữa clone; không đổi package/pipeline. Player không được nhận PASS từ Editor.

Sau clone: đọc [NEXT UP](../Production/NextUp.md), mở FIRST của mình, đọc owner/dependency/naming; chỉ nhận file lock đúng role. [TaskBreakdown](../Production/TaskBreakdown.md) là danh sách đầy đủ; [NamingConvention](NamingConvention.md) là nguồn tên chung. Tên path đề xuất mới phải ghi “chưa tồn tại”, không giả đã có prefab.

Lượt này không Play/kiểm hồi quy mới, không author Hierarchy/ref hoặc rename gameplay. Unity được xác nhận Edit Mode và scene sạch bằng snapshot mới. Hai file code core local từ đợt trước đã backup/hash/diff và giữ nguyên, chưa commit. Không làm tiếp phần này cho tới lượt được giao lại.

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

Script Unity chỉ dùng cho logic/chức năng: controller, interaction, validator, state/data/event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không tự dựng cấu trúc gameplay cố định.

GameObject, Hierarchy, parent/child, Transform, Prefab, Add/Remove Component, gắn script, serialized reference, Inspector, UnityEvent/Button OnClick, Canvas/Panel/Button/Text/Image, Camera, Collider/Rigidbody, Animator, AudioSource, Lighting/Material/Volume phải tạo và cấu hình trực tiếp bằng Unity Editor. Reference thiết kế có trước Play và sản phẩm chỉnh sửa được trong Edit Mode.

Không Editor Script dựng scene/gameplay, runtime bootstrap dựng cả hệ thống, AddComponent/gán reference thiết kế hàng loạt, sinh UI cố định bằng code, YAML editing, reflection/SerializedObject hoặc tool tạm để né thao tác thủ công. Runtime object động thật sự cần thiết, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán chỉ đọc được phép; không dùng ngoại lệ dựng sẵn cả gameplay.

**Blender:** được dùng thao tác thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ và tự động export/xử lý mesh. Sau import Unity, bố trí scene/gameplay, component, collider và reference vẫn cấu hình thủ công.

Nhiệm vụ tài liệu/audio/Blender chỉ áp dụng phần liên quan; không yêu cầu Unity evidence nếu không dùng Unity. Kiểm Play, thoát Play, missing/broken reference theo phạm vi; không nhận screenshot/fixture là gameplay tự nhiên. Lượt tổ chức Issue này không thực hiện bất kỳ migration hoặc đổi tên asset/script thực tế nào.

Chỉ main. Nhận lock file/scene/prefab và ghi phạm vi trên Issue → kiểm git status → pull --ff-only khi tree sạch → làm đúng owner → kiểm thử/đổi tên an toàn → xem diff → stage đúng file/meta → commit → kiểm remote → push main → ghi SHA/evidence và bàn giao. Remote không fast-forward: giữ dữ liệu, phối hợp Trug-Kin; không reset/clean/restore gây mất dữ liệu, không force push/branch phụ. Không hai người sửa cùng scene/prefab. Chỉ N1 tích hợp Investigation.unity và cấu hình build/ProjectSettings theo phạm vi đã duyệt.
