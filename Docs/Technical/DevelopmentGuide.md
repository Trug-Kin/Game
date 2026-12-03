# Hướng dẫn phát triển CON RỐI

**Workflow hiện hành:** theo [GitWorkflow](../Production/GitWorkflow.md), branch theo Issue/PR thay main-only từ 03/12/2026. Các checkpoint 02/12 và ghi chú “Chỉ main, chưa commit/push” phía dưới được giữ làm lịch sử, không phải chỉ dẫn hiện hành.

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

Trug-Kin tích hợp/scene chung; MeDoon33 UI/UX/narrative/audio, không grader; anvodangiu environment/3D, không gameplay logic hoặc vị trí vật chứng có nghĩa điều tra. Không hai người cùng sửa một scene/prefab. Giữ P0–P4 và NEXT UP #2→#13→#18; #4/#7/#9; #10/#12/#33 (#33 chờ #13). Main ổn định; branch theo Issue → kiểm thử → commit/push branch → PR → review thật → kiểm tích hợp → merge → kiểm main → Issue/SHA. Bảo toàn local nếu xung đột, phối hợp N1; không force/reset/clean/restore.

Ending chưa nghiệm thu nội dung; reviewed/fallChainReviewed không bật; T10 chỉ ghi chú, T9 tám tình huống; IO-OPEN-01 OPEN; không Save/Load profile đĩa, không phát triển T6–T8. GDD v3.7 là căn cứ duy nhất. Không đổi ProjectSettings/package/URP.

Project local chính thức D:/ConRoi_Game; nguồn đối chứng C:/ConRoi_PREVIEW_LOCAL_20261111 giữ nguyên. GDD v3.7 là căn cứ duy nhất. Unity 6000.6.2f1, URP; mở Assets/_Game/Scenes/Investigation.unity. Không dùng menu dựng scene tự động hoặc sửa YAML để dựng gameplay.

Baseline đã có trên main; #105 giữ CLOSED. Không cần clone lại để dùng branch/PR. Xem README và GitWorkflow; trạng thái lịch sử trước baseline không phải hướng dẫn hiện hành.

Đọc Handoff, CurrentStatus, NamingMigration, Architecture, IntegrationGuide và KnownIssues. CurrentStatus quyết định trạng thái mới; báo cáo cũ chỉ đúng phiên/phạm vi ghi trong bằng chứng. Tên cũ trong mapping/MovedFrom/schema tương thích không có nghĩa đã đổi hết project.

| Thành viên | NEXT UP tối đa 3 | Ownership và bàn giao |
|---|---|---|
| Trug-Kin — Technical Lead/Gameplay | #2 → #13 → #18 | Scene tích hợp/Scripts/contract data-event; xử lý chẩn đoán kiểm định trước migration tiếp, giao contract cho N2/N3 |
| MeDoon33 — UI/UX/Narrative/Audio | #4, #7, #9 | Style/wireframe/audio direction; UI/GameCanvas chỉ đọc khi chưa có contract. Không grader/validator; giao prefab dựng tay/reference/cue sheet cho N1 |
| anvodangiu — Environment/3D | #10, #12, #33 (#33 chờ #13) | Art Bible/inventory/license; World chỉ đọc, không scene Workshop tách riêng. Giao model/meta/feature/license cho N1/N2, không dịch vật chứng có nghĩa điều tra |

Không hai người cùng sửa scene/prefab. Các việc chuẩn bị tài liệu độc lập có thể làm song song; chưa mở gameplay ownership từ clone. P0 baseline/contract/rights → P1 vertical slice xưởng → P2 gameplay/map → P3 polish → P4 nghiệm thu.

Main ổn định; branch theo Issue (`feature/<issue-number>-<functional-name>`, `fix/<issue-number>-<functional-name>`, `docs/<issue-number>-<functional-name>`). Nhận ownership/lock có path, owner, SHA nền, phạm vi và điều kiện bàn giao; tree sạch mới cập nhật main bằng `pull --ff-only`, sau đó tạo branch. Kiểm thử, stage đúng file/.meta, xem staged diff, commit/push branch và mở PR; ít nhất một người khác review, duyệt lại khi diff thay đổi, giải quyết conversation/conflict, kiểm bản tích hợp trước merge và kiểm lại main sau merge. Không push trực tiếp main, force push, rewrite lịch sử, bypass hay xóa main; không reset/clean/restore làm mất local. Không hai người sửa cùng scene/prefab; N1 tích hợp Investigation.unity. Giữ naming, Unity authoring thủ công và ngoại lệ Blender Python/procedural/Geometry Nodes/AI. Chi tiết tại [GitWorkflow](https://github.com/Trug-Kin/Game/blob/main/Docs/Production/GitWorkflow.md).

Mỗi nhóm migration phải có backup/hash, diff, compile/Console, Inspector/reference/override và hồi quy mới. Asset qua Project Window; Hierarchy/UI/reference qua Inspector. Không sửa ProjectSettings/Packages/URP. `ProjectSettings/ProjectSettings.asset` / `PlayerSettings.productName` hiện `Con Roi`; đề xuất `CON RỐI` cần chủ duyệt riêng, chưa sửa.

Khi lỗi IO/chẩn đoán: giữ state/file/log, không replay lệnh lỗi. Gate native sau nhãn cuối đang BLOCKED; xem Handoff và receipt riêng, không dùng API PASS thay gameplay PASS. Ending chưa nghiệm thu nội dung; reviewed/fallChainReviewed giữ nguyên; không Save/Load đĩa hoặc phát triển T6–T8 trong lượt này.
