# Asset và hợp đồng bàn giao

Owner anvodangiu; N2 cung cấp nhu cầu presentation/audio; N1 chốt contract dữ liệu.

| Bộ | Asset | Gate đọc được |
|---|---|---|
| T4 | R-03/R-12/thẻ/dây/nhãn | Mã và điểm gắn nhất quán, không clip |
| T5 vải | Mảnh/áo/mẫu gần giống | Mép/chỉ/dệt; ít nhất hai khác biệt |
| T5 giày | Giày/dấu/mẫu gần giống | Mòn/gót; không định danh tuyệt đối |
| T6 | Trượt/giày/đinh/bụi | Lớp riêng, giao/đè đúng |
| T7 | Ba hộp/vòng bụi/đinh | Đế/mòn/bẩn đúng nguồn |
| T8 | Thẻ/nút dở/dụng cụ/dây/sơ đồ | Bước cần hai tay, tầm với |
| T9 | Rig/bản sao/nguồn khám | Bụi M, dấu D, chốt/lò xo/sổ riêng |
| Mật thư |26pose/giấy/sổ | Pose ID dùng chung, ngắt từ đúng |
| Map | Xưởng trước, map cũ sau | Theo Locations, không mở rộng thành phố |
| Audio/font | WAV/font/icon | Quyền public source rõ |

Manifest mỗi asset ghi owner, editable/export, GUID, dependency, license và phạm vi công khai, scale/pivot/axes, UV/material channels/collider/LOD, ảnh cận và test prefab. Quyền dùng asset mua trong build không đồng nghĩa phân phối source. File>100MiB và LFS quota chưa rõ: BLOCKED push. Không bỏ dependency chỉ để push nhẹ.
