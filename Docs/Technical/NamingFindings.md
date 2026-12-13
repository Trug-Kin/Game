## #16 — Nhóm menu Editor/caller đã triển khai

Nền `c6a011d51fc35ab3bf9f086ef018d10897128925`, branch `feature/16-editor-menu-migration`; #2/#3/#15 đã CLOSED/Completed, dependency được xác minh trực tiếp GitHub. Phạm vi hiện hành của #16 là **điều phối mapping N1 theo nhóm dependency nhỏ và giao naming cho đúng Issue sản xuất**, không phải đổi tên mọi asset/UI/art hoặc toàn bộ namespace92. Đây là sản phẩm code thực: 13 đường dẫn menu hợp nhất dưới CON RỐI/Development, Validation, Diagnostics; một entry kiểm hợp đồng mới; sửa năm dispatch caller để dùng đúng registration. Không xóa review/log/lịch sử hoặc đổi permission của tooling.

`Assets/ConRoi/Modules/Gameplay/Editor/InvestigationEditorMenus.cs` là nguồn hằng số của các caller trong Assembly-CSharp-Editor. Entry RAM tests thuộc asmdef Editor độc lập nên giữ literal đúng đường dẫn, được contract test đối chiếu; không thêm assembly reference ngược hoặc sửa asmdef. `Assets/Tests/Editor/EditorMenuContractChecks.cs` kiểm registry đã compile: 14 action duy nhất, method/type/signature/Editor assembly đúng, không còn root cũ; chỉ đọc metadata, không gọi builder/profile IO.

| Đường dẫn cũ | Đường dẫn mới thực tế | Target giữ nguyên |
|---|---|---|
| `Tools/CON ROI/Run baseline API and RAM` | `CON RỐI/Validation/Run baseline API and RAM` | `ConRoi.Development.Testing.ProductionBaselineChecks.Run` |
| `Tools/CON ROI/Build Windows verification` | `CON RỐI/Validation/Build Windows verification` | `ConRoi.Development.Testing.WindowsPlayerBuildCheck.Run` |
| `CON ROI/v3.7/Run RAM tests` | `CON RỐI/Validation/Investigation/Run RAM tests` | `ConRoi.Tests.InvestigationRam.Editor.RamRun.RunRequested` |
| `Con Roi/Gameplay/Toan tuyen chưa nghiệm thu` | `CON RỐI/Development/Investigation sandbox (unaccepted)` | `ConRoi.Gameplay.EditorChecks.FullCaseSandboxWindow.Open` |
| `Con Roi/Gameplay/Choi the gioi TEST ONLY (Play Mode)` | `CON RỐI/Development/Legacy gameplay Play session (unaccepted)` | `ConRoi.Gameplay.EditorChecks.FullCasePlayLauncher.Open` |
| `C3 v30/Prepare manual W1 spawn` | `CON RỐI/Development/Legacy route/Prepare fixture (automated authoring)` | `C3LiveEditorBridge.PrepareManual` |
| `C3 v30/Inspect exact scene` | `CON RỐI/Diagnostics/Legacy route/Inspect scene` | `C3LiveEditorBridge.Inspect` |
| `CON ROI/v3.7/Run instrumented sweep 108` | `CON RỐI/Diagnostics/Investigation/Run instrumented sweep` | `ConRoi.Investigation.MechanismConfigurationSweep.Run` |
| `CON ROI/v3.7/RAM diagnostic original` | `CON RỐI/Diagnostics/Investigation/RAM round-trip original` | `ConRoi.Investigation.InvestigationRamDiagnostics.Original` |
| `CON ROI/v3.7/RAM diagnostic corrected` | `CON RỐI/Diagnostics/Investigation/RAM round-trip corrected` | `ConRoi.Investigation.InvestigationRamDiagnostics.Corrected` |
| `CON RỐI/Preview Local/Workshop/Chụp bộ góc đã cấu hình` | `CON RỐI/Diagnostics/Workshop/Capture configured views` | `ConRoi.PreviewLocal.PreviewLocalWorkshopVisualChecks.CaptureSet` |
| `CON RỐI/Preview Local/Workshop/Đo FPS tại góc đã cấu hình` | `CON RỐI/Diagnostics/Workshop/Measure configured FPS` | `ConRoi.PreviewLocal.PreviewLocalWorkshopVisualChecks.MeasureFps` |
| `CON ROI/Assemble playable journey` | `CON RỐI/Development/Legacy journey assembly (automated authoring)` | `ConRoiSceneAssembly.Assemble` |
| `(mới)` | `CON RỐI/Validation/Check Editor menu contract` | `ConRoi.Development.Testing.EditorMenuContractChecks.Run` |

**Caller đã sửa:** ApprovedProducerChecks, FullCaseBootstrapChecks, FullCaseDeliveryChecks, PlayableSandboxChecks, ReadingProducerChecks từng gọi `Con Roi/Gameplay/Toan tuyen TEST ONLY` không còn registration; nay dùng InvestigationEditorMenus.Sandbox. FullCasePlayLauncher cũng dùng hằng số cho đường dẫn Play và hướng dẫn menu mới. Đây là sửa tính nhất quán entry/caller; không báo các route legacy đã chạy PASS.

**Nhóm type/namespace/GUID:** nhóm EditorChecks đã có namespace chức năng `ConRoi.Gameplay.EditorChecks`; các check mới thuộc `ConRoi.Development.Testing`. Không phát hiện namespace cần đổi trong hai nhóm Editor này. Type FullCaseSandboxWindow/Panel/PlayLauncher là tooling kiểm legacy, không component production mới; giữ tên type/SessionState keys và API để không phá diagnostic callers hoặc EditorWindow state. Không đổi serialized field, không cần FormerlySerializedAs/MovedFrom mới. Tên runtime GameplayConfiguration, InvestigationData, ActorPresentation, MechanismView và binding đã được #15 chuyển đúng path/namespace chức năng, tiếp tục dùng mapping đã nghiệm thu; không làm lại. Gói `ConRoi.Investigation.V36.R107`/folder World không được thực hiện trong nhóm menu: là nhóm compatibility riêng của N1 trong #72, phải chốt caller/type/Resources và serializer round-trip trước migration; không gọi namespace92 PASS hoặc thay schema để xóa tên. UI/audio/art đổi trong Issue owner dưới đây, không chuyển việc của thành viên sang N1.

**Legacy authoring:** các entry Prepare fixture, Legacy gameplay Play session và Legacy journey assembly vẫn giữ handler cũ để nhận diện/tương thích; chúng có thao tác dựng tự động không phù hợp authoring hiện hành. Đổi menu không cấp phép chạy; lượt16 không gọi các handler này, không nghiệm thu chúng là workflow authoring hợp lệ. Dùng scene Investigation đã author thủ công; cấu trúc/ref luôn chỉnh bằng GUI. Các action capture/FPS/sweep/legacy routes chỉ được kiểm registration/signature, execution NOT RUN. Không tạo cảnh/phần tử để thử menu.

**Kiểm mới:** compiled registry14 PASS qua GUI; menu baseline mới chạy T9/B4/RAM30/15/4 PASS; Play/UI16/exit PASS, scene sạch/runtimeConfigured/missing0/broken0. So 14.485 object bằng path/Transform/component/reference và UnityEvent giữ nguyên (bỏ entityId process-local thay đổi sau reload, không phải GUID/fileID). Console trước Build0errors/148warnings; cuối0errors/0warnings; 133 dòng compiler warning quan sát khớp nguyên dòng source baseline, không lỗi compiler mới; guard filename diagnostic cũ vẫn giữ log, không Clear. Assertion so entityId thô ban đầu không hợp lệ được giữ receipt và sửa phép so ổn định, không sửa scene để khớp test. Windows Player mới **NOT RUN, không bắt buộc trong nhóm Editor-only**; Windows Build kiểm thêm đã PASS0errors/0warnings, artifact7921e92d (incremental; không thay Player): mọi runtime file/scene/prefab/Packages/ProjectSettings giữ byte, không lấy Player15 làm kết quả mới. Gamepad NOT RUN; IO-OPEN-01 OPEN, Save/Load đĩa khóa, D/ending chưa nghiệm thu.

**Bảo toàn và rollback:** tất cả .meta cũ khớp hash; hai script mới có GUID do Unity importer tạo, không sửa .meta/YAML. Không đổi file/class component production hoặc persistent callback. GDD và nguồn125/1097/23/73 (+72/30) khớp. Không sửa checker/automation/Rulesets. Hoàn tác bằng commit/PR mới đổi menu và caller cùng nhau; giữ GUID/meta đã phát hành, không reset/force/clean. Các script/tools runtime authoring cũ không bị xóa hoặc chạy để vượt quy định.

Evidence local ignored: `LocalPreviewEvidence/Naming16_20261206_174259/` gồm before-manifest/before backup, menu-mapping/menu-results, baseline-results, r16_ui16/play-regression, static-preservation, snapshot-compare, Console/GUI screenshots và owner-issue backups. Registry run `EditorMenuContract/98a4896199f248c2a0cdebf522746bc5`, baseline `ProductionBaseline/3b50397e532f42e385a9265069df71f9`. Trug-Kin là owner/người nhận nhóm code menu; PR và Issue16 ghi SHA/review/gate/hậu kiểm cuối. Chỉ đóng16 sau merge và hậu kiểm main; không suy nghiệm thu naming toàn project.

### Phân công trong Issue sản xuất (giữ nguyên owner/trạng thái)

| Issue | Owner / phạm vi thật | Mapping và điều kiện bàn giao |
|---|---|---|
| #27 | MeDoon33; prefab UI độc lập dưới Assets/_Game/UI/Prefabs; scene Investigation chỉ N1 tích hợp | T5_Panel/Help/Result/Mode/Pick/Turn/Zoom/Place/Close → PhysicalEvidenceComparisonPanel/InstructionText/ComparisonResultText và Button theo chức năng; prefab author GUI, giữ callback contract13/18, IDs và một persistent listener/nút |
| #29 | MeDoon33; T9/T10 UI prefab; N1 giữ binding/validator | T9_MechanismBoard/Selection/Report và T10_ → MechanismBoardPanel/ScenarioSelectionText/SimulationReportText/HypothesisBoardPanel; T9.return và notes-only không đổi |
| #32/#44 | MeDoon33; cue sheet/Assets/ConRoiGame/Audio sau license gate | V39_Step/Wire là tên lịch sử local chưa có quyền phát hành; FootstepWood/MechanismWireTension chỉ là đề xuất sau kiểm source/surface/license. Không nhập WAV hoặc giả audio binding PASS |
| #57 | anvodangiu; Feedback07 prefab vải/áo, từng file lock | Mau_fabric_TEST_ONLY/Mau_coat_TEST_ONLY → FabricFragment/CoatCuff là đề xuất; giữ GUID/feature/pivot/reference, N1 giữ T5.fabric/validator; chưa rename thay owner |
| #58 | anvodangiu; Feedback07 prefab giày/mẫu đối chứng, từng file lock | Mau_shoe_TEST_ONLY/Mau_shoecontrol_TEST_ONLY → WornShoe/ReferenceShoe chỉ chốt sau xác minh vai trò mẫu; giữ T5.shoe và GUID |
| #72 | Trug-Kin; nhóm runtime Session/registry/legacy domain | Namespace V36.R107 → namespace chức năng là group riêng cần caller/type/Resources/schema-preserving migration evidence; chưa triển khai trong16. Không dồn92file hoặc đổi API13/18 vào menu group |

Các trách nhiệm đã có trong body từng Issue được tận dụng; comment bàn giao16 bổ sung version/link/output hiện hành, không yêu cầu làm lại phần đã đạt hoặc đóng Issue chưa nghiệm thu. Không cần N2/N3 duyệt PR N1; không nhận thay sản phẩm của họ.

---

# Phân công xử lý tên từ đợt tổ chức Issue

Quy chuẩn duy nhất: [NamingConvention](NamingConvention.md). #16 chỉ điều phối tên kỹ thuật/menu và migration cross-module của N1; N2 chuẩn hóa UI/audio trong Issue của mình, N3 chuẩn hóa art/model/map. Ví dụ cụ thể #27(T5 UI), #29(T9/T10 UI), #57/#58(vải/giày), #32/#44(audio legacy), #15(binding), #86–93(gói map). 24 Issue có ví dụ tên hiện hữu đã xác minh; mọi Issue có nhiệm vụ rà/chuẩn hóa riêng hoặc phải ghi không phát hiện tên cần sửa. Không chạy lại inventory tài nguyên trong lượt này.

Không có rename thực tế. Các số đếm/entry dưới là snapshot lịch sử, không kết quả scan mới. Không sửa log/backup hoặc ID nghiệp vụ để xóa tên cũ.

---

# Tên thử nghiệm còn lại

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Quét Assets+Docs trước cập nhật tài liệu: 1524path hits, 2425dòng nội dung. Không phải số vi phạm độc lập; gồm history/schema/canon exemptions cần review. Không đổi namespace92 khi chưa ổn dependency.

| File | Dòng | Nội dung |
|---|---|---|
| Assets/PreviewLocal/ActorPresentation.cs | 5 | using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/ActorPresentation.cs | 8 | [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal", "Assembly-CSharp", "PreviewLocalActorPresentation")] |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 13 |   m_Name: Catalog_PREVIEW_TEST_ONLY |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 14 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalData |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 15 |   Warning: "PREVIEW LOCAL / TEST ONLY \u2014 feature, rubric v\xE0 media ch\u01B0a \u0111\u01B0\u1EE3c ch\u1EE9ng nh\u1EADn C3" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 20 |     testOnly: 1 |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 23 |       label: "TEST ONLY \u2022 V\u0103n ph\xF2ng" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 26 |       label: "TEST ONLY \u2022 X\u01B0\u1EDFng" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 29 |       label: "TEST ONLY \u2022 H\u1ED3/c\u1EA7u" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 35 |       label: "TEST ONLY \u2022 Ch\u1EE3" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 41 |       label: "TEST ONLY \u2022 Tr\u01B0\u1EDDng/l\u1EDBp 203" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 47 |       label: "TEST ONLY \u2022 D\u1ED1c/nh\xE0 T\xF9ng" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 53 |       label: "TEST ONLY \u2022 Nh\xE0 h\xE1t" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 56 |       label: "TEST ONLY \u2022 Homestay" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 59 |       label: "TEST ONLY \u2022 V\u01B0\u1EDDn Lan" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 62 |       label: "TEST ONLY \u2022 Ga" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 70 |       label: "TEST ONLY \u2022 slide" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 71 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 82 |       label: "TEST ONLY \u2022 shoeprint" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 83 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 94 |       label: "TEST ONLY \u2022 r03" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 95 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 107 |       label: "TEST ONLY \u2022 r12" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 108 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 120 |       label: "TEST ONLY \u2022 mechanism" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 121 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 122 |       text: "TEST ONLY: M\u1EE5c prototype gi\u1EEF ID; h\xECnh/ngu\u1ED3n ch\xEDnh th\u1EE9c d\xF9ng b\xE1o c\xE1o g\xF3i g\u1ED1c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 124 |       - 'TEST ONLY: mechanism:0' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 125 |       - 'TEST ONLY: mechanism:1' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 126 |       - 'TEST ONLY: mechanism:2' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 133 |       label: "TEST ONLY \u2022 hook" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 134 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 135 |       text: "TEST ONLY: M\u1EE5c prototype gi\u1EEF ID; h\xECnh/ngu\u1ED3n ch\xEDnh th\u1EE9c d\xF9ng b\xE1o c\xE1o g\xF3i g\u1ED1c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 137 |       - 'TEST ONLY: hook:0' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 144 |       label: "TEST ONLY \u2022 fabric" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 145 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 157 |       label: "TEST ONLY \u2022 phone" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 158 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 159 |       text: "TEST ONLY: M\u1EE5c prototype gi\u1EEF ID; h\xECnh/ngu\u1ED3n ch\xEDnh th\u1EE9c d\xF9ng b\xE1o c\xE1o g\xF3i g\u1ED1c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 161 |       - 'TEST ONLY: phone:0' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 162 |       - 'TEST ONLY: phone:1' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 170 |       label: "TEST ONLY \u2022 clip" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 171 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 184 |       label: "TEST ONLY \u2022 khai" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 185 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 186 |       text: "TEST ONLY: M\u1EE5c prototype gi\u1EEF ID; h\xECnh/ngu\u1ED3n ch\xEDnh th\u1EE9c d\xF9ng b\xE1o c\xE1o g\xF3i g\u1ED1c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 188 |       - 'TEST ONLY: khai:0' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 195 |       label: "TEST ONLY \u2022 samples" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 196 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 197 |       text: "TEST ONLY: M\u1EE5c prototype gi\u1EEF ID; h\xECnh/ngu\u1ED3n ch\xEDnh th\u1EE9c d\xF9ng b\xE1o c\xE1o g\xF3i g\u1ED1c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 199 |       - 'TEST ONLY: samples:0' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 210 |       label: "TEST ONLY \u2022 coat" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 211 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 226 |       label: "TEST ONLY \u2022 shoe" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 227 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 242 |       label: "TEST ONLY \u2022 shoecontrol" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 243 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 254 |       label: "TEST ONLY \u2022 ha" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 255 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 256 |       text: "TEST ONLY: M\u1EE5c prototype gi\u1EEF ID; h\xECnh/ngu\u1ED3n ch\xEDnh th\u1EE9c d\xF9ng b\xE1o c\xE1o g\xF3i g\u1ED1c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 258 |       - 'TEST ONLY: ha:0' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 259 |       - 'TEST ONLY: ha:1' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 266 |       label: "TEST ONLY \u2022 letter" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 267 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 279 |       label: "TEST ONLY \u2022 receipt" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 280 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 291 |       label: "TEST ONLY \u2022 henri" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 292 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 303 |       label: "TEST ONLY \u2022 draft" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 304 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 305 |       text: "TEST ONLY: M\u1EE5c prototype gi\u1EEF ID; h\xECnh/ngu\u1ED3n ch\xEDnh th\u1EE9c d\xF9ng b\xE1o c\xE1o g\xF3i g\u1ED1c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 307 |       - 'TEST ONLY: draft:0' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 315 |       label: "TEST ONLY \u2022 decoded" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 316 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 317 |       text: "TEST ONLY: M\u1EE5c prototype gi\u1EEF ID; h\xECnh/ngu\u1ED3n ch\xEDnh th\u1EE9c d\xF9ng b\xE1o c\xE1o g\xF3i g\u1ED1c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 319 |       - 'TEST ONLY: decoded:0' |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 327 |       label: "TEST ONLY \u2022 letter.bao" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 328 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 329 |       text: "TEST ONLY: Th\u01B0 B\u1EA3o: d\u1EEF li\u1EC7u t\u01B0 th\u1EBF d\xF9ng \u0111\xFAng b\u1EA3n r\xF5 GDD5.2." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 331 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu letter.bao" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 339 |       label: "TEST ONLY \u2022 letter.mai" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 340 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 341 |       text: "TEST ONLY: Th\u01B0 Mai: GDD5.2." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 343 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu letter.mai" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 351 |       label: "TEST ONLY \u2022 letter.tung" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 352 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 353 |       text: "TEST ONLY: Th\u01B0 T\xF9ng: GDD5.2." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 355 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu letter.tung" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 363 |       label: "TEST ONLY \u2022 letter.lan" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 364 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 365 |       text: "TEST ONLY: Th\u01B0 Lan: GDD5.2, kh\xF4ng timer th\u1EADt." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 367 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu letter.lan" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 375 |       label: "TEST ONLY \u2022 lead.theatre" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 376 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 377 |       text: "TEST ONLY: \u0110\u1EA7u m\u1ED1i th\u1EED \u0111i nh\xE0 h\xE1t; gate c\u1EA7n n\u1ED9i dung duy\u1EC7t." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 379 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu lead.theatre" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 387 |       label: "TEST ONLY \u2022 lead.homestay" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 388 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 389 |       text: "TEST ONLY: \u0110\u1EA7u m\u1ED1i th\u1EED \u0111i homestay; gate c\u1EA7n n\u1ED9i dung duy\u1EC7t." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 391 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu lead.homestay" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 399 |       label: "TEST ONLY \u2022 M1" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 400 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 401 |       text: "TEST ONLY: GDD3.7: s\u1ED5 Henri/b\u1ED9 r\u1ED1i/Kho S\xE1u; kh\xF4ng t\u1EF1 n\xF3i \u0111\xE3 b\xE1n." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 403 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu M1" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 411 |       label: "TEST ONLY \u2022 M2" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 412 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 413 |       text: "TEST ONLY: GDD3.7: phi\u1EBFu ba g\xF3i; ng\xE0y kh\u1EDBp c\u1EA7n n\u1ED9i dung/asset, kh\xF4ng t\u1EF1 n\xF3i h\xE0ng trong th\xF9ng." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 415 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu M2" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 423 |       label: "TEST ONLY \u2022 M3" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 424 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 425 |       text: "TEST ONLY: GDD3.7: bi\xEAn b\u1EA3n quy l\u1ED7i/\u0111u\u1ED5i; kh\xF4ng t\u1EF1 ch\u1EE9ng minh oan." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 427 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu M3" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 435 |       label: "TEST ONLY \u2022 M4" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 436 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 437 |       text: "TEST ONLY: GDD3.7: l\u1EDDi Lan tr\u01B0\u1EDBc ch\u1ED1t; ch\u01B0a c\xF3 tho\u1EA1i ch\xEDnh th\u1EE9c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 439 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu M4" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 447 |       label: "TEST ONLY \u2022 M5" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 448 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 449 |       text: "TEST ONLY: GDD3.7: nh\xE1p/b\u1EA3n d\u1ECBch th\u1ECFa thu\u1EADn; ch\u01B0a x\xE1c nh\u1EADn thanh to\xE1n." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 451 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu M5" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 459 |       label: "TEST ONLY \u2022 M6" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 460 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 461 |       text: "TEST ONLY: GDD3.7: s\u1ED5 ph\xE1c/\xFD b\xF9 m\u01B0\u1EDDi hai n\u0103m; kh\xF4ng ch\u1EE9ng minh g\xE2y ng\xE3." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 463 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu M6" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 471 |       label: "TEST ONLY \u2022 paper.khai" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 472 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 473 |       text: "TEST ONLY: M\u1EABu nh\xE1p/gi\u1EA5y \u0111\u1EC3 ki\u1EC3m b\xE0i gh\xE9p; kh\xF4ng \u0111\u1ED5i draft H\xE0 th\xE0nh nh\xE1p Kh\u1EA3i." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 475 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu paper.khai" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 483 |       label: "TEST ONLY \u2022 log.homestay" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 484 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 485 |       text: "TEST ONLY: GDD3.6: m\u1ED1c giao/nh\u1EADn ch\xECa, kh\xF4ng ch\u1EE9ng minh m\u1ECDi ph\xFAt." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 487 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu log.homestay" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 495 |       label: "TEST ONLY \u2022 test.antique.labels" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 496 |       source: "TEST ONLY: ngu\u1ED3n m\u1EABu theo GDD, ch\u01B0a l\xE0 b\u1EA3n ghi/tho\u1EA1i s\u1EA3n ph\u1EA9m" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 497 |       text: "TEST ONLY: B\u1EA3ng \u0111\u1ECBnh danh r\u1ED1i c\u1ED5 TEST ONLY; kh\xF4ng l\xE0 m\xE3/t\xEAn r\u1ED1i ch\xEDnh th\u1EE9c." |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 499 |       - "TEST ONLY: ghi nh\u1EADn m\u1EABu test.antique.labels" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 507 |       label: "TEST ONLY \u2022 paper" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 523 |       label: "TEST ONLY \u2022 cargo" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 543 |       label: "TEST ONLY \u2022 staging" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 563 |       label: "TEST ONLY \u2022 shoe" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 579 |       label: "TEST ONLY \u2022 fabric" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 595 |       label: "TEST ONLY \u2022 counter" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 625 |       label: "TEST ONLY \u2022 Ph\u01B0\u01A1ng/quy\u1EC1n truy c\u1EADp m\u1EABu" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 633 |       label: "TEST ONLY \u2022 sender" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 661 |       label: "TEST ONLY \u2022 presence" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 679 |       label: "TEST ONLY \u2022 fall" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 712 |       label: "TEST ONLY \u2022 motive" |
| Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset | 738 |   MapSource: ConRoi_Chinh / r107 immutable source |
| Assets/PreviewLocal/GameplayConfiguration.cs | 3 | using ConRoi.Interaction;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/GameplayConfiguration.cs | 5 | [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal", "Assembly-CSharp", "PreviewLocalConfiguration")] |
| Assets/PreviewLocal/InvestigationData.cs | 2 | using UnityEngine;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/InvestigationData.cs | 3 | namespace ConRoi.Investigation { [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal", "Assembly-CSharp", "PreviewLocalData")] |
| Assets/PreviewLocal/InvestigationData.cs | 6 | public FullCaseCatalog Catalog;public string RuntimeSource="c68d1769671251d89d3a5c855e67e5c97abb9de8";public string MapSource="ConRoi_Chinh / r107 immutable source"; |
| Assets/PreviewLocal/MechanismView.cs | 3 | using ConRoi.Interaction;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/MechanismView.cs | 6 | [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal", "Assembly-CSharp", "PreviewLocalMechanismView")] |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.Grounded.cs | 17 |   var story=FindAnyObjectByType<DieuPhoiHanhTrinh>();story.SavePathOverride=Path.GetFullPath("Docs/Reviews/lake_gate_market_current/v36_fixture_save.json");story.Sleep();story.market.SetActive(true);story.enabled=false; |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.Grounded.cs | 22 |   folder="Docs/Reviews/lake_gate_market_current/v36_grounded_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");Directory.CreateDirectory(folder); |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.JourneyChecks.cs | 22 |   regionalRoute=Resources.Load<TextAsset>("VerificationV36/route");yield return null; |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.Region.cs | 75 |         if(gameObject.scene.path!="Assets/Scenes/JourneyExperience_v42.unity"&&gameObject.scene.path!="Assets/Scenes/JourneyExperience_v41.unity"&&gameObject.scene.path!="Assets/Scenes/JourneyExperience_v40.unity"&&gameObject.scene.path!="Assets/Scenes/JourneyIntegration_v39.unity"&&gameObject.scene |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.School.cs | 34 |   var previous=new DirectoryInfo("Docs/Reviews/lake_gate_market_current/v36").GetDirectories("walkthrough_*").OrderByDescending(d=>d.Name).First(d=>File.Exists(d.FullName+"/result.json")&&(string)JObject.Parse(File.ReadAllText(d.FullName+"/result.json"))["status"]=="PASS"); |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.School.cs | 35 |   string seed=Path.GetFullPath(folder+"/seed-from-v36.json");File.Copy(previous.FullName+"/test-save.json",seed);string save=Path.GetFullPath(folder+"/school-save.json");File.Copy(seed,save);walkingStory.SavePathOverride=save;walkingStory.Load(); |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.School.cs | 39 |   yield return new WaitForSeconds(.5f);WalkCheck("continued_actual_v36_save",walkingStory.data.region==-1&&walkingStory.data.nextRegion==2); |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.School.cs | 64 |   // Independent bypass branch from the retained v36 save, through runtime Load. |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.Standalone.cs | 13 |   string root=string.IsNullOrEmpty(VerificationOutput)?"Docs/Reviews/lake_gate_market_current/v36":VerificationOutput; |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.Standalone.cs | 34 |   runner.regionalRoute=Resources.Load<TextAsset>("VerificationV36/route");runner.bridgeRecord=Resources.Load<TextAsset>("VerificationV36/bridge"); |
| Assets/WRouteC3Test_v30_20261016/C3ActualPlayRun.Wall.cs | 46 |   folder="Docs/Reviews/lake_gate_market_current/v36_wall_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");Directory.CreateDirectory(folder);walkingStory.SavePathOverride=Path.GetFullPath(folder+"/test-save.json");walkingStory.Sleep();walkingStory.Wake();walkingStory.Sleep(); |
| Assets/_Game/Scripts/Gameplay/GameplaySessionHost.cs | 7 | using ConRoi.Investigation.V36.R107; |
| Assets/_Game/Scripts/Gameplay/GameplaySessionHost.cs | 11 |     [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.Gameplay.TestOnly", "Assembly-CSharp", "FullCasePlayHost")] |
| Assets/_Game/Scripts/Gameplay/InteractionTarget.cs | 7 |     [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.Gameplay.TestOnly", "Assembly-CSharp", "FullCasePlayTarget")] |
| Assets/_Game/Scripts/Gameplay/InteractionTarget.cs | 12 |         public ConRoi.Investigation.V36.R107.FullCaseModal Page; |
| Assets/_Game/Scripts/UI/ConclusionPanelUI.cs | 5 | using ConRoi.PreviewLocal.FunctionalIntegration; |
| Assets/_Game/Scripts/UI/HypothesisBoardUI.cs | 5 | using ConRoi.PreviewLocal.FunctionalIntegration; |
| Assets/_Game/Scripts/UI/MechanismBoardUI.cs | 5 | using ConRoi.PreviewLocal.FunctionalIntegration; |
| Assets/_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs | 11 | using ConRoi.Investigation.V36.R107; |
| Assets/_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs | 12 | using ConRoi.PreviewLocal.FunctionalIntegration; |
| Assets/_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs | 19 |     [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal.Investigation37", "Assembly-CSharp", "PreviewT5PhysicalMatch37")] |
| Assets/_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs | 184 |             dossier.observations.Add(new ObservationRecord{id=id,kind="observation",source="T5_PHYSICAL_MATCH_TEST_ONLY", |
| Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs | 10 | using ConRoi.PreviewLocal.FunctionalIntegration; |
| Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs | 17 |     [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "ConRoi.PreviewLocal.Investigation37", "Assembly-CSharp", "PreviewT4RepairMatch37")] |
| Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs | 118 |                 dossier.observations.Add(new ObservationRecord { id = "R03R12", source = "T4_REPAIR_MATCH_TEST_ONLY", |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 12 | using ConRoi.PreviewLocal; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 20 |         const string Root="LocalPreviewEvidence/DIAG_IO_01_20261126/"; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 21 |         const string LegacyRoot="LocalPreviewEvidence/V37_followup_20261124/"; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 75 |                         SessionState.GetString("Prototype37.Followup.Nonce","")==nonce; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 83 |                     else if(phase=="world-snapshot")data=PreviewLocalEditor.CaptureWorldForDiagnostics(); |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 84 |                     else if(phase=="authoring-snapshot")data=PreviewLocalEditor.CaptureAuthoringForDiagnostics(); |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 149 |                 if(!asset.StartsWith("Assets/")//!(asset.EndsWith(".cs")//asset=="Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset"))continue; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 150 |                 if(!(asset.StartsWith("Assets/PreviewLocal/")//asset.StartsWith("Assets/Scripts/InvestigationV36R107/")// |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationDiagnostics.cs | 155 |                         ["outsidePreviewLocal"]=!asset.StartsWith("Assets/PreviewLocal/"), |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationRamDiagnostics.cs | 9 | using ConRoi.PreviewLocal.MechTest; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationRamDiagnostics.cs | 10 | using ConRoi.Investigation.V36.R107; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationRamDiagnostics.cs | 12 | using ConRoi.PreviewLocal; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationRamDiagnostics.cs | 21 |             var p=AssetDatabase.LoadAssetAtPath<MechTestConfig>("Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationRamDiagnostics.cs | 24 |                 "Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset").Catalog); |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationRamDiagnostics.cs | 88 |             var p=AssetDatabase.LoadAssetAtPath<MechTestConfig>("Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 10 | using ConRoi.PreviewLocal.MechTest; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 12 | using ConRoi.PreviewLocal; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 18 |         const string Root="LocalPreviewEvidence/V37_20261124/"; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 37 |             if(string.IsNullOrEmpty(nonce)//SessionState.GetString("Prototype37.Command","")==nonce)return; |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 39 |             SessionState.SetString("Prototype37.Command",nonce); |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 74 |             "Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters.Copy(); |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 78 |                 "Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset").Catalog); |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 122 |                 "Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset").Catalog.fallChainReviewed); |
| Assets/_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs | 180 |                 var profile=Path.GetFullPath("PreviewProfiles/prototype37_"+Guid.NewGuid().ToString("N")); |
| Assets/_Game/Scripts/Investigation/Editor/MechanismConfigurationSweep.cs | 8 | using ConRoi.PreviewLocal.MechTest; |
| Assets/_Game/Scripts/Investigation/Editor/MechanismConfigurationSweep.cs | 25 |             string output=Path.Combine(root,"LocalPreviewEvidence/V37_followup_20261124/sweep108"); |
| Assets/_Game/Scripts/Investigation/Editor/MechanismConfigurationSweep.cs | 28 |             var source=AssetDatabase.LoadAssetAtPath<MechTestConfig>("Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters; |
| Assets/_Game/Scripts/Investigation/Resources/MechanismScenarioCatalog.json | 3 |   "warning": "TEST ONLY; không kiểm chứng vật lý ngoài đời", |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationDossier.cs | 85 |         public string namespaceId="conroi.preview.prototype37"; |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationModelBridge.cs | 3 | namespace ConRoi.Investigation.V36.R107 |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationModelBridge.cs | 12 |             if(!TestOnly)throw new InvalidOperationException("Investigation model validation is pending"); |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationModelBridge.cs | 19 |             if(!InvestigationModelActive)throw new InvalidOperationException("Prototype37 not active"); |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs | 7 | using ConRoi.PreviewLocal; |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs | 8 | using ConRoi.PreviewLocal.MechTest; |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs | 96 |                 id=id,source="TEST_ONLY_MODEL",kind="observation",text=Kernel.Report}); |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs | 114 |                 id="T9.return",source="TEST_ONLY_MODEL",kind="observation", |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs | 127 |             if(incoming.version!=37//incoming.namespaceId!="conroi.preview.prototype37") |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs | 179 |             if(o.source!="TEST_ONLY_MODEL")return o.text; |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs | 312 |             ["prototype37Active"]=Runtime.InvestigationModelActive,["modal"]=Runtime.Modal.ToString(),["paused"]=Runtime.Paused, |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationProfileStore.cs | 27 |                 !name.StartsWith("prototype37_",StringComparison.Ordinal)// |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationProfileStore.cs | 28 |                 !Guid.TryParseExact(name.Substring("prototype37_".Length),"N",out _)) |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationProfileStore.cs | 29 |                 throw new ArgumentException("Only a NEW prototype37_UUID profile is permitted"); |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationProfileStore.cs | 41 |             Debug.LogError("Prototype37 IO STOPPED; IO-OPEN-01 OPEN. No retry. Profile="+Profile+ |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationProfileStore.cs | 52 |                 var directory=Path.Combine(Profile,"Prototype37"); |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationProfileStore.cs | 79 |             if(s==null//s.version!=37//s.namespaceId!="conroi.preview.prototype37"// |
| Assets/_Game/Scripts/Investigation/Runtime/InvestigationProfileStore.cs | 86 |                 throw new InvalidDataException("Invalid prototype37 snapshot"); |
| Assets/_Game/Scripts/Investigation/Runtime/MechanismSimulation.cs | 4 | using ConRoi.PreviewLocal.MechTest; |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 101 |             else if(action=="open_v36") EditorSceneManager.OpenScene(ConRoiStabilizationV36.ScenePath); |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 104 |             else if(action=="v36_geometry") ConRoiStabilizationV36.InspectGeometry(); |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 105 |             else if(action=="v36_wall_geometry") ConRoiStabilizationV36.InspectMarketWall(); |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 106 |             else if(action=="repair_v36_market") ConRoiStabilizationV36.RepairMarketWinding(); |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 107 |             else if(action=="assemble_v36") ConRoiStabilizationV36.Assemble(); |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 108 |             else if(action=="blend_v36") ConRoiStabilizationV36.BlendShoulders(); |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 109 |             else if(action=="run_v36_fixed") {EditorSceneManager.OpenScene(ConRoiStabilizationV36.ScenePath);SessionState.SetBool("GroundedDiagnostic",true);EditorApplication.isPlaying=true;} |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 110 |             else if(action=="run_v36_wall") {EditorSceneManager.OpenScene(ConRoiStabilizationV36.ScenePath);SessionState.SetBool("WallDiagnosticRequested",true);EditorApplication.isPlaying=true;} |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 111 |             else if(action=="run_v36_bridge"//action=="run_v36_walkthrough") {EditorSceneManager.OpenScene(ConRoiStabilizationV36.ScenePath);SessionState.SetBool(action=="run_v36_bridge"?"OngDaoRequested":"WalkthroughRequested",true);EditorApplication.isPlaying=true;} |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 112 |             else if(action=="run_v36_route") {EditorSceneManager.OpenScene(ConRoiStabilizationV36.ScenePath);SessionState.SetBool("RegionalV34Route",true);SessionState.SetBool("RegionalV32RunRequested",true);EditorApplication.isPlaying=true;} |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 113 |             else if(action=="build_v36") ConRoiStabilizationV36.BuildWindows(); |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 114 |             else if(action=="run_v36_grounded") {EditorSceneManager.OpenScene(ConRoiOngDaoV35.ScenePath);SessionState.SetBool("GroundedDiagnostic",true);EditorApplication.isPlaying=true;} |
| Assets/WRouteC3Test_v30_20261016/Editor/C3LiveEditorBridge.cs | 331 |             if(SceneManager.GetActiveScene().path==ConRoiRouteV33.ScenePath)ConRoiRouteV33.Inspect();else if(SceneManager.GetActiveScene().path!=ConRoiStabilizationV36.ScenePath&&SceneManager.GetActiveScene().path!=ConRoiLakeMarketV34.ScenePath&&SceneManager.GetActiveScene().path!=ConRoiOngDaoV35.Sc |
| Assets/Tests/Editor/ProductionBaselineChecks.cs | 23 |             output="LocalPreviewEvidence/ProductionBaseline/"+Guid.NewGuid().ToString("N"); |
| Assets/Tests/Editor/WindowsPlayerBuildCheck.cs | 22 |             string evidence="LocalPreviewEvidence/WindowsBuild/"+nonce; |
| Assets/Scripts/Editor/ConRoiHandoffV47.cs | 31 |   var route=(JArray)JObject.Parse(File.ReadAllText("Assets/Resources/VerificationV36/route.json"))["route"]; |
| Assets/Scripts/Editor/ConRoiRepairV48.cs | 46 |   var route=JObject.Parse(File.ReadAllText("Assets/Resources/VerificationV36/route.json"))["route"]; |
| Assets/Scripts/Editor/ConRoiSchoolV37.cs | 56 |   var marketMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Art/Environment/StabilizationV36/MarketPosts_Outward.asset"); |
| Assets/Scripts/Editor/ConRoiSchoolV37.cs | 73 |   File.WriteAllText("Docs/Reviews/school_v37/scene-integrity.json",new JObject{["scene"]=ScenePath,["missing_scripts"]=roots.Sum(r=>r.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject))),["chapter_attached"]=chapter.story.schoolCha |
| Assets/Scripts/Editor/ConRoiSchoolV37.cs | 94 |   EditorSceneManager.OpenScene(ConRoiStabilizationV36.ScenePath);Directory.CreateDirectory(Folder);Directory.CreateDirectory("Docs/Reviews/school_v37"); |
| Assets/Scripts/Editor/ConRoiSchoolV37.cs | 143 |   File.WriteAllText("Docs/Reviews/school_v37/assembly.json",new JObject{["scene"]=ScenePath,["source_v36_preserved"]=true,["model_sources"]=new JArray("Model.blend: student desks/chairs/teacher furniture","Existing Minh puppet and face projection","Scene-native classroom, window wall and courtyard") |
| Assets/Scripts/Editor/ConRoiSchoolV38.cs | 9 | // Additive authoring from v37. Neither the v36 checkpoint nor source models are rewritten. |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 7 | public static class ConRoiStabilizationV36 |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 9 |  public const string ScenePath="Assets/Scenes/LakeMarketIntegration_v36.unity"; |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 26 |   File.WriteAllText("Docs/Reviews/lake_gate_market_current/v36/market-wall-geometry.json",output.ToString()); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 55 |   string path="Assets/Art/Environment/StabilizationV36/MarketPosts_Outward.asset"; |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 60 |   File.WriteAllText("Docs/Reviews/lake_gate_market_current/v36/market-winding-fix.json",new JObject{["collider"]="Context_142",["vertices_unchanged"]=vertices.SequenceEqual(mesh.vertices),["reversed_triangles"]=changed,["components"]=report,["asset"]=path}.ToString()); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 91 |   var mesh=new Mesh{name="SE_Visible_Graded_Shoulders"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,"Assets/Art/Environment/StabilizationV36/SE_Shoulders.asset"); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 94 |   File.WriteAllText("Docs/Reviews/lake_gate_market_current/v36/shoulders.json",new JObject{["width_each_side_m"]=3,["vertices"]=vertices.Count,["triangles"]=triangles.Count/3,["visual_mesh_is_collision_mesh"]=true,["original_143_meshes_unchanged"]=true}.ToString()); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 98 |   Directory.CreateDirectory("Assets/Resources/VerificationV36"); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 99 |   File.Copy(ConRoiRouteV32.Folder+"/regional_route.json","Assets/Resources/VerificationV36/route.json",true); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 100 |   File.Copy(ConRoiOngDaoV35.Folder+"/bridge_record.json","Assets/Resources/VerificationV36/bridge.json",true);AssetDatabase.Refresh(); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 106 |   File.WriteAllText("Docs/Reviews/lake_gate_market_current/v36/dependencies.json",new JObject{["missing_scripts"]=missing,["assets"]=new JArray(dependencies),["all_project_relative"]=dependencies.All(p=>p.StartsWith("Assets/")//p.StartsWith("Packages/"))}.ToString()); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 109 |   var report=BuildPipeline.BuildPlayer(new[]{ScenePath},"Builds/Windows_v36/ConRoi-HoCho.exe",BuildTarget.StandaloneWindows64,BuildOptions.None); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 110 |   File.WriteAllText("Docs/Reviews/lake_gate_market_current/v36/build.json",new JObject{["result"]=report.summary.result.ToString(),["errors"]=report.summary.totalErrors,["warnings"]=report.summary.totalWarnings,["bytes"]=report.summary.totalSize,["path"]=report.summary.outputPath,["scene"]=ScenePath |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 115 |   string folder="Assets/Art/Environment/StabilizationV36";Directory.CreateDirectory(folder); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 129 |   var mesh=Object.Instantiate(original);mesh.name="SE_Link_Continuous_Grade_v36";mesh.vertices=changed;mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,folder+"/SE_Link.asset");col.sharedMesh=mesh; |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 139 |   File.WriteAllText("Docs/Reviews/lake_gate_market_current/v36/geometry_fix.json",new JObject{["source"]=ConRoiOngDaoV35.ScenePath,["scene"]=ScenePath,["collider_vertices"]=old.Length,["matched_visual_vertices"]=matched,["old_vertices"]=new JArray(old.Select(v=>new JArray(v.x,v.y,v.z))),["new_vertic |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 144 |   Directory.CreateDirectory("Docs/Reviews/lake_gate_market_current/v36"); |
| Assets/Scripts/Editor/ConRoiStabilizationV36.cs | 145 |   File.WriteAllText("Docs/Reviews/lake_gate_market_current/v36/link_mesh.json",new JObject{["name"]=col.name,["vertices"]=new JArray(col.sharedMesh.vertices.Select(v=>{var p=col.transform.TransformPoint(v);return new JArray(p.x,p.y,p.z);})),["triangles"]=new JArray(col.sharedMesh.triangles)}.ToStrin |
| Assets/Scripts/Editor/ConRoiV48AcceptanceRepair.cs | 103 |   var oldRoute=JObject.Parse(File.ReadAllText("Assets/Resources/VerificationV36/route.json"))["route"].Select(P).ToArray(); |
| Assets/Scripts/Editor/ConRoiV48R19.cs | 73 |   // V36 sampled the highest of several trimmed ground layers at every interior |
| Assets/Scripts/Editor/ConRoiV48R20.cs | 74 |   // V36 sampled the highest of several trimmed ground layers at every interior |
| Assets/Scripts/Editor/ConRoiV48R21ApproachLayers.cs | 63 |   File.WriteAllText("Docs/Reviews/journey_v48/r21/retired-shoulder-draft.json",new JObject{["status"]="DRAFT_REQUIRES_BUILD_IMAGES_AND_NATIVE_WALK",["object"]=shoulder.name,["reason"]="V36 raised shoulder overlaps current approach roads and the locally closed r21 terrain, leaving disjoint paving wed |
| Assets/Scripts/Editor/ConRoiV48R21BridgeLinks.cs | 30 |   // V36 already smoothed the SE collision grade. Later visual re-exports kept |
| Assets/Scripts/Editor/ConRoiV48R21BridgeLinks.cs | 31 |   // the V35 heights while retaining that V36 collider. Preserve the verified |
| Assets/Scripts/Editor/ConRoiV48R21BridgeLinks.cs | 70 |   File.WriteAllText(Out+"/authored-bridge-links-draft.json",new JObject{["status"]="DRAFT_REQUIRES_BUILD_VISUAL_AND_NATIVE_WALK",["source_faces"]=expected,["historical_grade_matched_vertices"]=historicalGradeMatches,["baseline"]="Existing NW/V36 smoothed SE colliders, preserving previous continuous  |
| Assets/Scripts/Editor/ConRoiV48R21Footpaths.cs | 105 |   // The old V36 shoulder can be retired after the terrain patch closes its |
| Assets/Scripts/GiaoDien/HoanThienTrinhBayV40.cs | 13 | // Authored only into v40. The shipped v36/v39 scenes and builds remain checkpoints. |
| Assets/Scripts/InvestigationV36/InvestigationActor.cs | 2 | namespace ConRoi.Investigation.V36 |
| Assets/Scripts/InvestigationV36/InvestigationEvidence.cs | 5 | namespace ConRoi.Investigation.V36 |
| Assets/Scripts/InvestigationV36/InvestigationEvidence.cs | 49 |         public int schema=1; public string namespaceId="conroi.investigation.v36.r102"; |
| Assets/Scripts/InvestigationV36/InvestigationInteractable.cs | 3 | namespace ConRoi.Investigation.V36 |
| Assets/Scripts/InvestigationV36/InvestigationSession.cs | 8 | namespace ConRoi.Investigation.V36 |
| Assets/Scripts/InvestigationV36/InvestigationSession.cs | 25 |         public string SavePath => Path.Combine(string.IsNullOrEmpty(SaveDirectoryOverride)?Application.persistentDataPath:SaveDirectoryOverride,"InvestigationV36","r102","prototype.json"); |
| Assets/Scripts/InvestigationV36/InvestigationSession.cs | 223 |                 if(incoming==null//incoming.schema!=1//incoming.namespaceId!="conroi.investigation.v36.r102"//!float.IsFinite(incoming.position.x)//!float.IsFinite(incoming.position.y)//!float.IsFinite(incoming.position.z))throw new Exception("Schema/namespace/vị trí không hợp lệ; không migration sa |
| Assets/Scripts/InvestigationV36/InvestigationSessionUI.cs | 4 | namespace ConRoi.Investigation.V36 |
| Assets/Scripts/InvestigationV36/RepairHandBinding.cs | 2 | namespace ConRoi.Investigation.V36 |
| Assets/Scripts/InvestigationV36/ReturnGateMechanism.cs | 4 | namespace ConRoi.Investigation.V36 |
| Assets/Scripts/InvestigationV36R103/InvestigationActor.cs | 2 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R103/InvestigationEvidence.cs | 5 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R103/InvestigationEvidence.cs | 50 |         public int schema=1; public string namespaceId="conroi.investigation.v36.r103"; |
| Assets/Scripts/InvestigationV36R103/InvestigationInteractable.cs | 3 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R103/InvestigationSession.cs | 8 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R103/InvestigationSession.cs | 28 |         public string SavePath => Path.Combine(string.IsNullOrEmpty(SaveDirectoryOverride)?Application.persistentDataPath:SaveDirectoryOverride,"InvestigationV36","r103","prototype.json"); |
| Assets/Scripts/InvestigationV36R103/InvestigationSession.cs | 54 |             data.namespaceId="conroi.investigation.v36.r103"; |
| Assets/Scripts/InvestigationV36R103/InvestigationSession.cs | 227 |                 if(incoming==null//incoming.schema!=1//incoming.namespaceId!="conroi.investigation.v36.r103"//!float.IsFinite(incoming.position.x)//!float.IsFinite(incoming.position.y)//!float.IsFinite(incoming.position.z))throw new Exception("Schema/namespace/vị trí không hợp lệ; không migration sa |
| Assets/Scripts/InvestigationV36R103/InvestigationSessionUI.cs | 4 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R103/MechanismPresentation.cs | 2 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R103/PresentationHands.cs | 2 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R103/RepairHandBinding.cs | 2 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R103/ReturnGateMechanism.cs | 4 | namespace ConRoi.Investigation.V36.R103 |
| Assets/Scripts/InvestigationV36R104/InvestigationActor.cs | 2 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/InvestigationEvidence.cs | 5 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/InvestigationEvidence.cs | 50 |         public int schema=1; public string namespaceId="conroi.investigation.v36.r104"; |
| Assets/Scripts/InvestigationV36R104/InvestigationInteractable.cs | 3 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/InvestigationReviewUI.cs | 2 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/InvestigationSession.cs | 8 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/InvestigationSession.cs | 28 |         public string SavePath => Path.Combine(string.IsNullOrEmpty(SaveDirectoryOverride)?Application.persistentDataPath:SaveDirectoryOverride,"InvestigationV36","r104","prototype.json"); |
| Assets/Scripts/InvestigationV36R104/InvestigationSession.cs | 54 |             data.namespaceId="conroi.investigation.v36.r104"; |
| Assets/Scripts/InvestigationV36R104/InvestigationSession.cs | 230 |                 if(incoming==null//incoming.schema!=1//incoming.namespaceId!="conroi.investigation.v36.r104"//!float.IsFinite(incoming.position.x)//!float.IsFinite(incoming.position.y)//!float.IsFinite(incoming.position.z))throw new Exception("Schema/namespace/vị trí không hợp lệ; không migration sa |
| Assets/Scripts/InvestigationV36R104/InvestigationSessionUI.cs | 4 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/MechanismPresentation.cs | 2 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/PresentationHands.cs | 2 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/RepairHandBinding.cs | 2 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R104/ReturnGateMechanism.cs | 4 | namespace ConRoi.Investigation.V36.R104 |
| Assets/Scripts/InvestigationV36R105/InvestigationActor.cs | 2 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/InvestigationEvidence.cs | 5 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/InvestigationEvidence.cs | 50 |         public int schema=1; public string namespaceId="conroi.investigation.v36.r105"; |
| Assets/Scripts/InvestigationV36R105/InvestigationInteractable.cs | 3 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/InvestigationReviewUI.cs | 2 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/InvestigationSession.cs | 8 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/InvestigationSession.cs | 28 |         public string SavePath => Path.Combine(string.IsNullOrEmpty(SaveDirectoryOverride)?Application.persistentDataPath:SaveDirectoryOverride,"InvestigationV36","r105","prototype.json"); |
| Assets/Scripts/InvestigationV36R105/InvestigationSession.cs | 54 |             data.namespaceId="conroi.investigation.v36.r105"; |
| Assets/Scripts/InvestigationV36R105/InvestigationSession.cs | 230 |                 if(incoming==null//incoming.schema!=1//incoming.namespaceId!="conroi.investigation.v36.r105"//!float.IsFinite(incoming.position.x)//!float.IsFinite(incoming.position.y)//!float.IsFinite(incoming.position.z))throw new Exception("Schema/namespace/vị trí không hợp lệ; không migration sa |
| Assets/Scripts/InvestigationV36R105/InvestigationSessionUI.cs | 4 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/MechanismPresentation.cs | 2 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/PresentationHands.cs | 2 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/RepairHandBinding.cs | 2 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R105/ReturnGateMechanism.cs | 4 | namespace ConRoi.Investigation.V36.R105 |
| Assets/Scripts/InvestigationV36R106/InvestigationActor.cs | 2 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/InvestigationEvidence.cs | 5 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/InvestigationEvidence.cs | 50 |         public int schema=1; public string namespaceId="conroi.investigation.v36.r106"; |
| Assets/Scripts/InvestigationV36R106/InvestigationInteractable.cs | 3 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/InvestigationReviewUI.cs | 2 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/InvestigationSession.cs | 8 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/InvestigationSession.cs | 28 |         public string SavePath => Path.Combine(string.IsNullOrEmpty(SaveDirectoryOverride)?Application.persistentDataPath:SaveDirectoryOverride,"InvestigationV36","r106","prototype.json"); |
| Assets/Scripts/InvestigationV36R106/InvestigationSession.cs | 59 |             data.namespaceId="conroi.investigation.v36.r106"; |
| Assets/Scripts/InvestigationV36R106/InvestigationSession.cs | 237 |                 if(incoming==null//incoming.schema!=1//incoming.namespaceId!="conroi.investigation.v36.r106"//!float.IsFinite(incoming.position.x)//!float.IsFinite(incoming.position.y)//!float.IsFinite(incoming.position.z))throw new Exception("Schema/namespace/vị trí không hợp lệ; không migration sa |
| Assets/Scripts/InvestigationV36R106/InvestigationSessionUI.cs | 4 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/MechanismPresentation.cs | 2 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/PresentationHands.cs | 2 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/RepairHandBinding.cs | 2 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/ReturnGateMechanism.cs | 4 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R106/TrialTimeline.cs | 3 | namespace ConRoi.Investigation.V36.R106 |
| Assets/Scripts/InvestigationV36R107/FullInvestigationData.cs | 5 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/FullInvestigationData.cs | 44 |         public string id,revision,startLocation; public bool testOnly; |
| Assets/Scripts/InvestigationV36R107/FullInvestigationData.cs | 64 |         public int schema=2; public string namespaceId="conroi.investigation.v36.fullcase",catalogHash,location,held=""; |
| Assets/Scripts/InvestigationV36R107/FullInvestigationInterview.cs | 4 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/FullInvestigationInterview.cs | 7 |     // load-context identity. This boundary supports full-case IDs without changing r107 IDs. |
| Assets/Scripts/InvestigationV36R107/FullInvestigationLetters.cs | 5 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/FullInvestigationPersistence.cs | 11 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/FullInvestigationPersistence.cs | 116 |             Require(s!=null&&s.schema==2&&s.namespaceId=="conroi.investigation.v36.fullcase"&&s.catalogHash==catalogHash,"Sai schema, namespace hoặc catalog/feature revision; không tự chuyển tiến trình."); |
| Assets/Scripts/InvestigationV36R107/FullInvestigationPersistence.cs | 145 |         public static string SavePathFor(string profile)=>Path.Combine(Path.GetFullPath(profile),"InvestigationV36","fullcase","case.json"); |
| Assets/Scripts/InvestigationV36R107/FullInvestigationPersistence.cs | 191 |                 ValidateState(incoming);state=incoming;ResetTransient();Publish(false);return Done("Đã nhập dữ liệu r107 đã kiểm. Chưa suy tiến trình toàn tuyến hoặc kết luận mới; tệp nguồn không đổi.");} |
| Assets/Scripts/InvestigationV36R107/FullInvestigationPersistence.cs | 192 |             catch(Exception){return Fail("import","Không nhập được hồ sơ r107; dữ liệu hiện tại được giữ.");} |
| Assets/Scripts/InvestigationV36R107/FullInvestigationProducers.cs | 5 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/FullInvestigationRuntime.cs | 6 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/FullInvestigationRuntime.cs | 18 |         public bool TestOnly=>catalog.testOnly; |
| Assets/Scripts/InvestigationV36R107/FullInvestigationRuntime.cs | 38 |             if(!catalog.testOnly){productBindings=bindings==null?null:Copy(bindings);ValidateProductBindings();} |
| Assets/Scripts/InvestigationV36R107/FullProductConfiguration.cs | 7 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/FullProductConfiguration.cs | 53 |             if(definitions==null//definitions.testOnly)return FullActionResult.Fail("product-catalog","Cần catalog sản phẩm tường minh; không dùng catalog chưa nghiệm thu."); |
| Assets/Scripts/InvestigationV36R107/FullProductConfiguration.cs | 78 |             if(TestOnly)return FullActionResult.Ok("Mô phỏng chưa nghiệm thu, không chứng nhận review sản phẩm."); |
| Assets/Scripts/InvestigationV36R107/FullProductConfiguration.cs | 87 |             if(TestOnly)return FullActionResult.Ok("Presenter mô phỏng chưa nghiệm thu, không phải media sản phẩm."); |
| Assets/Scripts/InvestigationV36R107/InvestigationActor.cs | 2 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationComparisonViews.cs | 7 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationConclusionCommit.cs | 6 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationEvidence.cs | 5 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationEvidence.cs | 50 |         public int schema=1; public string namespaceId="conroi.investigation.v36.r107"; |
| Assets/Scripts/InvestigationV36R107/InvestigationInspectionControls.cs | 4 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationInteractable.cs | 3 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationInterview.cs | 6 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationInterviewData.cs | 4 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationNoteProvenance.cs | 5 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationOnboarding.cs | 3 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationReviewUI.cs | 2 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationSaveFile.cs | 5 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationSaveFile.cs | 44 |             try {var log=System.IO.Path.GetFullPath(path.Replace('\\','/').Contains("/PreviewProfiles/feedback07-")?"LocalPreviewEvidence/feedback-07/io.jsonl":"LocalPreviewEvidence/feedback-06/io.jsonl"); |
| Assets/Scripts/InvestigationV36R107/InvestigationSaveValidation.cs | 6 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationSaveValidation.cs | 42 |             if (incoming == null // incoming.schema != 1 // incoming.namespaceId != "conroi.investigation.v36.r107") |
| Assets/Scripts/InvestigationV36R107/InvestigationSession.cs | 8 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/InvestigationSession.cs | 28 |         public string SavePath => Path.Combine(string.IsNullOrEmpty(SaveDirectoryOverride)?Application.persistentDataPath:SaveDirectoryOverride,"InvestigationV36","r107","prototype.json"); |
| Assets/Scripts/InvestigationV36R107/InvestigationSession.cs | 69 |             data.namespaceId="conroi.investigation.v36.r107"; |
| Assets/Scripts/InvestigationV36R107/InvestigationSessionUI.cs | 4 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/MechanismPresentation.cs | 2 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/PresentationHands.cs | 2 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/RepairHandBinding.cs | 2 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/ReturnGateMechanism.cs | 4 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/InvestigationV36R107/TrialTimeline.cs | 3 | namespace ConRoi.Investigation.V36.R107 |
| Assets/Scripts/KhoiDong/ChuongTruongHocV37.cs | 7 | // Optional continuation, serialized only in the v37 scene. The v36 milestone |
| Assets/Scripts/KiemThuLichSu/R30WalkReview.cs | 130 |   var bridge=Resources.Load<TextAsset>("VerificationV36/bridge");var link=JObject.Parse(bridge.text)["connections"][0].Select(P).Reverse().ToArray(); |
| Assets/Scripts/KiemThuLichSu/R30WalkReview.cs | 136 |   var route=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/route").text)["route"].Select(P).ToArray(); |
| Assets/Scripts/KiemThuLichSu/R30WalkReview.cs | 167 |   var route=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/route").text)["route"].Select(P).ToArray(); |
| Assets/Scripts/KiemThuLichSu/R32WalkReview.cs | 131 |   var bridge=Resources.Load<TextAsset>("VerificationV36/bridge");var link=JObject.Parse(bridge.text)["connections"][0].Select(P).Reverse().ToArray(); |
| Assets/Scripts/KiemThuLichSu/R32WalkReview.cs | 137 |   var route=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/route").text)["route"].Select(P).ToArray(); |
| Assets/Scripts/KiemThuLichSu/R32WalkReview.cs | 233 |   var route=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/route").text)["route"].Select(P).ToArray(); |
| Assets/Scripts/KiemThuLichSu/R35WalkReview.cs | 141 |   var route=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/route").text)["route"].Select(P).ToArray(); |
| Assets/Scripts/KiemThuLichSu/R36IntegrationReview.cs | 145 |   var route=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/route").text)["route"].Select(P).ToArray(); |
| Assets/Scripts/KiemThuLichSu/R37LakeReview.cs | 96 |   yield return Walk(new Vector3(682.23f,1.14f,492.19f),"LEAVE_bridge_footway");yield return Walk(new Vector3(688.34f,1.14f,487.02f),"LEAVE_bridge_end");yield return Walk(new Vector3(703.95f,.95f,484.53f),"LEAVE_land_link");var link=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/bridge").te |
| Assets/Scripts/KiemThuLichSu/R38LakeReview.cs | 113 |   yield return Walk(new Vector3(682.23f,1.14f,492.19f),"LEAVE_bridge_footway");yield return Walk(new Vector3(688.34f,1.14f,487.02f),"LEAVE_bridge_end");yield return Walk(new Vector3(703.95f,.95f,484.53f),"LEAVE_land_link");var link=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/bridge").te |
| Assets/Scripts/KiemThuLichSu/R39LakeReview.cs | 121 |   yield return Walk(new Vector3(682.23f,1.14f,492.19f),"LEAVE_bridge_footway");yield return Walk(new Vector3(688.34f,1.14f,487.02f),"LEAVE_bridge_end");yield return Walk(new Vector3(703.95f,.95f,484.53f),"LEAVE_land_link");var link=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/bridge").te |
| Assets/Scripts/KiemThuLichSu/R42JourneyReview.cs | 104 |   var link=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/bridge").text)["connections"][0].Select(P).Reverse().ToArray();foreach(var v in link.Where((v,i)=>i%4==0//i==link.Length-1))yield return Walk(v,"ramp");yield return Walk(new Vector3(718.7f,0,481.5f),"lake_exit");var wake=Item(TuongT |
| Assets/Scripts/KiemThuLichSu/R42JourneyReview.cs | 106 |   var route=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/route").text)["route"].Select(P).ToArray();for(int i=166;i<244;i+=3)yield return Walk(route[i],"market_street_"+i); |
| Assets/Scripts/KiemThuLichSu/R42JourneyReview.cs | 114 |   var schoolRoute=JObject.Parse(Resources.Load<TextAsset>("VerificationV36/route").text); |
| Assets/PreviewLocal/Areas03/Khu_homestay.prefab | 6437 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/B1_Xuong_Go_TEST_ONLY.mat | 10 |   m_Name: B1_Xuong_Go_TEST_ONLY |
| Assets/PreviewLocal/ArtPass02/NhanVat_chu_homestay.prefab | 71 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_khai.prefab | 1005 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_lan.prefab | 599 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_lan_ga.prefab | 229 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_npc.bao.prefab | 266 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_npc.ha.prefab | 1074 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_npc.mai.prefab | 919 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_npc.phuong.prefab | 1081 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_phuong_ga.prefab | 454 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/ArtPass02/NhanVat_tung.prefab | 759 |   m_EditorClassIdentifier: Assembly-CSharp::ConRoi.PreviewLocal.PreviewLocalActorPresentation |
| Assets/PreviewLocal/Editor/PreviewLocalAreas.cs | 3 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalAreas.cs | 4 | const string AreaRoot="Assets/PreviewLocal/Areas03"; |
| Assets/PreviewLocal/Editor/PreviewLocalAreas.cs | 23 | var map=GameObject.Find("World/Map_r107_reused_LOCAL");var all=map.GetComponentsInChildren<Transform>(true);var crown=all.First(t=>t.name=="Pine_Crown").gameObject;var flower=all.First(t=>t.name=="FlowerModule_0").gameObject;var chair=all.First(t=>t.name=="Ghe_Sinh_Vien_V37").gameObject;var story=As |
| Assets/PreviewLocal/Editor/PreviewLocalAreas.cs | 56 | static void AreasInventory(){var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(!cfg//cfg.gameObject.scene.path!=ScenePath)throw new Exception("Preview scene only");var map=GameObject.Find("World/Map_r107_reused_LOCAL");var matches=map.GetComponentsInChildren<Rend |
| Assets/PreviewLocal/Editor/PreviewLocalArtAudit.cs | 2 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalArtAudit.cs | 3 | static void ArtAudit(){var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(!cfg)throw new Exception("Preview scene only");var rows=new JArray();foreach(var path in new[]{"Assets/Art/InvestigationV36/R104/Khai.fbx","Assets/Art/InvestigationV36/R104/Ha.fbx","Assets/A |
| Assets/PreviewLocal/Editor/PreviewLocalArtAudit.cs | 4 | var map=GameObject.Find("World/Map_r107_reused_LOCAL");var landmarks=new JArray(map.GetComponentsInChildren<Transform>(true).Where(t=>t.name.Contains("Spawn")//t.name.Contains("Khai")//t.name.Contains("Ha_")//t.name.Contains("table")//t.name.Contains("203")).Select(t=>new JObject{["path"]=PathOf(t), |
| Assets/PreviewLocal/Editor/PreviewLocalArtPass.cs | 3 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalArtPass.cs | 4 | const string ArtRoot="Assets/PreviewLocal/ArtPass02"; |
| Assets/PreviewLocal/Editor/PreviewLocalArtPass.cs | 7 | static GameObject ArtClone(GameObject source,string name,Transform parent,Vector3 ground,float size=0,bool asHeight=false){var g=UnityEngine.Object.Instantiate(source,parent);g.name=name;foreach(var c in g.GetComponentsInChildren<MonoBehaviour>(true))UnityEngine.Object.DestroyImmediate(c);foreach(va |
| Assets/PreviewLocal/Editor/PreviewLocalArtPass.cs | 11 | static GameObject ArtModel(string name){string original=name=="Khai"//name=="Ha"?"Assets/Art/InvestigationV36/R104/"+name+".fbx":"Assets/PreviewLocal/Characters/"+name+"_PREVIEW.fbx";string path=ArtRoot+"/"+name+"_Generic.fbx";if(!AssetDatabase.LoadAssetAtPath<GameObject>(path)){AssetDatabase.CopyAs |
| Assets/PreviewLocal/Editor/PreviewLocalArtPass.cs | 17 | var marker=GO("ArtPass02_Applied",GameObject.Find("World").transform);var stone=ArtMaterial("Nen_da_xam",new Color(.27f,.29f,.27f));var wood=ArtMaterial("Go_cu",new Color(.23f,.15f,.09f));var plaster=ArtMaterial("Tuong_vo_i",new Color(.63f,.61f,.52f));var map=GameObject.Find("World/Map_r107_reused_L |
| Assets/PreviewLocal/Editor/PreviewLocalArtPass.cs | 19 | foreach(var actor in map.GetComponentsInChildren<ConRoi.Investigation.V36.R107.InvestigationActor>(true))foreach(var rr in actor.GetComponentsInChildren<Renderer>(true))rr.enabled=false; |
| Assets/PreviewLocal/Editor/PreviewLocalArtPolish.cs | 2 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalArtPolish.cs | 11 | var stages=new JArray();var map=GameObject.Find("World/Map_r107_reused_LOCAL");foreach(var root in map.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Reconstruction_stage"//t.name=="Repair_clip_illustration"))stages.Add(new JObject{["root"]=PathOf(root),["nodes"]=new JArray(root.GetCompo |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 1 | using System;using System.IO;using System.Linq;using System.Collections.Generic;using Newtonsoft.Json.Linq;using UnityEngine;using UnityEngine.UI;using UnityEngine.EventSystems;using UnityEngine.InputSystem.UI;using UnityEditor;using UnityEditor.Events;using UnityEditor.SceneManagement;using UnityEn |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 3 | namespace ConRoi.PreviewLocal { |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 4 | public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 13 |  Directory.CreateDirectory("Assets/PreviewLocal"); |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 27 |  var originalRoots=scene.GetRootGameObjects();var world=GO("World");var map=GO("Map_r107_reused_LOCAL",world.transform);foreach(var r in originalRoots)r.transform.SetParent(map.transform,true); |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 31 |  AssetDatabase.CreateAsset(data,"Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset");config.Data=data; |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 45 |  else {visual=Block("Bảng/đạo cụ thay thế TEST ONLY",target.transform,Vector3.zero,new Vector3(.55f,.7f,.08f));UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());} |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 56 |  var footer=BoxUI("Footer",canvasGo.transform,Vector2.zero,new Vector2(1,.12f),new Color(.025f,.06f,.075f,.96f));config.Prompt=TextUI("Prompt",footer.transform,"E tương tác",new Vector2(0,.5f),Vector2.one,25,Color.white);config.Footer=TextUI("TestOnly warning",footer.transform,"PREVIEW LOCAL • TEST  |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 61 |  var ending=GO("Ending");config.EndingStage=ending.transform;var endingPanel=BoxUI("Presenter tạm",canvasGo.transform,new Vector2(.22f,.84f),new Vector2(.98f,.89f),new Color(.03f,.09f,.08f));config.EndingText=TextUI("Text",endingPanel.transform,"ENDING • media tạm TEST ONLY",Vector2.zero,Vector2.one |
| Assets/PreviewLocal/Editor/PreviewLocalAssembly.cs | 65 |  File.WriteAllText(EvidencePath+"/assembly.json",new JObject{["scene"]=ScenePath,["targets"]=targets.Count,["mapOrigins"]=JObject.FromObject(origins.ToDictionary(x=>x.Key,x=>x.Value.ToString())),["profile"]=config.ProfileKey,["catalog"]=AssetDatabase.GetAssetPath(data),["testOnly"]=true}.ToString()) |
| Assets/PreviewLocal/Editor/PreviewLocalBindViews.cs | 1 | using System;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.Rendering.Universal;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalBindViews.cs | 2 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalBindViews.cs | 3 | static void BindViews(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.path!=ScenePath//cfg.gameObject.scene.isDirty)throw new Exception("Clean preview onl |
| Assets/PreviewLocal/Editor/PreviewLocalBindViews.cs | 6 | var camera=root.GetComponentInChildren<Camera>(true);camera.gameObject.SetActive(true);camera.enabled=false;camera.cullingMask=1<<30;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.13f,.17f,.18f);if(!camera.GetComponent<UniversalAdditionalCameraData>())camera.gameObje |
| Assets/PreviewLocal/Editor/PreviewLocalEditor.cs | 2 | namespace ConRoi.PreviewLocal { |
| Assets/PreviewLocal/Editor/PreviewLocalEditor.cs | 3 | [InitializeOnLoad] public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalEditor.cs | 5 | public const string EvidencePath="LocalPreviewEvidence"; static double next; static string last {get=>SessionState.GetString("PreviewLocal.CommandNonce","");set=>SessionState.SetString("PreviewLocal.CommandNonce",value);} |
| Assets/PreviewLocal/Editor/PreviewLocalEditor.cs | 8 | static PreviewLocalEditor(){} |
| Assets/PreviewLocal/Editor/PreviewLocalEditor.cs | 12 | try{string action=(string)c["action"];if(action=="feedback09-check")ConRoi.Gameplay.EditorChecks.PreviewLocalRouteChecks.RunFeedback09((string)c["path"]);else if(action=="feedback09-audit")Feedback09Audit();else if(action=="feedback08-foliage")Feedback08Foliage();else if(action=="feedback08-west-pol |
| Assets/PreviewLocal/Editor/PreviewLocalEditor.cs | 14 | public static void Report(){var scene=SceneManager.GetActiveScene();var roots=scene.GetRootGameObjects();var rows=new JArray(); foreach(var r in roots)rows.Add(new JObject{["name"]=r.name,["active"]=r.activeSelf,["position"]=r.transform.position.ToString(),["children"]=r.transform.childCount});var l |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05.cs | 3 | namespace ConRoi.PreviewLocal { public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05.cs | 4 |  const string F5="LocalPreviewEvidence/feedback-05"; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05.cs | 10 |  static void FeedbackDetail(){Physics.SyncTransforms();var rows=new JArray();foreach(float x in new[]{840f,845,850,855,860,865})foreach(float z in new[]{100f,150,200,210,220,230,240,250,260,300,350,400}){var hits=Physics.RaycastAll(new Vector3(x,80,z),Vector3.down,150).Where(h=>!h.collider.name.Star |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05.cs | 14 |  const string FAsset="Assets/PreviewLocal/Feedback05"; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05.cs | 16 |  static void FeedbackFix(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Never interrupt Play");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(!cfg//cfg.gameObject.scene.path!=ScenePath//cfg.gameObject.scene.isDirty)throw new Exceptio |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05.cs | 30 |  foreach(var t in cfg.Targets.Where(t=>t.LocationId=="workshop"&&t.Action==ConRoi.Interaction.InteractionAction.Evidence)){var before=FRow(t.transform);if(positions.TryGetValue(t.StableId,out var p))t.transform.localPosition=p;changes.Add(new JObject{["before"]=before,["after"]=FRow(t.transform),["f |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05.cs | 34 |  static void FeedbackVerify(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Read saved Edit scene");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();var rows=new JArray();Physics.SyncTransforms();foreach(float z in new[]{82f,100,180,185,19 |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05.cs | 35 |  static void FeedbackTail(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Preserve dirty scene");var map=GameObject.Find("Wor |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Play.cs | 2 | using ConRoi.Interaction;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Play.cs | 3 | namespace ConRoi.Gameplay.EditorChecks { public static partial class PreviewLocalRouteChecks { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Play.cs | 4 |  public static void RunFeedback05Play(){if(EditorApplication.isPlayingOrWillChangePlaymode//UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Preserve current session/dirty scene first");SessionState.SetBool("PreviewLocal.PreserveFailedSave",false);RunPreview();S |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Play.cs | 15 |  static IEnumerator FSave(string label){File.WriteAllText(Path.Combine(output,label+"-live-before-save.json"),S.ExportStateJson());yield return Key(UnityEngine.InputSystem.Key.F5);if(!S.LastMessage.StartsWith("Đã lưu")){SessionState.SetBool("PreviewLocal.PreserveFailedSave",true);File.WriteAllText(P |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Play.cs | 20 |  yield return FWorld("travel.office.garden");C("locked_garden_not_unlocked",S.Location=="office"&&!S.CanTravel("garden"));yield return Shot("locked-garden-feedback");yield return FGo("workshop");yield return FWorld("evidence.slide");point=h.Movement.transform.position;interactions=h.RayInteractions; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Resume.cs | 1 | using System;using System.IO;using System.Linq;using System.Collections;using UnityEngine;using UnityEditor;using UnityEngine.InputSystem;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Resume.cs | 2 | namespace ConRoi.Gameplay.EditorChecks { public static partial class PreviewLocalRouteChecks { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Resume.cs | 3 |  public static void RunFeedback05Resume(){RunFeedback05Play();SessionState.SetBool("PreviewLocal.Feedback05Play",false);SessionState.SetBool("PreviewLocal.Feedback05Resume",true);string key="feedback05-resume-"+Guid.NewGuid().ToString("N");var dir=Path.GetFullPath("PreviewProfiles/"+key+"/Investigat |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Resume.cs | 4 |  static IEnumerator Feedback05Resume(){yield return Delay(.6);C("resume_initially_no_implicit_progress",S.GetRecords().Length==0);yield return FWorld("actor.office");yield return Click(S.GetConversationTopics().Single(t=>t.Id=="phuong.direction.homestay").Question);yield return Close();yield return  |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback05Resume.cs | 6 |  yield return FWorld("table.workshop");C("E_reconstruction_modal",S.Modal==FullCaseModal.Reconstruction&&!S.CanMove);yield return Shot("reconstruction-modal");yield return Close();yield return FGo("office");var actor=h.Targets["actor.office"].GetComponentInChildren<ConRoi.Dialogue.ActorPresentation> |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06.cs | 3 | namespace ConRoi.PreviewLocal { public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06.cs | 4 | const string F6Dir="LocalPreviewEvidence/feedback-06"; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06.cs | 11 | Directory.CreateDirectory("Assets/PreviewLocal/Feedback06");AssetDatabase.Refresh();var changes=new JArray(); |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06.cs | 14 | var map=GameObject.Find("World/Map_r107_reused_LOCAL");var chair=map.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Ghe_Sinh_Vien_V37").gameObject; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06.cs | 32 | AssetDatabase.CreateAsset(mesh,"Assets/PreviewLocal/Feedback06/"+mesh.name+".asset");merged.sharedMesh=mesh;foreach(var r in parts)r.enabled=false;} |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06.cs | 41 | foreach(string id in new[]{"r03","r12"}){var target=cfg.Targets.Single(t=>t.Key=="evidence."+id);var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/InvestigationV36/R104/"+id.ToUpperInvariant()+".fbx");if(model){var paper=target.transform.Find("Tai_lieu_tren_ban");if(paper)paper.gameObj |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06.cs | 65 | PrefabUtility.SaveAsPrefabAsset(root.gameObject,"Assets/PreviewLocal/Feedback06/Trang_tri_"+loc+".prefab"); |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 1 | using System;using System.IO;using System.Linq;using System.Collections;using Newtonsoft.Json.Linq;using UnityEditor;using UnityEngine;using UnityEngine.InputSystem;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 2 | namespace ConRoi.Gameplay.EditorChecks {public static partial class PreviewLocalRouteChecks { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 3 | public static void RunFeedback06(){RunFeedback05Play();SessionState.SetBool("PreviewLocal.Feedback05Play",false);SessionState.SetBool("PreviewLocal.Feedback06",true);SessionState.SetBool("PreviewLocal.Feedback06Photos",false);SessionState.SetString("PreviewLocal.RouteProfile","feedback06-io-"+Guid.N |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 4 | public static void RunFeedback06Recovery(){RunFeedback06();SessionState.SetString("PreviewLocal.Feedback06Mode","recover");SessionState.SetString("PreviewLocal.RouteProfile","feedback06-io-8ab1f21de616489aaee3ece886165721");} |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 5 | static IEnumerator Feedback06(){yield return Delay(.6);if(SessionState.GetString("PreviewLocal.Feedback06Mode","")=="recover"){SessionState.EraseString("PreviewLocal.Feedback06Mode");yield return Page("Load");yield return Close();C("recover_committed_not_temp",S.HasRecordedObservation("hook",0)&&S.L |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 10 | yield return FSave("after_controlled_lock_released");yield return FGo("office");yield return Key(UnityEngine.InputSystem.Key.F6);C("recovery_same_profile_no_temp_load",S.ExportStateJson()==live&&S.Location=="workshop");SessionState.SetBool("PreviewLocal.Feedback06",false);} |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 11 | public static void RunFeedback06Photos(string stage){if(EditorApplication.isPlayingOrWillChangePlaymode//UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Preserve state first");SessionState.SetBool("PreviewLocal.PreserveFailedSave",false);RunPreview();SessionSta |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 12 | var prior=JObject.Parse(File.ReadAllText("LocalPreviewEvidence/route_20261111_172604/results.json"));string key="feedback06-visual-"+Guid.NewGuid().ToString("N");string dir=Path.GetFullPath("PreviewProfiles/"+key+"/InvestigationV36/fullcase");Directory.CreateDirectory(dir);foreach(string name in new |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 14 | if(SessionState.GetString("PreviewLocal.Feedback06PhotoStage","")=="overview08-station"){ |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 15 | yield return FAim(h.Movement.transform.position+Vector3.forward*8+Vector3.up*1.3f);yield return Shot("overview08-station-room");yield return FAim(h.Movement.transform.position+new Vector3(-12,2,-20));yield return Shot("overview08-station-outlook");yield return FWorld("appointment");C("F08_station_E_ |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 16 | if(SessionState.GetString("PreviewLocal.Feedback06PhotoStage","").EndsWith("-station")){yield return FAim(h.Movement.transform.position+Vector3.forward*8+Vector3.up*1.3f);yield return Shot(SessionState.GetString("PreviewLocal.Feedback06PhotoStage","")+"-entrance");File.WriteAllText(Path.Combine(outp |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 17 | yield return Page("Hồ sơ");yield return Click("Chủ động quay lại điều tra • checkpoint trước chốt");yield return Close();string stage=SessionState.GetString("PreviewLocal.Feedback06PhotoStage","before");var poses=new JArray(); |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 21 | SessionState.SetBool("PreviewLocal.Feedback06Photos",false);yield break;} |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 24 | yield return FGo("garden");foreach(var dir in new[]{new Vector3(-50,4,80),new Vector3(80,4,60)}){yield return FAim(h.Movement.transform.position+dir);yield return Shot("corrected-garden-"+(dir.x<0?"west":"east"));poses.Add(new JObject{["position"]=h.Movement.transform.position.ToString("F4"),["eye"] |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 30 | SessionState.SetBool("PreviewLocal.Feedback06Photos",false);yield break;} |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 34 | yield return FGo("workshop");yield return FGo("homestay");C("changed_board_two_way",S.Location=="homestay"&&S.CanMove);yield return FSave("after-decor");string expected=S.ExportStateJson();yield return FGo("office");yield return Key(UnityEngine.InputSystem.Key.F6);C("after_decor_save_load_spawn_inpu |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 42 | C("typing_blocks_world_and_save_load_shortcuts",S.Modal==FullCaseModal.Cipher&&Vector3.Distance(pos,h.Movement.transform.position)<.01f&&h.RayInteractions==n&&S.ExportStateJson()==state&&good.SequenceEqual(File.ReadAllBytes(FullInvestigationRuntime.SavePathFor(h.Profile))));yield return Text("Cụm hồ |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback06Checks.cs | 44 | }File.WriteAllText(Path.Combine(output,"photo-poses.json"),poses.ToString());SessionState.SetBool("PreviewLocal.Feedback06Photos",false);} |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 1 | using UnityEditor.SceneManagement;using System;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.InteropServices;using System.Security.Cryptography;using Newtonsoft.Json.Linq;using UnityEngine;using UnityEditor;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 2 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 3 | const string F7="LocalPreviewEvidence/feedback-07"; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 13 | static void Feedback07Io(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");string dir=Path.GetFullPath("PreviewProfiles/feedback07-io-"+Guid.NewGuid().ToString("N"));string path=FullInvestigationRuntime.SavePathFor(dir);Directory.CreateDirectory(Path.GetDirectoryN |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 15 | for(int i=0;i<6;i++){string payload=i%2==0?next:good;var r=new JObject{["step"]=i,["utc"]=DateTime.UtcNow.ToString("O"),["source"]=path+".tmp",["destination"]=path,["backup"]=JValue.CreateNull(),["beforeDestination"]=F7File(path),["beforeSource"]=F7File(path+".tmp"),["usersBefore"]=F7Users(path),["c |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 18 | static void Feedback07Inventory(){var assets=new JArray();foreach(string f in new[]{"Assets/Art/InvestigationV36/R104/MECHANISM.fbx","Assets/Art/InvestigationV36/R104/EVIDENCE.fbx","Assets/Art/Gameplay/LakeMarketV34/StoryProps.fbx"}){var g=AssetDatabase.LoadAssetAtPath<GameObject>(f);assets.Add(new  |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 19 | static void Feedback07Visual(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty//cfg.gameObject.scene.path!=ScenePath)throw new Exception("Clean prev |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 20 | var evidence=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/InvestigationV36/R104/EVIDENCE.fbx");var mechanism=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/InvestigationV36/R104/MECHANISM.fbx"); |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 22 | for(int i=0;i<ids.Length;i++){var t=cfg.Targets.Single(x=>x.Key=="evidence."+ids[i]);var source=(i==0?mechanism:evidence).transform.Find(nodes[i]);if(!source)throw new Exception("Missing node "+nodes[i]);var table=t.transform.Find("Ban_vat_chung");var paper=t.transform.Find("Tai_lieu_tren_ban");if(! |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 24 | var terrain=GameObject.Find("World/CanhQuan_Layout04");var crown=GameObject.Find("World/Map_r107_reused_LOCAL").GetComponentsInChildren<Transform>(true).First(t=>t.name=="Pine_Crown").gameObject;wood=AssetDatabase.LoadAssetAtPath<Material>("Assets/PreviewLocal/ArtPass02/Areas03_Go_cu.mat");Physics.S |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 26 | PrefabUtility.SaveAsPrefabAsset(root.gameObject,"Assets/PreviewLocal/Feedback07/CanhTrung_Thong.prefab");Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(cfg.gameObject.scene);EditorSceneManager.SaveScene(cfg.gameObject.scene,ScenePath);AssetDatabase.SaveAssets();File.WriteAllText(F7+"/vis |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback07.cs | 28 | static void Feedback07Adjust(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Clean saved preview required");var root=GameObje |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 3 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 4 | const string F8="LocalPreviewEvidence/feedback-08",F8Assets="Assets/PreviewLocal/Feedback08"; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 9 | var map=GameObject.Find("World/Map_r107_reused_LOCAL");var crown=map.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Pine_Crown").gameObject;var chair=map.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Ghe_Sinh_Vien_V37").gameObject;var story=AssetDatabase.LoadAssetAtPath<Game |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 31 | static void Feedback08SurfaceSurvey(){var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();Physics.SyncTransforms();var output=new JObject();foreach(string id in new[]{"school","slope"}){var zone=cfg.Zones[Array.IndexOf(cfg.LocationIds,id)];var at=zone.position;output[ |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 36 | var slope=GameObject.Find("World/Map_r107_reused_LOCAL").transform.Find("DaLat_Slope_V39");var structural=new[]{"Road","Slope_Understructure","House_Retaining_Plinth","DaLat_House_Plaster","Pitched_Roof","Wooden_Door","Tung_Door_Panel"};slope.gameObject.SetActive(true);foreach(var t in slope.GetComp |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 41 | var crown=GameObject.Find("World/Map_r107_reused_LOCAL").GetComponentsInChildren<Transform>(true).First(t=>t.name=="Pine_Crown").gameObject;Physics.SyncTransforms();foreach(float z in new[]{80f,99f,125f,151f,175f}){float x=843+(z%3)*2;var tree=GO("Thong_ngo_van_phong_"+z,patch).transform;tree.positi |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 46 | foreach(string name in new[]{"Doi_xa_tay","Doi_xa_nam","Mat_cat_noi_dia_hinh"}){var t=terrain.Find(name);var filter=t.GetComponent<MeshFilter>();var original=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/PreviewLocal/Layout04/"+name+".asset");var mesh=filter.sharedMesh;var v=original.vertices;for(int  |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 48 | var source=GameObject.Find("World/Map_r107_reused_LOCAL");var crown=source.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Pine_Crown").gameObject; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback08.cs | 55 | static void Feedback08Foliage(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Save first");var actor=cfg.Zones[Array.IndexOf( |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09.cs | 4 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09.cs | 5 | const string F9="LocalPreviewEvidence/feedback-09"; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09Checks.cs | 2 | using System;using System.IO;using System.Linq;using System.Collections;using Newtonsoft.Json.Linq;using UnityEditor;using UnityEngine;using UnityEngine.InputSystem;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09Checks.cs | 3 | namespace ConRoi.Gameplay.EditorChecks {public static partial class PreviewLocalRouteChecks { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09Checks.cs | 4 | public static void RunFeedback09(string mode){RunFeedback05Play();SessionState.SetBool("PreviewLocal.Feedback05Play",false);SessionState.SetBool("PreviewLocal.Feedback09",true);SessionState.SetString("PreviewLocal.Feedback09Mode",mode);SessionState.SetString("PreviewLocal.RouteProfile","feedback09-" |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09Checks.cs | 7 | string mode=SessionState.GetString("PreviewLocal.Feedback09Mode","baseline");SessionState.SetBool("PreviewLocal.Feedback09",false); |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09Checks.cs | 18 | File.WriteAllText(Path.Combine(output,"clip-timeline-TEST_ONLY.json"),samples.ToString());yield return Close();} |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09Checks.cs | 19 | for(int repeat=0;repeat<3;repeat++){yield return FWorld("table.workshop");yield return Click("Buông dây");var ts=new JArray();while(S.TrialRunning){ts.Add(new JObject{["time"]=S.TrialTime,["state"]=JObject.FromObject(S.TrialState)});yield return Delay(.05);}File.WriteAllText(Path.Combine(output,"rel |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback09Checks.cs | 20 | yield return FWorld("table.workshop");yield return Click("Móc vướng");yield return Wait(()=>S.TrialTime>5.1f,"hook_visible_running");yield return Click("Pause tay");yield return Shot09("hook-before-clear");yield return Click("Bỏ giữ");var clear=new JArray();while(S.TrialRunning){clear.Add(new JObjec |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback10Checks.cs | 1 | using System;using System.IO;using System.Linq;using System.Collections;using Newtonsoft.Json.Linq;using UnityEngine;using UnityEngine.InputSystem;using UnityEditor;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback10Checks.cs | 2 | namespace ConRoi.Gameplay.EditorChecks { public static partial class PreviewLocalRouteChecks { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback10Checks.cs | 7 | var cfg=ConRoi.PreviewLocal.PreviewLocalPlay.Config; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback10Checks.cs | 8 | File.WriteAllText(Path.Combine(output,"review-blockers.json"),new JObject{["testOnly"]=S.TestOnly,["fallChainReviewed"]=cfg.Data.Catalog.fallChainReviewed,["rules"]=JArray.FromObject(cfg.Data.Catalog.conclusions.Select(r=>new {r.id,r.reviewed})),["trialPhysicalContact"]=cfg.TrialView.Gate.checkPlaye |
| Assets/PreviewLocal/Editor/PreviewLocalFeedback10Checks.cs | 12 | trace.Add(new JObject{["time"]=S.TrialTime,["final"]=true,["state"]=JObject.FromObject(S.TrialState)});File.WriteAllText(Path.Combine(output,"trial-"+trial+"-TEST_ONLY.json"),trace.ToString());yield return Shot09("trial-"+trial+"-finished");yield return Close(); |
| Assets/PreviewLocal/Editor/PreviewLocalFeedbackIo.cs | 1 | using System;using System.IO;using Newtonsoft.Json.Linq;using UnityEngine;using UnityEditor;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalFeedbackIo.cs | 2 | namespace ConRoi.PreviewLocal { public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalFeedbackIo.cs | 3 |  static void FeedbackIo(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Preserve Play first");string source="LocalPreviewEvidence/feedback-05/io-failure-191449";string live=File.ReadAllText(source+"/final-state.json");string root=Path.GetFullPath("PreviewProfiles/feedback05 |
| Assets/PreviewLocal/Editor/PreviewLocalFurnitureFix.cs | 3 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 2 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 3 | const string L4="LocalPreviewEvidence/layout-04"; |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 6 | static void LayoutSurvey(){var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(!cfg//cfg.gameObject.scene.path!=ScenePath)throw new Exception("Preview scene only");Directory.CreateDirectory(L4);var map=GameObject.Find("World/Map_r107_reused_LOCAL");var groups=new J |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 11 | static string L4Assets="Assets/PreviewLocal/Layout04"; |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 35 | var crown=GameObject.Find("World/Map_r107_reused_LOCAL").GetComponentsInChildren<Transform>(true).First(t=>t.name=="Pine_Crown").gameObject;var rng=new System.Random(4104);for(int i=0;i<75;i++){float x=i<35?260+(float)rng.NextDouble()*90:375+(float)rng.NextDouble()*730;float z=i<35?190+(float)rng.Ne |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 40 | static void LayoutFix(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Preserve dirty scene");var root=GameObject.Find("World/ |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 53 | static void LayoutAudit(){var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(EditorApplication.isPlayingOrWillChangePlaymode//cfg.gameObject.scene.isDirty)throw new Exception("Saved Edit preview only");Validate();var baseline=JObject.Parse(File.ReadAllText(L4+"/su |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 55 | var original=File.ReadAllLines("PREVIEW_LOCAL_VI_TRI.csv");string Q(string s)=>"\""+s.Replace("\"","\"\"")+"\"";var csv=new System.Text.StringBuilder("ID,Key,Khu,Hierarchy,World position (m preview),Action,Phu thuoc\n");for(int i=0;i<cfg.LocationIds.Length;i++)csv.AppendLine(string.Join(",",cfg.Loca |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 60 | static void LayoutScenery(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Dirty scene");var root=GameObject.Find("World/CanhQ |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 65 | static void LayoutBerm(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Dirty scene");var root=GameObject.Find("World/CanhQuan |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 66 | static void LayoutStationGround(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Dirty scene");var root=GameObject.Find("World |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 68 | static void LayoutShells(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Dirty scene");var root=GameObject.Find("World/CanhQu |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 69 | static void LayoutIoProbe(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var output=new JArray();string dir=Path.GetFullPath("PreviewProfiles/layout04-io-probe-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);var type=typeof(ConRoi.Investigation.V |
| Assets/PreviewLocal/Editor/PreviewLocalLayout04.cs | 71 | static void LayoutGroundHouses(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit only");var cfg=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(cfg.gameObject.scene.isDirty)throw new Exception("Dirty scene");var root=GameObject.Find("World/ |
| Assets/PreviewLocal/Editor/PreviewLocalPlay.cs | 2 | using ConRoi.Interaction;using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalPlay.cs | 3 | namespace ConRoi.PreviewLocal { |
| Assets/PreviewLocal/Editor/PreviewLocalPlay.cs | 4 | [InitializeOnLoad] public static class PreviewLocalPlay { |
| Assets/PreviewLocal/Editor/PreviewLocalPlay.cs | 6 |  static PreviewLocalPlay(){EditorApplication.playModeStateChanged+=OnState;AssemblyReloadEvents.beforeAssemblyReload+=Shutdown;EditorApplication.update+=Tick;} |
| Assets/PreviewLocal/Editor/PreviewLocalPlay.cs | 8 |  static void Boot(){if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=PreviewLocalEditor.ScenePath)return;Config=UnityEngine.Object.FindAnyObjectByType<ConRoi.Core.GameplayConfiguration>();if(!Config//!Config.Data//Config.Data.Catalog==null//!Config.Data.Catalog.testOnly)throw new E |
| Assets/PreviewLocal/Editor/PreviewLocalPlay.cs | 9 |  string key=SessionState.GetString("PreviewLocal.RouteProfile",Config.ProfileKey);string profile=Path.GetFullPath(Path.Combine(Application.dataPath,"../PreviewProfiles",key));Panel=new FullCaseSandboxPanel(null,profile,Config.Data.Catalog);Panel.PreviewConfig=Config; |
| Assets/PreviewLocal/Editor/PreviewLocalPlay.cs | 14 |  h.Initialize(adapter.Runtime);var view=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));view.Show();view.Focus();PreviewLocalEditor.FitGameView();Tick();} |
| Assets/PreviewLocal/Editor/PreviewLocalRefine.cs | 2 | namespace ConRoi.PreviewLocal { public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalRefine.cs | 9 |  foreach(var target in cfg.Targets){var box=target.GetComponent<BoxCollider>();box.size=new Vector3(.65f,1.4f,.3f);} var cleared=new JArray();var map=GameObject.Find("World/Map_r107_reused_LOCAL");foreach(var c in map.GetComponentsInChildren<Collider>(true)){if(c is TerrainCollider)continue;foreach( |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 12 | using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 17 | [InitializeOnLoad] public static partial class PreviewLocalRouteChecks { |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 18 |  const string K="ConRoi.PreviewLocal.Route"; |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 23 |  static PreviewLocalRouteChecks(){EditorApplication.update+=Tick;} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 25 |  public static void RunPreview(){SessionState.SetString(K,"");if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Stop preview before route check");output=Path.GetFullPath("LocalPreviewEvidence/route_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss"));Directory.CreateDirectory(output) |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 27 |  static void Tick(){if(EditorApplication.isCompiling//EditorApplication.isUpdating)return;var phase=SessionState.GetString(K,"");if(phase=="finished"&&!EditorApplication.isPlayingOrWillChangePlaymode){SessionState.SetString(K,"");SessionState.EraseString("PreviewLocal.RouteProfile");ConRoi.PreviewLo |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 28 |  try{if(phase=="pending"&&ConRoi.PreviewLocal.PreviewLocalPlay.Host){h=ConRoi.PreviewLocal.PreviewLocalPlay.Host;w=ConRoi.PreviewLocal.PreviewLocalPlay.Panel;output=SessionState.GetString(K+".out","");rows=new JArray();inputs=new JArray();keyboard=InputSystem.AddDevice<Keyboard>("PrivateWorldKeyboar |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 36 |  static void Finish(){InputSystem.onBeforeUpdate-=InjectMouse;InputSystem.onAfterUpdate-=TraceMouse;if(h){File.WriteAllText(Path.Combine(output,"final-state.json"),S.ExportStateJson());ScreenCapture.CaptureScreenshot(Path.Combine(output,fail==0?"final.png":"failure.png"));}File.WriteAllText(Path.Com |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 43 |  C("nearest_raycast_"+key,h.Focused==target);if(key=="actor.office"&&!rows.OfType<JObject>().Any(c=>(string)c["name"]=="nearest_obstruction_blocks_target")){var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.name="TEST ONLY ray obstruction";blocker.transform.position=Vector3.Lerp(h.E |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 54 |  static IEnumerator Page(string label){if(S.Modal==FullCaseModal.None)yield return Key(UnityEngine.InputSystem.Key.P);var button=ConRoi.PreviewLocal.PreviewLocalPlay.Config.Canvas.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b=>b.name==label);UnityEngine.EventSystems.ExecuteEvents.Exe |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 59 |  public static void RunVisual(){RunPreview();SessionState.SetBool("PreviewLocal.VisualCheck",true);SessionState.SetString("PreviewLocal.RouteProfile","check-9f9f2609c99848fc983c3a3c4614d9ce");} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 60 |  static IEnumerator VisualRoute(){yield return Delay(.5);yield return Key(UnityEngine.InputSystem.Key.F6);C("existing_preview_profile_loaded",S.EndingViewed&&S.GetRecordedReadings().Length==5);yield return Page("Đối chiếu");yield return Click("Chọn • "+FullCasePlayGuide.Evidence("letter"));yield ret |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 62 |  public static void RunArtSmoke(){RunPreview();SessionState.SetBool("PreviewLocal.ArtSmoke",true);SessionState.SetString("PreviewLocal.RouteProfile","check-7304659a4c8245a19d3afd6c48802907");} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 66 |  yield return Go("workshop");yield return World("evidence.slide");yield return Shot("inspection-furniture-corrected");yield return Close();yield return Page("Đoạn quay");yield return Click("Tua về đầu");yield return Click("Phát");yield return Wait(()=>S.MediaTime>3,"clip_view_advances");var cfg=ConR |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 69 |  public static void RunActorCheck(){RunPreview();SessionState.SetBool("PreviewLocal.ActorCheck",true);} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 74 |  public static void RunLayoutShore(){RunLayoutFocused();SessionState.SetBool("PreviewLocal.LayoutFocused",false);SessionState.SetBool("PreviewLocal.LayoutShore",true);} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 76 |  public static void RunLayoutShellCheck(){RunLayoutFocused();SessionState.SetBool("PreviewLocal.LayoutFocused",false);SessionState.SetBool("PreviewLocal.LayoutShellCheck",true);} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 79 |  string key="layout04-followup-"+Guid.NewGuid().ToString("N");var prior=JObject.Parse(File.ReadAllText("LocalPreviewEvidence/route_20261111_172604/results.json"));var src=Path.Combine((string)prior["profile"],"InvestigationV36/fullcase");var dst=Path.GetFullPath("PreviewProfiles/"+key+"/Investigatio |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 84 |  public static void RunLayoutAfter(){RunPreview();SessionState.SetBool("PreviewLocal.LayoutAfter",true);} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 86 |  public static void RunLayoutBefore(){RunAreasCheck();SessionState.SetBool("PreviewLocal.AreasCheck",false);SessionState.SetBool("PreviewLocal.LayoutBefore",true);} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 89 |  public static void RunAreasVisual(){RunAreasCheck();SessionState.SetBool("PreviewLocal.AreasCheck",false);SessionState.SetBool("PreviewLocal.AreasVisual",true);} |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 93 |  string key="areas03-check-"+Guid.NewGuid().ToString("N");var src=Path.GetFullPath("PreviewProfiles/check-7304659a4c8245a19d3afd6c48802907/InvestigationV36/fullcase");var dst=Path.GetFullPath("PreviewProfiles/"+key+"/InvestigationV36/fullcase");if(!File.Exists(Path.Combine(src,"case.json"))//!File.E |
| Assets/PreviewLocal/Editor/PreviewLocalRouteChecks.cs | 100 |  static IEnumerator Route(){yield return Delay(.5);C("clean_TEST_ONLY_no_progress",S.TestOnly&&S.GetRecords().Length==0&&S.GetHeardStatements().Length==0&&!S.Finalized&&!Directory.Exists(h.Profile)&&!w.ControllerForChecks.TestCatalog.fallChainReviewed);C("real_controller_no_test_movement_hook",h.Mov |
| Assets/PreviewLocal/Editor/PreviewLocalRouteEntry.cs | 1 | namespace ConRoi.PreviewLocal { public static partial class PreviewLocalEditor { static partial void StartRoute(){ConRoi.Gameplay.EditorChecks.PreviewLocalRouteChecks.RunPreview();} }} |
| Assets/PreviewLocal/Editor/PreviewLocalValidate.cs | 3 | namespace ConRoi.PreviewLocal {public static partial class PreviewLocalEditor { |
| Assets/PreviewLocal/Editor/PreviewLocalValidate.cs | 7 | var j=new JObject{["scene"]=cfg.gameObject.scene.path,["playing"]=EditorApplication.isPlaying,["dirty"]=cfg.gameObject.scene.isDirty,["missingScripts"]=missing,["brokenReferences"]=broken,["configBound"]=cfg.Data&&cfg.Host&&cfg.PlayerCamera&&cfg.Canvas&&cfg.ModalRoot&&cfg.EventSystem&&cfg.EndingText |
| Assets/PreviewLocal/Editor/PreviewLocalValidate.cs | 15 | if(PreviewLocalPlay.Panel!=null){var r=PreviewLocalPlay.Panel.ControllerForChecks.Runtime;j["focusedWindow"]=EditorWindow.focusedWindow?EditorWindow.focusedWindow.GetType().Name:"";j["eyePosition"]=cfg.PlayerCamera.transform.position.ToString();j["eyeForward"]=cfg.PlayerCamera.transform.forward.ToSt |
| Assets/PreviewLocal/Editor/PreviewLocalWorkshopVisualChecks.cs | 13 | namespace ConRoi.PreviewLocal |
| Assets/PreviewLocal/Editor/PreviewLocalWorkshopVisualChecks.cs | 16 |     public static class PreviewLocalWorkshopVisualChecks |
| Assets/PreviewLocal/Editor/PreviewLocalWorkshopVisualChecks.cs | 18 |         const string ConfigPath = "LocalPreviewEvidence/B1_20261122/workshop-shots.json"; |
| Assets/PreviewLocal/Editor/PreviewLocalWorkshopVisualChecks.cs | 20 |         const string Pending = "PreviewLocal.WorkshopVisualChecks.Request"; |
| Assets/PreviewLocal/Editor/PreviewLocalWorkshopVisualChecks.cs | 43 |         static PreviewLocalWorkshopVisualChecks() |
| Assets/PreviewLocal/Editor/PreviewLocalWorkshopVisualChecks.cs | 75 |                     var message = "LocalPreviewEvidence/B1_20261122/capture-request.json"; |
| Assets/PreviewLocal/Editor/PreviewLocalWorkshopVisualChecks.cs | 144 |             output = Path.Combine("LocalPreviewEvidence/B1_20261122", |
| Assets/PreviewLocal/Feedback07/Mau_coat_TEST_ONLY.prefab | 15 |   m_Name: Mau_coat_TEST_ONLY |
| Assets/PreviewLocal/Feedback07/Mau_fabric_TEST_ONLY.prefab | 15 |   m_Name: Mau_fabric_TEST_ONLY |
| Assets/PreviewLocal/Feedback07/Mau_hook_TEST_ONLY.prefab | 15 |   m_Name: Mau_hook_TEST_ONLY |
| Assets/PreviewLocal/Feedback07/Mau_phone_TEST_ONLY.prefab | 15 |   m_Name: Mau_phone_TEST_ONLY |
| Assets/PreviewLocal/Feedback07/Mau_shoecontrol_TEST_ONLY.prefab | 15 |   m_Name: Mau_shoecontrol_TEST_ONLY |
| Assets/PreviewLocal/Feedback07/Mau_shoe_TEST_ONLY.prefab | 15 |   m_Name: Mau_shoe_TEST_ONLY |
| Assets/PreviewLocal/Prototype37Controls/Editor/DControlsHarness.cs | 10 | using ConRoi.PreviewLocal.MechTest; |
| Assets/PreviewLocal/Prototype37Controls/Editor/DControlsHarness.cs | 13 | namespace ConRoi.PreviewLocal.Prototype37Controls |
| Assets/PreviewLocal/Prototype37Controls/Editor/DControlsHarness.cs | 31 |         const string Root="LocalPreviewEvidence/V37_controls_20261125/"; |
| Assets/PreviewLocal/Prototype37Controls/Editor/DControlsHarness.cs | 46 |             config=JsonUtility.FromJson<DControlConfig>(Resources.Load<TextAsset>("Prototype37DControls").text); |
| Assets/PreviewLocal/Prototype37Controls/Editor/DControlsHarness.cs | 56 |                 "Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters.Copy(); |
| Assets/PreviewLocal/Prototype37Controls/Editor/DControlsHarness.cs | 58 |             var scenario=new T9Scenario {id=c.id,label=c.id,expected="TEST_ONLY_counterfactual", |
| Assets/PreviewLocal/Prototype37Controls/Resources/Prototype37DControls.json | 4 |   "parameters": "Read-only MECH_TEST_ONLY.asset; no changes", |
| Assets/PreviewLocal/Prototype37Controls/Resources/Prototype37DControls.json | 21 |       "setup": "TEST_ONLY_fixture_preopens_L_before_wedge", |
| Assets/PreviewLocal/Prototype37Controls/Resources/Prototype37DControls.json | 39 |       "setup": "TEST_ONLY_fixture_preopens_L_before_wedge", |
| Assets/PreviewLocal/Prototype37Controls/Resources/Prototype37DControls.json | 57 |       "setup": "TEST_ONLY_fixture_preopens_L_before_wedge", |
| Assets/PreviewLocal/Prototype37Controls/Resources/Prototype37DControls.json | 75 |       "setup": "TEST_ONLY_fixture_preopens_L_before_wedge", |
| Assets/PreviewLocal/Prototype37Controls/Tests/Editor/ConRoi.PreviewLocal.Prototype37Controls.Tests.asmdef | 2 |   "name": "ConRoi.PreviewLocal.Prototype37Controls.Tests", |
| Assets/PreviewLocal/Prototype37Controls/Tests/Editor/DControlsTests.cs | 11 | namespace ConRoi.PreviewLocal.Prototype37Controls.Tests |
| Assets/PreviewLocal/Prototype37Controls/Tests/Editor/DControlsTests.cs | 17 |             var type=Type.GetType("ConRoi.PreviewLocal.Prototype37Controls.DControlsHarness, Assembly-CSharp-Editor",true); |
| Assets/PreviewLocal/Prototype37Controls/Tests/Editor/DControlsTests.cs | 34 |         const string Root="LocalPreviewEvidence/V37_controls_20261125/"; |
| Assets/PreviewLocal/Prototype37Controls/Tests/Editor/DControlsTests.cs | 65 |                 assemblyNames=new[]{"ConRoi.PreviewLocal.Prototype37Controls.Tests"}})); |
| Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset | 13 |   m_Name: MECH_TEST_ONLY |
| Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset | 14 |   m_EditorClassIdentifier: ConRoi.PreviewLocal.MechTest::ConRoi.PreviewLocal.MechTest.MechTestConfig |
| Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset | 15 |   warning: TEST ONLY. Deterministic constrained model; not real-world physics or forensic proof. |
| Assets/PreviewLocal/MechTest/Runtime/ConRoi.PreviewLocal.MechTest.asmdef | 2 |   "name": "ConRoi.PreviewLocal.MechTest", |
| Assets/PreviewLocal/MechTest/Runtime/ConRoi.PreviewLocal.MechTest.asmdef | 3 |   "rootNamespace": "ConRoi.PreviewLocal.MechTest" |
| Assets/PreviewLocal/MechTest/Runtime/MechTestConfig.cs | 4 | namespace ConRoi.PreviewLocal.MechTest |
| Assets/PreviewLocal/MechTest/Runtime/MechTestConfig.cs | 48 |     [CreateAssetMenu(fileName = "MECH_TEST_ONLY", |
| Assets/PreviewLocal/MechTest/Runtime/MechTestConfig.cs | 49 |         menuName = "Con Roi/TEST ONLY Mechanism Configuration")] |
| Assets/PreviewLocal/MechTest/Runtime/MechTestConfig.cs | 53 |             "TEST ONLY. Deterministic constrained model; not real-world physics or forensic proof."; |
| Assets/PreviewLocal/MechTest/Runtime/MechTestModel.cs | 4 | namespace ConRoi.PreviewLocal.MechTest |
| Assets/PreviewLocal/MechTest/Runtime/MechTestModel.cs | 6 |     // TEST ONLY: overdamped angular mobility, kinematic body contact. |
| Assets/PreviewLocal/MechTest/Runtime/MechTestModel.cs | 18 |                 throw new ArgumentException("Invalid TEST ONLY configuration"); |
| Assets/PreviewLocal/MechTest/Runtime/MechTestRig.cs | 4 | namespace ConRoi.PreviewLocal.MechTest |
| Assets/PreviewLocal/MechTest/Runtime/MechTestRig.cs | 6 |     [AddComponentMenu("Con Roi/TEST ONLY/Mech Test Rig")] |
| Assets/PreviewLocal/MechTest/Runtime/MechTestRig.cs | 16 |                 "MECH_DK", "MECH_P", "Tu_TEST_ONLY", "Operator_TEST_ONLY" }; |
| Assets/PreviewLocal/MechTest/Runtime/MechTestRig.cs | 18 |             if (!config) throw new InvalidOperationException("Missing TEST ONLY config"); |
| Assets/PreviewLocal/MechTest/Runtime/MechTestState.cs | 4 | namespace ConRoi.PreviewLocal.MechTest |
| Assets/PreviewLocal/MechTest/Tests/EditMode/ConRoi.PreviewLocal.MechTest.Tests.asmdef | 2 |   "name": "ConRoi.PreviewLocal.MechTest.Tests", |
| Assets/PreviewLocal/MechTest/Tests/EditMode/ConRoi.PreviewLocal.MechTest.Tests.asmdef | 4 |     "ConRoi.PreviewLocal.MechTest" |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 9 | namespace ConRoi.PreviewLocal.MechTest.Tests |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 14 |         const string TestScene = "Assets/PreviewLocal/MechTest/Scenes/MECH_TEST_ONLY.unity"; |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 40 |             public string warning = "TEST ONLY. Deterministic model tests, not real-world physical proof. Missing event=-1. Timeout is observation horizon, not acceptance threshold."; |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 52 |             output = Path.Combine(project, "LocalPreviewEvidence", "MechTest", |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 55 |             Debug.Log("MECH TEST ONLY BEGIN " + output); |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 79 |             Debug.Log("MECH TEST ONLY END runs=" + runs.Count + " evidence=" + output); |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 169 |             Debug.Log("MECH normal field: no wedge/fault model, M unused, healthy C/return; geometry TEST ONLY"); |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 292 |             File.WriteAllText(Path.Combine(output, "midreturn_TEST_ONLY.json"), json); |
| Assets/PreviewLocal/MechTest/Tests/EditMode/MechTestEditModeTests.cs | 297 |                 Path.Combine(output, "midreturn_TEST_ONLY.json")))); |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/ConRoi.PreviewLocal.FunctionalMechanism.asmdef | 2 |   "name": "ConRoi.PreviewLocal.FunctionalMechanism", |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/ConRoi.PreviewLocal.FunctionalMechanism.asmdef | 4 |     "ConRoi.PreviewLocal.MechTest" |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/PreviewFunctionalMechanism.cs | 4 | using ConRoi.PreviewLocal.MechTest; |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/PreviewFunctionalMechanism.cs | 6 | namespace ConRoi.PreviewLocal.Functional |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/PreviewFunctionalMechanism.cs | 8 |     // TEST ONLY. Live input -> immutable kernel -> scene rig. Never samples a presenter. |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/PreviewFunctionalMechanism.cs | 31 |             public string warning = "TEST ONLY; live deterministic component, not forensic/real-world proof"; |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/PreviewFunctionalMechanism.cs | 47 |                 throw new ArgumentException("Inconsistent private TEST ONLY state"); |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/PreviewFunctionalMechanism.cs | 94 |                 "TEST ONLY - live mechanism, rubric NOT REVIEWED"); |
| Assets/PreviewLocal/FunctionalMechanism/Runtime/PreviewFunctionalMechanism.cs | 109 |             if (GUILayout.Button("Reset TEST ONLY model")) { RunFixedSteps = false; ResetEngine(); } |
| Assets/PreviewLocal/FunctionalMechanism/Tests/Editor/ConRoi.PreviewLocal.FunctionalMechanism.Tests.asmdef | 2 |   "name": "ConRoi.PreviewLocal.FunctionalMechanism.Tests", |
| Assets/PreviewLocal/FunctionalMechanism/Tests/Editor/ConRoi.PreviewLocal.FunctionalMechanism.Tests.asmdef | 4 |     "ConRoi.PreviewLocal.FunctionalMechanism", |
| Assets/PreviewLocal/FunctionalMechanism/Tests/Editor/ConRoi.PreviewLocal.FunctionalMechanism.Tests.asmdef | 5 |     "ConRoi.PreviewLocal.MechTest" |
| Assets/PreviewLocal/FunctionalMechanism/Tests/Editor/PreviewFunctionalMechanismTests.cs | 8 | using ConRoi.PreviewLocal.MechTest; |
| Assets/PreviewLocal/FunctionalMechanism/Tests/Editor/PreviewFunctionalMechanismTests.cs | 10 | namespace ConRoi.PreviewLocal.Functional.Tests |
| Assets/PreviewLocal/FunctionalMechanism/Tests/Editor/PreviewFunctionalMechanismTests.cs | 15 |         const string ScenePath = "Assets/PreviewLocal/FunctionalMechanism/Scenes/FUNCTIONAL_MECHANISM_TEST_ONLY.unity"; |
| Assets/PreviewLocal/FunctionalMechanism/Tests/Editor/PreviewFunctionalMechanismTests.cs | 27 |             output = Path.Combine(root, "LocalPreviewEvidence", "FunctionalMechanism", |
| Assets/PreviewLocal/FunctionalMechanism/Tests/Editor/PreviewFunctionalMechanismTests.cs | 52 |                     "TEST ONLY. Real EditMode execution of a live scene component using the immutable kernel. " + |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalEditorBindings.cs | 5 | using ConRoi.PreviewLocal.FunctionalIntegration; |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalEditorBindings.cs | 7 | namespace ConRoi.PreviewLocal |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalEditorBindings.cs | 18 |                 SceneManager.GetActiveScene().path!=PreviewLocalEditor.ScenePath // |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalEditorBindings.cs | 21 |             SessionState.SetString("PreviewLocal.RouteProfile",key); |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 8 | using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 9 | using ConRoi.PreviewLocal.MechTest; |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 10 | using ConRoi.PreviewLocal.FunctionalIntegration; |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 12 | namespace ConRoi.PreviewLocal |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 16 |         const string Command="LocalPreviewEvidence/FunctionalIntegration/command.json"; |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 17 |         const string Ack="LocalPreviewEvidence/FunctionalIntegration/ack.json"; |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 37 |                 if(!output.StartsWith(root+@"\LocalPreviewEvidence\FunctionalIntegration\",StringComparison.OrdinalIgnoreCase)// |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 67 |             "Assets/PreviewLocal/Catalog_PREVIEW_TEST_ONLY.asset").Catalog; |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 69 |             "Assets/PreviewLocal/MechTest/Config/MECH_TEST_ONLY.asset").parameters.Copy(); |
| Assets/PreviewLocal/FunctionalIntegration/Editor/PreviewFunctionalIntegrationChecks.cs | 107 |             Check("review_flags_stay_false",Catalog().testOnly && |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/FullInvestigationFunctionalPreview.cs | 3 | using ConRoi.PreviewLocal.MechTest; |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/FullInvestigationFunctionalPreview.cs | 4 | using ConRoi.PreviewLocal.FunctionalIntegration; |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/FullInvestigationFunctionalPreview.cs | 6 | namespace ConRoi.Investigation.V36.R107 |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/FullInvestigationFunctionalPreview.cs | 12 |         public bool FunctionalPreviewEnabled => TestOnly && previewParameters!=null; |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/FullInvestigationFunctionalPreview.cs | 16 |             if(!TestOnly)throw new InvalidOperationException("Functional preview is TEST ONLY"); |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/FullInvestigationFunctionalPreview.cs | 26 |             return Done("TEST ONLY: input -> kernel B2; ket qua khong chung minh loi giai."); |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveMechanismBinding.cs | 3 | using ConRoi.PreviewLocal.MechTest; |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveMechanismBinding.cs | 5 | using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveMechanismBinding.cs | 6 | namespace ConRoi.PreviewLocal.FunctionalIntegration |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveTrialKernel.cs | 4 | using ConRoi.PreviewLocal.MechTest; |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveTrialKernel.cs | 5 | using ConRoi.Investigation.V36.R107; |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveTrialKernel.cs | 7 | namespace ConRoi.PreviewLocal.FunctionalIntegration |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveTrialKernel.cs | 9 |     // TEST ONLY: prescribed inputs to the immutable B2 kernel, never sampled presentation. |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveTrialKernel.cs | 39 |                 throw new ArgumentException("Unknown TEST ONLY trial ID"); |
| Assets/PreviewLocal/FunctionalIntegration/Runtime/PreviewLiveTrialKernel.cs | 129 |         public string Report => "TEST ONLY, kernel B2; t0="+Snapshot.t0+"; t1="+Snapshot.t1+ |
| Assets/ConRoi/Modules/TichHop/Editor/IntegratedRuntimeReviewChecks.cs | 11 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 8 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 37 |             EditorSceneManager.OpenScene("Assets/ConRoi/Modules/Gameplay/Scenes/Gameplay_ThuNghiem.unity");EditorApplication.ExecuteMenuItem("Con Roi/Gameplay/Toan tuyen TEST ONLY"); |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 44 |             finally{string profile=a.Profile;if(window)window.Close();File.WriteAllText(Path.Combine(output,"results.json"),new JObject{["source"]=Arg("--approved-source"),["unity"]=Application.unityVersion,["kind"]="API_ACTION_ROUTE_AND_EDITOR_UI_EVENTS; TEST_ONLY_ASSETS_RUBRIC; NOT_WINDOWS_OR_NATU |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 48 |             C("cargo_placeholder_not_R12_antique_substitute",!a.TestCatalog.comparisons.Single(t=>t.id=="cargo").evidenceIds.Contains("r12")&&a.TestCatalog.evidence.Any(e=>e.id=="test.antique.labels")&&a.TestCatalog.testOnly); |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 130 |             var go=new GameObject("TEST ONLY legacy report projection"); |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 131 |             try{var session=go.AddComponent<InvestigationSession>();session.data=new InvestigationSave();session.data.trials.Add(new TrialRecord{id="hook",report="TEST ONLY legacy report",returnSeconds=-1}); |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 133 |                 C("r107_report_classification_source_conditions_limits_no_save_mutation",note.Kind==NoteProvenanceKind.Observation&&note.Source=="Mô hình dựng lại"&&note.Conditions.Contains("hook")&&note.Limitations.Contains("không phải sự kiện")&&before==JsonUtility.ToJson(session.data),"API_LEGACY |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 144 |             var go=new GameObject("TEST ONLY old mixed source notes"); |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 158 |                 C("unsupported_"+dimension+"_combined_consequences",view.Ending==FullEnding.Unsupported&&view.UnsupportedDimensions.Length==dimension.Split('+').Length&&lines.Length==dimension.Split('+').Length+2&&lines.Any(x=>x.Contains("Lan")),"API_TEST_ONLY_RUBRIC_FIXTURE_NOT_OFFICIAL_ENDING"); |
| Assets/ConRoi/Modules/Gameplay/Editor/ApprovedProducerChecks.cs | 178 |             var revised=(JObject)original.DeepClone();revised["heardStatements"][0]["answer"]="TEST ONLY archived snapshot";File.WriteAllText(path,revised.ToString());Must(S.TryLoad(p));C("archived_snapshot_not_rewritten_from_current_script",S.GetHeardStatements()[0].answer=="TEST ONLY archived snap |
| Assets/ConRoi/Modules/Gameplay/Editor/EvidenceViewChecks.cs | 12 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseBootstrapChecks.cs | 34 |   if(Phase=="direct.observe"&&EditorApplication.timeSinceStartup-SessionState.GetFloat(K+"time",0)>2){File.WriteAllText(Path.Combine(Output,"direct.json"),Snapshot().ToString());C("direct Play does not bypass explicit bootstrap",!FullCasePlayLauncher.Active&&UnityEngine.Object.FindObjectsByType<Came |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseBootstrapChecks.cs | 35 |   else if(Phase=="menu.start"){SessionState.SetInt(K+"renders",0);Phase="menu.pending";C("real menu executes",EditorApplication.ExecuteMenuItem("Con Roi/Gameplay/Choi the gioi TEST ONLY (Play Mode)"));} |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseChecks.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseChecks.cs | 46 |             if(!string.IsNullOrWhiteSpace(output)){Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"results.json"),new JObject{["source"]=Arg("--full-source"),["unity"]=Application.unityVersion,["kind"]="EDITMODE_API_TEST_ONLY_CATALOG_ACTION_ROUTE_NOT_WINDOWS_NOT_NATURAL_PLAY |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseChecks.cs | 116 |                 a.Cancel();Must(a.Interact(FullPlaceholderKind.Location,"market","market"));Must(rt.TryCollect("ha"));Must(rt.TryInspect("ha"));Must(rt.TryRecordObservation("ha",0));a.Cancel();Must(a.Interact(FullPlaceholderKind.Actor,"test.full.actor.ha","market"));Must(a.Ask("test.full.topic.ha")) |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseChecks.cs | 123 |             New();bool rejected=false;Action nested=()=>{rejected=!s.TryTravel("workshop").Success;};Action bad=()=>throw new InvalidOperationException("TEST ONLY callback");s.Changed+=nested;s.Changed+=bad;s.SetModal(FullCaseModal.Comparison);Check("callback_isolation_and_no_reentry",rejected&&s.Lo |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseConversationChecks.cs | 12 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseDeliveryChecks.cs | 11 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseDeliveryChecks.cs | 15 |     // TEST ONLY. A menu-started, unseeded command route through the delivered adapter. |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseDeliveryChecks.cs | 19 |         const string Menu="Con Roi/Gameplay/Toan tuyen TEST ONLY"; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseInputFocusChecks.cs | 14 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseInputFocusChecks.cs | 41 |  try{if(phase=="pending"&&FullCasePlayLauncher.Active){h=FullCasePlayLauncher.Active;w=FullCasePlayLauncher.Panel;output=SessionState.GetString(K+".out","");checks=new JArray();inputs=new JArray();mouse=InputSystem.AddDevice<Mouse>("PrivateFocusProbeMouse");InputSystem.onBeforeUpdate+=Inject;foreach |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseInputFocusChecks.cs | 128 |  static IntPtr FindGameWindow(){IntPtr found=IntPtr.Zero;EnumWindows((window,p)=>{GetWindowThreadProcessId(window,out uint pid);if(pid==OwnPid){var text=new System.Text.StringBuilder(512);GetWindowText(window,text,512);if(text.ToString().Contains("ConRoi TEST ONLY Game View")//text.ToString()=="Game |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseOnboardingChecks.cs | 12 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseOrderChecks.cs | 6 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseOrderChecks.cs | 8 | // TEST ONLY. Real action APIs; no progress grants. Controller input remains a manual check. |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePanelLifecycleChecks.cs | 10 | // TEST ONLY. Runs only on explicit invocation, in a separate Unity project. |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePanelLifecycleChecks.cs | 33 |   File.WriteAllText("Assets/ConRoi/Modules/Gameplay/Editor/ConversationCompileSentinel.cs","// TEST ONLY lifecycle compile trigger\nnamespace ConRoi.Gameplay.EditorChecks { internal static class ConversationCompileSentinel {} }\n// "+Guid.NewGuid().ToString("N")); |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayChecks.cs | 12 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayChecks.cs | 44 |  C("nearest_raycast_"+key,h.Focused==target);if(key=="actor.office"&&!rows.OfType<JObject>().Any(c=>(string)c["name"]=="nearest_obstruction_blocks_target")){var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.name="TEST ONLY ray obstruction";blocker.transform.position=Vector3.Lerp(h.E |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayChecks.cs | 59 |  static IEnumerator Route(){yield return Delay(.5);C("clean_TEST_ONLY_no_progress",S.TestOnly&&S.GetRecords().Length==0&&S.GetHeardStatements().Length==0&&!S.Finalized&&!Directory.Exists(h.Profile)&&!w.ControllerForChecks.TestCatalog.fallChainReviewed);C("real_controller_no_test_movement_hook",h.Mov |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayChecks.cs | 68 |  yield return Go("office");yield return World("actor.office");yield return Click("TEST ONLY • Phương/quyền truy cập mẫu");yield return Close();yield return Go("homestay");yield return View("paper.khai",true);yield return Page("Đối chiếu");yield return Click("paper • letter");yield return Click("pape |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayGuide.cs | 3 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 24 |             Debug.LogWarning("TEST ONLY: compile/domain reload đã ngắt phiên Play. Không tự khởi tạo runtime mới; save thử đã lưu được giữ nguyên. Dừng Play rồi mở lại từ menu và chọn đúng profile nếu cần tải."); |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 29 |         [MenuItem("Con Roi/Gameplay/Choi the gioi TEST ONLY (Play Mode)")] |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 43 |             if(allow==null){Debug.LogWarning("TEST ONLY: Unity Editor cursor permission API unavailable; native cursor requires recheck.");return;} |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 46 |         static GameObject Cube(string name,Transform parent,Vector3 point,Vector3 scale){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="TEST ONLY • "+name;g.transform.SetParent(parent,false);g.transform.localPosition=point;g.transform.localScale=scale;return g;} |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 47 |         static void Target(ConRoi.Core.GameplaySessionHost host,Transform zone,string location,string key,string id,ConRoi.Interaction.InteractionAction action,float x,FullCaseModal page=FullCaseModal.None){var g=Cube(key,zone,new Vector3(x,1.6f,0),new Vector3(.65f,.8f,.3f));var t=g.AddComponent<Con |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 48 |             var sign=new GameObject("TEST ONLY label");sign.transform.SetParent(g.transform,false);sign.transform.localPosition=new Vector3(0,.8f,-.8f);sign.transform.localScale=new Vector3(1/.65f,1/.8f,1/.3f);var text=sign.AddComponent<TextMesh>();text.text=id;t.Sign=text;text.characterSize=.1f;tex |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 51 |             var root=new GameObject("TEST ONLY • Full-case controller environment");root.tag="EditorOnly";var host=root.AddComponent<ConRoi.Core.GameplaySessionHost>();Active=host; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 52 |             var player=new GameObject("TEST ONLY player");player.transform.SetParent(root.transform,false);player.SetActive(false);var cc=player.AddComponent<CharacterController>();cc.height=2;cc.radius=.32f;cc.center=Vector3.up;cc.minMoveDistance=0;var movement=player.AddComponent<DieuKhienDiChuyen |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 53 |             var eye=new GameObject("TEST ONLY eye");eye.transform.SetParent(player.transform,false);eye.transform.localPosition=Vector3.up*1.6f;var camera=eye.AddComponent<Camera>();camera.nearClipPlane=.03f;camera.farClipPlane=150;var look=player.AddComponent<DieuKhienGocNhin>();player.SetActive(tr |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 54 |             var lamp=new GameObject("TEST ONLY light");lamp.transform.SetParent(root.transform,false);lamp.transform.rotation=Quaternion.Euler(45,-25,0);lamp.AddComponent<Light>().type=LightType.Directional; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 57 |                 var zone=new GameObject("TEST ONLY zone "+location.id);zone.transform.SetParent(root.transform,false);zone.transform.position=new Vector3(zoneIndex++*160,0,0);host.Zones.Add(location.id,zone);host.Spawns.Add(location.id,zone.transform.position+new Vector3(location.id=="office"?-4:0,. |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 74 |         internal const string Instructions="TEST ONLY: Gameplay_ThuNghiem là template rỗng. Play trực tiếp không khởi tạo world/player/camera; No cameras rendering chưa phải lỗi camera. Dừng Play, rồi chọn Con Roi > Gameplay > Choi the gioi TEST ONLY (Play Mode). Menu tạo toàn bộ môi trường và profi |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 75 |         internal static void ShowDirectPlayHelp(){var w=GetWindow<FullCasePlayLaunchHelp>(true,"Cách mở Gameplay TEST ONLY");w.minSize=new Vector2(480,240);w.ShowUtility();} |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 78 |             EditorGUILayout.LabelField("Chưa khởi tạo môi trường TEST ONLY",EditorStyles.boldLabel); |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePlayLauncher.cs | 85 |                 using(new EditorGUI.DisabledScope(!ready)){if(GUILayout.Button("Khởi chạy qua menu TEST ONLY"))EditorApplication.ExecuteMenuItem("Con Roi/Gameplay/Choi the gioi TEST ONLY (Play Mode)");} |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCasePreviewPanel.cs | 1 | using System;using System.Collections.Generic;using System.Linq;using UnityEditor;using UnityEngine;using ConRoi.PreviewLocal;using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseSandbox.cs | 7 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 4 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 8 |     // TEST ONLY: route gates, specimen keys, equivalence sets and conversations are |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 14 |         static FullLocationDefinition Location(string id,string label,params FullRequirement[] needs)=>new FullLocationDefinition{id=id,label="TEST ONLY • "+label,requires=needs}; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 15 |         static FullEvidenceDefinition Item(string id,string location,string text,bool portable=true)=>new FullEvidenceDefinition{id=id,location=location,label="TEST ONLY • "+id,source="TEST ONLY: nguồn mẫu theo GDD, chưa là bản ghi/thoại sản phẩm",text="TEST ONLY: "+text,observations=new[]{"TEST ONL |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 16 |         static FullComparisonDefinition Task(string id,string[] evidence,params FullRequirement[] needs)=>new FullComparisonDefinition{id=id,label="TEST ONLY • "+id,evidenceIds=evidence,requires=needs,options=new[]{"test.feature.match","test.feature.near"},expectedOption="test.feature.match"}; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 25 |                 d.observations=old.observations.Select((_,i)=>"TEST ONLY: "+old.id+":"+i).ToArray(); |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 35 |             FullConclusionRule Rule(string id,FullRequirement[] support)=>new FullConclusionRule{id=id,label="TEST ONLY • "+id,claims=new[]{"test.gdd-claim","test.alternative-claim"},correctClaim="test.gdd-claim",reviewed=reviewedTestRubric,alternatives=new[]{new FullSupportSet{requires=support}}}; |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 38 |             return new FullCaseCatalog{id="test.only.fullcase",revision="1",testOnly=true,startLocation="office",locations=locations,evidence=evidence.ToArray(),comparisons=tasks,conclusions=rules,fallChainReviewed=reviewedTestRubric,permissions=new[]{new FullPermissionDefinition{id="test.samples",l |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 40 |         // TEST ONLY specimens/rubric remain separate; approved producer APIs are real runtime. |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 46 |             c.evidence=c.evidence.Concat(new[]{Item("test.antique.labels","school","Bảng định danh rối cổ TEST ONLY; không là mã/tên rối chính thức.")}).ToArray(); |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseTestCatalog.cs | 51 |         public static InterviewTopicDefinition[] Topics()=>new[]{"bao","ha","mai","tung","lan","khai","phuong","host"}.Select(id=>new InterviewTopicDefinition("test.full.topic."+id,"test.full.actor."+id,"TEST ONLY: hỏi lại nguồn "+id+"?","TEST ONLY: phản hồi cơ chế, không phải thoại chính thức.",new |
| Assets/ConRoi/Modules/Gameplay/Editor/FullCaseWindowChecks.cs | 8 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 17 |         public const string TestOnlyParticipantA="test.only.interview.a", TestOnlyParticipantB="test.only.interview.b"; |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 18 |         // TEST ONLY. This Editor fixture is not shipped as an NPC/story catalog. |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 19 |         public static InterviewTopicDefinition[] CreateTestOnlyCatalog() => new[] { |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 20 |             new InterviewTopicDefinition("test.open",TestOnlyParticipantA,"TEST ONLY: câu không gate?","TEST ONLY: đáp án A"), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 21 |             new InterviewTopicDefinition("test.acquired",TestOnlyParticipantA,"TEST ONLY: câu có ID?","TEST ONLY: đáp án B",new InterviewRequirement(InterviewRequirementKind.AcquiredEvidence,"shoe")), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 22 |             new InterviewTopicDefinition("test.recorded",TestOnlyParticipantA,"TEST ONLY: câu cần ghi?","TEST ONLY: đáp án C",new InterviewRequirement(InterviewRequirementKind.RecordedObservation,"slide",0)), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 23 |             new InterviewTopicDefinition("test.and",TestOnlyParticipantA,"TEST ONLY: hai điều kiện?","TEST ONLY: đáp án D",new InterviewRequirement(InterviewRequirementKind.AcquiredEvidence,"shoe"),new InterviewRequirement(InterviewRequirementKind.RecordedObservation,"slide",1)), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 24 |             new InterviewTopicDefinition("test.clip",TestOnlyParticipantA,"TEST ONLY: clip đã đọc?","TEST ONLY: đáp án E",new InterviewRequirement(InterviewRequirementKind.RecordedObservation,"clip",0)), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 25 |             new InterviewTopicDefinition("test.invalid-id",TestOnlyParticipantA,"TEST ONLY: dữ liệu lỗi?","TEST ONLY: không được lộ",new InterviewRequirement(InterviewRequirementKind.AcquiredEvidence,"unknown-fixture")), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 26 |             new InterviewTopicDefinition("test.invalid-index",TestOnlyParticipantA,"TEST ONLY: index lỗi?","TEST ONLY: không được lộ",new InterviewRequirement(InterviewRequirementKind.RecordedObservation,"shoe",999)), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 27 |             new InterviewTopicDefinition("test.invalid-kind",TestOnlyParticipantA,"TEST ONLY: kind lỗi?","TEST ONLY: không được lộ",new InterviewRequirement((InterviewRequirementKind)99,"shoe")), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 28 |             new InterviewTopicDefinition("test.invalid-acquired-index",TestOnlyParticipantA,"TEST ONLY: cấu trúc lỗi?","TEST ONLY: không được lộ",new InterviewRequirement(InterviewRequirementKind.AcquiredEvidence,"shoe",0)), |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 29 |             new InterviewTopicDefinition("test.other",TestOnlyParticipantB,"TEST ONLY: người B?","TEST ONLY: đáp án người B") |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 48 |             Check("missing_source_rejected",Throws<ArgumentNullException>(()=>new InvestigationInterview(null,CreateTestOnlyCatalog()))); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 50 |             var catalog=CreateTestOnlyCatalog(); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 51 |             Check("blank_ids_and_missing_text_rejected",Throws<ArgumentException>(()=>new InterviewTopicDefinition(" ",TestOnlyParticipantA,"TEST ONLY","TEST ONLY"))&&Throws<ArgumentException>(()=>new InterviewTopicDefinition("test.x",TestOnlyParticipantA,"TEST ONLY",""))); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 54 |             Check("no_product_catalog_or_topics_by_default",!noTopics.TryBeginInterview(TestOnlyParticipantA,out error)&&noTopics.GetTopics().Length==0); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 59 |             Check("begin_no_world_or_save_mutation",interview.TryBeginInterview(TestOnlyParticipantA,out error)&&interview.ActiveParticipantId==TestOnlyParticipantA&&State()==before&&s.Page==""&&s.movement.enabled&&s.look.enabled); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 67 |             Check("available_answer_and_single_event",interview.TryAsk("test.open",out reply,out error)&&reply.Answer=="TEST ONLY: đáp án A"&&reply.ParticipantId==TestOnlyParticipantA&&answered==1&&error==""); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 71 |             Check("explicit_acquired_condition_asks",interview.TryAsk("test.acquired",out reply,out error)&&reply.Answer=="TEST ONLY: đáp án B"); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 72 |             s.Observe("slide",0);Check("recorded_condition_opens_only_after_record",interview.GetTopicState("test.recorded").CanAsk&&interview.TryAsk("test.recorded",out reply,out error)&&reply.Answer=="TEST ONLY: đáp án C"); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 82 |             Check("readable_recorded_clip_condition",interview.TryAsk("test.clip",out reply,out error)&&reply.Answer=="TEST ONLY: đáp án E"); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 84 |             var immutable=new InterviewTopicDefinition("test.immutable",TestOnlyParticipantA,"TEST ONLY: immutable?","TEST ONLY: immutable",requirements); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 85 |             var privateEngine=new InvestigationInterview(s,new[]{immutable});privateEngine.TryBeginInterview(TestOnlyParticipantA,out error); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 90 |             Check("pause_blocks_query_ask_and_begin",interview.GetAvailableTopics().Length==0&&interview.GetTopicState("test.open").Availability==InterviewTopicAvailability.Paused&&!interview.TryAsk("test.open",out reply,out error)&&Empty(reply)&&!interview.TryBeginInterview(TestOnlyParticipantB,out |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 94 |             interview.TryBeginInterview(TestOnlyParticipantB,out error); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 95 |             Check("participant_switch_isolated",interview.GetAvailableTopics().Length==1&&interview.GetAvailableTopics()[0].Id=="test.other"&&!interview.TryAsk("test.open",out reply,out error)&&interview.TryAsk("test.other",out reply,out error)&&reply.Answer=="TEST ONLY: đáp án người B"); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 96 |             interview.TryBeginInterview(TestOnlyParticipantA,out error);count=answered;bool reentryRejected=false; |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 98 |             Action<InterviewReply> bad=r=>{throw new InvalidOperationException("TEST ONLY listener");};interview.Answered+=recursive;interview.Answered+=bad;before=State(); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 105 |             interview.TryAsk("test.open",out reply,out error);interview.EndInterview();interview.TryBeginInterview(TestOnlyParticipantA,out error);interview.GetTopics(); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 109 |             Check("begin_after_load_rechecks_saved_conditions",interview.TryBeginInterview(TestOnlyParticipantA,out error)&&interview.GetTopicState("test.and").CanAsk&&interview.TryAsk("test.and",out reply,out error)); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 110 |             var rebuilt=new InvestigationInterview(s,CreateTestOnlyCatalog());rebuilt.TryBeginInterview(TestOnlyParticipantA,out error); |
| Assets/ConRoi/Modules/Gameplay/Editor/InterviewRevisitChecks.cs | 118 |         static void Finish(){if(root)UnityEngine.Object.DestroyImmediate(root);File.WriteAllText(Path.Combine(output,"results.json"),new JObject{["source"]=Arg("--interview-source"),["kind"]="PLAYMODE_API_PROXY_TEST_ONLY_CATALOG_NOT_UI_NOT_WINDOWS",["unity"]=Application.unityVersion,["scene"]=Scene, |
| Assets/ConRoi/Modules/Gameplay/Editor/InvestigationControllerRouteChecks.cs | 13 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/InvestigationFlowChecks.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/IoOpenChecks.cs | 10 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/IoOpenChecks.cs | 140 |             var type = typeof(InvestigationSession).Assembly.GetType("ConRoi.Investigation.V36.R107.InvestigationSaveFile", true); |
| Assets/ConRoi/Modules/Gameplay/Editor/LoadFeedbackChecks.cs | 10 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/NoteProvenanceChecks.cs | 10 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/ObservationProgressChecks.cs | 8 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/PlayableSandboxChecks.cs | 10 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/PlayableSandboxChecks.cs | 47 |             EditorSceneManager.OpenScene("Assets/ConRoi/Modules/Gameplay/Scenes/Gameplay_ThuNghiem.unity");EditorApplication.ExecuteMenuItem("Con Roi/Gameplay/Toan tuyen TEST ONLY");w=Resources.FindObjectsOfTypeAll<FullCaseSandboxWindow>().Single();w.position=new Rect(40,40,1100,900);w.Show();w.Focu |
| Assets/ConRoi/Modules/Gameplay/Editor/PlayableSandboxChecks.cs | 51 |         static void Finish(){EditorApplication.update-=Update;AppDomain.CurrentDomain.FirstChanceException-=ObserveIO;string profile=w.ControllerForChecks.Profile;string state=S.ExportStateJson();w.Close();File.WriteAllText(Path.Combine(output,"final-state.json"),state);File.WriteAllText(Path.Combin |
| Assets/ConRoi/Modules/Gameplay/Editor/PlayableSandboxChecks.cs | 61 |             yield return Click("Bắt đầu sạch • profile mới TEST ONLY"); |
| Assets/ConRoi/Modules/Gameplay/Editor/PlayableSandboxChecks.cs | 62 |             activeProfile=Profile;C("profile_outside_Unity_project",!Path.GetFullPath(Profile).StartsWith(Path.GetFullPath(Directory.GetCurrentDirectory())+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase));C("explicit_clean_TEST_ONLY_rubric",S.TestOnly&&w.ControllerForChecks.TestCatal |
| Assets/ConRoi/Modules/Gameplay/Editor/PlayableSandboxChecks.cs | 92 |             yield return Go("office");yield return Click("Nói chuyện • phuong");yield return Click("TEST ONLY • Phương/quyền truy cập mẫu");yield return Go("homestay");foreach(string id in new[]{"paper.khai","shoe","coat","M6"})yield return View(id,true); |
| Assets/ConRoi/Modules/Gameplay/Editor/PlayableSandboxChecks.cs | 144 |             yield return Click("Bắt đầu sạch • profile mới TEST ONLY");C("clean_no_progress_no_fake_review",S.GetRecords().Length==0&&S.GetHeardStatements().Length==0&&!S.EndingViewed&&!w.ControllerForChecks.TestCatalog.fallChainReviewed); |
| Assets/ConRoi/Modules/Gameplay/Editor/PlayableSandboxChecks.cs | 153 |             yield return Go("office");yield return Click("Nói chuyện • phuong");yield return Click("TEST ONLY • Phương/quyền truy cập mẫu");yield return Go("homestay");yield return View("paper.khai",true); |
| Assets/ConRoi/Modules/Gameplay/Editor/ProductBindingChecks.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/ProductBindingChecks.cs | 21 |             id="fixture.product.contract",revision="1",testOnly=false,startLocation="office", |
| Assets/ConRoi/Modules/Gameplay/Editor/ProductBindingChecks.cs | 46 |             C("TEST_ONLY_catalog_rejected_for_product",!FullInvestigationRuntime.TryCreateProduct(FullCaseTestCatalog.CreateApproved(),b,out n).Success&&n==null); |
| Assets/ConRoi/Modules/Gameplay/Editor/ProductBindingChecks.cs | 85 |             var prefab=new GameObject("TEST ONLY presenter binding fixture"); |
| Assets/ConRoi/Modules/Gameplay/Editor/ProductBindingChecks.cs | 94 |                 var restoredPrefab=new GameObject("TEST ONLY restored presenter fixture"); |
| Assets/ConRoi/Modules/Gameplay/Editor/ReadingProducerChecks.cs | 8 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/ReadingProducerChecks.cs | 28 |             if(!EditorApplication.ExecuteMenuItem("Con Roi/Gameplay/Toan tuyen TEST ONLY"))throw new Exception("Menu missing"); |
| Assets/ConRoi/Modules/Gameplay/Editor/ReadingProducerChecks.cs | 35 |             finally{string profile=a.Profile;if(window)window.Close();File.WriteAllText(Path.Combine(output,"results.json"),new JObject{["source"]=Arg("--reading-source"),["unity"]=Application.unityVersion,["kind"]="MENU_API_ACTION_ROUTE_AND_UNITY_KEY_EVENTS_TEST_ONLY_WORLD_NOT_WINDOWS_NOT_NATURAL_P |
| Assets/ConRoi/Modules/Gameplay/Editor/ReadingProducerChecks.cs | 73 |             var json=JObject.Parse(S.ExportStateJson());Check("no_transcript_text_or_new_schema_saved",json.Value<int>("schema")==1&&json.Value<string>("namespaceId")=="conroi.investigation.v36.fullcase"&&!json.Properties().Any(x=>x.Name.Contains("Transcript")//x.Name.Contains("Reading"))); |
| Assets/ConRoi/Modules/Gameplay/Editor/RelationReferenceAudit.cs | 7 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/SaveEvidenceCollectionChecks.cs | 10 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/SaveGuardControllerChecks.cs | 10 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/SaveLoadContractChecks.cs | 8 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/SaveWriteContractChecks.cs | 8 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/SaveWriteContractChecks.cs | 153 |             var type=typeof(InvestigationSession).Assembly.GetType("ConRoi.Investigation.V36.R107.InvestigationSaveFile"); |
| Assets/ConRoi/Modules/Gameplay/Editor/TrialContextControllerChecks.cs | 10 | using ConRoi.Investigation.V36.R107; |
| Assets/ConRoi/Modules/Gameplay/Editor/TrialPlaybackContextChecks.cs | 9 | using ConRoi.Investigation.V36.R107; |
| Assets/Art/Environment/JourneyV48/TerrainR107/BankR91_Grade_017_IntegratedR101_FinalWindingR107.asset | 9 |   m_Name: BankR91_Grade_017_IntegratedR101_FinalWindingR107 |
| Assets/Art/Environment/JourneyV48/TerrainR107/M95_002_BoundR97_WindingR107_FinalWindingR107.asset | 9 |   m_Name: M95_002_BoundR97_WindingR107_FinalWindingR107 |
| Assets/Art/Environment/JourneyV48/TerrainR107/M95_023_BoundR97_WindingR107_FinalWindingR107.asset | 9 |   m_Name: M95_023_BoundR97_WindingR107_FinalWindingR107 |
| Assets/Art/Environment/JourneyV48/TerrainR107/TerrainColliderJoin_R90_IntegratedR101_WindingR107_FinalWindingR107.asset | 9 |   m_Name: TerrainColliderJoin_R90_IntegratedR101_WindingR107_FinalWindingR107 |

Hierarchy/scene path và full corpus nằm naming-current.json nội bộ. Issue#16 chia theo caller/GUID/dependency; không thay ID schema/observation để xóa chữ TEST_ONLY.


Ghi bổ sung kiểm cuối: registry14 + helpTargetsRegisteredMenu PASS tại `EditorMenuContract/c97d00c93eea4c43ac5d727499ba190f`. Hướng dẫn Play và assertion bootstrap cùng dùng LegacyPlay constant. Có Windows Code Integrity3077/3033 chặn BurstCache/JIT lúc compile; giữ log/notification, không tắt Burst/WDAC hoặc đổi Settings. Compile managed/registry sau đó PASS nên không chặn acceptance nhóm Editor-menu; không tuyên bố mọi tính năng Burst/Player đã kiểm. Lượt GUI chọn nhầm Build do submenu thứ tự thay đổi sau reload có receipt riêng; GraphicsSettings chỉ bị Unity rewrite line endings, đã giữ bản tự sinh và khôi phục nguyên bytes backup #15 (không đổi giá trị). Các lượt chọn nhầm/timeout không tính PASS.
