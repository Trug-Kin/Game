## Kiểm thực tế trước game commit

Đã đổi scene list bằng Unity GUI+SaveProject:chỉ Investigation.unity GUID9f6a9df69d947fc41b9511f7e89be802 bật,index0;ConRoi_Chinh file vẫn giữ. Build Windows mới **Succeeded54s**,log xác nhậnscene/packed assets Investigation,không Shadererror/errorCS. Không BuildAndRun;Player NOT RUN/WDAC lịch sử. Chỉ scene list đổi ngữ nghĩa;Graphics line ending tựghi được bảo toàn/khôi phục đúngbackup.

Hồi quy mới sau7shader:T9/B4/RAM30/15/4,UI16,nativeT4T5/bridgeR03R12,T5.shoe/T5.fabric,phone,pause/Esc đạt. NonceUI mg_e50e524b405a4d76a861422c4cb530c6;APIoutputef34ad63f38d4349af3b9083a3655881. Không nhận runtime/endingmanualauthoring toàn diệnPASS. Game push/clone sẽ ghi riêng sau thực hiện.

# Setup development baseline

Theo README:clone main vàgitlfspull,mởbằngUnity6000.6.2f1,đợiUPM/import,rồimởAssets/_Game/Scenes/Investigation.unity. Khôngcần sourceartModel.blend/Blender trongscopepháthành;legacyr92ngoàiscope. KhôngcopiedLibrary hoặcfilethiếu từmáy khác. SceneBuildSettingsphảiInvestigationquaGUI,khôngnhầmConRoi_Chinh. OutcomecloneHandofflàmchuẩn.

---

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

### 1. Script Unity

Script chỉ thực hiện logic/chức năng: controller, interaction, minigame, validator, state, data, event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không dùng script tự dựng cấu trúc gameplay cố định.

### 2. Unity Editor thủ công

Thực hiện trực tiếp trong Unity Editor: tạo GameObject/Hierarchy/parent-child/Transform/Prefab; Add/Remove Component, gắn script, Inspector/reference, UnityEvent/Button OnClick; Canvas/Panel/UI; Collider/Rigidbody/Camera/Animator/AudioSource; Lighting/Volume/Material. Reference thiết kế phải được cấu hình trước Play Mode.

### 3. Không được

Không Editor Script dựng gameplay; không dựng toàn Hierarchy/Canvas/UI cố định bằng code; không AddComponent hàng loạt hoặc gán reference thiết kế tự động; không runtime bootstrap dựng cả scene; không sửa YAML, dùng reflection/SerializedObject hoặc tạo tool tạm rồi xóa để né thao tác Editor.

### 4. Ngoại lệ hợp lệ

Đối tượng thực sự phát sinh động trong gameplay, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán không dựng gameplay được phép. Không dùng ngoại lệ để tự tạo sẵn toàn bộ hệ thống.

### 5. Blender

Map/model/asset3D được dựng thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ, xử lý mesh/export tự động. Sau import Unity, bố trí môi trường, scene, gameplay component, Collider, reference và điểm tương tác phải thực hiện thủ công trong Editor; không tự ráp toàn map gameplay bằng script Unity.

### 6. Nghiệm thu

Nhiệm vụ Unity phải có scene/prefab/component được lưu và chỉnh sửa được trong Edit Mode; không cần chạy script dựng scene để tiếp tục. Kiểm Play, sau thoát Play, missing script/broken reference và lưu bằng chứng đúng phạm vi. Issue tài liệu/audio/Blender chỉ áp dụng phần liên quan, không bắt bằng chứng Unity nếu công việc không dùng Unity. Không báo PASS vượt bằng chứng.

Main duy nhất; giữ ownership, không nhiều người sửa cùng scene/prefab, tree sạch mới pull --ff-only. Kiểm Unity/diff/meta rồi commit/push main và ghi SHA Issue. Không force/reset bỏ công việc. GDD3.7 canon;D/ending chưa nghiệm thu,không đổi reviewed/fallChainReviewed/rubric/schema/observation IDs hoặc bật SaveLoad profile đĩa.

---

# Trạng thái clone #105 — 03/12/2026

Cập nhật 03/12/2026 — lượt giải quyết #105. **Chủ đã duyệt repository Public và công khai cốt truyện/đáp án cùng lịch sử commit. Blocker spoiler đã gỡ.** Quyền asset/chi phí LFS, dependency đầy đủ và clone sạch là điều kiện riêng.

Main từ xa đã được tạo bằng push hợp lệ tại `4b10d3c3f7178a20af6866c90f4360cecae95917`; đó chỉ là tài liệu/workflow. Commit cập nhật này cũng không chứa Assets/Packages/ProjectSettings. **Baseline Unity chưa phát hành; #105 vẫn OPEN.**

Chỉ khi main có Assets/Packages/ProjectSettings và clean clone được xác minh mới nhận gameplay. Mở Unity6000.6.2f1, scene Assets/_Game/Scenes/Investigation.unity. Các scene legacy khác chưa nhận chứng nhận gameplay mới. Không copy Library/file từ máy chủ để chữa clone; giải quyết bằng setup/dependency đúng. Model.blend trong scene r92 có dependency Blender/import cần xác minh trước công bố hỗ trợ scene đó. Package registry/builtin theo lock, không file/git dependency ngoài repo.

---

## Bắt đầu giai đoạn nhóm — 03/12/2026

Đọc CurrentStatus/Handoff và Issue#1. Unity6000.6.2f1 URP, Investigation là scene kiểm; game chưa có remote clone baseline. Không tự đổi BuildSettings/Packages/URP. Chỉ N1 main scene, N2 UI/audio/narrative, N3 environment/3D. Cấu trúc cố định phải dựng trực tiếp trong Unity Editor: Hierarchy, parent/Transform, component, prefab, UI, camera/collider/light/audio và reference/UnityEvent. Script chỉ thực thi chức năng. Không builder script, YAML, Reflection hoặc SerializedObject gán cấu trúc. Runtime object động phải ghi lý do, vòng đời và owner; không dùng để dựng cả gameplay.

Main duy nhất; tree sạch mới pull --ff-only; xác nhận ownership/lock trước sửa, stage đúng file và meta, kiểm diff/secret/license, commit, kiểm remote rồi push khi đủ quyền. Có remote mới thì bảo toàn thay đổi và phối hợp Trug-Kin; không reset/clean/restore/force/branch phụ. Chỉ Trug-Kin tích hợp Investigation; MeDoon33 giữ UI/audio/narrative, anvodangiu giữ môi trường/model/material/animation.

Chưa mở SaveLoad đĩa/ending flags; không dùng API fixture như gameplay. Local docs/game khác nhau; chờ Issue#105 có remote SHA+clone compile/play mới thông báo nhóm nhận game. Còn Public rights lịch sử/asset/LFS. Các phần không cần game làm song song ngay.


---

# Lịch sử trước checkpoint (không dùng thay trạng thái hiện hành)

# Hướng dẫn Unity

## T9 uGUI — checkpoint 02/12/2026

T9 đã chuyển trong scene Investigation: root `MechanismBoard`, panel `UI/GameCanvas/T9_MechanismBoard`, hai Text, mười Button/Label và diagram gồm Image cùng P/ĐK/Tư. Tổng 29 GO/125 document mới được tạo/duplicate/parent bằng Unity GUI; không dùng builder/YAML/API gán reference. `MechanismBoardUI` gắn Add Component; 19 reference thiết kế và binding `PreviewLiveMechanismBinding.MechanismView` gán bằng Object Picker Inspector. Mười persistent OnClick RuntimeOnly, mỗi nút đúng một target/method; Navigation Automatic. Không nhận Object Picker là kéo thả. Component bật, panel đóng khi Edit, scene lưu/mở lại sạch. Không tạo prefab riêng vì binding theo scene.

Logic còn lại: `Assets/_Game/Scripts/UI/MechanismBoardUI.cs` hiển thị/trạng thái/callback/diagram; adapter giữ nguyên kernel/catalog/RecordModel/RecordFiniteReturnObservation. Sau parity đã bỏ `InvestigationPresentationAdapter.DrawMechanism` và `Line`; thiếu view báo lỗi cấu hình, không fallback IMGUI/tự dựng UI. Không sửa grader/rubric/schema/serializer, không thay T9.return/T5 IDs, không bật reviewed/fallChainReviewed. T9 vẫn đúng tám tình huống; T10 chỉ ghi chú.

Đã kiểm native trước/sau retirement: chọn/wrap tám ca, bắt đầu, dừng/tiếp tục, thả dây, bỏ vật chèn, tua nhanh, khóa ghi sớm, không cấp sớm/trùng, finite return T9-04, diagram theo model, input lock, đóng/mở/Esc/pause/resume, T10 cách ly claims/observations/grade signature/ending. RAM native khôi phục đúng tình huống/tick/observation. Hai nút Save/Load thanh bên được bật qua Inspector và runtime chỉ gọi Chụp/Khôi phục RAM qua adapter, không profile đĩa. Lượt RAM đầu FAIL do nền/diagram chặn raycast; đã hoàn nguyên qua Inspector, xác minh scene byte-identical với backup SHA e4ca6fadd1717bef4e96a79c45076409ea98193d5fce1a237e6bf5324edcdbf1. Nhóm sửa mới tắt RaycastTarget nền/diagram T9, bật lại nút và native PASS. Giữ nguyên bằng chứng FAIL, không replay IO.

API trước retirement: ProductionBaseline/16dc3dfc42dc49f58322b654ab90d2e9; sau retirement: ProductionBaseline/9e1d4f8f24ec4bcd9f2c3574ac09195f; mỗi lượt T9/B4/RAM30/15/4. UI16 mới PASS nonce mg_5182312c71624564864ee379bab5dd39; đây là fixture diagnostics riêng, không dùng thay native. Bằng chứng `LocalPreviewEvidence/ManualGameplay_20261130/t9-ugui/` (native-a, ram-native-c, native-after-retirement-d, ui16-after-retirement-d, final-world/authoring-d, input JSON/screenshots).

Diff scene54925→55050 document: thêm125, xóa0, đổi5 document cũ: binding MechanismView, Canvas children, SceneRoots, activeSelf hai nút RAM. 29 GO mới; các document cũ khác byte-identical, gồm T4/T5/T10, layer30 R-12/collider/Transform và prefab-instance documents. Chỉ xác nhận phạm vi scene/diff đã kiểm, không chứng nhận mọi prefab/override toàn project. Component còn #if UNITY_EDITOR; runtime/Player/bootstrap chưa chuyển.

Hoàn tác: kiểm SHA manifest trước copy đúng source+scene cùng checkpoint; giữ T5/T10/camera. `t9-ugui/backup-manifest.json` là trước T9; `presentation-fit/`, `ram-access/backup-manifest.json`, `renderer-retirement/backup-manifest.json` cho các stage; tài liệu có manifest riêng. Không git reset/clean/restore. Scene author qua Editor, không sửa YAML. Nguồn khóa125/1097/23/73, oldProfiles72/settings30 và GDD được hash lại trong receipt; Packages/ProjectSettings chính thức không đổi.

A: Chưa hoàn tất manual toàn gameplay. B: Còn đường tạo fixed camera/light/material/cube ở FullCasePreviewPanel.Visual và builder/legacy đã liệt kê; PreviewLocalPlay.Boot vẫn composition managed/Editor, chưa bị loại bỏ. C: T9 mới19+backpointer, T10 và camera scope đã cấu hình; chưa kiểm đủ mọi design reference production. D: tên thử nghiệm còn Assets/PreviewLocal, namespaces ConRoi.PreviewLocal/Investigation.V36.R107, schema conroi.preview.prototype37 (giữ nguyên), các tool/scene/nhãn cũ; inventory mới nằm remaining-name-inventory-d.json, chưa suy reachability từ tên. Namespace92 chưa áp dụng; chỉ tiếp sau gameplay ổn định theo dependency nhỏ.

Còn phải chuyển `InvestigationPresentationAdapter.DrawClaims`, `FullCasePreviewPanel.DrawPreviewUI/Visual`, hội thoại/vật chứng/phone/inventory/journal/pause/travel/ending và camera viewer; manual/runtime/bootstrap/legacy audit chưa đạt toàn production. NEXT UP Trug-Kin #2→#13→#18 panel hồ sơ/kết luận; MeDoon33 UI/UX/narrative/audio; anvodangiu environment/3D. Console vẫn có lỗi Inspector khi reload, không có compiler error mới được xác định; không Clear/filter. Timestamp DB stale nguyên nhân sâu INCONCLUSIVE. Player/build mới NOT RUN; push BLOCKED vì nghiệm thu/manual/runtime/asset/license/LFS/privacy/dependency. Chỉ main, chưa commit/push.

Ending chưa nghiệm thu nội dung; chuỗi D/gate chốt hỏng gián đoạn INCONCLUSIVE; reviewed/fallChainReviewed false; IO-OPEN-01 OPEN; không Save/Load đĩa. Kết quả kỹ thuật không thay nghiệm thu nội dung.

## Cập nhật camera và GitHub — 02/12/2026

Đã bỏ lookup/fallback của `Assets/Scripts/NguoiChoi/DieuKhienGocNhin.cs::Start`: Player/Eye dùng SerializeField gán qua Inspector; Journey tùy chọn gán cho scene có journey controller. Thiếu Player/Eye báo lỗi cấu hình rõ ràng, không tìm/tạo Camera hay component. Giữ thuật toán input/pitch/yaw/cursor và sensitivity300/500 theo scene. Không thêm GO/component/prefab ở nhóm camera.

Đã gán và lưu trực tiếp bằng Object Picker Inspector ở cả sáu scene dùng script: Investigation; ConRoi_Chinh (đang bật trong BuildSettings); JourneyPresentation_v48_r92; _Recovery/0; A1_CAMERA_CANDIDATE_FAIL_20261115; A_RECOVERY_UNREVIEWED_20261115. Journey duy nhất gán Lake_Market_Story_GDD21. Các scene legacy chỉ mở Edit Mode để cấu hình dependency dùng chung, không khôi phục clip/A1/sáu ca hoặc chạy profile IO. Camera gameplay năm scene này NOT RUN; không chứng nhận toàn bộ scene legacy.

`camera-inspector/six-scenes-reference-verification.json` kiểm GUID/component/owner và Eye là camera con. GUID/meta/fileID, Transform, layer/tag, camera settings và component list giữ nguyên. Diff mỗi scene chỉ có camera reference; _Recovery có thêm NotesView:null do Unity lưu field mới. Scene Journey có thêm sáu giá trị mặc định ở ba component khác do SaveScene: bridgeDeckElevation1.14006, migrateRaisedDamSectionfalse, previousLakePuppetRootY0; preferredCurrentSupports[], loadProbeAbove2; restoreOnRegradedSupportfalse. Đã đối chiếu source mặc định, không đổi giá trị cũ; null/empty support đều không paired với previousSupports đang có dữ liệu. Không viết YAML để gán hay hoàn tác.

API mới sau bỏ lookup: `ProductionBaseline/c63a23323f3047258f6e3fcdc0258703` đạt T9/B4/RAM30/15/4. Native `camnat/camph/camnotes` đạt T4/T5/bridge/vải-giày/R03R12, hai Disable/Enable, chuột nhìn/di chuyển/E/P/modal/pause/Esc, điện thoại nguồn thật, T9.return và T10 cách ly. UI16 mới đạt nonce `mg_ce226f5046a44228a58c84f7c7f8275d`. Thoát Play và mở lại Investigation sạch, reference Player/Eye còn đúng; không missing/broken reference trong snapshot scene chính. Không nhận fixture UI16 là native.

Một lần gọi menu API khi focus kích hoạt Unity Refresh/compile không chạy suite, giữ log timeout. Đã sửa riêng công cụ chuột/phím: focus trước, dùng ack mới xác nhận Editor sẵn sàng rồi mới chọn menu. Bộ API nêu trên là output mới, không replay command IO. Console vẫn lưu lỗi Inspector nội bộ reload; số counter cuối ở receipt, không Clear/filter/restart để che lỗi. Không có compiler error mới. Nguyên nhân sâu stale import DB vẫn INCONCLUSIVE.

GitHub đã cập nhật body bốn Issue hiện có #1/#2/#13/#18; xác minh vẫn104 Issue, state/labels/assignees giữ nguyên. Connector401, dùng REST với credential có sẵn, không ghi credential vào log. Bằng chứng `github-checkpoint-dec02/`. Không commit/push/branch/visibility/quota change; gate phát hành còn BLOCKED.

Backup/hash trước thay đổi ở `camera-inspector/backup-manifest.json`; stage diff, `lookup-removal/`, toàn bộ input JSON/ảnh Inspector và saved verification được giữ. Hoàn tác nhóm camera: kiểm SHA backup tương ứng trước copy lại source và cả sáu scene cùng checkpoint; giữ riêng thay đổi T5/T10 đã đạt, không git reset/clean/restore. Không báo camera toàn project PASS: viewer/minigame/legacy khác vẫn cần audit/chuyển; `FullCasePreviewPanel.Visual` còn tạo fixed preview camera/light/material/cube fallback. T9, các panel điều tra/hồ sơ/hội thoại/phone/pause/conclusion và composition runtime Editor còn chưa hoàn tất. Namespace92 chưa áp dụng.

## Checkpoint mới — 02/12/2026

T5: sáu listener cố định đã chuyển sang Inspector, bỏ runtime AddListener/RemoveListener tương ứng; giữ OnDisable.Close/validator/bridge. T10: panel uGUI24 GO author trong Editor, reference qua Object Picker Inspector, mười persistent callback; lưu/mở lại, native và API30/15/RAM4/UI16 đạt, đã bỏ DrawNotes IMGUI sau parity. Hai nhóm này không chứng nhận manual toàn project. Camera/Bootstrap/IMGUI các panel khác/runtime Editor/legacy/namespace92/Player/push còn chưa hoàn tất. Bằng chứng mới: `LocalPreviewEvidence/ManualGameplay_20261130/`; chi tiết module/ref/event/diff/hoàn tác/A–D: [báo cáo checkpoint](../Technical/ManualGameplayConversion_20261202.md).

Console lỗi Inspector nội bộ reload còn INCONCLUSIVE, không có compiler error mới, không Clear/filter. Nguyên nhân sâu cảnh báo timestamp lịch sử vẫn INCONCLUSIVE. Sửa nhận định30/11: 21 RectTransform UI tính toán khác do CanvasScaler/Game View; serialized Transform và non-UI Transform giữ nguyên. Không tuyên bố toàn bộ14.407 computed Transform bất biến. Không áp namespace92, commit/push mới hoặc launch/bypass Player. Ending chưa nghiệm thu; chuỗi D INCONCLUSIVE; reviewed flags không bật; IO-OPEN-01 OPEN.

## Quy trình authoring bắt buộc — 30/11/2026

Áp dụng cho cả ba thành viên. Dựng và sửa Hierarchy/GameObject/Transform/prefab/component/Collider/Camera/Light/Canvas/uGUI/UnityEvent bằng chuột và bàn phím trong Unity Editor. Reference thiết kế phải được gán trong Inspector. Script chức năng chỉ điều khiển input, state, data, validator, event, UI/audio/animation đã author và chuyển cảnh. Không dùng bootstrap, YAML, reflection hoặc SerializedObject để tự dựng/gán cấu trúc thay Editor. Không dùng GameObject.Find hoặc AddComponent để che thiếu cấu hình; báo lỗi rõ. Không tạo IMGUI gameplay mới.

API Instantiate/Destroy/SetParent không tự là vi phạm: đối tượng động thật sự hoặc visual clone có lifecycle rõ phải giải thích mục đích; không dùng để dựng toàn bộ gameplay cố định. Test fixture/chẩn đoán phải biệt lập, Editor test assembly riêng; không dùng fixture làm bằng chứng gameplay tự nhiên. Công cụ Editor được giữ IMGUI nếu không tham gia luồng người chơi. Builder lịch sử không được dùng như workflow production.

Mỗi nhóm nhỏ: đọc dependency → backup/hash → script chức năng và compile/Console → author cấu trúc/ref/event trực tiếp trong Editor → lưu scene/prefab → kiểm Inspector/reference/override/layer/tag/world position → Play tự nhiên → thoát Play kiểm lại → hồi quy mới theo phạm vi. Chỉ bỏ đường tự dựng cũ khi đường mới tương đương, không chạy hai đường cùng lúc. Không Clear Console, đổi filter để che lỗi, xóa Library/cache, sửa timestamp hàng loạt hoặc tắt chính sách Windows.

DoD bắt buộc có ảnh Hierarchy/Inspector trước/sau, danh sách GO/component tạo/gắn, field kéo thả và UnityEvent, diff source/scene, nonce và kết quả mới, kiểm sau thoát Play. Có sẵn trong Edit Mode chưa chứng minh provenance thủ công; GameObject count không chứng minh uGUI nếu vẫn dùng IMGUI. Đọc Docs/Technical/ManualAuthoringAudit.md và DiagnosticTransportReview.md.

Trug-Kin tích hợp/scene chung; MeDoon33 UI/UX/narrative/audio, không grader; anvodangiu environment/3D, không gameplay logic hoặc vị trí vật chứng có nghĩa điều tra. Không hai người cùng sửa một scene/prefab. Giữ P0–P4 và NEXT UP #2→#13→#18; #4/#7/#9; #10/#12/#33 (#33 chờ #13). Chỉ main; status → pull --ff-only khi sạch → đúng ownership → test → diff → commit → kiểm remote → push → Issue/SHA. Bảo toàn local nếu xung đột, phối hợp N1; không force/reset/clean/restore.

Ending chưa nghiệm thu nội dung; reviewed/fallChainReviewed không bật; T10 chỉ ghi chú, T9 tám tình huống; IO-OPEN-01 OPEN; không Save/Load profile đĩa, không phát triển T6–T8. GDD v3.7 là căn cứ duy nhất. Không đổi ProjectSettings/package/URP.

> Trạng thái mới 29/11: các nhóm Investigation/Core/presentation đã kiểm; nhóm nhãn cuối native/UI BLOCKED vì đọc ack chẩn đoán lỗi JSON, chưa rõ nguyên nhân; namespace world runtime chưa áp dụng. Xem CurrentStatus/Handoff/NamingMigration. Các kết quả cũ bên dưới chỉ đúng phiên/phạm vi.

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Clone repo duy nhất https://github.com/Trug-Kin/Game bằng git clone --single-branch; branch main. Remote chưa chắc đã có baseline, xem Handoff. Mở D:/ConRoi_Game qua Hub đúng6000.6.2f1, URP theo Packages/ProjectSettings giữ nguyên. Không nâng package hoặc sửa settings để bỏ warning.

Sau compile mở Assets/_Game/Scenes/Investigation.unity bằng Project window. Không mở checkpoint làm entry hoặc bấm menu tự dựng. Player/GameplaySystems/UI/World giữ refs; chọn object kiểm component/reference/Overrides/layer trước-sau. evidence.r12 root layer0 baseline, chi tiết R12 legacy layer30; không áp layer30 toàn cây.

Tạo minigame: N1 component với serialized fields; N2 Canvas/Panel/Button dựng Editor và gán refs/UnityEvent; N3 prefab nguồn thật có feature/provenance. N1 nối validator→bridge. Không script dựng scene/UI/AddComponent/reference hoặc YAML. Đổi tên asset/class đồng bộ bằng nhóm dependency nhỏ, file asset move/rename Project window giữ meta/GUID; không rename schema/field chỉ để đẹp.

Địa điểm: chốt scope§4, scene môi trường có owner riêng, dựng tay collision/spawn/tuyến. N1 tích hợp scene chung, không tự dịch vật chứng ý nghĩa. Tên English PascalCase, namespace chức năng; T/R/P/observation IDs giữ nguyên. _Game chỉ tạo folder khi có asset thật đủ điều kiện chuyển.

T4/T5: `Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs` và `PhysicalEvidenceComparison.cs`, namespace `ConRoi.Minigames`; không đổi serialized field. Canvas hiện là `UI/GameCanvas`. Chẩn đoán build ở Tools/CON ROI/Build Windows verification; output Builds/Verification, không vào Git. Không coi build thành công là gameplay Player đạt.
