## Biên nhận kiểm cuối — 03/12/2026

- API mới T9/B4/RAM30/15/4 PASS: `94ad95407acd4ddfa2c59679d611b1f8`.
- Native T4/T5 PASS: `teamnat-core-native-result-v2.json`; phone nguồn E/lock/close PASS: `teamph-core-phone-result.json`; không phải full phone app acceptance.
- UI16 mới PASS16/16, nonce `mg_93d904893f0b475987b96c18d6e033e4`; Console80errors/201warnings/72logs trước/sau không tăng trong suite. Không gọi Console sạch; lỗi Inspector tích lũy còn OPEN.
- Lần Ctrl+P đầu không thoát Play, assertion FAIL được giữ; sau kiểm trạng thái dùng Esc và Stop qua GUI, không phát lại diagnostic. Mở lại Investigation bằng GUI rồi snapshot mới xác minh **Edit Mode/dirty=false/missing0/broken0 trong scene kiểm**. Prefab override/all-scene runtime ngoài phạm vi NOT RUN.
- Scene SHA256 `2603bf36f1752f2c4e56ef54119b4dd68554e364435103eaf86477a51a1beb94`. Source groups125/1097/23/73, oldProfiles72/settings30 giữ nguyên;30Packages/ProjectSettings không đổi; GDD giữ SHA gốc. Source guide không sửa mới, giữ checkpoint report-only đã có.
- Build mới NOT RUN (không thay code trong lượt baseline; D còn khoảng2,85GiB); Player BLOCKED theo WDAC lịch sử, không launch/bypass. Player release/runtime migration không là hard gate để commit tài liệu hoặc phát hành baseline Editor nếu compile/scene/rights/dependency đạt.
- Game và docs push hiện BLOCKED: Public history chứa nội dung vụ án chưa được chủ duyệt; game thêm rights/LFS/dependency. Không tự visibility/mua quota/branch/rewrite. Local commit tài liệu hợp lệ được phép, SHA cuối theo Git receipt; không giả gọi game đã có remote.
- Backup/hash/diff của45tài liệu và bản amend: `TeamBaseline_20261202/documentation-manifest.json`, `final-amend-manifest.json`; Issue trước/sau và112directGET giữ riêng. Hoàn tác bằng backup đã kiểm SHA từng file, giữ bản mới riêng trước; không reset/clean/restore.


## Bổ sung cuối giai đoạn — Claims uGUI và baseline

Claims_Dossier/ConclusionDossier đã dựng tay24GO/105documents,14refs+binding.ClaimsView,10persistentcallbacks: NextDraft,PreviousObservation,NextObservation,ToggleGround,ChooseInsufficient,ChooseKhai,ChooseOther,Confirm,FinalizeRecord,Close. Source ConclusionPanelUI.cs; adapter/binding/MechanismBoardUI và read-only validator cập nhật. Không sửa evaluator/finalization contract. Renderer DrawClaims và toolbar IMGUI đã bỏ sau parity. Shared raycast8decorative elements/bounds T9/T10/claims chỉnh Inspector để sidebar dùng được. Layout source/hash final phải theo scene hash trong receipt, không dùng SHA trước bounds.

Claims-native-c thao tác Esc mất focus giữ FAIL; guard native-d và UI16 checkpoint đạt. No ending approval. New baseline có T4/T5/phone native và API30/15/4; UI16 mới theo TeamBaseline_20261202/ui16-new.json. Hierarchy/Inspector/reference/event/GameView trước/sau và backup ở ManualGameplay_20261130/claims-ugui; việc chụp ảnh riêng không thay bằng chứng reference/persistent count/scene reopen.


---

# Lịch sử trước checkpoint (không dùng thay trạng thái hiện hành)

# Chuyển đổi gameplay thủ công — checkpoint 02/12/2026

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

Project chưa tuân thủ toàn diện: **FAIL / chưa hoàn tất**. Đây là checkpoint local đang phát triển, không phải nghiệm thu toàn project hoặc Player. Căn cứ GDD v3.7; Unity 6000.6.2f1. Bằng chứng mới ở `LocalPreviewEvidence/ManualGameplay_20261130/`; không dùng kết quả cũ làm kiểm mới.

| Module | Cấu trúc, logic và reference | Chuyển đổi và bằng chứng | Trạng thái, phần còn lại |
|---|---|---|---|
| T5 | `PhysicalEvidenceComparison.cs`: ToggleMode/NextSample/Rotate/Zoom/Place/Close; `PhysicalEvidenceComparison` và sáu button `UI/GameCanvas/T5_Panel/T5_*` có trước Play | Sáu OnClick Runtime Only cấu hình bằng Inspector, mỗi nút đúng một target/method. Bỏ sáu AddListener/RemoveListener tương ứng; OnDisable giữ Close. Source/scene backup, hash, diff ở `t5-events/`. Scene nhóm này chỉ đổi sáu event tails, 54.814 document khác giữ byte | PASS phạm vi listener, validator/bridge và native; không chứng nhận lại provenance của toàn bộ cấu trúc T5 cũ. T5.fabric/T5.shoe giữ nguyên |
| T10 | `HypothesisBoardUI.cs` chỉ điều khiển panel, text, trạng thái, callback; `InvestigationPresentationAdapter` giữ session/dossier/validator; `PreviewLiveMechanismBinding.NotesView` gán trong Inspector | Root `HypothesisBoard` + `UI/GameCanvas/T10_HypothesisBoard`, hai Text, mười Button và mười Label: 24 GO; 105 document mới. Component gắn bằng Add Component Editor. 14 reference view và backpointer NotesView chọn bằng Object Picker trong Inspector, không phải kéo thả thành công. 10 persistent OnClick, Navigation Automatic; dùng Canvas/EventSystem có sẵn. Lưu và mở lại scene, panel đóng trong Edit | PASS phạm vi T10 uGUI/main scene. Đã bỏ DrawNotes IMGUI sau parity; thiếu NotesView báo lỗi, không dựng fallback. Hiện vẫn phụ thuộc composition UNITY_EDITOR; Player NOT RUN/BLOCKED, bootstrap chưa bỏ. Không tạo prefab riêng vì reference theo scene |
| Camera nhìn | `Assets/Scripts/NguoiChoi/DieuKhienGocNhin.cs`: Start tìm player/journey/camera; Update xoay góc | Đọc dependency: sáu scene dùng component, chưa sửa source/reference trong checkpoint này | Chưa chuyển; phải gán player/eye/journey thiết kế qua Inspector trước bỏ lookup; giữ sensitivity 300 của Investigation |
| T9 | `InvestigationPresentationAdapter.DrawMechanism` dùng IMGUI và managed simulation | T9.return native mới đạt, đúng tám tình huống qua UI16/API; không thay kernel/catalog/grader | Chưa chuyển uGUI; không phải hệ thống đã manual hoàn toàn |
| Hồ sơ/kết luận | `InvestigationPresentationAdapter.DrawClaims` | Grader/schema/serializer/reviewed flags không sửa | Gameplay IMGUI còn hoạt động; phải author panel và reference trước retirement |
| Vật chứng/điện thoại/inventory/journal/hội thoại/pause/travel | `Assets/ConRoi/Modules/Gameplay/Editor/FullCasePreviewPanel.cs`: DrawPreviewUI/Visual; `FullCaseSandbox.DrawConversation` | Điện thoại native nguồn E, modal/input, đóng đạt trong route mới; không nghiệm thu toàn app hoặc nội dung | Chưa chuyển các panel uGUI. Visual thực tế tên method là Visual, không phải DrawVisual; fixed preview camera/light/material và cube fallback còn phải chuyển, clone visual động cần phân loại riêng |
| Bootstrap/composition | `PreviewLocalPlay.Boot/Tick`, binding/adapter constructor, host delegates | Boot tạo managed controller/panel/dictionary/delegate; không có bằng chứng Boot tạo cả scene chính. Hai reference binding và năm event T4 đã đạt trước, giữ nguyên | Runtime boundary còn Editor; chưa bỏ composition/bootstrap, không đổi tên để nhận PASS |
| Legacy/menu/audio/scene phát hành | Xem bảng đầy đủ ManualAuthoringAudit.md | Chưa Play nhánh profile IO hoặc khôi phục clip/A1/sáu ca | NOT RUN ở scene legacy chưa kiểm. BuildSettings đang bật ConRoi_Chinh, không phải Investigation; không sửa ProjectSettings. Cần giải quyết dependency/scene phát hành trong phạm vi được phép |

## Kiểm mới và giới hạn

- T5 sau đổi event: API 30/15/4 tại `ProductionBaseline/5e69e88e8de94db6b197e97f49e1e481`; native g7 có hai Disable/Enable và đủ sáu nút, vải/giày sai/thiếu/đúng, không observation sớm/trùng, RAM/modal/controller/E/P/Esc, điện thoại, T9.return/T10; UI16 nonce `mg_da943c663d324603b5b62be4226c70a2`.
- T10 trước retirement: API `aa57ec89cd3642e09b2cc108d02d57ba`, native `d3nat/d3ph/d3notes`, UI16 `mg_39029677f387413c801b9d3558ce5daa`. Sau retirement: API mới `209921e02b5c44d1979b6f5e4d8f5add` đạt 30/15/4, native `d4notes` và UI16 `mg_5a37c82f793e41b0b6ab8c34c68c5791` đạt 16/16. T10 chưa có quan sát khóa mark, không cấp observation; đủ chín giả thuyết, wrap/quan sát, ba mark, phân trang, đóng/mở, keyboard, modal/Esc/pause. Grade input/claims/observations/reviewed/ending giữ nguyên trong các thao tác T10. UI16 dùng fixture chẩn đoán, tách khỏi bằng chứng native.
- Transport: `diagnostic-inspector/transport12-dec02.json` xác minh 12 nonce mới sau cache completed receipt; nonce/phase/result bytes/SHA đúng. Ack incident lịch sử vẫn INCONCLUSIVE, không đồng nhất IO-OPEN-01. Không replay command lỗi.
- Lượt d2 native dừng do Game View 0.73 crop, tọa độ nút travel không khớp; giữ nguyên FAIL của input route, không suy gameplay FAIL. Sau kiểm tỷ lệ 0.49 mới chạy d3 nonce mới đạt. Một menu API timeout chưa khởi chạy suite. Lần menu sau suite thực sự chạy nhưng guard dừng vì Test Runner đổi tên scene; thu đúng output209921, không chạy lại lượt đó.
- T10 scene diff: 54.820→54.925 document; thêm105, xóa0, đổi3 document cũ (root list, Canvas child list, binding NotesView). Các document cũ khác byte-identical, bao gồm Transform/layer/tag/collider/R-12 và prefab-instance document. Không tuyên bố đã kiểm mọi prefab asset/override trong toàn project.
- Sửa nhận định báo cáo30/11: 21 RectTransform UI tính toán khác khi Game View/CanvasScaler đổi1280→1920; mọi serialized Transform document và Transform ngoài UI giữ nguyên. Không đúng nếu nói toàn bộ14.407 Transform tính toán bất biến. Xem `ManualAuthoring_20261130/calculated-ui-transform-comparison.json`.
- Console đã ghi lỗi Inspector nội bộ khi domain/scene reload (GameObjectInspector, RectTransformEditor, GraphicEditor, ButtonEditor), không có lỗi C# compile mới. Không Clear/filter/restart để che lỗi. Counter cuối checkpoint được ghi trong receipt; chưa tuyên bố Console sạch hoặc nguyên nhân lỗi đã sửa.
- Log Dec2 chưa ghi `Build asset version error` tới checkpoint; các occurrence compiler/Burst/telemetry/invalid historical filename tách riêng. 31.469 occurrence lịch sử là ba message timestamp lặp, không phải31.469 lỗi độc lập; DB stale sâu vẫn INCONCLUSIVE. Không xóa cache/chỉnh timestamp/WDAC.

## A / B / C / D

A. Chưa: T5 listener và T10 uGUI đạt phạm vi nêu trên; không đủ bằng chứng toàn production manual.

B. Còn code tạo fixed viewer/camera/light/material/cube trong FullCasePreviewPanel.Visual và các builder/legacy đã kê trong audit. Boot managed composition phải tách khỏi Editor; không gọi toàn bộ Boot là scene builder.

C. Chưa: T5/T10 ref/event trong phạm vi đã kiểm có Inspector; camera Start và composition/bootstrap còn thiết kế nối bằng code.

D. Còn `Assets/PreviewLocal/`, namespace `ConRoi.PreviewLocal`, `Assets/Scripts/InvestigationV36R107/`, schema namespace lịch sử `conroi.preview.prototype37` (không được thay schema), ID nguồn test giữ theo quy tắc, label `T5 • Đối chiếu vật thể • TEST ONLY` được thấy trong Edit snapshot, Game View preset `PREVIEW LOCAL 1080p`, builder/diagnostic/history và tài liệu. Chưa chuẩn hóa toàn diện; namespace92 chưa áp dụng, không dùng số đếm cũ làm scan mới.

## Backup, diff và hoàn tác

`t5-events/backup` và manifest/diff chứng minh trước/sau nhóm T5. `t10-ugui/backup`, `backup-manifest.json`, `revisions/`, `presentation-logic/`, `checkpoint-dec02/`, `renderer-retirement/` chứa checkpoint theo thứ tự. Không tráo scene giữa nhóm source không tương thích. Chọn cùng checkpoint, kiểm SHA trong manifest trước khi copy lại đúng path; với file mới chỉ loại bỏ sau khi kiểm không còn reference/dependency, dùng Editor cho scene/component. Không git reset/clean/restore. Scene/prefab thay đổi qua Editor; Python chỉ đọc diff hoặc lưu backup/hash, không viết YAML/UnityEvent/reference.

Chưa có rename filename/namespace mới trong checkpoint này ngoài tên cấu trúc T10 mới. Build/Player mới NOT RUN; lỗi WDAC lịch sử chưa có quyền bypass. Commit/push BLOCKED do manual scope/Player/dependency cùng asset/license/LFS/quota/Public-spoiler gates chưa đủ. Giữ main@1b3bfba4a990bf510c41fda0aae5d8b93995a4be và104 Issue, không tạo hàng loạt; Issue mới trong checkpoint này chưa cập nhật.

NEXT UP: Trug-Kin #2→#13→#18 camera/host/uGUI/runtime; MeDoon33 #4/#7/#9 presentation/narrative/audio; anvodangiu #10/#12/#33 environment/3D (#33 chờ#13). Giữ ownership/P0–P4, một owner mỗi scene. Chỉ main. Không cần chờ GitHub để tiếp tục local.

Ending chưa nghiệm thu nội dung; chuỗi D/gate chốt hỏng gián đoạn INCONCLUSIVE; không bật reviewed/fallChainReviewed, T10 chỉ ghi chú, T9 tám tình huống, IO-OPEN-01 OPEN, không Save/Load đĩa. Kết quả kỹ thuật không thay nghiệm thu nội dung.
