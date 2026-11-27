# Vai trò và ownership

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

| Người | GitHub | Vai trò | Ownership |
|---|---|---|---|
| 1 | Trug-Kin | Technical Lead & Gameplay Programmer | Gameplay/contracts/scripts/tests/catalog/scene tích hợp, review và tích hợp cuối |
| 2 | MeDoon33 | UI/UX, Narrative & Audio Designer | UI prefab/nội dung/font-icon hợp lệ/Audio-Mixer/UserGuide |
| 3 | anvodangiu | Environment & 3D Artist | Art/Materials/Animations/prefab art/scene môi trường/visual |

Phân công này thay mọi phân công cũ. N2 không sửa grader/validator/gameplay chung; N3 không đổi tình tiết/vị trí evidence ý nghĩa/điều kiện gameplay. Một file/scene/prefab và meta chỉ một chủ sửa tại một thời điểm. N1 sở hữu duy nhất scene tích hợp, nhận prefab từ N2/N3. Chuyển lock phải ghi Issue/file/người giao-nhận/thời gian/commit.

## Đường dẫn thực tế trước migration
N1: Assets/PreviewLocal/{Investigation37,Prototype37,FunctionalIntegration,FunctionalMechanism}/Runtime; Assets/Scripts/InvestigationV36R107; Assets/ConRoi/Modules/Gameplay; Assets/Tests; scene Assets/PreviewLocal/CON_ROI_PREVIEW_LOCAL.unity.
N2: Assets/ConRoiGame/Audio; UI hiện đang trong scene chung nên chỉ gửi prefab/patch cho N1, chưa tự sửa scene. Prefab UI riêng chưa có đầy đủ, không bịa đường dẫn.
N3: Assets/Art/Assets/Model/Assets/Blender và prefab art; không source/validator/placement ý nghĩa.
Docs: GameDesign N2 biên tập theo GDD, Technical N1, ArtDirection N3 trừ Audio/UI của N2, Production N1, UserGuide N2. Packages/ProjectSettings đóng băng; N1 điều phối quyết định riêng. _Game là đích, không giả đã move. Source/meta cùng owner.
