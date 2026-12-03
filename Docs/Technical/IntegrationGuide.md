# Quy trình tích hợp và đổi tên theo owner

Contract hiện hành theo module ở phần bên dưới; phần chưa có implementation vẫn PARTIAL/PLANNED. Đọc [ownership](../Production/TeamRoles.md), [NamingConvention](NamingConvention.md), [dependency](../Production/TaskDependencies.md).

| Chuỗi bàn giao | Người giao → nhận | Điều kiện |
|---|---|---|
| Component contract → UI prefab → logic | N1 #13 → N2 UI Issue → N1 | Class/path/GO/field bắt buộc-tùy chọn, callbacks/UnityEvent, modal/cursor/input, dữ liệu và version/SHA phải rõ |
| Evidence contract → art prefab → inspection UI → gameplay | N1 #18/#13 → N3 #33/#56–64 → N2 #24/#27 → N1 #71/#75 | Giữ ID/GUID/fileID/layer30, đặc điểm phi màu và vị trí evidence; không lấy asset đẹp thay validator |
| Map → gameplay → ambience | N3 #54/#86–93 → N1 #83 → N2 #43/#45 | Scope scene/spawn/collision và điểm tương tác được N1 duyệt; art draft có thể làm trước loop xưởng |
| Cue sheet → audio asset/mixer → trigger | N2 #32/#42–44 → N1 integration | Clip/source/license/timing/loop/spatial/mixer/stop-pause rõ; không coi Mixer đề xuất đã có |

Ví dụ naming hiện hữu: PhysicalEvidenceComparison có Panel/Help/Result và sáu Button; object vẫn T5_Panel/T5_Mode/T5_Pick/T5_Turn/T5_Zoom/T5_Place/T5_Close. N2#27 chịu tên panel/button; N1#75 giữ field/callback/reference trong scene và N1#13 chốt migration nếu đổi field. N3#57/#58 giữ prefab vải/giày. T5.fabric/T5.shoe/R03R12 không đổi. Đây là phân công tương lai, không phải ghi nhận đã rename.

Mỗi sản phẩm: file thực + owner + GUID/meta + dependencies + tên cũ→mới + version/SHA + reference/UnityEvent đã cấu hình thủ công + cách kiểm + giới hạn/NOT RUN + người nhận. Thiếu field/callback hoặc source/ID thì ghi WAITING đầu ra cụ thể; không yêu cầu chờ toàn game.

## Component contract T4/T5 — phiên sản xuất 03/12/2026

Phạm vi kiểm là Editor development trong `Assets/_Game/Scenes/Investigation.unity`; **Đã kiểm native Editor T4/T5 và merge main tại f339985 (PR113)**. N1 nhận API để dùng/kiểm source→UI thật; N2/N3 nhận field/ID/path để bắt đầu phần độc lập, receipt prefab sản phẩm cụ thể vẫn cần kiểm khi giao. Không coi bản contract hoặc UI16 PASS là Player-ready. N1 duyệt logic/reference scene; N2 có thể chuẩn bị view độc lập; N3 giữ nguyên [AssetRequirements](../ArtDirection/AssetRequirements.md) hợp lệ của #33, không viết lại art/export.

### Host và bridge

| Component / file | Inspector / input | Output / ownership |
|---|---|---|
| `ConRoi.Core.GameplaySessionHost`, `_Game/Scripts/Gameplay/GameplaySessionHost.cs` | Movement (có controller), Look, Eye bắt buộc; KeepZoneGeometryVisible/ExternalUi theo scene hiện hành. `Initialize(FullInvestigationRuntime)` do composition gọi | Focused, LastFeedback; input/modal/cursor, callbacks Inspect/Talk/Feedback/DrawPanel. Thiếu callback inspection phải báo configuration trước collect. Không tự lookup camera |
| `ConRoi.Interaction.InteractionTarget`, `_Game/Scripts/Gameplay/InteractionTarget.cs` | Key, StableId, LocationId, Label, Action; Sign tùy chọn; Page khi action Page | Metadata raycast, không tự grant observation. Collider trên root/con, không trigger để đáp ứng raycast hiện hành |
| `ConRoi.Investigation.InvestigationSessionBinding`, `_Game/Scripts/Investigation/Runtime/InvestigationSessionBinding.cs` | GameplayHost bắt buộc. Editor hiện tại thêm Configuration cùng Host, Parameters và NotesView/MechanismView/ClaimsView có sẵn | `Bind(runtime, currentSession)` không dựng scene; `IsBound`/`Session` read-only; TryRecord… nhận producer thật. Canonical session theo provider sau RAM restore, không ghi profile đĩa |

### UI component thật và callback

`PuppetComparison` tại `_Game/Scripts/Minigames/Runtime/PuppetComparison.cs`, scene root `GameplaySystems/PuppetComparison`:

- Field bắt buộc: `R03`, `R12`, `SuspensionSource`, `PropLabelSource` (GameObject nguồn); `Panel` (khác object controller); `Feedback` (uGUI Text); năm Button `CardButton`, `CordButton`, `LabelButton`, `CheckButton`, `CloseButton`; `GameplayHost`, `InvestigationBinding`. `RepairCard` là nội dung serialized hiện có, không đổi canon.
- Button OnClick persistent lần lượt: `CycleCard`, `CycleCord`, `CycleLabel`, `Check`, `Close`, mỗi nút một listener. Không AddListener từ script dựng UI. `Open` được logic E trên r03/r12 ở workshop gọi sau binding sẵn sàng; `Close` dùng cho hủy/back.
- `IsConfigured`, `IsOpen`, `Completed`, `AssignmentSignature`, `ValidSubmissions` là trạng thái đọc. `ValidatedMatch` UnityEvent chỉ phát lần đầu ghép đúng; hiện danh sách listener trống. Có thể dùng cho cue thành công sau phối hợp N2; không nối grant observation/đổi state. Ghi dossier thuộc bridge, không thuộc event UI.
- Thiếu/sai ba lựa chọn không ghi `R03R12`; đúng + modal Comparison + không pause + đúng source/host/binding mới ghi. Kiểm lặp không tạo bản ghi trùng.

`PhysicalEvidenceComparison` tại `_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs`, scene root `GameplaySystems/PhysicalEvidenceComparison`:

- Field bắt buộc: Panel, Help/Result (Text), Mode/Pick/Turn/Zoom/Place/CloseButton; GameplayHost/InvestigationBinding; Fabric/Shoe board mỗi bộ có Root + Target/A/B/C RectTransform. Giữ feature codes Expected/FeaturesA/B/C hiện tại; đây là validator input, N2/N3 không thay đáp án bằng art.
- OnClick theo thứ tự sáu nút: `ToggleMode`, `NextSample`, `Rotate`, `Zoom`, `Place`, `Close`; `PreviousSample` có API cho điều hướng. `Open` từ nguồn E thực. Keyboard 1/2/Tab/Q/Z/F/R và gamepad D-pad/Y/LB/RB/A/B đã có logic; thiết bị gamepad thật phải kiểm riêng.
- `IsOpen`, `IsConfigured`, `IsFabricMode`, `FabricCompleted`, `ShoeCompleted` chỉ đọc. Completed là kết quả ghép trong RAM, **không đồng nghĩa observation đã ghi**. Muốn ghi phải còn đúng mẫu/hướng/zoom-inspected/placed và đủ hai nguồn thực + quyền `test.samples`.
- Không có UnityEvent audio/success riêng trong T5. Audio cue T5 đang **PLANNED** (#9/#32/#44); không giả API đã có. Feedback qua Help/Result. UI gọi action, không ghi thẳng dossier.

Cả hai: modal do runtime/host sở hữu; mở → Comparison, movement/look khóa và cursor hiện; close → Cancel khi vẫn Comparison. Escape/pause/chuyển modal khiến LateUpdate đóng panel; OnDisable cũng đóng, không xóa state RAM. Host trả quyền cursor theo world/modal. Không cho hai panel tranh DrawPanel; giữ previous delegate và phục hồi khi đóng.

### Ví dụ Inspector thực tế cho MeDoon33

Dùng Canvas **đã có** `UI/GameCanvas` trong Investigation làm mẫu đọc, không tự sửa scene chung. `UI/GameCanvas/T4_Panel` chứa năm nút và Text. Controller đặt trên GameplaySystems/PuppetComparison, không đặt trên Panel sẽ bị tắt. N2 nhận lock và dựng prefab UI riêng bằng Editor sau khi đường dẫn sản phẩm được đăng ký; folder **Assets/_Game/UI/Prefabs** đã tạo trực tiếp Project Window và bàn giao MeDoon33, chưa có prefab gameplay mới; N1 gán scene refs trên instance.

N1 tích hợp: kéo T4_Panel vào Panel, Text vào Feedback, các Button đúng field, nguồn evidence.r03/evidence.r12 và hai source phụ đúng field; gán GameplaySystems host/binding. Inspector Button OnClick kéo controller → chọn method tương ứng ở trên, một listener/nút. Canvas/EventSystem giữ cấu hình scene hiện hành. Chơi tới workshop → nhìn r03/r12 → E; Check khi thiếu/sai không có observation; chọn cả ba R12 → Check ghi một R03R12; Check lại, close/reopen vẫn một bản ghi. Không dùng fixture hoặc event grant thay route này.

N2 sở hữu naming T4_Panel/T5_Panel và Button/Text trong #27; N1 chỉ đổi tên root controller và fields. Không đổi ID nghiệp vụ T4/T5 để làm sạch tên.

### Phạm vi các UI khác

| Hệ thống | Component / nơi thật | Mức bàn giao và phần chờ |
|---|---|---|
| HUD / Interaction Prompt / Pause | `Assets/PreviewLocal/GameplayConfiguration.cs` Header/Goal/Prompt/Footer/ModalRoot, `PreviewLocalPlay.Tick`, host input | PARTIAL Editor; không có controller Player riêng. N2 #4/#7 thiết kế READY; tích hợp Player chờ #15 + contract module #13 |
| Evidence Inspection / Phone / Journal | FullCaseSandboxPanel/FullCasePreviewPanel legacy, Config.Notebook/Back | PARTIAL IMGUI; chưa có component prefab độc lập. Đừng tạo contract giả; UI production chờ #13/#15/#18 theo module |
| Evidence Comparison / Minigame | PuppetComparison / PhysicalEvidenceComparison | Contract cụ thể ở trên, native Editor PASS trên branch; UI styling N2, logic/scene N1 |
| Investigation Panel / T9 | `_Game/Scripts/UI/MechanismBoardUI.cs` trên GameplaySystems/MechanismBoard; `UI/GameCanvas/T9_MechanismBoard` | PARTIAL Editor. Context/Panel/Selection/Report, Diagram/Door/RepairPoint/ControlPoint/Person + 10 Button; callback Previous/NextScenario, StartScenario, Release, ClearHolds, FastForward, ToggleRunning, RecordObservation, OpenNotes, Close |
| T10 notes | `_Game/Scripts/UI/HypothesisBoardUI.cs`, HypothesisBoard / T10_HypothesisBoard | PARTIAL Editor. Context/Panel/Selection/Notes + các nút chọn hypothesis/observation, mark, phân trang/Close. Runtime.Modal là Reconstruction với Session.page=T10 (không phải Media). Notes không tham gia grade signature |
| Conclusion | `_Game/Scripts/UI/ConclusionPanelUI.cs`, ConclusionDossier / Claims_Dossier | PARTIAL Editor. Context/Panel/Selection/Status + chọn draft/observation/ground/claim/Confirm/Finalize/Close. Hai claim hiện có; D/ending nội dung chưa nghiệm thu |

Ba view cuối vẫn `UNITY_EDITOR`, Context trỏ binding mới, canonical adapter giữ data. Không đổi field Context của view chỉ để giống minigame (ngoài scope). Không có audio callback mới cho các view. `Configuration` điều hướng Media/Reconstruction/Conclusions và Back/Pause; chờ Player composition #15 trước gọi READY Player. Không dùng Save/Load đĩa; label RAM không cấp quyền persistence.

### Contract asset thực cho anvodangiu (#33)

Giữ scale/pivot/axes/UV/PBR/LOD và đặc điểm evidence trong AssetRequirements.md. Đó là output art/export đã có; không yêu cầu làm lại. Bổ sung phần component:

- Root evidence giữ InteractionTarget + Key/StableId/LocationId/Action từ scene/canonical catalog; mesh con có thể thay theo lock, giữ collider hittable và đặc điểm không dựa màu. Rigidbody không bắt buộc cho vật chứng tĩnh, không thêm nếu chưa có nhu cầu vật lý.
- Raycast hiện hành 3.2m, bỏ layer29/30 và trigger. **R12_Investigation dưới `World/Map_r107_reused_LOCAL/Investigation_V36_R107/Repair_clip_illustration` giữ layer30** (visual minh họa legacy). Nguồn `World/Xưởng/evidence.r12` hiện layer0, collider tương tác phải giữ đúng layer/path; không đổi layer toàn prefab/project để làm E hoạt động. N1 tích hợp InteractionTarget, N3 không tự đổi ID/gate.
- Ví dụ đang dùng: prefab `Assets/PreviewLocal/Feedback07/Mau_fabric_TEST_ONLY.prefab` và `Mau_coat_TEST_ONLY.prefab`, các scene source evidence.fabric/evidence.coat; tương tự Mau_shoe_TEST_ONLY/Mau_shoecontrol_TEST_ONLY. Đây là tên legacy thật; đích FabricFragment/CoatCuff/WornShoe/ReferenceShoe thuộc #57/#58, đổi bằng Editor khi làm đúng scope.
- T4 scene sources r03/r12 + SuspensionSource/PropLabelSource do controller giữ reference. T5 visual board hiện là RectTransform uGUI, không có API mesh 3D/inspection camera/anchor mới để N3 tự nối. **InspectionAnchor/InteractionPoint component riêng: PLANNED**, chưa tồn tại contract component độc lập. Pivot inspect theo art guide vẫn có thể chuẩn bị.
- Map: Investigation chỉ N1 sửa. N3 giao prefab môi trường riêng có scale/collision/lighting proposal; không thay spawn/lối vào-ra/điểm chứng cứ trong scene. Prefab môi trường thật: `Assets/PreviewLocal/Areas03/Khu_homestay.prefab`, Khu_garden/Khu_station/Khu_theatre; nhận lock từng file + meta, không cả gói mixed.
- Animation: không có animation-event callback gameplay mới trong lát này. Giữ rig/Animator/clip đã có, event mới phải phối hợp N1/N2 trước; không tự phát observation từ clip.

#18 đang PARTIAL: `R03R12` (T4), `T5.fabric` (fabric+coat), `T5.shoe` (shoeprint+shoe); giữ provenance hiện hành. N3 có thể chuẩn bị art/metadata, tích hợp prefab #33 còn chờ receipt component/data theo module; không đóng #33 chỉ vì thêm tài liệu này.

### Data/Observation contract #18 — lát T4/T5 đã kiểm

Không có component mang tên ObservationRegistry mới. Registry thật là `InvestigationSession.dossier.observations` (`InvestigationDossier.cs`); schema `ObservationRecord { id, source, kind, text }` giữ nguyên. `Runtime.GetRecords()` là kho collect/view/observation-option khác, không đồng nhất với dossier.

| Source → validator | Registry ID / source hiện hành | Cách ghi / chống sớm-trùng |
|---|---|---|
| E nguồn r03/r12 đúng workshop → PuppetComparison ba lựa chọn R12 + nguồn Inspector | `R03R12` / `T4_REPAIR_MATCH_TEST_ONLY` | Bridge cùng host/binding, active/configured, Comparison không pause, source validated; giữ một record, không ghi đè record sẵn khác provenance |
| E fabric ở workshop và coat ở homestay, cả hai viewed, quyền test.samples → T5 chọn/soi/hướng/đặt + Features==Expected | `T5.fabric` / `T5_PHYSICAL_MATCH_TEST_ONLY` | `verifiedSources` do E thật ở đúng location tích lũy; viewed/fixture một mình không đủ. Ghép đúng thiếu nguồn không ghi. Lặp không nhân đôi |
| E shoeprint workshop + shoe homestay và quyền như trên → cùng validator T5 | `T5.shoe` / `T5_PHYSICAL_MATCH_TEST_ONLY` | Như vải; shoecontrol không thay shoe. Completed UI khác với record canonical |
| T9-04 hoàn tất hữu hạn + người chơi bấm RecordObservation | `model.T9-04`, `T9.return` / `TEST_ONLY_MODEL` | Adapter giữ model origin, không giả hiện trường; chỉ record sau Done; đủ tám tình huống, giữ rubric/flags |

UI thật đọc cùng session từ binding: HypothesisBoardUI chọn observation để ghi notes, ConclusionPanelUI chọn ground; adapter quản lý selection/display, không cấp bằng chứng từ Text/Button. `SyncObserved` chỉ chuyển observation-option đã chọn từ runtime, không auto coi collect/viewed là kết quả so khớp. Phân biệt `kind=observation`, lời kể nguồn hội thoại, và `dossier.notes` giả thuyết; không lấy lời kể/notes thành chứng cứ chấm. T10 dùng Reconstruction/page T10, chỉ notes; native đã kiểm grade signature không đổi sau mark.

Native phiên này ghi đủ R03R12/T5.fabric/T5.shoe từ hồ sơ rỗng, thiếu/sai/quyền/lặp và nguồn thực; T9.return chỉ sau bấm record. **Source→validator→registry→UI T10 T4/T5 PASS**: lượt Play mới hồ sơ rỗng, UI chọn/hiển thị đúng canonical text của cả ba ID và note tham chiếu đúng ID, grade signature/flags không đổi. UI ground kết luận và các source khác chưa có receipt mới, #18 còn PARTIAL theo phạm vi đó. Không dùng UI16 (test biệt lập) thay nghiệm thu luồng này. Các source/contract khác giữ nguyên, không thay schema/grader hoặc mở gate23/108.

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
