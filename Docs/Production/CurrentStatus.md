# Trạng thái hiện hành — tổ chức Issue

## Technical Lead merge control — quy định hiện hành

Trug-Kin là người duy nhất merge main; được tự merge PR của mình sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần người khác Approve. PR MeDoon33/anvodangiu cần Trug-Kin review/Approve và merge. Không ai push trực tiếp main; Quality Gate không bypass. Review/Update gate chỉ miễn cho admin đã xác minh, chế độ For pull requests only; không force/delete/rewrite. Các ghi nhận review #114 trước đây là lịch sử, không phải yêu cầu mọi PR hiện tại cần người khác Approve.

#14 còn PARTIAL nếu setup máy thành viên chưa xác nhận, nhưng không chặn tiếp tục gameplay ở lượt được giao riêng. Lượt cấu hình này vẫn dừng gameplay, #113 giữ Draft. Naming/ownership/Unity thủ công và ngoại lệ Blender không đổi.

## Chuyển Git workflow — 03/12/2026

[PR #114](https://github.com/Trug-Kin/Game/pull/114), merge1236e945, đã đưa branch theo Issue/PR và cấu hình nền tảng vào main; approval của anvodangiu ở #114 được giữ làm bằng chứng lịch sử. Quyền review/merge hiện hành đã được thay bằng ba Ruleset Technical Lead nêu trên; required check Lightweight checks vẫn bắt buộc, Quality Gate không bypass. Xem [GitWorkflow](GitWorkflow.md) và [#14](https://github.com/Trug-Kin/Game/issues/14).

Gameplay đang tạm dừng. Năm file WIP #2/#13 đã được backup/hash và commit trên `feature/2-runtime-contract`, [Draft PR #113](https://github.com/Trug-Kin/Game/pull/113); không merge khi chưa nghiệm thu. Remote main ca31f584a9a16c73dbe7bb9dd4cb7800a309ee99 giữ nguyên năm commit của anvodangiu. Các ghi chú “hai file core chưa commit” bên dưới phản ánh thời điểm tổ chức Issue trước chuyển đổi, không phải trạng thái WIP hiện tại.

Giữ assignment, Execution Order, milestone, dependency, trạng thái Issue, naming và ownership. Unity cấu trúc cố định vẫn author thủ công; Blender Python/procedural/Geometry Nodes/AI được phép. Trug-Kin chỉ tiếp tục gameplay khi được phép; MeDoon33 dùng branch #4/#9, anvodangiu dùng branch theo công việc mới; không push trực tiếp main hoặc clone lại.

Gameplay đang tạm dừng. Baseline #105 vẫn COMPLETED/đóng tại584ba8a0f943f514e600a129f42d871bcfd6866c; không mở lại. Hai file core local dở được giữ ngoài commit docs, xem [Handoff](Handoff.md). Đợt này không thực hiện migration/rename asset/script hoặc Play/build mới.

## NEXT UP — mở Issue nào đầu tiên

| Thành viên | FIRST | NEXT | PARALLEL | WAITING |
|---|---|---|---|---|
| Trug-Kin | [P1-001/#2](https://github.com/Trug-Kin/Game/issues/2): khi được tiếp tục, đọc diff đang dở, chốt runtime map/API tối thiểu | [P1-003/#13](https://github.com/Trug-Kin/Game/issues/13): chốt contract từng module ngay sau bản nền tảng, không chờ mọi debt #2 | [P1-002/#3](https://github.com/Trug-Kin/Game/issues/3): chốt owner/path/lock trước sửa scene | Refactor và gameplay đang tạm dừng; hai file core local không được ghi đè/commit lẫn docs |
| MeDoon33 | [P2-001/#4](https://github.com/Trug-Kin/Game/issues/4): typography/màu/state và một màn mẫu | [P2-003/#7](https://github.com/Trug-Kin/Game/issues/7): wireframe sau draft style guide; gửi yêu cầu field/event cho N1 | [P2-002/#9](https://github.com/Trug-Kin/Game/issues/9): audio direction/cue/routing nháp, không đợi #13 | Prefab/callback tích hợp chờ contract module #13, dữ liệu #18; không sửa Investigation hoặc validator |
| anvodangiu | [P3-001/#12](https://github.com/Trug-Kin/Game/issues/12): đọc ledger đã có, chỉ bổ sung gói thật sự sẽ dùng, không audit lại baseline | [P3-003/#11](https://github.com/Trug-Kin/Game/issues/11) sau draft reference; #33 là bước chốt prefab contract tiếp theo | [P3-002/#10](https://github.com/Trug-Kin/Game/issues/10): reference board/photorealistic target | Bản nháp #33 làm được; field/ID/interaction cần N1 chốt #13 trước prefab tích hợp. Không sửa scene chung |

Mỗi người chỉ có ba Issue ưu tiên ở bảng này. Các hàng tiếp theo trong danh sách đầy đủ không tự thành IN PROGRESS. Thứ tự là ưu tiên nhận việc, không phải khóa tuần tự tuyệt đối; chỉ HARD và artifact gate đã ghi mới chặn đầu ra tương ứng.

Trạng thái từng Issue và đầy đủ ba chuỗi ở [TaskBreakdown](TaskBreakdown.md), [dependency](TaskDependencies.md). Không có thành viên được tự gán IN PROGRESS nếu chưa nhận lock. GDD3.7/D/ending/IO giữ nguyên.


## Bàn giao sau merge PR #114

- Main local/remote: `1236e945df773b3b58e15ce21126c1338a543fe8`. Branch gameplay `feature/2-runtime-contract`: `55da2050ef9a920f852d72d4f3392f906f052dd3`, đã tích hợp main và push; [PR #113](https://github.com/Trug-Kin/Game/pull/113) vẫn Draft, không merge, chưa được tiếp tục phát triển gameplay.
- WIP năm file + năm .meta giữ hash gốc trên disk/backup; Git C# dùng LF theo attributes sẵn có, nội dung đã đối chiếu tương đương. Không sửa chức năng, GUID/fileID/Inspector/UnityEvent; giữ năm commit của anvodangiu.
- PASS: Assets Refresh qua Ctrl+R; Editor đã idle, Console 0 lỗi (183 cảnh báo giữ nguyên); scene Edit Mode sạch, missing/broken0/0, snapshot button/target/reference so với trước merge không đổi. Không chạy clean/full rebuild, gameplay hồi quy hoặc Player mới trong lượt docs/config.
- PASS: nguồn125/1097/23/73, oldProfiles72/settings30 và GDD hash khớp; ProjectSettings/Packages không đổi, LFS không tải lại.
- #14 giữ OPEN/PARTIAL: quy trình trên repository đã hoạt động; còn WAITING MeDoon33/anvodangiu xác nhận cập nhật main, cài/test SmartMerge cục bộ và diễn tập PR/lock đúng ownership trên máy của mình. Approval PR tài liệu không được suy thành setup máy đã hoàn tất.

| Thành viên | Việc tiếp theo | Điều kiện |
|---|---|---|
| Trug-Kin | Giữ WIP #2/#13 trên feature/2-runtime-contract; nhận xác nhận setup cho #14 | Gameplay tạm dừng, không bỏ Draft #113 |
| MeDoon33 | Tree sạch rồi đồng bộ main; tạo docs/4-ui-style-guide hoặc docs/9-audio-direction; #7 sau draft #4 | Cài/test SmartMerge theo GitWorkflow; prefab tích hợp vẫn chờ #13/#18 |
| anvodangiu | Tree sạch rồi đồng bộ main; công việc mới dùng branch theo Issue thật, tiếp tục phối hợp #33 | Giữ năm commit hợp lệ; không sửa scene tích hợp; prefab contract chờ phần tương ứng #13 |

Mỗi người ghi xác nhận trong #14: SHA main, đường dẫn UnityYAMLMerge6000.6.2f1 trên máy mình, kết quả fixture biệt lập và PR/lock đã thử. Không cần clone lại, không tạo conflict thử trên Investigation. Nếu có WIP: backup/hash và commit lên branch đúng Issue trước khi chuyển main; không reset/clean/restore làm mất dữ liệu.

Quy trình lệnh/review/merge/cập nhật branch và cài SmartMerge nằm trong [GitWorkflow](GitWorkflow.md). Sau merge kiểm main đúng phạm vi trước đóng Issue. CODEOWNERS không khóa file. Naming bắt buộc; Unity cấu trúc cố định author thủ công; Blender Python/procedural/Geometry Nodes/AI được phép. D/ending vẫn chưa nghiệm thu, không mở gate hoặc Save/Load đĩa.
