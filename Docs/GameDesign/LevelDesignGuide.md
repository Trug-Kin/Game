# Level design và index brief địa điểm

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Config hiện có10 ID: office/workshop/lake/market/school/slope/theatre/homestay/garden/station. Có zone/asset không chứng minh10 map thành phẩm. Chủ yếu PARTIAL/REWORK REQUIRED; kiểm per-map chưa đầy đủ. Scene chính Investigation, không tự tạo scene/Hierarchy bằng script.

| ID / địa điểm | Vai trò | Scope đề xuất cho sản xuất | Đầu ra art/gameplay | Issue |
|---|---|---|---|---|
| office: Văn phòng/điểm đầu | Nhận câu hỏi và gặp NPC hiện hành | Nội thất nhỏ, route đọc được | Bàn/giấy/điện thoại; không tự thêm chứng cứ | #82 |
| workshop: Xưởng rối | Core vertical slice điều tra và đối chiếu | Nội thất/không gian nghề có tuyến kiểm vật chứng | Rối, dây, thẻ, vải, giày, cơ cấu và trace theo contract | #54–64 #75 #79 #85 |
| lake: Hồ Xuân Hương / Cầu Ông Đạo | Tuyến khám phá/chuyển thông tin theo canon | Một đoạn bờ/cầu giới hạn, không cả hồ | Nước/bờ/lan can/mặt đường; nguồn địa phương hợp pháp | #86 |
| market: Chợ đêm / đường vào chợ | Manh mối/lời khai và đời sống | Tuyến vào + cụm sạp nhỏ có landmark | Sạp/biển/đèn/props hoạt động có lý do | #87 |
| school: Trường/lớp học | Tài liệu hoặc tương tác theo canon | Một tuyến lớp/hành lang đủ mục đích | Bàn/bảng/tài liệu, chữ dễ đọc | #88 |
| slope: Dốc/khu dân cư / nhà Tùng | Tuyến tiếp cận và nội thất liên quan | Dốc ngắn + vùng nhà được phép khám | Tỷ lệ dốc, cổng/cửa/đồ sinh hoạt | #89 |
| garden: Vườn/nhà bà Lan | Nhân vật/đối chiếu và dấu môi trường theo canon | Vườn và vùng nhà giới hạn | Cây/đất/ẩm/đồ dùng, không trace ngẫu nhiên | #90 |
| theatre: Nhà hát/hậu đài | Nghề rối, cơ cấu và bối cảnh liên quan | Hậu đài ưu tiên, sân khấu theo nhu cầu | Rig/cánh gà/đạo cụ, công năng và route an toàn | #91 |
| homestay: Homestay | Route hiện có phục vụ nguồn vật chứng/hội thoại | Phòng/khu tiếp cận cần thiết | Giường/tủ/áo/giày theo contract evidence | #92 |
| station: Ga | Vai trò chỉ làm khi canon và gameplay cần | Brief trước, không mặc định map lớn | Kiến trúc/biển/ghế/lối đi nếu được duyệt | #93 |

## Thứ tự thiết kế

N2 xác nhận câu hỏi điều tra và dữ liệu đã biết → N1 contract interaction/source/transition → N3 layout/ref/scale → walkthrough giấy/graybox tay → tích hợp một route → UI/audio → người mới test → art polish/perf. Mỗi vùng phải có mục đích, không map rộng trống. Địa điểm chỉ nhắc trong thoại không tự chuyển thành map. Địa điểm mở rộng #112 PROPOSED.

Mỗi brief riêng dưới Docs/GameDesign/Maps/ có20 mục, phần chưa chốt được đánh rõ. Không có ảnh/layout thật thì chỉ là brief, chưa nghiệm thu level. Sơ đồ giấy được bàn giao trước scene, không tự generate geometry.
