# Bàn giao nghiệm thu tổng hợp — 03/12/2026

Đây là chốt tiến độ, không phát triển gameplay và không có đợt audit toàn project. [NEXT UP](NextUp.md) là lối vào nhận việc; [TaskBreakdown](TaskBreakdown.md) có đủ 112 trạng thái/bằng chứng/đầu ra và dependency. Không đánh số lại hoặc giao lại Issue đã hoàn thành.

## Kết quả nghiệm thu

| Issue | Phân loại | Đã đạt | Còn thiếu / người nhận |
|---|---|---|---|
|12 / f22fc07 | COMPLETED | Ledger nội bộ/public/attribution/legacy;17 manifest CSV khớp LFS pointer và Geography | Không còn trong gói nghiệm thu; gói mới cập nhật ledger theo Issue sản xuất |
|11 / 6145613 | COMPLETED | Quy chuẩn kiến trúc/địa hình/tuyến,interior-exterior,detail tiers và tích hợp10 địa điểm | N1 nhận guide làm đầu vào; không nghiệm thu map runtime ở Issue tài liệu |
|17 / 5275595 | COMPLETED | Hợp nhất Art Bible,hero/secondary/background,reference/readability/performance gates | N1 nhận đặc tả; FPS/visual thực tế ở95/98–103 |
|10 / d88ca00 | PARTIAL |15reference có author/license/EXCLUDED và mục tiêuURP/gap analysis | N3 bổ sung ảnh greybox đối chiếu; giữ guide, không làm lại |
|33 / ca31f58 | PARTIAL / WAITING DEPENDENCY | Draft art/export/naming/evidence và phiếu metadata | N1 chốt component13/IDs #18; N3 bàn giao prefab thật đã kiểm, không tự sửa IntegrationGuide đang phối hợp |
|4/9/7 | PARTIAL/PARTIAL/READY thiết kế | UIUXGuide/AudioDirection nền | Chưa có commit/branch/PR bàn giao chuyên biệt của N2 trên remote; còn màn mẫu/style, audio chốt và wireframe/walkthrough |
|2/3/13/18 | PARTIAL | Runtime field WIP113, role/lock và logic nguồn nền | Thiếu runtime/gameplay nghiệm thu; ma trận path/prefab cụ thể; contract Inspector/API/modal/observation được kiểm |
|14 | PARTIAL | Workflow và3Ruleset hoạt động;114/115 đã merge | Setup/testSmartMerge máy thành viên chưa xác nhận, không chặn sản xuất ở lượt được giao riêng |
|105 | COMPLETED, CLOSED | Baseline584ba8a | Không mở lại nếu không có hồi quy; không hồi tố naming/manual toàn production |

Năm commit anvodangiu và sáu file còn nguyên trong main/feature, đúng ownership, đã đối chiếu canonGDD v3.7, Photorealistic Realism, naming, Unity thủ công và art/map guide. Nhận phần hợp lệ của33 để làm13; không viết lại thay N3. Reference license ledger được kiểm hồ sơ, không tái chứng nhận pháp lý hoặc audit từng payload.

## Git và nghiệm thu

111 OPEN / 1 CLOSED trước lượt; sau khi PR nghiệm thu được merge và GitHub tự đóng11/12/17:108 OPEN / 4 CLOSED. Closes chỉ dùng cho ba sản phẩm đã đạt trước merge;1/14 chỉ Related to và113 không merge. Quy tắc chung tại [GitWorkflow](GitWorkflow.md), áp dụng mọi Issue còn mở qua link sẵn có, không viết lại112 body.

Trug-Kin đọc diff/kiểm đúng scope, Quality Gate PASS rồi merge; PR thành viên do Trug-Kin review/merge. Không đổi Rulesets/quyền, không push main/force/rewrite. Nếu còn cần nghiệm thu sau tích hợp thì Related to và đóng thủ công sau kiểm main, không dùng Closes trước. Sau merge xác minh state_reason Completed, kiểm main rồi cập nhật nhiệm vụ.

## Bảo toàn và giới hạn

Gameplay branch feature/2-runtime-contract, Draft PR #113 giữ nguyên. Năm file WIP+năm.meta có backup/hash; Git dùng LF theo attributes, rawdisk giữ bản gốc. Nguồn 125/1097/23/73 và GDD giữ nguyên; không Asset/Packages/ProjectSettings thay đổi. Không chạy gameplay/Build/Player mới cho docs-only; giữ IO-OPEN-01 OPEN, reviewed/fallChainReviewed khóa, không Save/Load đĩa; D/ending chưa nghiệm thu. Unity cuối lượt Edit Mode và scene sạch được kiểm riêng; Actions không chứng minh gameplay PASS.

## Tin nhắn gửi nhóm

Mọi người mở NEXT UP trên main rồi nhận đúng Issue còn mở. N3 không làm lại ledger12/guide11/ArtBible17 đã đạt: bổ sung ảnh đối chiếu10, giữ draft #33 chờ contract13 và chuẩn bị scope98 khi đúng gate95. N2 bắt đầu4, song song9, rồi7 sau draft #4; chưa cần chờ toàn bộ gameplay để thiết kế. N1 tiếp tục2, song song3, bàn giao13/18 theo module ở lượt phát triển tiếp. Mỗi việc dùng branch theo Issue và PR; Trug-Kin review/merge khi Quality Gate đạt. Làm xong phải nghiệm thu và đóng Issue: đủ toàn bộ trước merge dùng Closes, còn dở dùng Related to. Naming/ownership/Unity thủ công bắt buộc, Blender Python/procedural/GeometryNodes/AI được phép.
