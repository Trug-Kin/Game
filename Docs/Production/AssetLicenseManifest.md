# Asset License Manifest — development baseline

## Phạm vi và xác nhận chủ dự án

Chủ dự án xác nhận: **“Model.blend là model map đầu tiên được Codex hỗ trợ tạo dựa trên hình ảnh tham khảo thực tế tại Đà Lạt.”** Ghi nhận là project-authored/AI-assisted theo đúng lời chủ;không tự gán CC0/MIT cho toàn file hoặc mọi input.10script procedural nhúng,không linked library/texture ảnh/packed resource ngoài là bằng chứng kỹ thuật đã có. Dừng truy tác giả từng mesh/object/script/chỉnh tay.

Chủ đã duyệt Public/source code/story/answers/history,phi thương mại,học tập/nghiên cứu/chia sẻ. Phi thương mại không miễn nghĩa vụ third-party license. Rà theo nhóm cần cho baseline,không audit lại hàng nghìn mesh. Dữ liệu nguồn/backup được giữ nguyên.

| Nhóm | Nguồn / quyền dùng và chia sẻ / phạm vi | Trạng thái phạm vi phát hành |
|---|---|---|
| Project C#/assembly/docs/UI logic | Source project/nhóm với Codex hỗ trợ;chủ duyệt public source. Không cấp MIT/CC0 cho toàn repo. Legacy naming/manual-authoring debt không bị che giấu | CLEARED theo quyền công bố của chủ |
| Model đầu tiên và art procedural phát triển từ project | Xác nhận Model ở trên + creator/export recipes đã lưu,ASSET_SOURCES dự án/R104 ghi map/nhà/cơ cấu/vật chứng tự dựng. Thông tin provenance giữ theo nhóm;không tuyên bố mọi input CC0. Model.blend là source art dùng trực tiếp ở snapshotr92,không phải dependency serialized của Investigation/ConRoi_Chinh | CLEARED project publication theo xác nhận/phạm vi nguồn;Model.blend giữ local ngoài baseline để tránh dependency Blender không cần thiết |
| Environment địa lý/mesh dẫn xuất | OSMODbL1.0 và CopernicusGLO30-F riêng biệt;processor→Blender→FBX đã truy,mọi thay đổi published geometry/layout đi kèm bản database máy đọc được. Project procedural/art độc lập giữ quyền riêng | CLEARED có nghĩa vụ;source offer thực tế ở Source/Geography,hiệu lực khi publish cùng game |
| Quaternius character payload đã có ledger | Quaternius Ultimate Animated Characters/CC0;license đi kèm Assets/PreviewLocal/Characters/LICENSE_CC0.txt và provenance đã lưu. Không mở rộng CC0 sang toàn thư mục mixed hoặc art khác | CLEARED đúng payload/derivative đã map |
| Procedural textures/foley có recipe | 13SlopeR25PNG noise/Pillow;13WAV gốc Tone8/LakeR37seed37/JourneyV40seed40;recipe/hash đã đối chiếu đợt trước. Không dùng sample/ảnh chưa rõ nguồn để thay | CLEARED theo nguồn project |
|188shader source-mapped | Project compiler/template và ambient/cavity/reflection changes có nguồn;URP/Core17.6.0 includes/UsePass là dependency Unity Companion,không copyPackageCache | CLEARED,không audit lại188 |
|7shader cần baseline trước thiếu source | Bốn implementation chức năng mới cho world text/limewash/surface/park;ba route shader tái dùng body/template **đã cleared** Surface156/110,với road blend/shadow implementation mới. Giữ GUID/.meta/property/material contract;không sao chép shader chưa rõ rồi đổi tên. Source diff/compile/screenshots/regression lưu ở evidence lượt ship | CLEARED nguồn code mới/project source đã đối chiếu,nghiệm thu kỹ thuật theo Handoff |
|4shader legacy không cần baseline | ReadableUI,LocalTerrainDetail,WorldMist,Terrain176Shadow còn giữ local. Không tự gán nguồn hoặc xóa. Material/scene serialized phụ thuộc trực tiếp cũng giữ ngoài commit để không để reference mới bị thiếu | EXCLUDED khỏi phát hành;UNKNOWN quyền gốc,không phải infringement |
|5WAV V39_Step/V39_Wire/PaperRustle/ParcelCloth/Watering | Chưa generator/license matching;3scene đã kiểm chỉr92 dùng trực tiếp. Không cần thay audio toàn game để phát hành Editor baseline. Giữ local nguyên hash;không publish file chưa rõ quyền. #9có phương án tự thu/synthesis khi cần khôi phục nội dung legacy | EXCLUDED khỏi baseline;UNKNOWN nguồn |
|Unity packages | Registry/builtin manifest+lock đúng6000.6.2f1;URP/Core17.6.0,UnityCompanion và license tương ứng. Phân phối manifest/lock,khôngLibrary/PackageCache. Runtime resolve qua UPM | CLEARED quy trình setup package;clone/import là phép kiểm cuối |
|Reference photos / fonts / cache | Ảnh Đà Lạt dùng tham khảo bố cục,không pack/import làm texture theo policy. Không publish thư viện ảnh nguồn. Không copy font hệ thống;glyph/material/source output theo hồ sơ hiện có. Cache/log/backup/profile/build/private evidence không phải baseline | EXCLUDED các nguồn/cache/backup không cần phân phối |

## Source offer và attribution áp dụng

**© OpenStreetMap contributors**,ODbL1.0:https://www.openstreetmap.org/copyright . [Source/Geography](../../Source/Geography/README.md) chứa input OSM7.079.729byte,DEM40.056.051byte,full license gốc và DatabaseManifest.json liệt kê toàn bộ editable mesh/FBX/scene-prefab placement trong database được phát hành. Chọn ODbL4.6(a):cung cấp toàn database hiện hành,bao gồm modifications trực tiếp trong files public,máy đọc được/miễn phí qua clone+LFS;không chỉ hứa link tới file trên máy hoặc XML gốc. Offer có hiệu lực khi commit game thực sự được publish. ODbL chỉ áp database địa lý/quyền database và các phần dẫn xuất tương ứng,không áp cho code/story/audio/art độc lập/Unitypackage.

Copernicus GLO30-F,tileversion01,access2026-10-11. Raw input notice:

> © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

Modified product notice:

> produced using Copernicus WorldDEM-30 © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

> The organisations in charge of the Copernicus programme by law or by delegation do not incur any liability for any use of the Copernicus WorldDEM-30.

Không có official endorsement. Subsequent redistributors phải giữ nghĩa vụArticle6cùng attribution/no-endorsement/liability/transfer of obligations. DOI:https://doi.org/10.5270/ESA-c5d3d65 . Full licence ở Source/Geography/Licenses/CopernicusDEM.pdf,phần **GLO30-F Full,Free&Open**;không lấy điều kiện GLO90/restricted datasets khác áp sangGLO30. Không tuyên bố DEM public domain/CC0.

## Danh sách loại khỏi commit,không xóa local

- `Assets/Art/Environment/JourneyV41/PaperRustle.wav`: Unknown audio provenance; preserved local, not baseline dependency
- `Assets/Art/Environment/JourneyV41/ParcelCloth.wav`: Unknown audio provenance; preserved local, not baseline dependency
- `Assets/Art/Environment/JourneyV41/Watering.wav`: Unknown audio provenance; preserved local, not baseline dependency
- `Assets/Art/Environment/JourneyV48/IntegrationR30/Pipeline.asset`: References excluded local legacy/source asset Assets/Art/Environment/JourneyV48/IntegrationR30/Renderer.asset
- `Assets/Art/Environment/JourneyV48/IntegrationR30/Renderer.asset`: References excluded local legacy/source asset Assets/Art/Environment/JourneyV48/SceneryR22/WorldMist.shader
- `Assets/Art/Environment/JourneyV48/RouteGroundR55/LocalTerrainDetail.shader`: Source art or legacy shader not required by baseline; preserved local. Model owner origin recorded, no Blender import prerequisite in baseline.
- `Assets/Art/Environment/JourneyV48/SceneryR22/Pipeline.asset`: References excluded local legacy/source asset Assets/Art/Environment/JourneyV48/SceneryR22/Renderer.asset
- `Assets/Art/Environment/JourneyV48/SceneryR22/Renderer.asset`: References excluded local legacy/source asset Assets/Art/Environment/JourneyV48/SceneryR22/WorldMist.shader
- `Assets/Art/Environment/JourneyV48/SceneryR22/WorldMist.shader`: Source art or legacy shader not required by baseline; preserved local. Model owner origin recorded, no Blender import prerequisite in baseline.
- `Assets/Art/Environment/JourneyV48/ShadowR78/Terrain176Shadow.shader`: Source art or legacy shader not required by baseline; preserved local. Model owner origin recorded, no Blender import prerequisite in baseline.
- `Assets/Art/Models/Model.blend`: Source art or legacy shader not required by baseline; preserved local. Model owner origin recorded, no Blender import prerequisite in baseline.
- `Assets/Art/UI/R23/ReadableUI.mat`: References excluded local legacy/source asset Assets/Art/UI/R23/ReadableUI.shader
- `Assets/Art/UI/R23/ReadableUI.shader`: Source art or legacy shader not required by baseline; preserved local. Model owner origin recorded, no Blender import prerequisite in baseline.
- `Assets/ConRoiGame/Audio/V39_Step.wav`: Unknown audio provenance; preserved local, not baseline dependency
- `Assets/ConRoiGame/Audio/V39_Wire.wav`: Unknown audio provenance; preserved local, not baseline dependency
- `Assets/Scenes/JourneyPresentation_v48_r92.unity`: References excluded local legacy/source asset Assets/Art/Environment/JourneyV48/IntegrationR30/Pipeline.asset

Giữ ownership #12anvodangiu;#9MeDoon33 xử lý foley/audio polish;Trug-Kin tích hợp. Nâng chất lượng không phải gate phát hành baseline. File meta/guid cần thiết được giữ;không ghi public quyền không có.

## Sửa dependency render phát hiện từ clone sạch

Pipeline SceneryR22 là dependency đang dùng của GraphicsSettings và Quality PC, không phải legacy. Bổ sung Pipeline.asset/Renderer.asset cùng .meta nguyên byte/GUID; không đổi ProjectSettings hay cấu hình render. WorldMist.shader được viết mới từ hợp đồng tham số của RendererFeature: reconstruct depth, mật độ theo corridor, màu ngày/đêm, debug depth. Shader cũ bảo toàn local evidence, không phát hành. Không coi ba shader legacy khác hoặc năm WAV đã được clearance.
