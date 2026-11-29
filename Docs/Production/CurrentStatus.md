# Trạng thái sản xuất thực tế

Cập nhật 29/11/2026, GDD v3.7 là căn cứ duy nhất. Chưa hoàn tất toàn bộ chuyển đổi; push baseline game **BLOCKED**.

| Hạng mục | Kết quả | Phạm vi |
|---|---|---|
| Compile Editor | PASS | Sau từng nhóm; không thay package/settings |
| T4/T5 tự nhiên | PASS | Sau rename, sau scene, sau UI; E từ nguồn thật, thiếu/sai/đúng/đóng mở, permission, không cấp sớm/trùng |
| T9/B4/RAM/UI mới | PASS 30/15/4/16 | API/fixture không thay nghiệm thu tự nhiên; RAM không IO đĩa |
| T9.return/T10 | PASS trong scope kiểm | UI thả dây/Ghi; 3 mark giữ grade input/claims/observations |
| Rename/move | PASS trong 3 nhóm | Scene, 2 class/namespace, 4 tên Hierarchy, presentation giới hạn; module khác chưa chuyển |
| Windows build | PASS | Succeeded; xem Handoff |
| Chạy Player | BLOCKED | Không gọi Editor compile là Player PASS |
| Push baseline game | BLOCKED | Remote Public/trống; spoiler, redistribution, quota chưa đủ |
| T6–T8/SaveLoad/reviewed | NOT RUN | Khóa; IO-OPEN-01 OPEN; ending TEST ONLY |

Scene: `Assets/_Game/Scenes/Investigation.unity`. T4/T5: `Assets/_Game/Scripts/Minigames/Runtime`, namespace `ConRoi.Minigames`. Legacy còn lại có dependency, không xóa hoặc dựng lại bằng script.

173 compiler warning duy nhất khớp lịch sử 173/173, chưa có compiler warning mới chưa khớp. Phiên cũ 0/471 gồm cảnh báo import tên asset; 327 unique import name không cộng thành counter. Phiên 29/11 trước build có 0 lỗi/176 cảnh báo; một lỗi guard build mới đã giữ Console, sửa phép normalize đường dẫn, chưa chạy BuildPipeline ở lần bị guard chặn. Build phát sinh được ghi riêng. Nguồn giữ 2 lỗi lịch sử/179 cảnh báo; Unknown … missing INCONCLUSIVE.

Hash nguồn 125/1097/23/73 nguyên theo ngoại lệ scene đã ghi; Packages/ProjectSettings bản chính thức 30 file khớp manifest. Kết quả từng nhóm, nonce mới, hash/diff/backup và build ở LocalPreviewEvidence; raw evidence không push. Xem Handoff cho file và trạng thái cuối.

## Bổ sung kiểm cuối sau build

Console cuối snapshot 0 lỗi/31 cảnh báo/4 log sau quá trình build; trước build guard từng tạo một lỗi mới, vẫn giữ nguyên Unity log và ảnh Console làm bằng chứng. Không thao tác Clear hoặc đổi filter; không dùng counter cuối để nói lỗi lịch sử biến mất hay đã sửa. Build có cảnh báo pre-baked collision disabled trên 378 mesh được Mesh Collider tham chiếu; không tự đổi import/collider/settings, chưa kiểm va chạm Player do hệ điều hành chặn thực thi.

R12_Rig và R12_Body hiện layer0; bốn chi tiết R12_suspension_head/left/right và R12_repair_string giữ layer30. Đã xem Inspector hai phạm vi và đối chiếu serialized diff, không áp layer30 toàn cây. Kết thúc Editor Edit Mode, scene sạch, missingScripts/brokenReferences rỗng trong validation cuối; không mở rộng kết luận sang Player.

Kiểm byte cuối phát hiện Unity build đổi CRLF → LF của GraphicsSettings.asset; nội dung cấu hình giống hoàn toàn. Đã giữ bản sau build, xác minh baseline hash cc10d8f2f5f23b941ed9c7c6d5b1adab124c31ad3357d9ee87d48518bbb07586 rồi phục hồi đúng bytes từ backup. Không thay giá trị setting/pipeline. Bằng chứng graphics-settings-byte-restore.json; lần kiểm cuối đầu tiên bị assertion chặn trước khi gửi inbox, kết quả được giữ, lượt xác minh sau phục hồi có nonce riêng.
