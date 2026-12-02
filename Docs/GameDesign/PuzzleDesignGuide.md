# Quy trình thiết kế câu đố có căn cứ

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

## Phiếu thiết kế bắt buộc

Ghi câu hỏi người chơi cần giải; nguồn vật lý/lời khai; đặc điểm có thể quan sát; kết luận được phép và giới hạn không thể suy; thao tác; trạng thái thiếu/sai/đúng; ID observation hiện hành; owner validator/UI/art/audio; dependency; reset/cancel/RAM; acceptance người mới. Không thay rubric/schema để đáp ứng puzzle đề xuất.

## Trình tự sản xuất

1. MeDoon33 viết mục đích và chuỗi căn cứ, Trug-Kin đối chiếu validator/canon; anvodangiu xác định feature phải thể hiện bằng hình thật.
2. Prototype giấy: người chưa biết đáp án chỉ được tài liệu/ảnh dự kiến trong game. Ghi quan sát và suy luận của họ, không giảng trước.
3. Chốt feature: không chỉ màu, không tên file/label lộ đáp án, không đặt texture dấu vết ngẫu nhiên. Có so sánh sai hợp lý nhưng không dữ liệu giả ép kết luận.
4. Dựng đối tượng/panel/reference tay trong Editor. Chỉ viết logic state/validator/input. Không fixture thay gameplay.
5. Kiểm missing source, sai, thiếu, đúng, lặp, mở lại, disable/enable, modal/pause/Esc, RAM; observation không sớm/trùng. Dùng nonce mới khi chạm logic chung.
6. Playtest không biết đáp án; ghi thời gian/kẹt/hint/hiểu nhầm và chỉnh affordance, không tự bỏ điều kiện chứng cứ.

## Ràng buộc nội dung

T9 đúng tám tình huống; T10 chỉ ghi chú. Giữ T5.fabric/T5.shoe/R03R12/T9.return. Không suy ý định/thời điểm nhả chốt; sai động cơ/người gửi thư không dẫn tới bắt về cái chết. Không clip=true, không23/108 để mở gate, không bật reviewed/fallChainReviewed. D/ending chưa nghiệm thu. Hint theo phương pháp; người chơi được kết luận chưa đủ chứng minh.

## Bàn giao

Một phiếu puzzle + nguồn tham chiếu hợp pháp, scene/prefab có owner, feature close-up, observation mapping, cue list, test receipt và phần chưa kiểm. Chất lượng art chỉ đạt nếu người chơi phân biệt được dấu vết ở cỡ hiển thị dự kiến.
