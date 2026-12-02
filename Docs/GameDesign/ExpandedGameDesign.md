# Định hướng điều tra mở rộng

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

**PROPOSED: chưa duyệt nội dung hoặc triển khai mở rộng.** Mục tiêu first-person detective adventure PC: quan sát–đặt câu hỏi–tìm căn cứ–đối chiếu–giữ hoặc bác giả thuyết–kết luận/ghi chưa đủ chứng minh. Không chỉ tới điểm E và chọn đáp án. Tư liệu v3.7 vẫn là căn cứ hiện hành; không sửa lời giải/cốt truyện trong lượt baseline.

## Bốn layer

1. CORE: hoàn thiện nguồn chứng cứ, minigame hiện hành, route/thoại/xưởng và kết luận có căn cứ.
2. QUALITY: nâng quan sát vật thể, art/lighting/audio/UI/accessibility/perf; không thêm fact để làm puzzle dễ.
3. EXPANDED GAMEPLAY: chọn evidence links/timeline/hints/revisit sau prototype giấy, không mặc định triển khai mọi hệ thống.
4. FUTURE CONTENT: một pitch nhân vật/địa điểm/tuyến tùy chọn, duyệt nội dung và cost trước sản xuất.

| Hệ thống | Mục tiêu/giá trị | Liên hệ canon | Kỹ thuật/cơ chế | Asset/UI/audio | Owner | Dependency | Chi phí tương đối | Rủi ro | Ưu tiên/layer | Acceptance |
|---|---|---|---|---|---|---|---|---|---|
| Observation / physical inspection | Quan sát xoay/zoom/đối chiếu hình thái thay vì đọc lời giải | Chỉ mô tả chi tiết có thể thấy; không tự nối thành tội | Inspection component + authored camera/anchors; input→pose→recognized feature qua validator hiện hành | Model cận, mesh/material có dấu vết thật; comparison uGUI, foley cầm/giấy | Trug-Kin; N3 evidence, N2 UI/audio | #71 #24 #57 #58 | Vừa–lớn | Mất đọc dấu vết/đưa đáp án vào texture | P1 Layer2 | Người mới phân biệt feature, không màu duy nhất; không observation sớm |
| Evidence connection | Người chơi giải thích liên hệ giữa hai nguồn và phát hiện mâu thuẫn | Mọi edge có nguồn; không thay grader/case answer | Data link tạm trong session, ghi giả thuyết riêng; UI không tự kéo tới đáp án | Card/board UI, icon certainty, SFX nhẹ; không cần map mới | Trug-Kin + MeDoon33 | #72 #26 | Vừa | Nối dây vô nghĩa/ép đúng đáp án | P3 Layer3 | Playtest giấy giải thích được lý do edge và căn cứ |
| Timeline reconstruction | Phân biệt sự kiện xác minh với thứ tự giả định | Không bịa giờ hoặc thời điểm nhả chốt | Event records có provenance và certainty; thao tác sắp xếp không sửa fact | Timeline uGUI, tài liệu nguồn, cue thao tác | Trug-Kin + MeDoon33 | #72 #26 | Vừa | Suy diễn thời điểm quá chứng cứ | P3 Layer3 | Hai thứ tự chưa chứng minh được hiển thị là giả thuyết |
| Dialogue investigation | Hỏi lại theo chứng cứ đã biết và đối chiếu lời khai | Nói dối/biểu cảm không tự chứng minh phạm tội | Topic eligibility đọc facts hiện có; output testimony; cancel/return không grant | Thoại/subtitle/timing, close NPC rig, spatial voice nếu có license | MeDoon33 + Trug-Kin | #82 #36–41 | Lớn | Nổ số nhánh thoại/voice | P1 Layer1–2 | Không lộ topic chưa khám; transcript quay lại căn cứ |
| Journal / hint | Nhớ câu hỏi chưa giải, trợ giúp theo phương pháp | Journal không tự điền đáp án; hint chỉ dữ liệu đã khám | Session view, hint tiers objective/region/source/method; không IO đĩa | Readable paper/phone UI, font Việt, cue trang | MeDoon33 + Trug-Kin | #26 #7 | Vừa | Hint làm mất suy luận | P2/P3 Layer2–3 | Người mới tự chọn cấp hint; mức thấp không spoiler |
| Environmental puzzles / exploration | Đọc vị trí/dấu vết/cơ cấu gắn nghề rối và không gian | Không thêm khóa số vô nghĩa hoặc dấu vết giả | Interactable contract cho trạng thái quan sát, authored trigger; giữ validator | Prop rõ công dụng, collision/route, ambience/foley theo vật liệu | Cả ba | #13 #33 #55 #85 | Vừa–lớn | Map trống/chi phí asset/trace ngẫu nhiên | P1/P2 Layer1–2 | Mỗi tương tác trả lời câu hỏi điều tra hoặc đời sống có mục đích |
| Revisit / player choice | Thứ tự điều tra linh hoạt, quay lại có câu hỏi mới | Chọn chưa đủ chứng minh được phép; không ending tùy tiện | Eligibility theo discovered evidence; event/cancel không mất RAM | Một route ngắn, thoại mới có lý do, UI đánh dấu chưa đọc | Trug-Kin + MeDoon33 | #82 #83 | Vừa–lớn | Backtracking/softlock/nhánh quá nhiều | P3 Layer3 | Không bắt đi lại nếu không có thông tin mới; evidence nhất quán |
| Optional future location/content | Mở chiều sâu đời sống/địa phương qua một địa điểm nhỏ | Nội dung tách pitch, chưa là canon | Scope feasibility trước code; không đổi answer chain | Reference hợp pháp, map bounded, NPC/doc/cue riêng | MeDoon33 + anvodangiu | #8 #10 #11 | Lớn | Scope creep/mâu thuẫn văn hóa/quyền ảnh | P4 Layer4 | Chủ duyệt pitch, budget, evidence impact trước blockout |

## Quyết định sản xuất

Lát đầu: xưởng, một vật chứng vải và một đôi giày đủ quan sát; cùng flow inquiry–compare–journal. Chỉ mở proposal sau khi kiểm người mới và xác định vấn đề cần giải quyết. Mỗi pitch chấm giá trị điều tra, chi phí ba vai trò, dependency, mâu thuẫn canon, testability; ưu tiên giá trị cao/cost thấp. Không thêm framework lớn hoặc map rộng để thay chất lượng nội dung.

## Tham khảo và giới hạn nguồn

Các tựa user đưa: The Vanishing of Ethan Carter, The Painscreek Killings, Sherlock Holmes Chapter One, Nobody Wants to Die, Return of the Obra Dinn, The Case of the Golden Idol, L.A. Noire, Firewatch. Đây là danh mục để nhóm nghiên cứu nguyên tắc, không phải nguồn asset/code/story/puzzle. Lượt fetch nguồn ngoài gặp DNS, bằng chứng design-research-sources.json đánh NOT VERIFIED; tài liệu này là đề xuất thiết kế của nhóm, không khẳng định đã kiểm mô tả tính năng từ các studio. Khi bổ sung nguồn: lưu URL/chủ sở hữu/ngày truy cập/trích ý/nguyên tắc áp dụng, không sao chép tài nguyên.
