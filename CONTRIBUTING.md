# Quy trình đóng góp CON RỐI

Đọc [NEXT UP](Docs/Production/NextUp.md), [TaskBreakdown](Docs/Production/TaskBreakdown.md), [ownership](Docs/Production/TeamRoles.md) và **[NamingConvention](Docs/Technical/NamingConvention.md)** trước nhận Issue. Mỗi Issue phải có owner/thứ tự/priority/milestone, hard-soft-parallel, file/scene/prefab thật, sản phẩm, naming áp dụng riêng và nghiệm thu. Không để toàn bộ rename cho N1.

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

Script Unity chỉ dùng cho logic/chức năng: controller, interaction, validator, state/data/event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không tự dựng cấu trúc gameplay cố định.

GameObject, Hierarchy, parent/child, Transform, Prefab, Add/Remove Component, gắn script, serialized reference, Inspector, UnityEvent/Button OnClick, Canvas/Panel/Button/Text/Image, Camera, Collider/Rigidbody, Animator, AudioSource, Lighting/Material/Volume phải tạo và cấu hình trực tiếp bằng Unity Editor. Reference thiết kế có trước Play và sản phẩm chỉnh sửa được trong Edit Mode.

Không Editor Script dựng scene/gameplay, runtime bootstrap dựng cả hệ thống, AddComponent/gán reference thiết kế hàng loạt, sinh UI cố định bằng code, YAML editing, reflection/SerializedObject hoặc tool tạm để né thao tác thủ công. Runtime object động thật sự cần thiết, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán chỉ đọc được phép; không dùng ngoại lệ dựng sẵn cả gameplay.

**Blender:** được dùng thao tác thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ và tự động export/xử lý mesh. Sau import Unity, bố trí scene/gameplay, component, collider và reference vẫn cấu hình thủ công.

Nhiệm vụ tài liệu/audio/Blender chỉ áp dụng phần liên quan; không yêu cầu Unity evidence nếu không dùng Unity. Kiểm Play, thoát Play, missing/broken reference theo phạm vi; không nhận screenshot/fixture là gameplay tự nhiên. Lượt tổ chức Issue này không thực hiện bất kỳ migration hoặc đổi tên asset/script thực tế nào.

## Git workflow

Chỉ main. Nhận lock file/scene/prefab và ghi phạm vi trên Issue → kiểm git status → pull --ff-only khi tree sạch → làm đúng owner → kiểm thử/đổi tên an toàn → xem diff → stage đúng file/meta → commit → kiểm remote → push main → ghi SHA/evidence và bàn giao. Remote không fast-forward: giữ dữ liệu, phối hợp Trug-Kin; không reset/clean/restore gây mất dữ liệu, không force push/branch phụ. Không hai người sửa cùng scene/prefab. Chỉ N1 tích hợp Investigation.unity và cấu hình build/ProjectSettings theo phạm vi đã duyệt.

GDD v3.7 là canon; proposal chưa duyệt không triển khai. Giữ Unity6000.6.2f1/URP, GUID/.meta/fileID, schema, evidence/observation ID, rubric và điều kiện chấm. Giữ T5.fabric, T5.shoe, T9.return, R03R12, R-03/R-12; T9 đúng tám tình huống, T10 chỉ ghi chú; không tự cấp observation hoặc mở gate23/108. D/ending chưa nghiệm thu, reviewed/fallChainReviewed không bật. IO-OPEN-01 OPEN; Save/Load profile đĩa khóa. Không đổi package/pipeline, không bypass Windows Application Control, không phát sinh phí LFS; Budget$0/Usage blocked giữ nguyên.
