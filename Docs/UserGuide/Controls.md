# Điều khiển

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

| Ngữ cảnh | Phím đã kiểm ở preview | Hành vi |
|---|---|---|
| Di chuyển | W/A/S/D và chuột | Đi/nhìn, modal khóa |
| Tương tác | E | Động từ theo vật trong tầm |
| Hồ sơ | P | Mở theo trạng thái hiện có |
| Modal/pause | Esc | Đóng theo ngữ cảnh rồi pause/resume UI |
| T5 | 1/2, Tab, Q, Z, F, R | Đổi phần/chọn/xoay/phóng/đặt/cất |
| T4 | Nút chuột (`E` mở, `Esc` đóng) | Chọn thẻ/Đối chiếu/Đóng (`R` hiện thuộc T5, chưa gán ở T4) |
| T9/T10 | Nút chuột | Chạy/thả/tua/ghi hoặc chọn ghi chú |

### Quy tắc đóng/quay lại nhất quán (`#7`)
- **Esc** luôn đóng lớp giao diện trên cùng trước (ví dụ đóng bảng đối chiếu/hồ sơ về góc nhìn khám); chỉ khi không còn panel nào mở thì **Esc** mới mở/đóng màn Tạm dừng (`Pause`).
- **P** mở hoặc đóng Hồ sơ theo trạng thái hiện có, nhưng bị tạm khóa nếu người chơi đang tạm dừng hoặc đang nhập chữ.
- Khi bất kỳ màn hình đối chiếu/hồ sơ nào mở, di chuyển và xoay góc nhìn thế giới bị khóa và con trỏ chuột tự hiện; đóng màn hình sẽ khôi phục lại bình thường và giữ trạng thái đã ghi trong RAM phiên chơi.

Phím đã kiểm preview, bản copy mới cần kiểm riêng. Không công bố phím Save/Load vì đĩa KHÓA. R chỉ theo viewer đã kiểm, không khẳng định toàn project cùng phím. Gamepad có nhánh input T5 nhưng hardware NOT RUN, không quảng bá hỗ trợ hoàn chỉnh.
