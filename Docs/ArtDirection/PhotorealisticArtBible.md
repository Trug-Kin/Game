# Photorealistic cinematic realism — Art Bible

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Owner anvodangiu. Định hướng chất lượng đã duyệt: không gian có thể tồn tại ở Đà Lạt, grounded real-life environment, atmosphere trinh thám, URP. Không đòi AAA hoặc chuyển HDRP; không sửa package/pipeline trong baseline. Hiện phần lớn asset/map là nền và greybox, chưa phải art thành phẩm.

## Trụ cột hình ảnh

- Tỷ lệ thật, vật liệu có độ dày/cách ghép/công dụng; đồ vật kể về người dùng và nghề rối.
- Bề mặt gỗ/kim loại/vải/giấy/kính/đất phân biệt bằng roughness, normal, phản xạ và cấu tạo, không chỉ màu.
- Ánh sáng có nguồn, đủ đọc vật chứng; sương/ẩm và ánh sáng khuếch tán theo địa điểm, không phủ tối mọi nơi.
- Chi tiết có chủ đích: mòn tại chỗ chạm, ẩm ở vùng hợp lý; dấu điều tra phải được N1/N2 chốt, không thêm ngẫu nhiên.
- Nhân vật gần người chơi ưu tiên mặt/tóc/vải/animation; NPC xa dùng budget thấp có chủ đích.

## Reference và quy trình duyệt

Mỗi địa điểm có ledger URL/ảnh/chủ sở hữu/license/ngày/đặc điểm học được/quyền redistribute; được xem không tự có quyền copy. Ưu tiên ảnh thực Đà Lạt hợp pháp và reference tự chụp. Bản hiện tại chưa có board ảnh đã xác minh đầy đủ: #10 bắt đầu công việc này, không giả tạo nguồn. Moodboard phải tách photo reference khỏi asset dự định ship.
1. Một hero evidence và một góc xưởng: graybox đúng mét → material/light mẫu → review ở camera thật → polish vừa đủ.
2. Capture trước/sau cùng camera/exposure/resolution và chất lượng URP hiện hành; ghi hardware/perf nếu đo.
3. N1 kiểm feature điều tra, N2 kiểm readability/UX, N3 kiểm art; chủ duyệt hình ảnh. Không tăng poly/texture hàng loạt khi chưa thấy tác dụng.

## Asset contract

Tên mô tả chức năng; unit1m, scale hợp lý, pivot phục vụ cầm/đặt; normals/UV sạch, PBR theo shader URP hiện có, collider đơn giản phù hợp, LOD khi có lợi. Prefab dựng tay và không tự AddComponent/reference bằng importer script. Bàn giao source editable, export, texture/license và prefab với owner. Ngưỡng chi tiết dựa khoảng cách xem và PerformanceBudget, không cố định mọi vật cùng poly.

## Acceptance art

Cảnh nhận diện được địa điểm bằng kiến trúc/vật liệu/đời sống; không kit lặp mọi map. Người mới đọc được dấu vết ở góc và ánh sáng chơi thật, không thông tin sai. Không flicker/z-fighting/missing material/collider phá route; quyền tài nguyên rõ; kết quả đo không vượt budget đã chốt. Chưa đo thì NOT RUN.
