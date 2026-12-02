# Mapping tên và migration

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

| Cũ thật | Đích đề xuất | Ràng buộc | Trạng thái |
|---|---|---|---|
| Assets/PreviewLocal/CON_ROI_PREVIEW_LOCAL.unity | Assets/_Game/Scenes/Investigation.unity | GUID/meta nguyên; 4 caller path cập nhật, không đổi ProjectSettings | PASS |
| Investigation37/Runtime/PreviewT4RepairMatch37.cs | _Game/Scripts/Minigames/Runtime/PuppetComparison.cs | Class/file và ConRoi.Minigames; MovedFrom; MonoScriptGUID giữ | PASS |
| Investigation37/Runtime/PreviewT5PhysicalMatch37.cs | _Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs | Hai state/ID giữ; kiểm native mới; Editor boundary còn debt | PASS trong scope rename |
| MechanismSimulation.cs | _Game/Scripts/Minigames/MechanismSimulation.cs | API/kernel khóa, facade/contracts trước rename | BLOCKED |
| InvestigationPresentationAdapter.cs | Chuyển từng view | Reflection type/test/bridge; cần typedboundary | BLOCKED |
| FullCaseHost/Target và sessionpartials | _Game/Scripts/Core/Interaction/Investigation | Shared private state/Editor dependencies | BLOCKED |
| Canvas_PREVIEW_1920x1080 | UI/GameCanvas | Đổi Name Inspector, mọi ref/Transform giữ | PASS |
| T4_Panel/T5_Panel | Giữ tên hiện có | Hai panel uGUI đang hoạt động; chưa đổi tên panel | NOT RUN |
| Art/Environment,Model,Blender | _Game/Art hoặc ThirdParty theo nguồn | License/GUIDclosure/Resources/caller/LFS | BLOCKED |
| Testassembly Editor | Assets/Tests/EditMode/PlayMode | asmdef/ref/GUID, fixture tách gameplay | NOT RUN |

Đã hoàn tất ba nhóm T4/T5, scene/Hierarchy và presentation giới hạn; chưa hoàn tất toàn project. Mỗi nhóm: backup bytes/meta+hash; caller/Resources.Load/Addressable nếu có/reflection/type/asmdef/serialized refs/UnityEvent/ScriptableObject audit; Project window thao tác; class+filename đồng bộ; compile/Console/30-15-4-16/nativeUI/Inspector/override/layer30; diff và GUID. Không replace-all toàn repo, không tạo folder rỗng. _Game hiện có Scenes/Investigation và Scripts/Minigames/Runtime; chưa chuyển Art/Audio/Player/Interaction/Phone/Ending. Giữ legacy dependency dưới debt/Issue thay xóa tên.

Mapping Hierarchy thực tế: Gameplay → GameplaySystems; T5_PhysicalMatch → PhysicalEvidenceComparison; Canvas_PREVIEW_1920x1080 → GameCanvas; TestOnly warning → DevelopmentNotice. Không đổi parent/Transform/layer/tag/collider/ref. UI Save/Load/Debug sidebar inactive qua Inspector; IMGUI RAM controls còn debt.
