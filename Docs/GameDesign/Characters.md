# Nhân vật và yêu cầu sản xuất

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

## 2. Nhân vật

### 2.1. Khang

Tên làm việc chính thức trong bản triển khai: **Khang**, nam, người điều tra. Không có năng lực đặc biệt. Thông tin đến từ vật chứng, lời khai, tài liệu và thử giả thuyết. Tính cách thể hiện qua cách người chơi kết luận; không đặt sẵn việc bắt người trái với hồ sơ họ đã lập.

Tuổi và cấp bậc không tham gia câu đố, không cần chốt để lập trình prototype. Quy trình và tên nghiệp vụ cần được kiểm nguồn trước khi phát hành; bản này không mô tả các thao tác game như quy trình pháp lý đã xác thực.

### 2.2. Nhóm gánh rối cũ

| Nhân vật | Quá khứ và vai trò hiện tại | Điều họ che giấu |
|---|---|---|
| Ông Tư | Chủ gánh, nạn nhân ở xưởng | Khởi xướng chuyển bán ba rối cổ để trả nợ |
| Ông Bảo | Từng tháo và kéo rối; nay thường tựa lan can cầu Ông Đạo | Đóng thùng rối; im lặng vì nghĩ nói ra không thay đổi được gì |
| Chị Hà | Từng phụ trách hậu cần; nay bán hàng ở chợ | Tổ chức vận chuyển ba gói hàng |
| Cô Mai | Từng dịch thư cho gánh; nay dạy học | Dịch bản thỏa thuận bán rối và giữ bản nháp |
| Anh Tùng | Thành viên trẻ ngày trước; đang chuẩn bị rời Đà Lạt | Đi cùng chuyến giao hàng |
| Bà Lan | Từng giữ kho; sống trong khu vườn có hàng rào kín | Ký xuất kho và giấu phần rối còn lại |
| Khải | Cựu thành viên trở về, ở homestay | Gửi mật thư, thao tác dây nhả lan can và dàn dựng hiện trường |
| Ông Henri | Người thầy đã mất | Để lại bộ rối, sổ nghề và bảng tư thế; không có bí mật siêu nhiên |

**Chỉ Bà Lan biết chỗ cất hiện tại của bộ rối còn lại. Ông Tư không biết.** Ông Tư là người Lan còn chịu nghe nên Khải tìm ông để gây sức ép.

### 2.3. Nhân vật hỗ trợ

Trung úy Phương là đồng nghiệp, yêu cầu tách điều quan sát được khỏi kết luận; không đưa đáp án. Chủ homestay giữ sổ ra vào và làm nhân chứng. Nhân vật phụ không xuất hiện cuối để bất ngờ trở thành hung thủ.

Khải xuất hiện sớm. Người chơi nhìn thấy áo khoác có phần cổ tay sờn và đế giày có chỗ mòn; đây là chi tiết để quay lại đối chiếu, không hiện nhãn “đáng nghi”.


## Hợp đồng model/thoại
| Nhân vật | Đặc điểm/đạo cụ theo nội dung | Giới hạn |
|---|---|---|
| Khang | FP, người điều tra không năng lực | Không chốt tuổi/cấp bậc ngoài GDD |
| Khải | Áo thiếu cổ tay và giày mòn/khuyết gót | Không hiện tên như feedback xác nhận đáp án |
| Tư | Dụng cụ sửa R12, hộp đinh, vị trí P | Không tái diễn animation sự thật như nguồn chứng cứ |
| Bảo | Tựa lan can cầu | Không thay pose thành câu cá |
| Hà | Quầy, phiếu hàng, kênh trả giấy | Không tạo kênh liên lạc bí mật chưa giới thiệu |
| Mai | Bản dịch/biên bản/hộp đạo cụ lớp203 | Lời phản đối của Khải phải có trước chốt |
| Tùng | Hành lý ở nhà/dốc | Đi xa không là bằng chứng có tội |
| Lan | Sân/lối vào và thư cuối | Chỉ bà biết nơi cất rối còn lại |
| Henri | Sổ và bảng26 tư thế | Đã mất, không siêu nhiên |
| Phương/chủ homestay | Liên lạc/quyền thu mẫu | Cấp quyền không tự thu mẫu |

Assets/Art/Characters và Assets/Art/Models chỉ là ứng viên tái dùng, chưa duyệt art/redistribution. Không gán model với nhân vật mới theo tên folder legacy. N3 model/rig/idle/walk/talk/interact, N2 thoại/phụ đề, N1 animation logic. Bàn giao editable/FBX/meta/material/collider/nguồn license/ảnh nhìn gần. Không tự đặt thêm ngoại hình mang ý nghĩa chứng cứ.
