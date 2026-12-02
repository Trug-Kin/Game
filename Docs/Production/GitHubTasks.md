## Commit và GitHub thực tế — 03/12/2026

Đã commit local48file tài liệu/workflow theo hai nhóm: `045281e5e127f0c7a9e45b4b3b1fad8979d0fd0d` (production/technical/ownership) và `a702403a1e0a848fd1871ae053ec0d6506dfff22` (design/art/proposals). Commit biên nhận sau đó xem `git log -1`; đây không phải game baseline. Remote main vẫn chưa tồn tại, push chưa thực hiện vì quyền public lịch sử vụ án chưa chốt; asset/LFS/dependency còn gate riêng cho game. Không có Assets/Packages/ProjectSettings trong hai commit. Một số thay đổi/tài liệu có từ trước còn ngoài index; receipt ghi git status, không tự stage toàn project.

GitHub:104cũ cập nhật,8mới#105–112;112open,0closed/duplicate xác nhận. Seven milestonesM0–M6;28labels (tái dùng topic, đổi priority-high/medium thànhp1/p2). Blocked label#73/#84/#105; trạng thái sản phẩm61PARTIAL/41NOT STARTED/7PROPOSED/1DEFERRED/2BLOCKED. Assignment34Trug-Kin/41MeDoon33/37anvodangiu. Đã GET kiểm body/state/owner/labels/milestone đủ112. #84 catalog chặn nguồn thật; #73 SaveLoad DEFERRED, không kéo M0 theo IO; #74 runtime/Player là Known Issue, không đòi hoàn thiện trước baseline Editor.

Tài liệu định hướng có bốn layer và brief20mục cho10zone; chưa phải map thành phẩm. Nghiên cứu web bên ngoài NOT VERIFIED: DNS fetch thất bại, connector search MCP401; không giả nguồn hoặc copy asset/code/puzzle. Chủ cần quyết định Public/Private/public-spoiler, xác minh nguồn/license/LFS, Player hợp lệ, review người mới/hình/âm thanh/chuỗi D/ending và duyệt proposal. Tài liệu/reference/audio draft có thể bắt đầu ngay; gameplay clone chưa sẵn sàng.

# Điều phối GitHub

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

https://github.com/Trug-Kin/Game — Public, default main.104Issue ban đầu→112Issue đã direct GET verify;104cũ cập nhật,8mới#105–112,0đóng,0duplicate được xác nhận. Mọi assignment đúng vai trò; bảy expansion gắn proposed. Milestone7M0–M6, priority-p0..p4 riêng milestone, tái dùng label sẵn có. API list phân trang sau mutation có snapshot không đồng nhất; xác minh cuối từng Issue bằng direct GET, không phát lại mutation.

Scope chi tiết ở TaskBreakdown và Issue. Chưa đủ evidence đóng task sản phẩm dù một số lát kỹ thuật đã PASS. #10 direction khác #17art bible, #55environment khác #97lighting, #85loop khác #96naturalQA; không gộp giả.

| Thứ tự | Người | Issue | Đầu ra và lý do ưu tiên | Bắt đầu / dependency / người nhận |
|---|---|---|---|---|
| 1 | Trug-Kin | [#105](https://github.com/Trug-Kin/Game/issues/105) [B01] Baseline phát triển: quyền phát hành, dependency và clone acceptance | Quyền phát hành + dependency/clone | Chốt từng blocker; chưa push nếu chưa đủ |
| 2 | Trug-Kin | [#2](https://github.com/Trug-Kin/Game/issues/2) [F01] Kiến trúc chính thức | Ranh giới runtime/Editor | Bản sơ đồ hiện có; không viết framework lớn |
| 3 | Trug-Kin | [#13](https://github.com/Trug-Kin/Game/issues/13) [F02] Component interaction contract | Component contract | Sau bản #2; MeDoon33/anvodangiu đang chờ |
| 4 | MeDoon33 | [#4](https://github.com/Trug-Kin/Game/issues/4) [U01] UI Style Guide | UI Style Guide | Typography/state/màn điều tra mẫu |
| 5 | MeDoon33 | [#9](https://github.com/Trug-Kin/Game/issues/9) [S01] Audio Direction | Audio Direction | Cue/mixer/license; làm song song #4 |
| 6 | MeDoon33 | [#7](https://github.com/Trug-Kin/Game/issues/7) [U04] Wireframe toàn vòng chơi | Wireframe/flow | Sau draft #4; Trug-Kin nhận contract |
| 7 | anvodangiu | [#12](https://github.com/Trug-Kin/Game/issues/12) [A03] Asset inventory và redistribution rights | Asset rights | Nguồn/license/quyền public; baseline đang chờ |
| 8 | anvodangiu | [#10](https://github.com/Trug-Kin/Game/issues/10) [A01] Visual Direction | Photorealistic direction | Reference hợp pháp, tỷ lệ và vật liệu |
| 9 | anvodangiu | [#33](https://github.com/Trug-Kin/Game/issues/33) [A04] Asset contract | Asset contract | Draft song song; chốt với #13 |
