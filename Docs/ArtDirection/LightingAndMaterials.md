# Lighting và vật liệu URP

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Owner anvodangiu. Chỉ dùng pipeline/package hiện có. Mỗi map có phiếu mood/time/weather/exposure/contrast/palette/light sources/material response. Thiết lập light/volume/probe/material trực tiếp Editor, không runtime builder.

| Vật liệu | Kiểm thực tế | Cần tránh |
|---|---|---|
| Gỗ | Thớ theo cấu tạo, endgrain, roughness mòn tại điểm chạm | Normal quá sâu, scale thớ sai |
| Kim loại | Metallic hợp lý, roughness và cạnh mòn có lý do | Mọi kim loại như chrome |
| Kính | Độ dày/phản xạ đủ gợi vật liệu, không phá nhìn vật chứng | Trong suốt giả hoặc alpha quá nặng |
| Vải/giấy | Fiber/dệt, roughness cao phù hợp, chữ/mép rách đọc được | Texture tô đáp án, sparkle gây mất feature |
| Bê tông/gạch/đá/đất/sơn | Kích thước hạt/mạch/ẩm/mòn đúng nơi | Tile lặp rõ, noise/decal ngẫu nhiên |
| Cây/nhựa | Response khác nhau, silhouette và độ dày | Cùng shader look phẳng mọi bề mặt |

PBR BaseColor/Normal/Metallic/Smoothness/AO khi phù hợp shader hiện có; kiểm sRGB/linear đúng loại map. Không bake ánh sáng giả vào BaseColor làm sai feature. Reuse material/atlas khi có lợi, không mất chi tiết vật chứng.
Ánh sáng: nguồn tự nhiên/practical có lý do; diffuse/indirect tạo chiều sâu; ánh cận bảo toàn mép vải/dấu giày/vòng bụi/chữ. Kiểm bóng/probe/reflection và bake thủ công khi hợp scene; đo trước sau. Không lạm bloom/vignette/chromatic/fog/color grade; game trinh thám vẫn có vùng sáng rõ. Accessibility reduced effects theo #111, không tự đổi settings toàn project.

Acceptance: cùng camera và exposure có ảnh trước/sau, feature đủ đọc không clipping; không shadow leak/flicker/missing shader; perf đo có hardware và quality; owner review art riêng với technical PASS.
