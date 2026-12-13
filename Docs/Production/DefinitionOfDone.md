## UNITY EDITOR FIRST / SCRIPT LOGIC ONLY — gate hiện hành 09/12/2026

Áp dụng Trug-Kin/MeDoon33/anvodangiu theo [quy định canonical](../Technical/IntegrationGuide.md#unity-editor-first--script-logic-only--quy-định-hiện-hành-09122026). Các ghi chú tạm dừng/lượt tổ chức lịch sử phía dưới không thay quyết định sản xuất mới của người dùng.

- [ ] Fixed hierarchy/component/pose/layout/camera/light/material/placement/ref/UnityEvent author qua GUI Unity; không script/YAML/auto-wire/reflection/SerializedObject thay Inspector hoặc generate rồi save.
- [ ] Transform được đánh giá theo chức năng: không Empty/pivot/Anchor/reference dư; fixed startup setup không nằm trong script. Movement/look/animation/minigame/dynamic/restore hợp lệ và field contract còn cần được giữ, không cắt máy móc.
- [ ] Cấu trúc thay có Hierarchy/Inspector/GUI/component/ref/event/linkage/diff trước-sau và startup/interaction/post-Play evidence; logic-only ghi N/A authoring ảnh với lý do. Dynamic prefab/template có manual provenance/lifecycle.
- [ ] Finding giữ đúng MANUAL VERIFIED/LOGIC ONLY/DYNAMIC ALLOWED/LEGACY ISOLATED/VIOLATION/UNVERIFIED/NOT IMPLEMENTED theo scope; đóng một module không đổi toàn audit PASS. UNVERIFIED được kiểm thêm hoặc author lại thủ công.
- [ ] AC chức năng và manual authoring đều đạt; source/compiledhash/nonce/ack đúng, Editor/Build/Player theo phạm vi; required checks PASS không thay manual/native nghiệm thu. IO-OPEN-01 OPEN; không fee/Clear Console/security bypass/content unlock.

# Definition of Done

## Technical Lead merge control — quy định hiện hành

Trug-Kin là người duy nhất merge main; được tự merge PR của mình sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần người khác Approve. PR MeDoon33/anvodangiu cần Trug-Kin review/Approve và merge. Không ai push trực tiếp main; Quality Gate không bypass. Review/Update gate chỉ miễn cho admin đã xác minh, chế độ For pull requests only; không force/delete/rewrite. Các ghi nhận review #114 trước đây là lịch sử, không phải yêu cầu mọi PR hiện tại cần người khác Approve.

#14 còn PARTIAL nếu setup máy thành viên chưa xác nhận, nhưng không chặn tiếp tục gameplay ở lượt được giao riêng. Lượt cấu hình này vẫn dừng gameplay, #113 giữ Draft. Naming/ownership/Unity thủ công và ngoại lệ Blender không đổi.

## Chuyển Git workflow — 03/12/2026

[PR #114](https://github.com/Trug-Kin/Game/pull/114), merge1236e945, đã đưa branch theo Issue/PR và cấu hình nền tảng vào main; approval của anvodangiu ở #114 được giữ làm bằng chứng lịch sử. Quyền review/merge hiện hành đã được thay bằng ba Ruleset Technical Lead nêu trên; required check Lightweight checks vẫn bắt buộc, Quality Gate không bypass. Xem [GitWorkflow](GitWorkflow.md) và [#14](https://github.com/Trug-Kin/Game/issues/14).

Gameplay đang tạm dừng. Năm file WIP #2/#13 đã được backup/hash và commit trên `feature/2-runtime-contract`, [Draft PR #113](https://github.com/Trug-Kin/Game/pull/113); không merge khi chưa nghiệm thu. Remote main ca31f584a9a16c73dbe7bb9dd4cb7800a309ee99 giữ nguyên năm commit của anvodangiu. Các ghi chú “hai file core chưa commit” bên dưới phản ánh thời điểm tổ chức Issue trước chuyển đổi, không phải trạng thái WIP hiện tại.

Giữ assignment, Execution Order, milestone, dependency, trạng thái Issue, naming và ownership. Unity cấu trúc cố định vẫn author thủ công; Blender Python/procedural/Geometry Nodes/AI được phép. Trug-Kin chỉ tiếp tục gameplay khi được phép; MeDoon33 dùng branch #4/#9, anvodangiu dùng branch theo công việc mới; không push trực tiếp main hoặc clone lại.

Trạng thái COMPLETED yêu cầu sản phẩm đã kiểm đúng phạm vi, không suy từ code tồn tại. Áp dụng từ giai đoạn mới, không hồi tố #105; giữ giới hạn baseline Editor và D/ending chưa nghiệm thu.

- [ ] Hoàn thành sản phẩm và checklist riêng của Issue; người nhận xác nhận contract/version/SHA.
- [ ] Tài nguyên cũ/mới liên quan mang tên chức năng, file và nội dung nhất quán; không còn tên thử không phù hợp trong phạm vi đã thực hiện.
- [ ] Có mapping tên cũ→mới hoặc phạm vi “Không phát hiện tên cần sửa”; giữ GUID/meta/fileID/ID/schema và caller.
- [ ] Reference/dependency/UnityEvent/prefab override vẫn hoạt động; serialized field migration giữ dữ liệu nếu có.
- [ ] Cấu trúc Unity author thủ công, phần đã chuyển không còn builder cố định; Edit Mode chỉnh sửa được và thiết kế gán trước Play.
- [ ] Compile, missing script/broken reference và gameplay liên quan đạt; số lỗi Console/log cũ không bị Clear/filter để che.
- [ ] Kiểm mới theo phạm vi; T9/B4/RAM/UI30/15/4/16 khi đổi logic chung, native kiểm riêng; nonce/inbox mới, không replay hoặc log/XML cũ làm kết quả mới.
- [ ] Build/Player/nội dung/thiết bị thật báo riêng PASS/FAIL/BLOCKED/NOT RUN/INCONCLUSIVE; không bypass WDAC.
- [ ] Stage/commit/push đúng ownership, SHA/evidence/giới hạn và tài liệu/Issue được cập nhật.

Tài liệu/audio/Blender chỉ áp dụng tiêu chí liên quan, không tạo Unity evidence giả. Naming/quality chưa xong không đóng Issue; nếu tách phần chờ phải chỉ rõ đầu ra/người nhận/Issue còn theo dõi. Proposal chưa duyệt và Save/Load đĩa vẫn khóa.

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

Script Unity chỉ dùng cho logic/chức năng: controller, interaction, validator, state/data/event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không tự dựng cấu trúc gameplay cố định.

GameObject, Hierarchy, parent/child, Transform, Prefab, Add/Remove Component, gắn script, serialized reference, Inspector, UnityEvent/Button OnClick, Canvas/Panel/Button/Text/Image, Camera, Collider/Rigidbody, Animator, AudioSource, Lighting/Material/Volume phải tạo và cấu hình trực tiếp bằng Unity Editor. Reference thiết kế có trước Play và sản phẩm chỉnh sửa được trong Edit Mode.

Không Editor Script dựng scene/gameplay, runtime bootstrap dựng cả hệ thống, AddComponent/gán reference thiết kế hàng loạt, sinh UI cố định bằng code, YAML editing, reflection/SerializedObject hoặc tool tạm để né thao tác thủ công. Runtime object động thật sự cần thiết, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán chỉ đọc được phép; không dùng ngoại lệ dựng sẵn cả gameplay.

**Blender:** được dùng thao tác thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ và tự động export/xử lý mesh. Sau import Unity, bố trí scene/gameplay, component, collider và reference vẫn cấu hình thủ công.

Nhiệm vụ tài liệu/audio/Blender chỉ áp dụng phần liên quan; không yêu cầu Unity evidence nếu không dùng Unity. Kiểm Play, thoát Play, missing/broken reference theo phạm vi; không nhận screenshot/fixture là gameplay tự nhiên. Lượt tổ chức Issue này không thực hiện bất kỳ migration hoặc đổi tên asset/script thực tế nào.

GDD v3.7 là canon; proposal chưa duyệt không triển khai. Giữ Unity6000.6.2f1/URP, GUID/.meta/fileID, schema, evidence/observation ID, rubric và điều kiện chấm. Giữ T5.fabric, T5.shoe, T9.return, R03R12, R-03/R-12; T9 đúng tám tình huống, T10 chỉ ghi chú; không tự cấp observation hoặc mở gate23/108. D/ending chưa nghiệm thu, reviewed/fallChainReviewed không bật. IO-OPEN-01 OPEN; Save/Load profile đĩa khóa. Không đổi package/pipeline, không bypass Windows Application Control, không phát sinh phí LFS; Budget$0/Usage blocked giữ nguyên.

## Git/PR acceptance

- [ ] Branch theo Issue, PR đầy đủ, main đã tích hợp trước merge; Trug-Kin kiểm soát merge: PR thành viên cần Trug-Kin review/Approve; PR của Trug-Kin được tự merge sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần approval của người khác.
- [ ] Actions phù hợp đã kiểm; không suy gameplay PASS từ Actions.
- [ ] Kiểm đúng phạm vi trước và sau merge; xác nhận SHA main và người nhận.
- [ ] Không bypass Quality Gate/force push/ghi đè local; chỉ đóng Issue đủ nghiệm thu.

## Nghiệm thu và đóng Issue

Theo [quy tắc chung GitWorkflow](GitWorkflow.md); áp dụng mọi Issue còn mở, không hồi tố baseline #105.

- [ ] Đã kiểm toàn bộ AC áp dụng và bằng chứng sản phẩm; N/A rõ, không suy gameplay PASS từ Actions.
- [ ] Trug-Kin đã kiểm closing keyword: đủ toàn bộ trước merge mới Closes; partial/WIP/Draft hoặc còn hậu kiểm dùng Related to. Không closing keyword trong commit WIP/Draft.
- [ ] Sau merge main đã kiểm đúng phạm vi; xác minh CLOSED/Completed hoặc đóng thủ công sau nghiệm thu, cập nhật NEXT UP/TaskBreakdown.
- [ ] Có hồi quy thì mở lại Issue hoặc tạo bug phù hợp, giữ FAIL/lịch sử; không đóng Roadmap1 hoặc Issue còn thiếu như14/setup,2/13/gameplay.
