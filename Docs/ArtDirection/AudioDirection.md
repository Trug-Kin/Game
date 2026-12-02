# Audio Direction và Cue Sheet

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Owner MeDoon33; N1 trigger/mixer logic, N3 acoustic space/animation contacts. Mục tiêu chân thực và có khoảng lặng, không dùng horror stinger liên tục. Payload audio hiện có chưa tương đương mix thành phẩm; chưa thấy .mixer asset. Chưa tự tạo bằng script.

## Routing và authoring

Đề xuất Mixer Master → Music/Ambience/SFX/Dialogue/UI; dB và mute/volume settings chốt bằng nghe thử, không gán giá trị giả làm nghiệm thu. AudioSource, mixer groups, reverb/zone/curve và reference tạo/gán tay Editor. N1 chỉ logic play/stop/state, N2 chọn cue và mix. Không thêm middleware/package ngoài phạm vi.

| Cue ID mẫu thiết kế | Map/system | Trigger / stop | Spatial / loop | Nội dung cần | Routing / acceptance |
|---|---|---|---|---|---|
| workshop.room | Xưởng | Enter zone / exit | Room bed, loop không click | Gỗ, gió xa, hoạt động có lý do | Ambience; không che dấu cơ cấu |
| workshop.mechanism | Cơ cấu T9 | Thao tác thật / dừng | Source theo bộ phận, one-shot/loop theo state | Căng dây, gỗ, kim loại; không suy diễn ý định | SFX; đồng bộ hình/state, pause đúng |
| evidence.fabric/paper/metal | Inspection | Pick/rotate/place / close | Gần vừa đủ, one-shot | Foley đúng vật liệu, không lặp gây khó chịu | SFX; không grant observation bằng âm mặc định |
| lake.exterior | Hồ/cầu | Enter / exit | Bed có hướng gió/nước/xe phù hợp | Không dùng ambience chợ thay | Ambience; transition không đứt/gấp |
| market.activity | Chợ | Enter / exit | Nhiều lớp vị trí, không crowd noise phẳng | Hoạt động có reference/license | Ambience; thoại/subtitle rõ |
| dialogue.npc | NPC | Topic line / skip/cancel | Vị trí gần, attenuation hợp lý | Voice nếu khả thi, subtitle luôn rõ | Dialogue; không music lấn lời |
| ui.page/focus | Journal/phone | Action / close | 2D nhẹ, one-shot | Lật giấy/chạm phù hợp | UI; keyboard/mouse cùng phản hồi |

Đây là cue specification, không báo đã có file audio. Mỗi cue thực tế phải thêm path/source/license/team/public rights, format/channels/sample rate/loop bounds/loudness, variation/cooldown, distance curve, owner, dependency, test status. Có thể field-record hợp pháp, không thu giọng/người thật thiếu quyền.

## Kiểm nghe

Nghe indoor/outdoor/chuyển cảnh, gần/xa/quay đầu, dialogue với ambience/music, pause/modal/skip và volume extremes. Spatial có khoảng cách/hướng, reverb/occlusion chỉ nếu có ích và perf cho phép. Footstep theo surface, sync contact animation; không every action phát cùng cue. Review tai nghe và loa có hardware ghi lại; không tuyên bố chuẩn loudness khi chưa đo. Music tiết chế theo nhịp điều tra và cảm xúc, có silence. Tài nguyên chưa rõ license không ship.
