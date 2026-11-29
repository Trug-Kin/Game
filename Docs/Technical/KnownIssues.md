# Lỗi và giới hạn

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

| Hạng mục | Trạng thái | Owner/việc tiếp |
|---|---|---|
| IO-OPEN-01 | OPEN; đĩa NOT RUN | N1 chỉ chạy khi duyệt riêng, lỗi giữ nguyên không retry |
| Ending | TEST ONLY | reviewed/fallChainReviewed=false; rubric khóa |
| Chốt hỏng gián đoạn | INCONCLUSIVE | Chủ tổ chức người chưa biết đáp án; D chưa duyệt đủ |
| Unknown … missing | INCONCLUSIVE | Reload warning không object/stack, kiểm bản mới, không xóa object bừa |
| staging/counter/fall | BLOCKED | Thiếu mapping T6–T9 field, không clip→true |
| T6–T8 | Chưa hoàn thiện | N1 logic/N2UI/N3nguồn |
| T9 field | BLOCKED | Thiếu bụiM/dấuD/khechèn/chốt-lòxo/sổ18h |
| Gamepad | NOT RUN | Thiết bị chưa kiểm |
| Windows build / Player | PASS / BLOCKED | Build report riêng; Editor/runtime boundary chưa hoàn tất |
| Art vật chứng/vòng xưởng | NOT RUN nghiệm thu cuối | Nguồn và UI tự nhiên đầy đủ |
| Public asset rights/LFS | BLOCKED | Chưa chứng từ redistribution/quota, file>100MiB |
| Story public | BLOCKED chờ quyết định | Giữ spoiler local |

Console nguồn2lỗi/179warning: sharing violation mailbox cũ, và t5_src_ui_02 adapter not bound phát sinh lượt T5 rồi lượt mới đạt; vẫn giữ cả hai. Không gọi lỗi thứ hai có trước T5. 173compiler cũ+5môi trườngWDAC/InputManager+1Unknown. Không Clear/filter/restart làm đẹp. Bản copy phiên khác cần log mới; số đếm khác không chứng minh đã sửa.
Legacy adapters/bootstrap/IMGUI và checkpoint có dependency chưa đủ audit; không xóa chỉ vì tên xấu, tạo task chuyển phần nhỏ. Copy thành công không là gameplayPASS.

29/11: T4/T5 native mới đã PASS sau migration, không còn dùng lỗi helper scan-code cũ làm kết luận INCONCLUSIVE. Khóa T6–T8/SaveLoad/reviewed giữ. Tên Preview/Prototype/R107 trong runtime host/bridge/partial session, Reticle_LOCAL lookup và IMGUI RAM toolbar vẫn là debt #2/#13/#18; không xóa/ẩn để giả production-ready.

Lỗi mới phải giữ: WindowsPlayerBuildCheck guard lần đầu dùng đường dẫn chưa normalize, từ chối trước BuildPipeline. Đã backup/hash và sửa đúng Path.GetFullPath; không Clear Console. Build outcome và lỗi phát sinh sau đó xem Handoff/WindowsBuild result, không gộp với hai lỗi lịch sử nguồn.

## Bổ sung kiểm cuối sau build

Console cuối snapshot 0 lỗi/31 cảnh báo/4 log sau quá trình build; trước build guard từng tạo một lỗi mới, vẫn giữ nguyên Unity log và ảnh Console làm bằng chứng. Không thao tác Clear hoặc đổi filter; không dùng counter cuối để nói lỗi lịch sử biến mất hay đã sửa. Build có cảnh báo pre-baked collision disabled trên 378 mesh được Mesh Collider tham chiếu; không tự đổi import/collider/settings, chưa kiểm va chạm Player do hệ điều hành chặn thực thi.

R12_Rig và R12_Body hiện layer0; bốn chi tiết R12_suspension_head/left/right và R12_repair_string giữ layer30. Đã xem Inspector hai phạm vi và đối chiếu serialized diff, không áp layer30 toàn cây. Kết thúc Editor Edit Mode, scene sạch, missingScripts/brokenReferences rỗng trong validation cuối; không mở rộng kết luận sang Player.

Kiểm byte cuối phát hiện Unity build đổi CRLF → LF của GraphicsSettings.asset; nội dung cấu hình giống hoàn toàn. Đã giữ bản sau build, xác minh baseline hash cc10d8f2f5f23b941ed9c7c6d5b1adab124c31ad3357d9ee87d48518bbb07586 rồi phục hồi đúng bytes từ backup. Không thay giá trị setting/pipeline. Bằng chứng graphics-settings-byte-restore.json; lần kiểm cuối đầu tiên bị assertion chặn trước khi gửi inbox, kết quả được giữ, lượt xác minh sau phục hồi có nonce riêng.
