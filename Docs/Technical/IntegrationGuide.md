# Quy trình tích hợp và đổi tên theo owner

Đợt này chỉ tổ chức Issue; component contract đầy đủ vẫn thuộc #13, không tự gọi đã READY tích hợp. Đọc [ownership](../Production/TeamRoles.md), [NamingConvention](NamingConvention.md), [dependency](../Production/TaskDependencies.md).

| Chuỗi bàn giao | Người giao → nhận | Điều kiện |
|---|---|---|
| Component contract → UI prefab → logic | N1 #13 → N2 UI Issue → N1 | Class/path/GO/field bắt buộc-tùy chọn, callbacks/UnityEvent, modal/cursor/input, dữ liệu và version/SHA phải rõ |
| Evidence contract → art prefab → inspection UI → gameplay | N1 #18/#13 → N3 #33/#56–64 → N2 #24/#27 → N1 #71/#75 | Giữ ID/GUID/fileID/layer30, đặc điểm phi màu và vị trí evidence; không lấy asset đẹp thay validator |
| Map → gameplay → ambience | N3 #54/#86–93 → N1 #83 → N2 #43/#45 | Scope scene/spawn/collision và điểm tương tác được N1 duyệt; art draft có thể làm trước loop xưởng |
| Cue sheet → audio asset/mixer → trigger | N2 #32/#42–44 → N1 integration | Clip/source/license/timing/loop/spatial/mixer/stop-pause rõ; không coi Mixer đề xuất đã có |

Ví dụ naming hiện hữu: PhysicalEvidenceComparison có Panel/Help/Result và sáu Button; object vẫn T5_Panel/T5_Mode/T5_Pick/T5_Turn/T5_Zoom/T5_Place/T5_Close. N2#27 chịu tên panel/button; N1#75 giữ field/callback/reference trong scene và N1#13 chốt migration nếu đổi field. N3#57/#58 giữ prefab vải/giày. T5.fabric/T5.shoe/R03R12 không đổi. Đây là phân công tương lai, không phải ghi nhận đã rename.

Mỗi sản phẩm: file thực + owner + GUID/meta + dependencies + tên cũ→mới + version/SHA + reference/UnityEvent đã cấu hình thủ công + cách kiểm + giới hạn/NOT RUN + người nhận. Thiếu field/callback hoặc source/ID thì ghi WAITING đầu ra cụ thể; không yêu cầu chờ toàn game.

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

Script Unity chỉ dùng cho logic/chức năng: controller, interaction, validator, state/data/event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không tự dựng cấu trúc gameplay cố định.

GameObject, Hierarchy, parent/child, Transform, Prefab, Add/Remove Component, gắn script, serialized reference, Inspector, UnityEvent/Button OnClick, Canvas/Panel/Button/Text/Image, Camera, Collider/Rigidbody, Animator, AudioSource, Lighting/Material/Volume phải tạo và cấu hình trực tiếp bằng Unity Editor. Reference thiết kế có trước Play và sản phẩm chỉnh sửa được trong Edit Mode.

Không Editor Script dựng scene/gameplay, runtime bootstrap dựng cả hệ thống, AddComponent/gán reference thiết kế hàng loạt, sinh UI cố định bằng code, YAML editing, reflection/SerializedObject hoặc tool tạm để né thao tác thủ công. Runtime object động thật sự cần thiết, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán chỉ đọc được phép; không dùng ngoại lệ dựng sẵn cả gameplay.

**Blender:** được dùng thao tác thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ và tự động export/xử lý mesh. Sau import Unity, bố trí scene/gameplay, component, collider và reference vẫn cấu hình thủ công.

Nhiệm vụ tài liệu/audio/Blender chỉ áp dụng phần liên quan; không yêu cầu Unity evidence nếu không dùng Unity. Kiểm Play, thoát Play, missing/broken reference theo phạm vi; không nhận screenshot/fixture là gameplay tự nhiên. Lượt tổ chức Issue này không thực hiện bất kỳ migration hoặc đổi tên asset/script thực tế nào.

Main ổn định; branch theo Issue (`feature/<issue-number>-<functional-name>`, `fix/<issue-number>-<functional-name>`, `docs/<issue-number>-<functional-name>`). Nhận ownership/lock có path, owner, SHA nền, phạm vi và điều kiện bàn giao; tree sạch mới cập nhật main bằng `pull --ff-only`, sau đó tạo branch. Kiểm thử, stage đúng file/.meta, xem staged diff, commit/push branch và mở PR; Trug-Kin kiểm soát merge: PR thành viên cần Trug-Kin review/Approve; PR của Trug-Kin được tự merge sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần approval của người khác, PR thành viên phải được Trug-Kin duyệt lại khi diff thay đổi, giải quyết conversation/conflict, kiểm bản tích hợp trước merge và kiểm lại main sau merge. Không push trực tiếp main, force push, rewrite lịch sử, bypass Quality Gate hay xóa main; không reset/clean/restore làm mất local. Không hai người sửa cùng scene/prefab; N1 tích hợp Investigation.unity. Giữ naming, Unity authoring thủ công và ngoại lệ Blender Python/procedural/Geometry Nodes/AI. Chi tiết tại [GitWorkflow](https://github.com/Trug-Kin/Game/blob/main/Docs/Production/GitWorkflow.md).

GDD v3.7 là canon; proposal chưa duyệt không triển khai. Giữ Unity6000.6.2f1/URP, GUID/.meta/fileID, schema, evidence/observation ID, rubric và điều kiện chấm. Giữ T5.fabric, T5.shoe, T9.return, R03R12, R-03/R-12; T9 đúng tám tình huống, T10 chỉ ghi chú; không tự cấp observation hoặc mở gate23/108. D/ending chưa nghiệm thu, reviewed/fallChainReviewed không bật. IO-OPEN-01 OPEN; Save/Load profile đĩa khóa. Không đổi package/pipeline, không bypass Windows Application Control, không phát sinh phí LFS; Budget$0/Usage blocked giữ nguyên.

## Kiểm tích hợp branch/PR

Đọc [GitWorkflow](../Production/GitWorkflow.md) để cập nhật main, tạo branch, review và cài SmartMerge đúng Unity6000.6.2f1. Lock scene/prefab bằng path/owner/SHA nền/phạm vi/điều kiện bàn giao. Kiểm bản tích hợp trước merge và kiểm main sau merge; Actions không thay compile/Inspector/UnityEvent/reference/gameplay. Giữ LFS và metadata, không sửa ProjectSettings/Packages trong chuyển đổi.
