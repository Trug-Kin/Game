## #83 — Transition contract, native acceptance PASS 10/12/2026

SceneTransitionContract.Check/TryTransition nhận runtime hiện tại, destination ID, binding hợp lệ và cờ explicit fromPauseMenu; trả FullActionResult, không owns/replace session hoặc cấp quyền/viewed. GameplaySessionHost.CanTransition/TryTransition là entry production cho pause menu và InteractionAction.Travel, có host/controller/focus/binding/reentry guard. Destination khóa/thiếu/sai/modal/pause không hợp lệ không đổi dữ liệu, pose hoặc bỏ pause; menu hợp lệ mới resume. Same-location không reset pose. Chỉ location/DataContext RAM thay đổi mới di chuyển Player qua cơ chế đã có. Initialize đọc context, không đặt vị trí thiết kế lúc startup. Khi transaction đang chạy, world controls/cursor theo lease host; finally trả input đúng context.

GameplayConfiguration giữ10LocationIds/Zones/Spawns Inspector hiện có, xác minh catalog coverage/reference cùng scene; không auto-wire, component/GO mới, SceneManager hoặc Build Scenes changes. Transform hiện hữu chỉ đọc spawn data và ghi Player/camera tại travel/restore runtime. Không thêm field/Anchor dư. Fixed structure/reference nếu sửa sau này bắt buộc GUI. Source files: Gameplay/SceneTransitionContract.cs,GameplaySessionHost.cs,GameplayConfiguration.cs và UI/InvestigationCasePresenter.cs. Serialized field identity/UnityEvent/GUID/meta không đổi; không rename compatibility namespace hoặc ID.

Nghiệm thu lại bằng **exact Build `00d130e7c9954ddd8f577f30c6dd5589`**, source `8586c7a8a8b4d08744659764571d364e8bee9ebe`; không Build lại hoặc sửa runtime/settings. SHA256 manifest 14 file checkpoint khớp trước kiểm. Người dùng đã trực tiếp xử lý SAC; read-only thấy SAC state 0. Agent không thay policy/security. Burst DLL SHA256 `a37502c786226ef57f116806a7059254d6d6d6d76f2d64ad000a86e585e0b3b606` được map thật trong Player: 176 snapshot full flow và 5 snapshot restart. CodeIntegrity 3033/3077/3076 đúng Build: **0** trong cửa sổ mới 04:28:05–04:56:57 UTC. Không dùng log cũ làm PASS.

Native keyboard/mouse: valid/denied transitions, permission/viewed, same-location reentry không reset pose, session/evidence/observation/claims/notes/generation continuity, input/cursor/focus/modal/pause, T4/T5 nguồn thật, T9.return, T10 isolation, RAM restore/finalized guard **PASS**. Full và restart exit **0**, hai Player.log mới. Restart kiểm fresh RAM defaults, locked homestay, valid workshop và reentry. Gamepad hardware **NOT RUN**. Crash lịch sử **NOT REPRODUCED** trong luồng hữu hạn, root cause vẫn **INCONCLUSIVE**; không tuyên bố đã sửa.

Fresh #34 nonce `3906dfc4d7514289a797698cc2af9a7e`: T9/B4/RAM/UI **30/15/4/16 PASS**, native attachment PASS; source/compiled/nonce/ack/hash verified. #83 Edit28/Play31, input70 9/11, session72 15/24 PASS. #35:17 groups +5 negative fixtures từ23 checkpoint mới PASS;90 clone matrix riêng. Editor premerge: Edit sạch,0 errors,missing0/broken0 (2 warnings). Một lần verifier từ chối đúng guard khi còn Play được giữ trong log phiên trước; không Clear Console/hạ checker.

Scope **LOGIC ONLY**, không cấu trúc GUI mới, scene/prefab/serialized refs/UnityEvent/GUID/meta/GDD/nguồn125/1097/23/73 thay đổi trong lượt nghiệm thu. Transform giữ mục đích travel/RAM restore thực sự; không startup fixed pose/auto-wire/Anchor mới. 28 finding manual audit giữ nguyên phân loại và owner. Không chứng nhận toàn game/manual provenance/performance/content/1080p60.

Tích hợp qua [PR #157](https://github.com/Trug-Kin/Game/pull/157), [Issue #83](https://github.com/Trug-Kin/Game/issues/83); chỉ Completed sau Quality Gate, merge và hậu kiểm main. Evidence mới trong `SceneTransitionEvidence83.zip` namespace `NativeReacceptance/`; raw local `LocalPreviewEvidence/Native83Acceptance_20261210_112556/`, logs `NativePlayer/Full/Player.log` và `NativePlayer/Restart/Player.log`. Bằng chứng SAC block trước đây là lịch sử, không còn là kết quả phiên mới.

**NEXT UP:** #71 vẫn BLOCKED artifact #24/#25; #95 OPEN/PARTIAL, #156 Draft checkpoint `0691d5de27dcb52733ad80e62c950a45dbd936f3`, không nhập WIP95; #117/#125 giữ Draft/gate. IO-OPEN-01 OPEN. Không triển khai Issue tiếp theo trong lượt này; không phí.

---

## UNITY EDITOR FIRST / SCRIPT LOGIC ONLY — quy định hiện hành 09/12/2026

Áp dụng chung cho **Trug-Kin, MeDoon33, anvodangiu** và mọi sản phẩm mới/migration. Phần này là nguồn quy định authoring chung; NamingConvention, DefinitionOfDone, GitWorkflow và template dẫn về đây. Nội dung lịch sử bên dưới giữ nguyên giá trị nghiệm thu theo scope, không tự trở thành manual-authoring toàn project PASS. GDD v3.7 và contract13/18 vẫn là canon/contract, không bị sửa bởi quy định kỹ thuật này.

### Author cấu trúc cố định bằng GUI Unity

GameObject/Hierarchy/Scene/Prefab, Add/Remove Component, Transform/RectTransform và position/rotation/scale ban đầu, Collider/Rigidbody, Camera/Lighting/material assignment, Canvas/Panel/Button/Text/TMP và layout, NPC/evidence placement, InspectionAnchor, serialized design reference và UnityEvent cố định phải được tạo/cấu hình trực tiếp trong **giao diện Unity Editor**. AI được điều khiển chuột/phím GUI như người sử dụng Editor. Reference thiết kế phải có trước Play; sản phẩm chỉnh sửa được trong Edit Mode. Không dựng bằng script rồi SaveScene/SaveAsPrefabAsset và gọi là thủ công; tồn tại trong Edit, resave hoặc không spawn lúc startup không chứng minh nguồn gốc manual.

Cấm Editor script/runtime bootstrap sinh fixed gameplay, GameObject/prefab generation cố định, AddComponent thay authoring, auto-wire design refs bằng Find/lookup, Python sửa scene/prefab, sửa Unity YAML trực tiếp, reflection/SerializedObject author thay Inspector, hoặc tool/macro gọi Unity API để né GUI. Không đổi checker để hợp thức hóa. Legacy tooling/test hợp lệ được giữ cách ly, không xóa theo keyword; không được đưa output generated của nó vào production rồi gọi manual. Package/tooling tự làm dirty scene phải dừng, ghi nhận và bảo toàn baseline; không âm thầm Save.

### Transform: mục đích trước, tối thiểu cần thiết

Không dùng Transform trong script nếu chức năng không cần. Không thêm Empty GameObject/pivot/Transform trung gian/Anchor không có mục đích rõ; một root nhóm/ownership hoặc pivot/pose có chức năng thật có thể cần thiết. Nếu Camera/Renderer/Collider/component hiện tại cung cấp đủ dữ liệu, không khai báo thêm Transform reference trùng chỉ để lấy cùng dữ liệu. Không xóa Transform bắt buộc của Unity hoặc Anchor/serialized fields đang có chức năng/contract chỉ để giảm số lượng; thay field phải có compatibility/migration và test reference/UnityEvent thật.

Cấm Awake/Start/OnEnable/OnValidate (hoặc callback khác) tự đặt tọa độ/rotation/scale ban đầu cố định, bố trí NPC/evidence, dựng hierarchy/layout, tạo anchor hoặc tìm/gắn design refs thay cho Inspector. Giá trị đó phải được author trước Play. Script được **đọc** pose/ref đã author; thiết lập giá trị Transform chỉ khi phục vụ hành vi runtime thực sự: Player movement, camera look, animation/chuyển động, xoay/phóng vật khi inspection, cơ cấu minigame, dynamic object hợp lệ, travel/khôi phục runtime state theo thiết kế đã nghiệm thu. Không gọi fixed startup setup là “runtime” để né quy định. Actor/camera Awake chỉ chụp rest pose khác việc tự viết pose thiết kế.

Khi đánh giá Transform đáng nghi, ghi component/path/caller, đọc hay ghi, trigger, mục đích và owner. Ví dụ: Host.Refresh dùng spawn đã author khi travel/restore runtime context, Look đổi pitch/yaw, T5 xoay/phóng mẫu và T9 diagram theo model là các chức năng phải giữ theo contract70/13/18; không cắt máy móc vì có `.transform`. Tọa độ camera/light stage cố định của legacy viewer phải chuyển sang Inspector; normalize/rotate visual động chỉ được giữ theo nhu cầu gameplay và provenance template. Không tạo Transform mirror của Camera hoặc Anchor tự động làm đường tắt.

### Logic, dynamic và Blender

Script chỉ thực hiện logic/chức năng: input, movement/look, interaction, state/data/event/session/registry/observation sync, animation/minigame, điều kiện hội thoại, UI state/nội dung, kết luận/ending logic đúng gate, audio playback và dữ liệu được phép. GetComponent trên object hợp lệ, read-only diagnostic lookup/SerializedObject/reflection và listener lifecycle không tự là vi phạm; không dùng chúng để gán bù design ref hoặc dựng cấu trúc. Automated tests/diagnostics biệt lập được phép, không dùng fixture/ảnh/API thay gameplay tự nhiên hoặc seed observation live.

Dynamic Instantiate chỉ dùng khi gameplay thật cần object động **từ prefab/template đã author thủ công**, có source/provenance và lifecycle/cleanup rõ. UI được cập nhật dữ liệu/item động nhưng fixed template/layout/Canvas/camera/light phải author qua GUI. Clone model động không miễn quy định cho fixed viewer infrastructure; nguồn chưa đủ bằng chứng giữ UNVERIFIED. Blender giữ ngoại lệ Python/AI/procedural/Geometry Nodes/mesh generation/export; tích hợp, placement, material/component/ref trong Unity vẫn manual.

### Bằng chứng và nghiệm thu

Mỗi thay đổi cấu trúc ghi source SHA/owner/công cụ, Hierarchy/Inspector trước-sau, input GUI phù hợp, component/ref/UnityEvent, prefab linkage, scene/prefab diff và GUID/meta/fileID. Kiểm Edit trước Play, startup, tương tác liên quan và sau Play: phân loại object/component/ref mới là dynamic hợp lệ, engine/package hay fixed generation. Không đòi ảnh dư thừa cho logic-only; không tạo lại bằng chứng lịch sử. Thiếu provenance: kiểm thêm hoặc author lại thủ công có evidence, không nâng UNVERIFIED thành PASS bằng resave.

Theo dõi finding trong [ManualAuthoringAudit](ManualAuthoringAudit.md): MANUAL VERIFIED / LOGIC ONLY / DYNAMIC ALLOWED / LEGACY ISOLATED / VIOLATION / UNVERIFIED / NOT IMPLEMENTED, luôn kèm scope. Giữ phần đã verified; một Issue Completed không đóng toàn audit. Source hash/nonce/ack/compiled assemblies đúng khi dùng34/35/70; runtime thay thì kiểm Editor/Build/Player/restart theo scope. Native managed PASS không thành Player overall PASS; gamepad cần hardware. Không Clear Console, bypass Burst/CodeIntegrity/WDAC, đổi rubric/schema/IDs, mở reviewed/fallChainReviewed/content gates hoặc profile disk IO; IO-OPEN-01 OPEN, giữ125/1097/23/73/GDD/GUID/meta/fileID/reference/UnityEvent, không phí. Merge qua PR/Quality Gate và đóng Issue chỉ khi đủ toàn AC chức năng **và manual authoring**; required checks riêng không chứng minh manual.

### Gate tích hợp #71 hiện tại

P1-012/#71 không có hard dependency; nhận13/18/15/70/72 đã nghiệm thu. Soft24/25 cần đúng artifact module/version do MeDoon33 giao và N1 nhận trước tích hợp, không đòi đóng toàn Issue. Kiểm GitHub09/12: #24/#25 OPEN, chưa handoff/comment/PR module; main UIUXGuide là style4, view3D24 vẫn PLANNED; #7/PR141 còn Request changes đúng HEAD53f0fd315c1f4527219a062307f13ef659debcd2. **BLOCKED phần migration/integration71** ở artifact gate, không phải chờ audit toàn World. Không nhận PR137/138 narrative hoặc bảng style làm prefab/spec inspection/inventory đã nghiệm thu.

Đầu ra cần nhận: (24) flow đọc/xoay/phóng/reset/transcript, control/modal/focus/cursor, thiết kế camera/light/model/material và reference còn thiếu; (25) danh mục/collected/viewed/empty/filter/pagination/return, nguồn dữ liệu được phép hiển thị; cả hai có path/version/SHA, owner, trạng thái phần draft/đạt, API dùng thật và người nhận. Nếu giao prefab/template thì kèm GUI authoring/GUID/meta/events và ref nội bộ; nếu giao spec để N1 dựng view theo scope71 thì chốt tên/folder/lock với N2/#3. Chưa tự dựng/cấu hình camera/light/UI thay owner hoặc nối legacy CreateViewer/ComparisonPreview fallback. Không thêm Anchor nếu component/pose hiện có đã đáp ứng; nguồn và validator/registry giữ13/18.

## Canonical session/registry và adapter lifecycle — #72, 09/12/2026

Nhận contract13/18, runtime15 và input70 đã nghiệm thu trên main9d9f081. Code `fe4761adcc15426712d33d22babc5f72dd5fdb7f`. `InvestigationSessionState` sở hữu session canonical trong RAM; `Current` là đường tương thích mutable cho các lệnh hiện có, **không phải security boundary**. Reader mới dùng `InvestigationSessionBinding.ReadSessionSnapshot()` hoặc adapter cùng API để nhận bản sao sâu (observations/claims/grounds/notes); `ReadObservations/ReadClaims/ReadNotes` giữ API và detached records. Không cache Session/record để ghi sau restore. `SessionGeneration` tăng khi thay session RAM, chỉ metadata ngoài DTO/schema, không cấp quyền hay observation.

`RestoreSnapshot` kiểm version37/namespace/dossier rồi clone input và thay owner, không giữ alias. Adapter giữ đúng Runtime đã bind; `Activate/Suspend/Dispose` quản lý Current/Command/DrawPanel, trả callback cũ chỉ khi còn sở hữu. Suspend/resume giữ session/kernel/RAM, activate lặp không nối delegate; dispose không thể activate lại. Binding OnEnable/OnDisable/OnDestroy kích hoạt/nhả/hủy lease; đổi Runtime thì hủy adapter cũ. Writer qua adapter inactive/disposed bị chặn. `Bind(runtime, provider)` legacy vẫn đọc được nhưng comparison writer phải trùng owner hiện tại. `Current` không trả adapter stale/inactive. Các serialized fields, component GUID, UnityEvent, Inspector references giữ nguyên; không migration hoặc author scene.

Collect/view chỉ là trạng thái nguồn; chọn option generic mới được `ObservationSynchronization` đồng bộ ID đã có, không mint T4/T5 match. T4/T5 phải qua component/validator/source và guard13/18 rồi RecordComparison một lần vào owner hiện tại. T9.return chỉ explicit Record của model.T9-04 đủ guard; provenance TEST_ONLY_MODEL không thành bằng chứng hiện trường. T10 notes không vào grader/claims. Finalized chặn sync/comparison/model record/notes như contract cũ. Không đổi ID/schema/rubric/đáp án/gates.

Save/Load trên sidebar hiện tại là CaptureRam/RestoreRam **bộ nhớ**, không profile disk IO. Restore thay object, trả kernel/base state và reconcile observation/claim selection còn hợp lệ; UI phải đọc owner mới. Snapshot cũ độc lập, sửa nó không ghi registry. N2 nhận reader/owner/lifecycle/callback để UI không giữ stale record; N3 giữ wiring/source contract, #33 vẫn OPEN/PARTIAL. Không suy owner UI/art/audio/Namespace92 đã hoàn thành. Legacy namespace V36.R107/World là compatibility identity của serializer/caller; không đổi namespace để xóa dấu version, không claim migration toàn nhóm từ72. Không phát hiện tên cần sửa trong hai runtime component đã sửa; class mới theo chức năng, không dùng mã G03.

## Player input/reference lifecycle — #70, 08/12/2026

Nhận contract13/18 và runtime15 đã nghiệm thu; source70 `0983dd4f2ed4dd6bb4a833be3d4a8945b9b37fcf`. Các serialized fields/callback signatures/ID không đổi, không migration Inspector. Điều kiện cấu hình được kiểm chặt hơn: `DieuKhienDiChuyen.IsConfigured` yêu cầu CharacterController trên cùng Player; `DieuKhienGocNhin.IsConfigured`/`IsConfiguredFor(expectedPlayer, expectedEye)` đọc hai ref Player/Eye đã gán; `GameplaySessionHost.IsConfigured` yêu cầu đúng cặp Movement/Look/Eye. `GameplayConfiguration.RuntimeConfigured` kiểm PlayerCamera == Host.Eye. Reference thiếu/sai phải sửa bằng Inspector, không tìm/tạo hoặc gán bù bằng script. Scene hiện hành đã kiểm đúng, không cần đổi wiring.

`Host.WorldInputAvailable` là điều kiện tiêu thụ world input: initialized + host active + app focused + đúng refs/controller enabled + Runtime.CanMove + Visible delegate. `Runtime.CanMove` giữ nghĩa permission canonical, không tự bao gồm host/focus. Host thu hồi Movement/Look/action map/cursor khi disable hoặc mất focus; enable/focus trả lại theo modal/pause hiện tại. Không tự đổi trạng thái pause/business khi mất focus. Callback `CursorContextChanged(bool world)` giữ signature, chỉ phát khi giá trị đổi và sau khi controls/cursor khớp; không cấp observation. `LocationChanged/PauseChanged/ModalChanged` giữ hợp đồng, UnityEvent/serialized listeners không đổi. E chỉ raycast khi world input hợp lệ; mask/range3.2m/nguồn/StableId/LocationId và validator giữ nguyên. P/Esc/modal/pause vẫn do host sở hữu.

N2 nhận predicate world input/callback và các ref Inspector, không suy UI/audio production đã hoàn thành. N3 nhận yêu cầu controller/camera/source ref cố định; prefab asset không gán scene reference để né. PR143/152 chỉ nhận asset-prep/metadata;33 vẫn OPEN/PARTIAL. Tham khảo TestingGuide #70 cho kiểm mới và giới hạn; không nhận Namespace92 hoặc owner assets từ16.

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
- T4 scene sources r03/r12 + SuspensionSource/PropLabelSource do controller giữ reference. T5 visual board hiện là RectTransform uGUI, không có API mesh 3D/inspection camera. **InspectionAnchor/InteractionPoint là Transform fields tùy chọn trên InteractionTarget**, xem module contract 04/12; không có component riêng. Pivot inspect theo art guide vẫn có thể chuẩn bị.
- Map: Investigation chỉ N1 sửa. N3 giao prefab môi trường riêng có scale/collision/lighting proposal; không thay spawn/lối vào-ra/điểm chứng cứ trong scene. Prefab môi trường thật: `Assets/PreviewLocal/Areas03/Khu_homestay.prefab`, Khu_garden/Khu_station/Khu_theatre; nhận lock từng file + meta, không cả gói mixed.
- Animation: không có animation-event callback gameplay mới trong lát này. Giữ rig/Animator/clip đã có, event mới phải phối hợp N1/N2 trước; không tự phát observation từ clip.

Lát #18 trước phiên04/12: `R03R12` (T4), `T5.fabric` (fabric+coat), `T5.shoe` (shoeprint+shoe); giữ provenance hiện hành. N3 có thể chuẩn bị art/metadata, tích hợp prefab #33 còn chờ receipt component/data theo module; không đóng #33 chỉ vì thêm tài liệu này.

### Data/Observation contract #18 — lát T4/T5 đã kiểm

Không có component mang tên ObservationRegistry mới. Registry thật là `InvestigationSession.dossier.observations` (`InvestigationDossier.cs`); schema `ObservationRecord { id, source, kind, text }` giữ nguyên. `Runtime.GetRecords()` là kho collect/view/observation-option khác, không đồng nhất với dossier.

| Source → validator | Registry ID / source hiện hành | Cách ghi / chống sớm-trùng |
|---|---|---|
| E nguồn r03/r12 đúng workshop → PuppetComparison ba lựa chọn R12 + nguồn Inspector | `R03R12` / `T4_REPAIR_MATCH_TEST_ONLY` | Bridge cùng host/binding, active/configured, Comparison không pause, source validated; giữ một record, không ghi đè record sẵn khác provenance |
| E fabric ở workshop và coat ở homestay, cả hai viewed, quyền test.samples → T5 chọn/soi/hướng/đặt + Features==Expected | `T5.fabric` / `T5_PHYSICAL_MATCH_TEST_ONLY` | `verifiedSources` do E thật ở đúng location tích lũy; viewed/fixture một mình không đủ. Ghép đúng thiếu nguồn không ghi. Lặp không nhân đôi |
| E shoeprint workshop + shoe homestay và quyền như trên → cùng validator T5 | `T5.shoe` / `T5_PHYSICAL_MATCH_TEST_ONLY` | Như vải; shoecontrol không thay shoe. Completed UI khác với record canonical |
| T9-04 hoàn tất hữu hạn + người chơi bấm RecordObservation | `model.T9-04`, `T9.return` / `TEST_ONLY_MODEL` | Adapter giữ model origin, không giả hiện trường; chỉ record sau Done; đủ tám tình huống, giữ rubric/flags |

UI thật đọc cùng session từ binding: HypothesisBoardUI chọn observation để ghi notes, ConclusionPanelUI chọn ground; adapter quản lý selection/display, không cấp bằng chứng từ Text/Button. `SyncObserved` chỉ chuyển observation-option đã chọn từ runtime, không auto coi collect/viewed là kết quả so khớp. Phân biệt `kind=observation`, lời kể nguồn hội thoại, và `dossier.notes` giả thuyết; không lấy lời kể/notes thành chứng cứ chấm. T10 dùng Reconstruction/page T10, chỉ notes; native đã kiểm grade signature không đổi sau mark.

Native phiên này ghi đủ R03R12/T5.fabric/T5.shoe từ hồ sơ rỗng, thiếu/sai/quyền/lặp và nguồn thực; T9.return chỉ sau bấm record. **Source→validator→registry→UI T10 T4/T5 PASS**: lượt Play mới hồ sơ rỗng, UI chọn/hiển thị đúng canonical text của cả ba ID và note tham chiếu đúng ID, grade signature/flags không đổi. Tại receipt03/12 UI ground kết luận và các source khác chưa có kiểm mới; receipt/contract04/12 phía dưới cập nhật phạm vi tiếp theo. Không dùng UI16 (test biệt lập) thay nghiệm thu luồng này. Các source/contract khác giữ nguyên, không thay schema/grader hoặc mở gate23/108.

## Component contract — module runtime 04/12/2026 (#13)

Bổ sung trên main `5632ebf`, nhận Architecture/ownership đã nghiệm thu (#2/#3), contract T4/T5 của PR118 và phiếu 9 prefab/metadata của PR124. Giữ phần art/export hợp lệ trong AssetRequirements; không yêu cầu N3 viết lại. Bảng này định nghĩa module thật; IMPLEMENTED chỉ nói API/logic đã có, không chứng nhận Player, audio asset hoặc nội dung D/ending.

| Module / owner | Component thật, trách nhiệm và API | Inspector / điều kiện / bàn giao |
|---|---|---|
| Player/Input — N1 | `Assets/Scripts/NguoiChoi/DieuKhienDiChuyen.cs`: CharacterController, WASD/arrows, Space, mouse LookInput; `ReadMovementInput`, `MovementFilter`, `ResetVerticalMotion`; các getter displacement/input chỉ đọc. IMPLEMENTED keyboard/mouse, gamepad locomotion PLANNED | Controller bắt buộc; speed/gravity/jumpHeight theo scene; groundCheck/groundMask theo cấu hình đang dùng. `useImmediateMovementInput` và `enableAutomatedTestInput` tắt trong gameplay, hook chỉ cho DaLatMovementTest. Không tag/layer mới; không tự tìm/tạo controller. GUI: chọn player hiện hữu, kéo CharacterController cùng player vào controller, gán tham số/ground refs đã duyệt; không sửa map để bù controller |
| Look — N1 | `Assets/Scripts/NguoiChoi/DieuKhienGocNhin.cs`: đọc player.LookInput, xoay player/eye, `RestorePitch(float)`; IMPLEMENTED | Serialized player và eye bắt buộc, journey tùy chọn; mouseSensitivity hiện hành. Chọn component trong Inspector, kéo player/eye thật. Host disable movement/look khi modal/pause; không có UnityEvent look riêng |
| Gameplay session/input/modal — N1 | `ConRoi.Core.GameplaySessionHost`: `Initialize(FullInvestigationRuntime)`, IsConfigured/IsInitialized, LocationId/ActiveModal/IsPaused/WorldInputAvailable/Focused/LastFeedback. Modal owner là runtime; host cấp movement/look/cursor. IMPLEMENTED | Movement có controller, Look, Eye bắt buộc; Zones/Spawns/Targets và delegates do composition hiện hữu cung cấp. Không tự bootstrap scene. Bind/session/view Player vẫn PARTIAL #15. Không dùng Profile/F5/F6 để mở Save/Load đĩa |
| Host notification → UI/audio — N1 API, N2 consumer | `LocationChanged: UnityEvent<string>`, `PauseChanged: UnityEvent<bool>`, `ModalChanged: UnityEvent<FullCaseModal>`; snapshot đầu Initialize rồi chỉ phát khi đổi. `InteractionCompleted: event Action<InteractionTarget,FullActionResult>` sau E, raw result; không phát từ UI button/collect giả. CursorContextChanged(bool world), Feedback(result), Inspect/Talk/DrawPanel là delegates hiện có | GUI: trên GameObject GameplaySystems (component GameplaySessionHost), mở event, dấu +, kéo consumer component có thật, chọn method đúng kiểu dynamic. Hiện ba event chưa có persistent consumer; không tạo audio sink giả. C# consumer subscribe/unsubscribe theo lifecycle, sau subscribe đọc getters để nhận state ban đầu. Listener chỉ trình bày, không cấp observation, không gọi đổi modal đệ quy. `InteractionCompleted` không chứng minh validator đã hoàn tất |
| Interaction — N1; prefab art N3 | `ConRoi.Interaction.InteractionTarget`: Key, StableId, LocationId, Label, Action; Sign tùy chọn, Page cho action Page. Raycast 3.2m qua collider root/con, bỏ trigger/layer29/30; host kiểm LocationId trước action. IMPLEMENTED | N3 lấy Key/StableId/LocationId từ phiếu PR124 và catalog, không tự tạo ID; không thay Layer/Tag ProjectSettings. N1 gán scene integration. Không dùng GetInstanceID. API không tự grant observation |
| Inspection / anchor — N1 API, N3 authored pose | InteractionTarget có Transform `InspectionAnchor`, `InteractionPoint` tùy chọn; `TryGetInspectionPose(out Pose)` trả world pose hoặc false; `InteractionPosition` dùng point hoặc own transform. IMPLEMENTED metadata; view xoay/zoom mesh 3D PLANNED #24/#15. Không có class InspectionAnchor riêng | GUI: chọn evidence root hiện hữu, kéo Transform root/child đã author vào hai field. Ví dụ đã lưu `World/Xưởng/evidence.fabric`, hai ref cùng Transform fileID58418008, pose(899.5,6.3,280.5), rotation0. Không field nào thay raycast/source validator. Prefab asset chỉ tham chiếu Transform nội bộ prefab; scene refs do N1 nối trên instance. Pivot/scale/orientation giữ art guide #33 |
| Registry/session bridge — N1 | `ConRoi.Investigation.InvestigationSessionBinding`: `Bind(runtime,Func<InvestigationSession>)`, `IsBound`, `Session`, TryRecordPuppetComparison/TryRecordPhysicalComparison. Provider giữ canonical session sau RAM restore. IMPLEMENTED runtime bridge | GameplayHost bắt buộc cùng runtime; component active, model active. Editor thêm Configuration.Host cùng host, Parameters, NotesView/MechanismView/ClaimsView. Các view kéo trực tiếp bằng Inspector. Session không phải quyền để UI ghi dossier trực tiếp; writer contract chi tiết #18 |
| Audio state interface — N1 API, N2 clips/mixer/sink | `MechanismSimulation.ReadCurrentFrame():T9Frame` bản sao; `FrameAdvanced:Action<T9Frame>` mỗi fixedstep đã ghi. Frame gồm time/angle/clearance/latched/rope/hook/contact/markerAcross/tu/operatorPosition/dHolder. IMPLEMENTED read/event; không có OnGateReturnStarted(duration) | Pure model không MonoBehaviour/Inspector. Consumer đọc frame đầu, lưu frame trước, derive edge rope/hook/latched/contact/angle; unsubscribe model cũ khi đổi scenario/RAM restore và đọc lại frame mới. Payload không alias saved frame; không sửa Snapshot/Model. Các subscriber vẫn phải coi payload read-only. Host events phục vụ location/pause/modal. Clip/AudioSource/Mixer/binding và nghe kiểm PLANNED N2 #42/#44, không khẳng định audio đang phát |

Các module HUD/prompt/pause, inspection/phone/journal, MechanismBoardUI/HypothesisBoardUI/ConclusionPanelUI dùng component/fields/actions thực đã liệt kê ở phần T4/T5 và bảng UI phía trên. Vẫn PARTIAL Editor; không rename UI prefab của N2 hoặc dựng thay Player composition #15. Khi consumer chưa tồn tại: ghi PLANNED với Issue owner, không gán event vào method tưởng tượng. API T4/T5 đã bàn giao giữ nguyên, không viết lại validator.

### Kiểm và điều kiện nhận module

- N1: compile → chọn host/player/binding/source, kiểm required refs → Play mới WASD/mouse/E/P/Esc/pause; không movement/look khi modal; E sai location/source không grant. Callback phát transition một lần, idle không lặp. Gán và save scene bằng Editor, thoát Play rồi kiểm missing/broken.
- N2: nhận API/field/event trên SHA đã merge để thiết kế view và cue; T4/T5 OnClick theo contract cũ. T9/T10/claims lấy cùng session, không dùng UI label làm evidence. Audio chỉ nhận interface; chưa có listening/Player receipt. UI prefab/production binding vẫn nghiệm thu riêng, không đồng nghĩa #13 làm thay #20–31/#42–48.
- N3: nhận phiếu 9 prefab PR124 + layer/ID của PR118; có thể chuẩn bị prefab geometry/collider/anchor nội bộ theo từng lock. Chín prefab sản phẩm chưa được nghiệm thu, metadata/GUID/reference phải kiểm trên file thật; nguồn T6–T8/cơ cấu còn chờ #18/module riêng. Không sửa Investigation.unity, không đổi layer30 R12 illustration; nguồn tương tác evidence.r12 layer0 khác illustration.
- Hợp đồng UI–gameplay thật: T4 sai/thiếu/đúng/lặp/reopen; T5 thiếu quyền/thiếu nguồn/đúng hai mẫu; source→registry→cả hai claims và T10 đã kiểm native mới. T9.return chỉ sau Done+Record; phone giữ modal và khóa W. Callback/model-copy kiểm biệt lập được báo riêng.

Naming trong lát bổ sung: GameplaySessionHost, InteractionTarget, MechanismSimulation và API mới đều tên chức năng; không phát hiện tên cần sửa trong phần mới. Mapping Host→GameplayHost/Context→InvestigationBinding/MovedFrom/FormerlySerializedAs đã merge được giữ nguyên; không rename panel/button/model legacy ngoài ownership. Không sửa ID nghiệp vụ hoặc schema. Hoàn tác qua PR phục hồi đúng source backup và dùng Inspector bỏ refs mới nếu cần; không reset/rewrite và không ghi đè WIP người khác.

### Receipt mới #13

04/12/2026: compile0errors; T9/B4/RAM/UI30/15/4/16; native T4/T5→cảhai claims/T10, T9.return/pause/Esc/P, phone/input; model event/copy8scenario kiểm biệt lập. Windows build5770d949 PASS0errors/31warnings; Player/gamepad hardware NOT RUN, D/ending INCONCLUSIVE. Console warning legacy không Clear/bypass. Hash/meta/reference cũ giữ nguyên, scene mới chỉ optional fields/events và hai refs fabric gán tay. Evidence/backup/rollback trong Handoff. Hậu kiểm main5addd571 đã PASS T4→claims/T10/callback; #13 COMPLETED/CLOSED (receipt04/12).

## Data/Observation contract — nguồn, quyền ghi và UI (#18, 04/12/2026)

Nhận module #13 tại main5addd571/PR131; không tạo registry/schema mới. **Registry canonical:** `InvestigationSession.dossier.observations`; mỗi `ObservationRecord {id,source,kind,text}`. **Kho nguồn legacy:** `FullInvestigationRuntime.GetRecords()` trả bản sao FullEvidenceRecord (id/viewed/observations là index đã chọn), không phải observation canonical. Thu vật và xem vật không cấp kết quả so khớp. ID/catalog hiện có là ranh giới kỹ thuật, không chứng nhận text prototype thành nội dung sản phẩm GDD.

### Writer / reader thực

| Luồng / trạng thái | Component, quyền ghi và thất bại | Dữ liệu UI được đọc / cách kiểm |
|---|---|---|
| T4 IMPLEMENTED | InteractionTarget nguồn r03/r12 + PuppetComparison + InvestigationSessionBinding.TryRecordPuppetComparison; canonical `R03R12`, source `T4_REPAIR_MATCH_TEST_ONLY`, kind observation. Ba lựa chọn đúng, source Inspector, cùng host/binding, component active/configured, workshop, Comparison, không pause, dossier chưa finalized. Sai/thiếu nguồn/state không ghi; lặp không nhân bản hoặc ghi đè provenance khác | Binding.ReadObservations; T10/claims qua adapter chung session. Native thiếu/sai/đúng/lặp/reopen và canonical text/ground/notes; không đổi T4/T5 đã bàn giao |
| T5 IMPLEMENTED | Fabric pair `fabric`+`coat` → `T5.fabric`; shoe pair `shoeprint`+`shoe` → `T5.shoe`; source `T5_PHYSICAL_MATCH_TEST_ONLY`. PhysicalEvidenceComparison tích lũy verifiedSources chỉ từ E đúng nguồn/location; đủ viewed+test.samples+ghép/soi/hướng/đặt/feature, cùng host/binding active/configured, Comparison không pause, dossier mở. `shoecontrol` không thay shoe. RecordOnce giữ một ID/provenance | Mẫu art không được mã hóa đáp án bằng màu. UI chỉ hiển thị ID/text/provenance đã ghi, Completed UI không đủ. Native thiếu nguồn/quyền/đúng/lặp, ba canonical ID→hai claims/T10 đã có receipt; giữ phần feature validator hiện hành |
| T9 IMPLEMENTED model | MechanismSimulation → adapter.RecordModel chỉ sau Done + nút Record, không finalized; `model.T9-01`…`model.T9-08`, source TEST_ONLY_MODEL. Thay bản ghi cùng model ID bằng snapshot mới, không nhân đôi. `T9.return` chỉ completed T9-04 startOpen/pull/release, không lean/hook/wedge/personAtP, t0<t1<t2<=t3 hữu hạn, angle0/latched/rope=false/fallen=false và frames chuyển động thật | Model provenance phải ghi rõ: không phải quan sát hiện trường hoặc chứng minh ai giữ D. FrameAdvanced chỉ presentation/audio, không quyền cấp observation. Native trước/sau Record, repeat/pause; UI16/8scenario kiểm biệt lập được báo riêng |
| Observation-option legacy IMPLEMENTED / nội dung PARTIAL | `TryCollect` → `TryInspect` → người chơi bấm `TryRecordObservation(evidenceId,index)` khi Inspect, viewed và index hợp lệ; điều kiện runtime.Ready/location/permission vẫn áp dụng. `SyncObserved` chỉ nhập viewed+selected options, ID **`<evidenceId>.obs.<index>`** theo cơ chế đã có, source evidenceId, kind observation, text option gốc. Bỏ phone/clip; index sai bỏ qua; duplicate ID bỏ qua; **finalized thì không đồng bộ thêm** | N2 không đổi `.obs` thành grader IDs. Có thể hiển thị lựa chọn ghi nhận, source và giới hạn; không trình bày text TEST ONLY/Unclassified thành canon đã duyệt. Native r03: viewed chưa có `.obs`; chọn0/lặp, claims sync một r03.obs.0; chọn1 sau finalized vẫn không đổi canonical/grade input |
| Lời kể IMPLEMENTED bounded topics / kịch bản khác PLANNED | `FullInvestigationProducers.cs`: TryBeginConversation/TryAskTopic, điều kiện topic/location/permission, snapshot nghe lần đầu; GetHeardStatements khác GetRecordedStatements. Chỉ TryRecordStatement đã nghe mới ghi recordedStatements, lặp không trùng. Chưa nghe/khóa/ngoài context thất bại. Không nhập lời kể vào dossier.observations | Đọc copies `GetHeardStatements/GetRecordedStatements`, giữ participant/topic/question/answer/version; UI gọi “lời kể”, không khẳng định đúng. Không tự cấp canonical evidence hoặc ground từ dialogue. Nội dung/speaker/timeline khác thuộc #8/#36/#37/#82 |
| Thư / quyền / quan hệ IMPLEMENTED legacy, tích hợp canonical PLANNED | TryAssign/TryDecode/recorded readings; permission test.samples do hội thoại hợp lệ; quan hệ người chơi là hypothesis trong runtime. GetRecordedReadings/GetSourcedNotes phân loại nguồn, không tự chuyển thành ID chấm canonical. Quyền không tự thu mẫu; decoded là bản đọc dẫn xuất, không world collect; clip retired | Hiển thị bản đọc có provenance/giới hạn; không coi thư/động cơ chứng minh gây ngã. Giữ #80/#81/#82 và nội dung GDD; không đổi rubric hoặc producer ngoại lệ |
| Claims IMPLEMENTED prototype | ConclusionPanelUI → adapter.MoveDraft/MoveDraftObservation/SetDraftClaim/ToggleDraftGround/ConfirmDraft/FinalizeDraft. Chỉ Conclusions, không pause, chưa finalized; ground phải là observation đã tồn tại; confirm theo ClaimSignature hiện tại, đổi claim/ground phải confirm lại. Canonical chỉ hai claim presence/fall, không đồng nhất bốn kết luận GDD | Binding.ReadClaims sao chép cả nested grounds; adapter DraftSelectionText/DraftStatusText là UI thật. Chỉ thao tác xác nhận trong RAM; evaluator/rubric/answer giữ nguyên, contentGate INCONCLUSIVE, reviewed/fallChainReviewed false. Không trình bày kết quả kỹ thuật A-treo/C là ending sản phẩm đã nghiệm thu |
| T10 IMPLEMENTED notes-only | HypothesisBoardUI → MoveNoteHypothesis/MoveNoteObservation/MarkNote; phải observation đã tồn tại, mark hợp lệ, chưa finalized. Ghi dossier.notes; không ghi observations/claims hoặc ConclusionEvaluationInput | Binding.ReadNotes trả bản sao; canonical text cùng session. Note/đổi mark không đổi grade signature; finalized không ghi. “Phù hợp/mâu thuẫn/chưa phân biệt” là ý kiến người chơi, không mở gate |

`InvestigationSessionBinding.ReadObservations()/ReadClaims()/ReadNotes()` trả mảng bản sao; claim grounds cũng detached. Unbound trả mảng rỗng, không tự bind/tìm/tạo component. Reader không cấp quyền ghi canonical; không sửa trực tiếp `Session`/dossier list. `Session` legacy mutable vẫn tồn tại cho adapter, chưa phải security boundary hoàn chỉnh; di chuyển composition/consumer Player theo #15, không tuyên bố đã khóa mọi code caller. Provider luôn lấy session hiện tại sau RAM restore; không giữ reference bản sao làm registry.

### Inventory nguồn catalog hiện tại và giới hạn triển khai

Inventory đọc trực tiếp trong Play từ Configuration.Data.Catalog (35 entry), không tự phát minh evidence ID. Với các hàng dùng observation-option, ID canonical luôn theo công thức `.obs.<index>` ở trên; số option/placement/lời văn dùng catalog/Runtime.GetObservationOptions thực, không hardcode UI. Điều kiện chung: nguồn tiếp cận được ở location, quyền catalog, xem rồi chủ động chọn; gate travel cũng phải đạt. Đây là map contract, **không phải đã chơi nghiệm thu toàn bộ 35 nguồn**.

| Evidence ID / location | Producer hiện tại / giới hạn |
|---|---|
| slide, shoeprint, r03, r12, mechanism, hook, fabric / workshop | InteractionTarget→runtime collect/inspect→selected option bridge; shoeprint/r03/r12/fabric còn làm source T4/T5 ở bảng trên. Generic observations không thay các grader ID thiếu |
| phone / workshop | Phone Inspect, liên lạc/việc trước mắt; UI không có option ghi, SyncObserved loại trừ; không có clip sự cố |
| clip / workshop | Catalog legacy còn entry nhưng TryCollect/TryInspect từ chối retired-media, SyncObserved loại trừ; không producer gameplay hiện hành |
| khai, shoecontrol / workshop | Legacy evidence-source options; không đồng nhất npc actor Khải/lời kể đã nghe. shoecontrol chỉ mẫu đối chứng, không đáp ứng pair shoeprint+shoe |
| samples, coat, shoe / homestay | Catalog yêu cầu permission test.samples; không tự cấp permission/collect/viewed. coat/shoe chỉ thành T5 kết quả khi validator cảhai nguồn đạt |
| ha, letter, receipt, draft / market | Legacy source options; “ha” evidence không đồng nhất conversation npc.ha; receipt không chứng minh hàng trong gói. Thư có recorded-reading riêng, không tự canonical grader evidence |
| decoded / market | Bản đọc dẫn xuất, TryCollect từ chối derived-reading; không dựng world target để grant |
| henri, M1 / theatre | Source options/tài liệu; theatre travel cần heard mai.direction.theatre, không dùng fixture mở lối. Henri lookup không tự điền/chấm bài |
| letter.bao / lake; letter.mai, lead.theatre, M3, M5, test.antique.labels / school; letter.tung, lead.homestay / slope | Source/option IDs catalog hiện có; điều kiện travel/source/runtime phải kiểm. test.antique.labels là ID test hợp lệ hiện có, không đổi ID để làm sạch tên; không nhận là bằng chứng canon. Hai legacy lead không thay heard-statement gate |
| letter.lan, M4 / garden | Garden cần bản đọc letter.bao/điều kiện hiện hành; chưa coi lời Lan/hồ sơ prototype là thoại canon đã nghiệm thu |
| M2 / market; M6, paper.khai, log.homestay / homestay | Source options/recorded readings có provenance, không tự chứng minh động cơ/thời điểm/gây ngã; homestay travel cần heard phuong.direction.homestay ngoài quyền nguồn tương ứng |
| receipt.channel / market (producer bổ sung ngoài 35 entry) | FullInvestigationProducers.ChannelReceipt sau heard ha.channel.paper; liên kết đọc tới M2, không tự xác nhận gói; không tự biến thành canonical grading ID |

Bounded heard-statement IDs thật: `ha.receipt.facts` (đã inspect receipt), `ha.channel.paper`, `mai.direction.theatre`, `phuong.direction.homestay`, `phuong.samples.origin` (đã collect samples), `bao.direction.lan` (đã decode letter.bao). Topic IDs/participant/location lấy FullApprovedStatements, không đặt ID mới; ask hợp lệ mới nghe, bấm ghi riêng mới recorded, không nhập dossier observation. Native receipt chỉ khẳng định topic đã kiểm; các topic khác chưa chạy route mới phải ghi NOT RUN, không suy toàn narrative PASS.

### Canonical producer chưa triển khai — không tự cấp để đủ grader

| Observation ID đã có trong evaluator | Trạng thái / Issue nhận tiếp |
|---|---|
| P1.open, P2.order, P2.staged | PLANNED producer quan sát/lớp dấu vết #76 + catalog mapping #84; `.obs` hiện tại không thay thế |
| T7.box | PLANNED source/validator hộp đinh #77 và asset #60, UI #28 |
| T8.busy, T8.reach | PLANNED trình tự/tầm với #78 và asset #61/#62, UI #28 |
| T9.Mdust, T9.Dmark, T9.nowedge | PLANNED quan sát hiện trường cơ cấu #79 và asset #63, UI #29; không cấp từ model T9 hoặc notes |

Giữ nguyên rubric/required IDs/đáp án. Những producer này không phải yêu cầu viết toàn T6–T8 trong contract #18; bàn giao API/nguồn chờ đúng owner/Issue, không giả dữ liệu đã tồn tại và không mở gate23/108. #33 nhận T4/T5 ID/component/spatial field và phiếu9prefab; nguồn còn PLANNED không ghi vào prefab metadata như đã IMPLEMENTED.

### Hướng dẫn tích hợp UI / prefab

N2 kéo InvestigationSessionBinding thật vào consumer qua Inspector khi consumer được author thủ công; dùng read-copy API cho danh sách, giữ id/source/kind/text và claim grounds; nút gọi action adapter/validator thật theo module Editor hiện hành, không ghi list. Chưa có view/component Player thì PLANNED #15/#24/#27–31, không tự dựng bootstrap. N3 giữ scale/pivot/axes/feature của AssetRequirements và GUID/meta phiếu9prefab, collider layer đúng nguồn, optional anchor nội bộ; scene integration/ID validation do N1. API data không yêu cầu UI/model hoàn thành mới chuẩn bị asset độc lập; prefab tích hợp vẫn có gate nghiệm thu riêng.

Naming: không phát hiện tên cần sửa trong InvestigationSessionBinding/InvestigationPresentationAdapter/reader API/guard mới. Không đổi namespace/file/serialized field/ID/schema trong #18; không ép rename dữ liệu test hợp lệ hoặc sửa asset owner khác. Không cấu hình GameObject/UnityEvent mới ở lát data logic; Inspector refs đã kiểm giữ nguyên. Backup/data-before/meta và receipt ở Handoff; rollback bằng PR source logic, không reset/rewrite hoặc chỉnh YAML.

### Receipt #18 mới

04/12: compile0errors; T9/B4/RAM/UI30/15/4/16 mới (API/UI checks biệt lập tách native); native ba nguồn T4/T5→hai claims/T10, deep reader copies, Phương heard/recorded không grant, selected legacy option dedup và finalized freeze PASS. R focused mới PASS sau lượt input INCONCLUSIVE được giữ. Windows build4e106474 PASS0errors/30warnings; Player/gamepad/audio nghe NOT RUN. Không đổi scene/meta/ref/schema/IDs/grader/settings/packages; D/ending INCONCLUSIVE. Handoff có evidence/backup/rollback; hậu kiểm main18e80681 đã PASS, #18 COMPLETED/CLOSED sau PR132. Console còn1lỗi probe gọi trước live Play được giữ; lượt native đúng Play không tăng lỗi. Player main18/build4e106474 thật FAIL missing Editor-only data/view/layout (scope15), không suy Build/Editor thành Player-ready. Draft133 mới tách runtime sync, chưa merge; main vẫn dùng SyncObserved trong adapter.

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
