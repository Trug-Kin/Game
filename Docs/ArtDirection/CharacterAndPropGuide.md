# Nhân vật, props và animation

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

anvodangiu giữ model/rig/animation asset; Trug-Kin animation logic; MeDoon33 dialogue timing/presentation. Không đổi nhân vật/đáp án chưa duyệt. Nhân vật gần ưu tiên chân dung/da/tóc/vải/tỷ lệ/tay và cử chỉ; trang phục đúng tuổi/nghề/bối cảnh, có reference hợp pháp.

## Pipeline đầu ra

Character brief canon + reference rights → silhouette/scale/clothing test → model UV/PBR → rig/deformation test → animation → export kiểm lại Unity → prefab dựng tay → dialogue/interaction tích hợp. Source editable và license đi cùng; không mua/cài package tự động. Props có pivot cầm/đặt và collision đơn giản, không thêm dấu vết ngoài contract evidence.

## Animation set và tiêu chí

Idle/Walk/Turn/Talk/LookAt/Sit/Stand/Interact/Hold/Inspect theo nhu cầu scene thực tế, không sản xuất mọi clip cho mọi NPC. Mỗi clip ghi rig/version/root motion policy/loop/contact/event timing và owner. Kiểm foot sliding, đầu gối/tay, contact ghế/vật, clipping áo/tóc, facial/lip timing ở khoảng cách thoại. N2 xác nhận nhịp câu/subtitle; N1 xác nhận state/cancel/transition không kẹt input; N3 sửa asset. Controller/Animator/AudioSource reference dựng Editor.

Acceptance #65–69: cùng rig deformation đúng, export scale/normal/material, không missing bone/texture; animation tự nhiên tại camera chơi; trạng thái đi–dừng–quay–thoại không teleport. Không có nghiệm thu character toàn game trong baseline này.
