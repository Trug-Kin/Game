# Bàn giao tổ chức Issue — 03/12/2026

## Chuyển Git workflow — 03/12/2026

Quyết định mới thay quy định main-only: **main ổn định + branch theo Issue + PR + một người khác review + kiểm thử trước/sau merge**. Xem [GitWorkflow](https://github.com/Trug-Kin/Game/blob/docs/14-git-workflow/Docs/Production/GitWorkflow.md) và [#14](https://github.com/Trug-Kin/Game/issues/14). File cấu hình/tài liệu đang trên branch chuyển đổi, chờ review thật trước khi vào main; không giả đã merge.

Gameplay đang tạm dừng. Năm file WIP #2/#13 đã được backup/hash và commit trên `feature/2-runtime-contract`, [Draft PR #113](https://github.com/Trug-Kin/Game/pull/113); không merge khi chưa nghiệm thu. Remote main ca31f584a9a16c73dbe7bb9dd4cb7800a309ee99 giữ nguyên năm commit của anvodangiu. Các ghi chú “hai file core chưa commit” bên dưới phản ánh thời điểm tổ chức Issue trước chuyển đổi, không phải trạng thái WIP hiện tại.

Giữ assignment, Execution Order, milestone, dependency, trạng thái Issue, naming và ownership. Unity cấu trúc cố định vẫn author thủ công; Blender Python/procedural/Geometry Nodes/AI được phép. Trug-Kin chỉ tiếp tục gameplay khi được phép; MeDoon33 dùng branch #4/#9, anvodangiu dùng branch theo công việc mới; không push trực tiếp main hoặc clone lại.

**Gameplay tạm dừng theo chủ dự án.** Lượt này chỉ quản lý Issue, thứ tự, dependency, ownership, naming, tài liệu và template. #105 vẫn đóng; baseline584ba8a0f943f514e600a129f42d871bcfd6866c không có bằng chứng hồi quy mới. Không kiểm toán asset chuyên sâu lại.

Danh sách đầy đủ: [TaskBreakdown](TaskBreakdown.md); [Roadmap](DevelopmentRoadmap.md); [dependency](TaskDependencies.md); [vai trò/lock](TeamRoles.md); [NamingConvention](../Technical/NamingConvention.md). Giữ112Issue và số cũ,7milestone,5template; không tạo/đóng hàng loạt. P1/P2/P3 là thành viên, không phải priority. Proposed/deferred nằm riêng.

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

## Gameplay đang dở — không thuộc commit tổ chức

Hai file local từ đợt01 bỏ guard Editor toàn class; host thêm kiểm reference/unsubscribe khi rebind và giữ OnGUI trong Editor. Đã có compile/API30/15/4 ở đợt trước, chưa native/build đầy đủ nên không nhận migration hoàn tất. Lượt này không thực hiện thêm gameplay, không revert/xóa/rename và không commit hai file đó:

- `Assets/_Game/Scripts/Gameplay/GameplaySessionHost.cs`: SHA256 `6997781d79455b5e1a49493c76ed8d2f3fcf64391fc96905b7d65f7ee08b8161`.
- `Assets/_Game/Scripts/Gameplay/InteractionTarget.cs`: SHA256 `aa0cd0a1cceebb5bfcab218d81f1977fa7a9386d05260c08b16491b40e22ac94`.

Backup/diff/hash riêng ở LocalPreviewEvidence/IssueOrganization_e9c04fe1a72e/paused-gameplay.* và before/, cùng snapshot Edit/sạch/missing0/broken0. Không sửa .meta hoặc scene. Khôi phục chỉ theo yêu cầu riêng và từ backup đã xác minh; không tự reset/clean/restore. Sau commit tài liệu, working tree vẫn có đúng hai file này là điều được chủ yêu cầu bảo toàn.

## Quyền và giới hạn

GDD v3.7 là canon; proposal chưa duyệt không triển khai. Giữ Unity6000.6.2f1/URP, GUID/.meta/fileID, schema, evidence/observation ID, rubric và điều kiện chấm. Giữ T5.fabric, T5.shoe, T9.return, R03R12, R-03/R-12; T9 đúng tám tình huống, T10 chỉ ghi chú; không tự cấp observation hoặc mở gate23/108. D/ending chưa nghiệm thu, reviewed/fallChainReviewed không bật. IO-OPEN-01 OPEN; Save/Load profile đĩa khóa. Không đổi package/pipeline, không bypass Windows Application Control, không phát sinh phí LFS; Budget$0/Usage blocked giữ nguyên.

Giữ source locks125/1097/23/73; không ghi nguồn hoặc source .git. Không có lượt gameplay/build/Player mới trong đợt tổ chức. Bằng chứng #105/đợt01 giữ nguyên phạm vi lịch sử. Tài liệu/template/Issue mới bắt buộc naming và Unity thủ công; không tuyên bố asset hay manual toàn project đã đạt.

## Xác minh và hoàn tác quản lý

Evidence private IssueOrganization_e9c04fe1a72e: toàn metadata/body/comment/label/milestone/state/dependency trước-sau, plan.json, proposed/, báo cáo readback và backup tài liệu/hash/diff. Hoàn tác metadata có chọn lọc từ backup đã so trạng thái mới, không xóa comments/history. Không rewrite Git hoặc ghi đè công việc mới của thành viên.
