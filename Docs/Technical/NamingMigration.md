## Nhóm #16 hiện hành — menu và namespace boundary

13 menu N1 đã hợp nhất dưới CON RỐI; năm caller menu cũ bị lệch registration đã sửa bằng InvestigationEditorMenus. Không rename asset/GO/type/field trong nhóm này: .meta/GUID/fileID/serialized identity và EditorWindow API giữ nguyên. Namespace EditorChecks/Development.Testing là tên chức năng; namespace92 runtime không thuộc group menu và chưa được nhận PASS. Mapping đủ đường dẫn/target, lý do tương thích và bàn giao Issue27/29/32/44/57/58/72 xem [NamingFindings](NamingFindings.md#16--nhóm-menu-editorcaller-đã-triển-khai). Runtime15 đã được nghiệm thu ở main c6a011d; ghi nhận Player bị chặn bên dưới chỉ là lịch sử. Chỉ đóng16 sau PR/gate/hậu kiểm, không đóng thay các Issue owner.

Path runtime thực tế sau15: GameplayConfiguration → Assets/_Game/Scripts/Gameplay/GameplayConfiguration.cs; InvestigationData → Assets/_Game/Scripts/Investigation/Runtime/InvestigationData.cs; ActorPresentation → Assets/_Game/Scripts/Gameplay/ActorPresentation.cs; MechanismView → Assets/_Game/Scripts/UI/MechanismView.cs. Meta/GUID giữ nguyên từ các path PreviewLocal trong bảng lịch sử. Không thêm serialized field migration mới trong16.

---

# Mapping chuẩn hóa tên hiện hành

Đổi asset bằng Unity Project Window, giữ nguyên .meta/GUID. Mapping là tham chiếu migration; tên cũ trong bảng không phải tên production mới.

| Tên cũ | Tên mới thực tế | Nhóm |
|---|---|---|
| `Assets/PreviewLocal/Prototype37/Runtime/Prototype37Dossier.cs` | `Assets/_Game/Scripts/Investigation/Runtime/InvestigationDossier.cs` | investigation-domain |
| `Assets/PreviewLocal/Prototype37/Runtime/Prototype37Serializer.cs` | `Assets/_Game/Scripts/Investigation/Runtime/InvestigationSerializer.cs` | investigation-domain |
| `Assets/PreviewLocal/Prototype37/Runtime/Prototype37PlayAdapter.cs` | `Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs` | investigation-domain |
| `Assets/PreviewLocal/Prototype37/Runtime/Prototype37ProfileStore.cs` | `Assets/_Game/Scripts/Investigation/Runtime/InvestigationProfileStore.cs` | investigation-domain |
| `Assets/PreviewLocal/Prototype37/Runtime/Prototype37Mechanism.cs` | `Assets/_Game/Scripts/Investigation/Runtime/MechanismSimulation.cs` | investigation-domain |
| `Assets/PreviewLocal/Prototype37/Runtime/FullInvestigationPrototype37Bridge.cs` | `Assets/_Game/Scripts/Investigation/Runtime/InvestigationModelBridge.cs` | investigation-domain |
| `Assets/PreviewLocal/Prototype37/Resources/Prototype37Definition.json` | `Assets/_Game/Scripts/Investigation/Resources/MechanismScenarioCatalog.json` | investigation-domain |
| `Assets/ConRoi/Modules/Gameplay/Testing/FullCasePlayHost.cs` | `Assets/_Game/Scripts/Gameplay/GameplaySessionHost.cs` | core-interaction |
| `Assets/ConRoi/Modules/Gameplay/Testing/FullCasePlayTarget.cs` | `Assets/_Game/Scripts/Gameplay/InteractionTarget.cs` | core-interaction |
| `Assets/PreviewLocal/PreviewLocalConfiguration.cs` | `Assets/PreviewLocal/GameplayConfiguration.cs` | presentation |
| `Assets/PreviewLocal/PreviewLocalData.cs` | `Assets/PreviewLocal/InvestigationData.cs` | presentation |
| `Assets/PreviewLocal/PreviewLocalMechanismView.cs` | `Assets/PreviewLocal/MechanismView.cs` | presentation |
| `Assets/PreviewLocal/PreviewLocalActorPresentation.cs` | `Assets/PreviewLocal/ActorPresentation.cs` | presentation |
| `Assets/_Game/Scripts/Investigation/Editor/PreviewPrototype37Checks.cs` | `Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs` | editor-validation |
| `Assets/_Game/Scripts/Investigation/Editor/Prototype37FollowupChecks.cs` | `Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs` | editor-validation |
| `Assets/_Game/Scripts/Investigation/Editor/Prototype37RamDiagnostics.cs` | `Assets/_Game/Scripts/Investigation/Editor/InvestigationRamDiagnostics.cs` | editor-validation |
| `Assets/_Game/Scripts/Investigation/Editor/Prototype37Sweep108.cs` | `Assets/_Game/Scripts/Investigation/Editor/MechanismConfigurationSweep.cs` | editor-validation |
| `Assets/_Game/Scripts/Investigation/Tests/Editor/ConRoi.PreviewLocal.Prototype37.RamTests.asmdef` | `Assets/_Game/Scripts/Investigation/Tests/Editor/ConRoi.Tests.InvestigationRam.Editor.asmdef` | editor-validation |
| `Assets/_Game/Scripts/Investigation/Tests/Editor/Prototype37RamTests.cs` | `Assets/_Game/Scripts/Investigation/Tests/Editor/InvestigationRamTests.cs` | editor-validation |

Namespace: ConRoi.Investigation cho nhóm model/serializer/adapter; ConRoi.Core cho host/configuration; ConRoi.Interaction cho target/action; ConRoi.UI cho MechanismView; ConRoi.Dialogue cho ActorPresentation; ConRoi.Minigames cho T4/T5. Test assembly ConRoi.Tests.InvestigationRam.Editor giới hạn Editor.

Hierarchy đã đổi trực tiếp: Presenter tạm → EndingNotice, Text con → EndingStatusText, Reticle_LOCAL → InteractionReticle. Chỉ 5/54.820 document scene đổi: 3 m_Name và 2 m_Text; fileID, Transform, active, layer, tag, collider và reference nguyên. Bốn caller của reticle đổi đồng bộ.

Nhãn hiển thị chuyển sang chưa nghiệm thu, giữ cờ review, rubric, điều kiện ending và schema. Field `testOnly`/property `TestOnly`, profile key, evidence root và MovedFrom có thể giữ tên tương thích; không dùng đổi nhãn để mở kiểm định.

Nhóm namespace ConRoi.Investigation.V36.R107 → ConRoi.Investigation.Runtime và folder Investigation/World: mới backup/chuẩn bị 92 file, **NOT RUN, chưa áp dụng**, do kiểm định native hiện bị chặn. Cấu trúc Assets/Scripts/InvestigationV36R107 và Assets/PreviewLocal còn thực tế, không gọi chuẩn hóa toàn diện PASS.
