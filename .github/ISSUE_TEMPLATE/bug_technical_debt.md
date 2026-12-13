---
name: Bug/Technical Debt
about: Nhiệm vụ có thứ tự, dependency, ownership, naming và nghiệm thu bắt buộc
title: '[P1-NNN] Tên chức năng cụ thể'
labels: 'technical-debt'
assignees: 'Trug-Kin'
---

# Thông tin nhiệm vụ — bắt buộc điền

- GitHub Issue Number: # (điền sau khi tạo)
- Previous Task ID: mã cũ hoặc NEW, không đổi số Issue gốc
- Execution Order: P1-NNN do N1 điều phối; proposal/deferred không chen chuỗi bắt buộc
- Owner: Trug-Kin; người phối hợp và người nhận:
- Priority: priority-p0/p1/p2/p3/p4 (khác mã người)
- Milestone: chọn M0–M6 hiện có
- Trạng thái sản phẩm / khả năng bắt đầu: COMPLETED/PARTIAL/READY/IN PROGRESS/WAITING/BLOCKED/REWORK/PROPOSED/DEFERRED; nêu căn cứ

# Mục tiêu

Giá trị cụ thể cho người chơi hoặc người nhận sản phẩm.

# Hiện trạng

Đã có/chưa có/lỗi/asset liên quan; dẫn bằng chứng và giới hạn. Không nhận hoàn thành từ code.

# Điều kiện bắt đầu — bắt buộc

- HARD dependency: #, sản phẩm nghiệm thu phải nhận.
- SOFT dependency: #, bản nháp/phạm vi có thể chuẩn bị trước.
- PARALLEL: #, phạm vi độc lập.
- Người giao → nhận, version/SHA và gate tích hợp; kiểm không tạo vòng.

# Tài liệu cần đọc

Path thật; tối thiểu CONTRIBUTING, NamingConvention, TeamRoles và tài liệu module.

# Công việc cần thực hiện

- [ ] Chốt từng bước chức năng/sản phẩm của Issue này, không để checklist chung thay scope.

# File/Scene/Prefab được phép chỉnh — ownership bắt buộc

Path/file/.meta thật, owner đang giữ lock, scene/prefab cụ thể. Folder mới phải ghi là đề xuất/chưa tồn tại. Chỉ Trug-Kin tích hợp Investigation.

# Phần không được chỉnh

Path owner khác, validator/rubric/schema/ID; nguồn gốc và lịch sử; package/pipeline/ProjectSettings ngoài phạm vi duyệt.

# Yêu cầu gameplay / đồ họa / UI/UX / âm thanh

Ghi yêu cầu áp dụng riêng, mục không liên quan ghi N/A có lý do; giữ canon và trạng thái chưa nghiệm thu.

# QUY CHUẨN ĐẶT TÊN VÀ CHUẨN HÓA TÀI NGUYÊN LIÊN QUAN

- Phạm vi cũ và mới cần rà trong Issue:
- Tên cũ/path đã xác minh hoặc “Không phát hiện tên cần sửa” kèm phạm vi:
- Tên mới đề xuất, chức năng thật, owner rename và người phối hợp:
- Mapping caller/field/namespace/serialized reference/UnityEvent/GUID/meta phải giữ:
- Đọc Docs/Technical/NamingConvention.md; không chỉ đổi tên file bên ngoài.

- [ ] Kiểm kê tên cũ trong phạm vi nhiệm vụ và xác định tên chức năng mới.
- [ ] Kiểm caller/dependency, GUID/.meta; backup/hash trước sửa.
- [ ] Đổi tên asset qua Project Window, GameObject qua Hierarchy; đồng bộ C# file/class nếu cần.
- [ ] Cập nhật namespace/caller và đường dẫn; không find-replace toàn project.
- [ ] Khi đổi serialized field, dùng migration phù hợp và chứng minh dữ liệu Inspector không mất.
- [ ] Kiểm serialized reference, UnityEvent, prefab override; compile, missing script, broken reference.
- [ ] Kiểm gameplay liên quan; quét lại phạm vi và ghi mapping tên cũ → tên mới.

# Sản phẩm bàn giao

File/script/prefab/scene/model/audio/tài liệu cụ thể; source/license nếu có; mapping tên, version/SHA, reference và người nhận.

# Tiêu chí nghiệm thu

- [ ] Hoàn thành sản phẩm riêng và tên chức năng, file/nội dung nhất quán.
- [ ] Không còn tên thử nghiệm không phù hợp trong phạm vi; có mapping hoặc phạm vi không phát hiện lỗi tên.
- [ ] Reference/dependency/GUID/meta/UnityEvent/prefab override giữ đúng; field migration giữ dữ liệu nếu có.
- [ ] Cấu trúc Unity dựng thủ công; không builder cố định còn lại trong phần đã chuyển; Edit/Play/missing/broken đã kiểm nếu dùng Unity.
- [ ] Kiểm thử đúng phạm vi; không nhận code/screenshot/API thay native/Player/nội dung.
- [ ] Commit/push đúng owner; cập nhật Issue và tài liệu, người nhận xác nhận output.


## Unity Editor First / Script Logic Only — bằng chứng áp dụng

Theo [IntegrationGuide](https://github.com/Trug-Kin/Game/blob/main/Docs/Technical/IntegrationGuide.md#unity-editor-first--script-logic-only--quy-định-hiện-hành-09122026), áp dụng cả ba owner. Fixed structure/Transform-RectTransform pose ban đầu/camera/light/material/layout/placement/reference/UnityEvent phải author trực tiếp GUI Unity; cấm script/YAML/auto-wire/reflection/SerializedObject author thay GUI hoặc generate rồi save. Logic-only/ngoài Unity ghi N/A với lý do; Blender procedural/AI/export được phép, Unity integration vẫn thủ công.

- [ ] Transform usage: path/caller, đọc/ghi, runtime purpose; không Empty/Anchor/reference mirror dư hoặc fixed startup/OnValidate setup; giữ Transform/Anchor/serialized fields còn cần và compatibility13/18.
- [ ] Cấu trúc đổi: Hierarchy/Inspector/GUI/component/ref/UnityEvent/prefab linkage/scene diff trước-sau; kiểm Edit/startup/tương tác/post-Play, phân loại fixed vs dynamic/package. Dynamic dùng manual prefab/template và lifecycle thật.
- [ ] Finding ID → Issue → owner → scope/trạng thái/evidence; UNVERIFIED không thành PASS, chưa triển khai ghi NOT IMPLEMENTED, không đóng toàn audit vì một Issue.
- [ ] AC chức năng+manual đạt; required checks không thay manual/native acceptance; không tạo bằng chứng lịch sử hoặc Clear Console/bypass security/fee/content gate.


# Cách kiểm thử

Thao tác đầu vào/đầu ra cụ thể, trạng thái thiếu/sai/đúng/lặp/close-reopen nếu áp dụng; nonce mới, không replay/log cũ; ghi PASS/FAIL/BLOCKED/NOT RUN/INCONCLUSIVE.

# Issue tiếp theo

Issue nào được mở khóa, ai nhận, đầu ra nào là điều kiện; không chỉ ghi số Issue.

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

Script Unity chỉ dùng cho logic/chức năng: controller, interaction, validator, state/data/event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không tự dựng cấu trúc gameplay cố định.

GameObject, Hierarchy, parent/child, Transform, Prefab, Add/Remove Component, gắn script, serialized reference, Inspector, UnityEvent/Button OnClick, Canvas/Panel/Button/Text/Image, Camera, Collider/Rigidbody, Animator, AudioSource, Lighting/Material/Volume phải tạo và cấu hình trực tiếp bằng Unity Editor. Reference thiết kế có trước Play và sản phẩm chỉnh sửa được trong Edit Mode.

Không Editor Script dựng scene/gameplay, runtime bootstrap dựng cả hệ thống, AddComponent/gán reference thiết kế hàng loạt, sinh UI cố định bằng code, YAML editing, reflection/SerializedObject hoặc tool tạm để né thao tác thủ công. Runtime object động thật sự cần thiết, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán chỉ đọc được phép; không dùng ngoại lệ dựng sẵn cả gameplay.

**Blender:** được dùng thao tác thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ và tự động export/xử lý mesh. Sau import Unity, bố trí scene/gameplay, component, collider và reference vẫn cấu hình thủ công.

Nhiệm vụ tài liệu/audio/Blender chỉ áp dụng phần liên quan; không yêu cầu Unity evidence nếu không dùng Unity. Kiểm Play, thoát Play, missing/broken reference theo phạm vi; không nhận screenshot/fixture là gameplay tự nhiên. Lượt tổ chức Issue này không thực hiện bất kỳ migration hoặc đổi tên asset/script thực tế nào.

# Git workflow

Main ổn định; branch theo Issue (`feature/<issue-number>-<functional-name>`, `fix/<issue-number>-<functional-name>`, `docs/<issue-number>-<functional-name>`). Nhận ownership/lock có path, owner, SHA nền, phạm vi và điều kiện bàn giao; tree sạch mới cập nhật main bằng `pull --ff-only`, sau đó tạo branch. Kiểm thử, stage đúng file/.meta, xem staged diff, commit/push branch và mở PR; Trug-Kin kiểm soát merge: PR thành viên cần Trug-Kin review/Approve; PR của Trug-Kin được tự merge sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần approval của người khác, PR thành viên phải được Trug-Kin duyệt lại khi diff thay đổi, giải quyết conversation/conflict, kiểm bản tích hợp trước merge và kiểm lại main sau merge. Không push trực tiếp main, force push, rewrite lịch sử, bypass Quality Gate hay xóa main; không reset/clean/restore làm mất local. Không hai người sửa cùng scene/prefab; N1 tích hợp Investigation.unity. Giữ naming, Unity authoring thủ công và ngoại lệ Blender Python/procedural/Geometry Nodes/AI. Chi tiết tại [GitWorkflow](https://github.com/Trug-Kin/Game/blob/main/Docs/Production/GitWorkflow.md).

GDD v3.7 là canon; proposal chưa duyệt không triển khai. Giữ Unity6000.6.2f1/URP, GUID/.meta/fileID, schema, evidence/observation ID, rubric và điều kiện chấm. Giữ T5.fabric, T5.shoe, T9.return, R03R12, R-03/R-12; T9 đúng tám tình huống, T10 chỉ ghi chú; không tự cấp observation hoặc mở gate23/108. D/ending chưa nghiệm thu, reviewed/fallChainReviewed không bật. IO-OPEN-01 OPEN; Save/Load profile đĩa khóa. Không đổi package/pipeline, không bypass Windows Application Control, không phát sinh phí LFS; Budget$0/Usage blocked giữ nguyên.


## Branch / Pull Request / Review
- Branch theo Issue:
- SHA main nền:
- Ownership/lock comment (path, owner, phạm vi, điều kiện bàn giao):
- PR, tác giả, Trug-Kin review/merge hoặc self-review của Trug-Kin:
- Kiểm thử trước merge / phần NOT RUN:
- Kiểm thử sau merge / người nhận / SHA main:
- Backup/hash và cách hoàn tác:

Không push trực tiếp main. PR thành viên cần Trug-Kin review/Approve còn hiệu lực; PR Trug-Kin không cần approval người khác nhưng phải tự kiểm và đạt Quality Gate; chưa nghiệm thu giữ Draft. Actions không thay kiểm Unity/gameplay; tài liệu chỉ áp dụng kiểm phù hợp. Naming và Unity thủ công bắt buộc; Blender Python/procedural/Geometry Nodes/AI được phép.


## Nghiệm thu và đóng Issue
- PR liên quan / khai báo hoàn thành: mặc định Related to #<issue-number>.
- Tiêu chí áp dụng đã đạt / bằng chứng / commit hoặc PR:
- Phần còn thiếu / dependency / người nhận:
- Chỉ Closes #<issue-number> khi toàn bộ AC áp dụng đã đạt trước merge; còn hậu kiểm dùng Related to rồi đóng thủ công sau kiểm main.
- Trug-Kin kiểm closing keyword trước merge; sau merge xác minh CLOSED/Completed, kiểm main và cập nhật NEXT UP.

Không closing keyword trong commit WIP/Draft, không đóng vì Actions xanh hoặc có draft. N/A ghi rõ, không giả gameplay PASS. Quy tắc chung: Docs/Production/GitWorkflow.md; naming/ownership/Unity thủ công/ngoại lệ Blender giữ nguyên.
