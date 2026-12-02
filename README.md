# CON RỐI — Unity development baseline

First-person detective/puzzle adventure tại Đà Lạt,Unity **6000.6.2f1**,URP. Đây là baseline phát triển nhóm,chưa production/release-ready. GDDv3.7 giữ canon;chuỗiD và ending **chưa nghiệm thu nội dung**.

## Clone và mở project

1. Dùng Git và Git LFS hiện có:`git clone --branch main https://github.com/Trug-Kin/Game.git`.
2. Trong checkout:`git lfs pull`;không skipLFS hoặc copy Library/asset từ máy khác để chữa thiếu dependency.
3. Mở folder checkout bằng UnityHub/Unity6000.6.2f1;đợi UPMresolve packages và asset import. Không đổi Unity/package/pipeline.
4. Trong Project Window mở **Assets/_Game/Scenes/Investigation.unity**,GUID`9f6a9df69d947fc41b9511f7e89be802`,rồi Play. Đây là scene phát triển chính.

Source-art Model.blend và snapshotr92/audio/shader legacy chưa rõ quyền không thuộc phạm vi baseline,không phải prerequisite để mở Investigation. Chúng vẫn được bảo toàn local/source;không cần cài Blender để import baseline hiện hành. ConRoi_Chinh là scene khác,giữ lại làm integration history,không phải entry thay thế cho scene chính.

## Phạm vi hiện hành

T4/T5/interaction/controller/camera/phone/pause có kiểm chức năng theo Handoff. Runtime/Editor separation,manual authoring,naming,art/audio/UI polish và các minigame còn thiếu tiếp tục qua112Issue. Có view phụ thuộcEditor;EditorPASS/buildPASS không thay Player hoặc nội dungPASS. SaveLoad profile đĩa khóa;IO-OPEN-01OPEN;không đổi grader/rubric/IDs/flags.

## Nhóm và quy trình

- Trug-Kin:Technical/Gameplay/Integration;NEXTUP#105/#2/#13;chỉ N1 tích hợp scene chính.
- MeDoon33:UIUX/Narrative/Audio;NEXTUP#4/#9/#7;#7chờ draft#4.
- anvodangiu:Environment/3D;NEXTUP#12/#10/#33;#33phối hợp#13.

Main duy nhất,ownership/lockscene-prefab,tree sạch mới pull --ff-only,kiểmUnity/diff/.meta trước commit/push,ghiSHAIssue. Không branch phụ/force/reset bỏ công việc. [CONTRIBUTING](CONTRIBUTING.md) và mọi Issue/template có quy trình bắt buộc:script Unity chỉ logic/chức năng,cấu trúc cố định dựng thủ công trong Editor;Blender Python/procedural/GeometryNodes/AI/export được phép.

## License và attribution

[AssetLicenseManifest](Docs/Production/AssetLicenseManifest.md) mô tả quyền theo nhóm,không cấp CC0/MIT cho toàn game. [Geographic source/database offer](Source/Geography/README.md) và [machine-readable manifest](Source/Geography/DatabaseManifest.json) cung cấp dữ liệu thực tế/modified layouts cùng license. © OpenStreetMap contributors,ODbL1.0. Copernicus GLO30 giữ license riêng:

> produced using Copernicus WorldDEM-30 © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

> The organisations in charge of the Copernicus programme by law or by delegation do not incur any liability for any use of the Copernicus WorldDEM-30.

Không official endorsement;người phân phối tiếp giữ nghĩa vụ licenceArticle6. DOI:https://doi.org/10.5270/ESA-c5d3d65 . Không publish raw reference photos/Library/cache/backup/profile/private evidence.

Trạng thái xác minh/commit/clone:[Handoff](Docs/Production/Handoff.md). Các giới hạn:[KnownIssues](Docs/Technical/KnownIssues.md).
