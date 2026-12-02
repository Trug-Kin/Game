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

## Quy trình nhóm bổ sung 03/12/2026

Cấu trúc cố định phải dựng trực tiếp trong Unity Editor: Hierarchy, parent/Transform, component, prefab, UI, camera/collider/light/audio và reference/UnityEvent. Script chỉ thực thi chức năng. Không builder script, YAML, Reflection hoặc SerializedObject gán cấu trúc. Runtime object động phải ghi lý do, vòng đời và owner; không dùng để dựng cả gameplay.

PASS chỉ có scope+bằng chứng mới; API khác gameplay, greybox khác art, build khác Player. Inspector/persistent events, source/meta diff, GUID/fileID và override scope, missing/broken, Play native rồi Edit scene reopen phải ghi. Chỉ commit/push phần có rights/dependency rõ; không cần toàn game xong để baseline. Không tự bật ending/flags hoặc SaveLoad đĩa. Main duy nhất; tree sạch mới pull --ff-only; xác nhận ownership/lock trước sửa, stage đúng file và meta, kiểm diff/secret/license, commit, kiểm remote rồi push khi đủ quyền. Có remote mới thì bảo toàn thay đổi và phối hợp Trug-Kin; không reset/clean/restore/force/branch phụ. Chỉ Trug-Kin tích hợp Investigation; MeDoon33 giữ UI/audio/narrative, anvodangiu giữ môi trường/model/material/animation.


---

# Lịch sử trước checkpoint (không dùng thay trạng thái hiện hành)

# Điều kiện hoàn thành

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

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Output thật đúng GDD/scope tồn tại; owner xem diff/meta/GUID/reference/Inspector/override, compile không lỗi mới và đối chiếu Console bằng nội dung. Backup/hash và rollback rõ. Test đúng bản/nonce: API khác UI native,30/15/4/16 và ca liên quan; không XML cũ. Không ID sớm/trùng, T10 cách ly, flags false/endingTESTONLY.
Asset cần editable/export/provenance/quyền public, UV/pivot/collision/LOD và feature đọc được. UI cần focus/keyboard/cancel/font Việt/quyền và không đáp án lộ. Audio cần cue/event/Mixer/chú thích/quyền/nghe kiểm.
Giao file/meta/hash/diff/commit/evidence/known issues, người nhận dependency xác nhận. Gamepad/người mới/build chưa kiểm ghi NOT RUN, không kéo PASS theo suite khác. Commit/push chỉ khi gate công khai và bản mới đạt; viết tài liệu/fixture không tự DONE toàn gameplay.
