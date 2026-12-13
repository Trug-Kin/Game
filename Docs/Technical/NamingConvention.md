## UNITY EDITOR FIRST / SCRIPT LOGIC ONLY — 09/12/2026

Quy định chung cho cả ba owner tại [IntegrationGuide](IntegrationGuide.md#unity-editor-first--script-logic-only--quy-định-hiện-hành-09122026). Tên Transform/Anchor phải nói rõ chức năng thật; không tạo Empty/Transform mirror/pivot vô ích chỉ để đạt naming hoặc né Inspector. Chỉ dùng Transform khi runtime cần; pose/layout/placement ban đầu cố định author bằng GUI, không Awake/Start/OnEnable/OnValidate tự cấu hình. Giữ Transform bắt buộc, Anchor hữu ích, field identity/contract13/18 và dữ liệu đã nghiệm thu; không xóa serialized fields hoặc đổi namespace để che builder. Tên đẹp, scene tồn tại hoặc resave không thành manual proof. Mapping rename đi kèm caller/GUID/meta/fileID/ref/UnityEvent và GUI evidence khi đổi cấu trúc; logic-only không phải chụp ảnh authoring giả.

# Quy chuẩn đặt tên CON RỐI

Nguồn chung cho cả ba thành viên từ đợt tổ chức Issue 03/12/2026. Chỉ quy định công việc tương lai; lượt này không đổi tên asset, script, Hierarchy hoặc reference thực tế. Quy chuẩn mới không hồi tố #105 thành naming/manual-authoring toàn diện PASS.

## Nguyên tắc và phạm vi

Tên production mô tả chức năng/đối tượng; rà cả tài nguyên cũ được dùng hoặc sửa trong Issue, không chỉ file mới. Kiểm folder/filename, class/interface/namespace/method/field/property/constant/enum/asmdef; scene/GO/Hierarchy/prefab/component/Inspector/reference/UnityEvent; Canvas/Panel/Button/Text/Image; material/shader/texture/mesh/model/Animator/clip; AudioClip/Mixer; ScriptableObject/MenuItem/Tooltip/UI text; tài liệu hiện hành/báo cáo mới/đường dẫn. Không đổi tài nguyên bên thứ ba ngoài quyền quản lý; không sửa log, backup hoặc lịch sử nguồn.

Không dùng T1_…T11_ thay chức năng, PreviewLocal/LocalPreview/LocalTest/PreviewTest/Prototype37/InvestigationV36R107/FullCaseSandbox/Mau_*_TEST_ONLY/TEST ONLY hoặc số checkpoint R107/R92/V39/ngày thử nghiệm, Temp/NewNew/FinalFinal/TestObject/Object001/Cube001 trong tên production không có ý nghĩa thực. Kiểm từng trường hợp; không find-replace mù, không đổi từ Test/Debug/Tests hợp lệ của bộ kiểm/diagnostic.

## C#

Class/enum/method/property/constant: PascalCase; interface: I + PascalCase; private field: camelCase nhất quán, serialized private field dùng [SerializeField] và camelCase; local/parameter: camelCase. File khớp class chính. Không rename chỉ để chuyển tiếng Việt sang Anh khi tên hiện tại đã đúng chức năng.

Namespace theo chức năng: ConRoi.Core, ConRoi.Player, ConRoi.Interaction, ConRoi.Investigation, ConRoi.Evidence, ConRoi.Minigames, ConRoi.Dialogue, ConRoi.UI, ConRoi.Audio, ConRoi.Persistence, ConRoi.Endings; công cụ ConRoi.Editor, test ConRoi.Tests. Đây là đích, không yêu cầu tạo module chưa tồn tại. Không checkpoint/version/ngày trong namespace production. Migration từng nhóm caller; bảo toàn MonoScript GUID và field identity. Field đổi tên phải có migration phù hợp (ví dụ FormerlySerializedAs khi phù hợp), kiểm dữ liệu thật và persistent callback; không thay field bằng regex hàng loạt.

## Unity, art và audio

Scene/GO/prefab theo chức năng hoặc địa điểm: Investigation, Workshop, XuanHuongLake, DaLatNightMarket, MainMenu; Player, GameplaySystems, EvidenceInspectionCamera, WorkshopLighting; WoodenPuppet, RepairWorktable, FabricFragment. Đây là ví dụ, không phải xác nhận asset đã tồn tại. Giữ Investigation và ConRoi_Chinh là hai scene khác nhau.

Material theo vật liệu/biến thể (WoodAged, MetalRusted, ConcreteWet); model/mesh theo đối tượng; animation theo nhân vật/hành động; audio theo nội dung thật (FootstepWood chỉ khi đúng mặt gỗ, PaperRustle, ClothHandling, WorkshopAmbience). Không đổi tên audio để che nguồn chưa rõ hoặc sai chức năng. Không thêm tiền tố loại asset mới trong đợt này; nếu một gói đã thống nhất MAT_/TEX_/PF_/SFX_ thì duy trì nhất quán, không pha quy ước.

Menu chính của công cụ do nhóm sở hữu: **CON RỐI**; menu con theo Development/Validation/Diagnostics khi đúng chức năng. #16 kiểm caller/menu shortcut và công cụ còn dùng, không tự xóa. UI người chơi dùng tiếng Việt tự nhiên, không class/namespace/checkpoint/debug; trạng thái chưa nghiệm thu phải ghi chuyên nghiệp, không được xóa để giả hoàn chỉnh.

## Ví dụ đã thấy trong scene — đề xuất, chưa áp dụng

| Tên hiện tại | Đích đề xuất | Owner / phối hợp |
|---|---|---|
| T5_Panel | PhysicalEvidenceComparisonPanel | N2 #27; N1 tích hợp scene |
| T5_Help / T5_Result | InstructionText / ComparisonResultText | N2 #27 |
| T5_Mode / T5_Pick | ComparisonModeButton / SelectEvidenceButton | N2 #27; kiểm chức năng chọn mẫu |
| T5_Turn / T5_Zoom / T5_Place / T5_Close | RotateEvidenceButton / ZoomEvidenceButton / PlaceEvidenceButton / CloseButton | N2 #27, N1 persistent callbacks |
| PreviewLiveMechanismBinding | InvestigationSessionBinding | N1 #15/#16 sau tách trách nhiệm |
| Mau_fabric_TEST_ONLY / Mau_coat_TEST_ONLY | FabricFragment / CoatCuff | N3 #57, N1 ID/source |
| Mau_shoe_TEST_ONLY / Mau_shoecontrol_TEST_ONLY | WornShoe / ReferenceShoe | N3 #58; phải xác minh vai trò mẫu |
| V39_Step / V39_Wire | Tên theo surface/cơ cấu sau xác minh nguồn | N2 #32/#44; file local ngoài baseline không tự được phép phát hành |

Không lặp tên hệ thống trong mọi object con khi parent đã rõ. Host/Context phải được đánh giá theo trách nhiệm thật; N1 chốt tên field mới và migration, không để N2 sửa validator chỉ để đổi tên UI.

## Bảo toàn ID

T1–T11 được giữ trong GDD, đối chiếu minigame và business ID. **Không đổi T5.fabric, T5.shoe, T9.return, R03R12, R-03, R-12**, evidence/observation ID, schema/rubric/điều kiện chấm, GUID/.meta/fileID/serialized identity. Tests hợp lệ giữ Tests. Không xóa cảnh báo chưa nghiệm thu hoặc thay reviewed/fallChainReviewed.

## Trách nhiệm

N1: code/class/namespace/method/field/property/core component/system, menu/tool kỹ thuật, data/reference và scene tích hợp. N2: UI prefab/Canvas/Panel/Button/Text/Image/icon/font/UI text, audio clip/mixer/cue và tài liệu UI/audio/narrative. N3: model/mesh/texture/material/prefab môi trường/nhân vật/animation/map được giao/Blender object/collection/source art. Tài nguyên chung: một owner đang lock, người còn lại gửi yêu cầu mapping. #16 điều phối cross-module; từng Issue sản xuất vẫn phải tự chuẩn hóa phạm vi của mình.

## Checklist đổi tên an toàn

- [ ] Kiểm kê tên cũ trong phạm vi nhiệm vụ và xác định tên chức năng mới.
- [ ] Kiểm caller/dependency, GUID/.meta; backup/hash trước sửa.
- [ ] Đổi tên asset qua Project Window, GameObject qua Hierarchy; đồng bộ C# file/class nếu cần.
- [ ] Cập nhật namespace/caller và đường dẫn; không find-replace toàn project.
- [ ] Khi đổi serialized field, dùng migration phù hợp và chứng minh dữ liệu Inspector không mất.
- [ ] Kiểm serialized reference, UnityEvent, prefab override; compile, missing script, broken reference.
- [ ] Kiểm gameplay liên quan; quét lại phạm vi và ghi mapping tên cũ → tên mới.

Đổi asset trong Project Window, GO trong Hierarchy; mọi cấu trúc/ref/component/UI phải qua Editor thủ công. Không YAML/reflection/SerializedObject để lách. Không thể đổi an toàn: ghi tên/path/caller/GUID, lý do và Issue owner tiếp nhận; không báo hoàn thành naming phần đó. Issue không có tên cần sửa: ghi “Không phát hiện tên cần sửa” cùng phạm vi đã rà, không ép rename vô ích.

## Nghiệm thu

Mỗi Issue có mục áp dụng riêng: tên cũ đã xác minh hoặc trạng thái chưa có sản phẩm; tên mới là đề xuất cho tới review; owner/phối hợp; mapping trước-sau; reference/UnityEvent/prefab override/compile/missing/broken/gameplay test theo phạm vi. Công việc tài liệu/audio/Blender không phải dựng Unity chỉ để đủ checklist. Tên file và nội dung phải nhất quán; không đóng chỉ vì code xong trong khi naming hoặc cấu hình còn thiếu.
