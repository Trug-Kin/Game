# Vật chứng xem cận và tính đọc được

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Owner anvodangiu; N1 giữ observation/validator, N2 giữ mô tả/UI/audio. Art ưu tiên cao hơn prop trang trí. Hiện prefab viewer gồm TraceCrossing và Mau_*_TEST_ONLY (đa số mesh tĩnh); tên thử nghiệm và renderer legacy vẫn cần chuyển, không xóa mất GUID/reference.

| Nhóm | Feature cần thể hiện | Yêu cầu cận / tránh | Dependency |
|---|---|---|---|
| Mảnh vải/áo/đường chỉ | Mép rách, chỉ, hướng dệt có hình thái thật | Macro material/mesh đủ nét; không dùng màu hoặc label làm lời giải | #57/#75, N1 chốt T5.fabric |
| Giày/dấu giày | Chỗ mòn/khuyết, relief và hình dạng đọc được | Scale thật, ánh xiên hợp lý, so hai mẫu; không suy thứ tự từ texture | #58/#75, T5.shoe |
| R-03/R-12/dây/thẻ/nhãn | Chi tiết nguồn để đối chiếu | Mỗi object có tính chất, không gắn chữ đáp án vào mẫu | #56/#75 |
| Vệt trượt/đinh/hộp/vòng bụi | Bề mặt và vị trí nhất quán chuỗi chứng cứ | Decal/mesh có độ dày và scale đúng; không vẽ dấu ngẫu nhiên | #59/#60/#79/#84 |
| Dụng cụ/cơ cấu | Bộ phận thực sự quan sát/vận hành | Pivot/anchor/collision chốt với N1; không tự thêm chuyển động hàm ý | #61/#62/#63 |
| Giấy/tài liệu/mật thư | Typography Việt, vết gấp, mép giấy | Đọc ở cỡ thật, không nén mất chữ, không chèn lời giải chưa khám | N2 nội dung; #24/#30 |

## Phiếu mỗi vật chứng

ID hiện hành; source evidence; model/texture/material; scale; feature quan sát; khoảng cách/góc/zoom; interact point và bounds; inspection pivot/camera anchor; mô tả N2; observation mapping N1; prefab tay; cue cầm/đặt; license; screenshot và acceptance đối chiếu thiếu/sai/đúng. Không đưa ID kỹ thuật lên UI người chơi.

Kiểm trên background sáng/tối và không chỉ màu; so hai vật cùng scale, hướng, ánh sáng; chữ không bị specular che. Mẫu tĩnh chưa phải puzzle PASS: người chưa biết đáp án phải nêu feature họ thấy. Không đổi feature chứng cứ để đẹp hơn. Giữ source editable và mesh/material reference ổn định khi rename qua Project Window.
