# Thứ tự phát triển CON RỐI

## Technical Lead merge control — quy định hiện hành

Trug-Kin là người duy nhất merge main; được tự merge PR của mình sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần người khác Approve. PR MeDoon33/anvodangiu cần Trug-Kin review/Approve và merge. Không ai push trực tiếp main; Quality Gate không bypass. Review/Update gate chỉ miễn cho admin đã xác minh, chế độ For pull requests only; không force/delete/rewrite. Các ghi nhận review #114 trước đây là lịch sử, không phải yêu cầu mọi PR hiện tại cần người khác Approve.

#14 còn PARTIAL nếu setup máy thành viên chưa xác nhận, nhưng không chặn tiếp tục gameplay ở lượt được giao riêng. Lượt cấu hình này vẫn dừng gameplay, #113 giữ Draft. Naming/ownership/Unity thủ công và ngoại lệ Blender không đổi.

## Chuyển Git workflow — 03/12/2026

[PR #114](https://github.com/Trug-Kin/Game/pull/114), merge1236e945, đã đưa branch theo Issue/PR và cấu hình nền tảng vào main; approval của anvodangiu ở #114 được giữ làm bằng chứng lịch sử. Quyền review/merge hiện hành đã được thay bằng ba Ruleset Technical Lead nêu trên; required check Lightweight checks vẫn bắt buộc, Quality Gate không bypass. Xem [GitWorkflow](GitWorkflow.md) và [#14](https://github.com/Trug-Kin/Game/issues/14).

Gameplay đang tạm dừng. Năm file WIP #2/#13 đã được backup/hash và commit trên `feature/2-runtime-contract`, [Draft PR #113](https://github.com/Trug-Kin/Game/pull/113); không merge khi chưa nghiệm thu. Remote main ca31f584a9a16c73dbe7bb9dd4cb7800a309ee99 giữ nguyên năm commit của anvodangiu. Các ghi chú “hai file core chưa commit” bên dưới phản ánh thời điểm tổ chức Issue trước chuyển đổi, không phải trạng thái WIP hiện tại.

Giữ assignment, Execution Order, milestone, dependency, trạng thái Issue, naming và ownership. Unity cấu trúc cố định vẫn author thủ công; Blender Python/procedural/Geometry Nodes/AI được phép. Trug-Kin chỉ tiếp tục gameplay khi được phép; MeDoon33 dùng branch #4/#9, anvodangiu dùng branch theo công việc mới; không push trực tiếp main hoặc clone lại.

Đợt tổ chức Issue 03/12/2026. [Roadmap #1](https://github.com/Trug-Kin/Game/issues/1) điều phối lâu dài, không đóng trong đợt này. Baseline #105 đã đóng tại584ba8a0f943f514e600a129f42d871bcfd6866c; không kiểm toán asset lại hoặc áp naming/manual acceptance mới hồi tố.

112 Issue giữ nguyên số: 25 P1 +38 P2 +36 P3 +4 SHARED +7 PROPOSED +1 DEFERRED +Roadmap. Mã P1/P2/P3 là người và thứ tự ưu tiên, không phải priority. Priority dùng label priority-p0…p4. Previous Task ID giữ trong Issue và Tasks.json. Danh sách đầy đủ tại [TaskBreakdown](TaskBreakdown.md), dependency tại [TaskDependencies](TaskDependencies.md), quy chuẩn tên tại [NamingConvention](../Technical/NamingConvention.md).

## Trạng thái

COMPLETED chỉ khi nghiệm thu đủ; PARTIAL có sản phẩm một phần; READY đủ bắt đầu phạm vi đã ghi; IN PROGRESS chỉ khi thành viên thật sự nhận lock; WAITING chờ đầu ra chỉ rõ; BLOCKED có trở ngại cụ thể; REWORK phải sửa kiến trúc/chất lượng; PROPOSED chưa được duyệt; DEFERRED hoãn. Bảng tách trạng thái sản phẩm và khả năng bắt đầu để PARTIAL không bị hiểu là đã sẵn sàng tích hợp. Không gán IN PROGRESS trong lượt này vì gameplay đang tạm dừng.

## Milestone

Giữ M0–M6 hiện có: nền tảng/baseline; lát xưởng; nền tảng điều tra; thế giới/cốt truyện; trình bày chân thực; mở rộng được duyệt; tích hợp/phát hành. Không đổi milestone chỉ vì đổi mã thứ tự; không ép polish chờ hoàn tất toàn thế giới. M5 là tương lai có phê duyệt, không phải cam kết triển khai mọi proposal.

## NEXT UP — mở Issue nào đầu tiên

| Thành viên | FIRST | NEXT | PARALLEL | WAITING |
|---|---|---|---|---|
| Trug-Kin | [P1-001/#2](https://github.com/Trug-Kin/Game/issues/2): khi được tiếp tục, đọc diff đang dở, chốt runtime map/API tối thiểu | [P1-003/#13](https://github.com/Trug-Kin/Game/issues/13): chốt contract từng module ngay sau bản nền tảng, không chờ mọi debt #2 | [P1-002/#3](https://github.com/Trug-Kin/Game/issues/3): chốt owner/path/lock trước sửa scene | Refactor và gameplay đang tạm dừng; hai file core local không được ghi đè/commit lẫn docs |
| MeDoon33 | [P2-001/#4](https://github.com/Trug-Kin/Game/issues/4): typography/màu/state và một màn mẫu | [P2-003/#7](https://github.com/Trug-Kin/Game/issues/7): wireframe sau draft style guide; gửi yêu cầu field/event cho N1 | [P2-002/#9](https://github.com/Trug-Kin/Game/issues/9): audio direction/cue/routing nháp, không đợi #13 | Prefab/callback tích hợp chờ contract module #13, dữ liệu #18; không sửa Investigation hoặc validator |
| anvodangiu | [P3-001/#12](https://github.com/Trug-Kin/Game/issues/12): đọc ledger đã có, chỉ bổ sung gói thật sự sẽ dùng, không audit lại baseline | [P3-003/#11](https://github.com/Trug-Kin/Game/issues/11) sau draft reference; #33 là bước chốt prefab contract tiếp theo | [P3-002/#10](https://github.com/Trug-Kin/Game/issues/10): reference board/photorealistic target | Bản nháp #33 làm được; field/ID/interaction cần N1 chốt #13 trước prefab tích hợp. Không sửa scene chung |

Mỗi người chỉ có ba Issue ưu tiên ở bảng này. Các hàng tiếp theo trong danh sách đầy đủ không tự thành IN PROGRESS. Thứ tự là ưu tiên nhận việc, không phải khóa tuần tự tuyệt đối; chỉ HARD và artifact gate đã ghi mới chặn đầu ra tương ứng.

## Công việc song song và điểm tích hợp

| Giai đoạn | N1 | N2 | N3 | Gate bàn giao |
|---|---|---|---|---|
| Foundation | #2/#3 rồi bản module #13/#18 | #4/#9; draft #7/#5/#6/#8 | #12/#10/#11; draft #33/#17 | Contract có version/SHA, owner và field/event cụ thể; không đợi full game |
| Xưởng | #70/#72/#71, logic #75–79 theo nguồn | #19/#22/#24/#27/#29/#28; #36/#39; cue #32/#42–44 | #54–64, từng gói rối/vải/giày/cơ cấu | N2/N3 giao prefab/UI/model/cue; N1 gắn reference bằng Inspector và tích hợp scene |
| Full game | #82/#83/#80/#81/#94 theo canon | #23/#25/#26, thoại #37/#38, UI #20/#21/#30/#31, audio #45–48 | #86–93 từng địa điểm; nhân vật #65–69 | Draft map/thoại được làm trước loop xưởng; tích hợp state và nội dung theo gate riêng |
| Chất lượng | #34/#35/#74 và công việc chung #95/#96/#104 | #49–53, readability/audio/UX | #97–103, LOD/collision/material/performance | Chỉ công nhận từng phần đã đo/kiểm. Player và nội dung chưa nghiệm thu không nhận PASS từ Editor |
| Proposal | #106/#107/#109 khi được duyệt | #108/#110/#111 khi được duyệt | #112 khi được duyệt | Ngoài chuỗi bắt buộc; không tự triển khai |

HARD: phải có đầu ra nghiệm thu của Issue trước. SOFT: nhận bản nháp/phạm vi để chuẩn bị; không buộc đóng toàn Issue. PARALLEL: không phụ thuộc chiều hoàn thành. Artifact gate bắt buộc ghi đúng phần contract cần nhận; không suy trạng thái READY tích hợp từ việc đã có code/tài liệu.

GDD v3.7 là canon; proposal chưa duyệt không triển khai. Giữ Unity6000.6.2f1/URP, GUID/.meta/fileID, schema, evidence/observation ID, rubric và điều kiện chấm. Giữ T5.fabric, T5.shoe, T9.return, R03R12, R-03/R-12; T9 đúng tám tình huống, T10 chỉ ghi chú; không tự cấp observation hoặc mở gate23/108. D/ending chưa nghiệm thu, reviewed/fallChainReviewed không bật. IO-OPEN-01 OPEN; Save/Load profile đĩa khóa. Không đổi package/pipeline, không bypass Windows Application Control, không phát sinh phí LFS; Budget$0/Usage blocked giữ nguyên.
