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

## Contract bàn giao ba người — 03/12/2026

N1 source/logic/integration; N2 prefab UI/audio/narrative; N3 scene môi trường/model/material/animation assets. Asset brief gồm ID ổn định, source/license, scale/pivot/bounds/feature, callback/ref types, input/output/state/errors/cancel/RAM. N2/N3 chỉ bàn giao file có owner, N1 gán reference/persistent events bằng Inspector. Không hai người chỉnh Investigation. Cấu trúc cố định phải dựng trực tiếp trong Unity Editor: Hierarchy, parent/Transform, component, prefab, UI, camera/collider/light/audio và reference/UnityEvent. Script chỉ thực thi chức năng. Không builder script, YAML, Reflection hoặc SerializedObject gán cấu trúc. Runtime object động phải ghi lý do, vòng đời và owner; không dùng để dựng cả gameplay.

Điểm nhận: một hero evidence T5 và flow xưởng trước mở toàn game. Kiểm source→UI→validator→observation nguồn thật; không ID sớm/trùng; T10 cách ly; build và Player riêng. Dependency/lock trên Issue; các ý tưởng Layer3/4 vẫn PROPOSED.


---

# Lịch sử trước checkpoint (không dùng thay trạng thái hiện hành)

# Hợp đồng tích hợp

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

Owner Trug-Kin; MeDoon33 review presentation, anvodangiu review geometry. Không người khác tự đổi validator/rubric.

| Biên | Input | Output |
|---|---|---|
| Prefab→interaction | stable ID/location/collider/model/permission | E đúng nguồn, không collect khi spawn |
| UI→validator | Thao tác thật/lựa chọn/nguồn | Typed accepted/rejected; TryCompare.Success không chứng minh đúng |
| Validator→session | Canonical ID đã xác minh+provenance | Dedupe, không cấp khi mở/sai/fixture |
| T9→hồ sơ | Hoàn tất hồi hữu hạn+tự Ghi | T9.return, không Mdust/Dmark/nowedge hiện trường |
| T10→notes | Observation thật+mark | Chỉ ghi chú, không grader |
| Gameplay→audio | Event state+stable ID | Cue/chú thích/tín hiệu hình tương đương |

Asset: editable/FBX/meta/material/texture, scale/pivot/axes/UV/collision/LOD,≥2 feature phân biệt mẫu gần, hồ sơ quyền public source khác quyền dùng trong build, ảnh cận. N3 không đổi feature sau mapping mà không phối hợp validator.
UI: uGUI prefab dựng tay, refs Inspector, focus/tab/cancel/confirm/chọn–đặt keyboard/gamepad; không Find đường Hierarchy để che thiếu cấu hình. Giao prefab+Inspector+UnityEvent/API+data contract cho N1 tích hợp.
Bàn giao Issue gồm output/file/meta/hash/diff/source license/test evidence/giới hạn, SHA sau commit. Một chủ sửa scene/prefab một thời điểm. Không chuyển cả17hệ thống cùng lúc.

Điểm tích hợp hiện hành: scene Investigation do Trug-Kin giữ lock; T4/T5 dùng component mới trong ConRoi.Minigames, GUID/meta không đổi, Host/Context/UnityEvent giữ nguyên. MeDoon33 chỉ giao UI prefab riêng sau contract; anvodangiu giao asset kèm provenance/feature manifest. Chưa có prefab UI production độc lập để tự sửa scene chung.
