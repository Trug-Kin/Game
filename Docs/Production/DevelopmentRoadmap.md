# Lộ trình phát triển nhóm ba người

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

| Milestone | Đầu ra | Điều kiện rời milestone | Có thể song song |
|---|---|---|---|
| M0 DEVELOPMENT BASELINE | Repo mở/chạy được, quyền/dependency, ownership, Known Issues | Remote SHA, clone compile/play và meta đầy đủ; không đòi full game | N2 style/audio; N3 reference/license |
| M1 WORKSHOP VERTICAL SLICE | Xưởng điều tra được bằng nguồn thật | Loop khám–đối chiếu–ghi–kết luận có căn cứ, UI/art/audio đọc được, người mới kiểm | Ba người theo contract |
| M2 INVESTIGATION FOUNDATION | Inspection/journal/dialogue/observation tái dùng vừa đủ | Flow runtime trên map thứ hai; không framework lớn trước nhu cầu | M1/M3 cùng lát |
| M3 WORLD AND STORY | Map/NPC/thoại/route theo canon | Mỗi địa điểm có lý do điều tra và đầu ra | Art và narrative sau contract |
| M4 REALISTIC PRESENTATION | Photorealistic URP, evidence cận, audio/UI rõ | Reference hợp pháp, trước/sau, người chơi đọc được, perf đo | Áp dụng từ xưởng, không đợi M3 xong |
| M5 EXPANDED GAMEPLAY | Chọn proposal giá trị nhất | Duyệt nội dung và một lát playtest có kết quả | Có thể kéo timeline/hint sớm nếu core thật sự cần |
| M6 INTEGRATION AND RELEASE | QA, perf, Player, nội dung và quyền phát hành | Chủ nghiệm thu + người mới, ending/chuỗi D và Windows Player hợp lệ | Fix/polish có lock |

Ngắn hạn: M0 và một lát xưởng; trung hạn: M1/M2 cùng map thứ hai; dài hạn: M3–M6. Không ấn ngày khi chưa biết năng lực/phần cứng/cost asset. P0 chặn baseline; P1 core; P2 quality/content cần; P3 mở rộng; P4 tương lai. Priority khác milestone. Không mọi Issue mở rộng đều là cam kết thực hiện.

## NEXT UP

| Thứ tự | Người | Issue | Đầu ra và lý do ưu tiên | Bắt đầu / dependency / người nhận |
|---|---|---|---|---|
| 1 | Trug-Kin | [#105](https://github.com/Trug-Kin/Game/issues/105) [B01] Baseline phát triển: quyền phát hành, dependency và clone acceptance | Quyền phát hành + dependency/clone | Chốt từng blocker; chưa push nếu chưa đủ |
| 2 | Trug-Kin | [#2](https://github.com/Trug-Kin/Game/issues/2) [F01] Kiến trúc chính thức | Ranh giới runtime/Editor | Bản sơ đồ hiện có; không viết framework lớn |
| 3 | Trug-Kin | [#13](https://github.com/Trug-Kin/Game/issues/13) [F02] Component interaction contract | Component contract | Sau bản #2; MeDoon33/anvodangiu đang chờ |
| 4 | MeDoon33 | [#4](https://github.com/Trug-Kin/Game/issues/4) [U01] UI Style Guide | UI Style Guide | Typography/state/màn điều tra mẫu |
| 5 | MeDoon33 | [#9](https://github.com/Trug-Kin/Game/issues/9) [S01] Audio Direction | Audio Direction | Cue/mixer/license; làm song song #4 |
| 6 | MeDoon33 | [#7](https://github.com/Trug-Kin/Game/issues/7) [U04] Wireframe toàn vòng chơi | Wireframe/flow | Sau draft #4; Trug-Kin nhận contract |
| 7 | anvodangiu | [#12](https://github.com/Trug-Kin/Game/issues/12) [A03] Asset inventory và redistribution rights | Asset rights | Nguồn/license/quyền public; baseline đang chờ |
| 8 | anvodangiu | [#10](https://github.com/Trug-Kin/Game/issues/10) [A01] Visual Direction | Photorealistic direction | Reference hợp pháp, tỷ lệ và vật liệu |
| 9 | anvodangiu | [#33](https://github.com/Trug-Kin/Game/issues/33) [A04] Asset contract | Asset contract | Draft song song; chốt với #13 |

## Hợp tác

N1 chốt contract/tích hợp; N2 UI/narrative/audio; N3 environment/3D/animation asset. Tài liệu làm ngay được; gameplay nhóm trên clone chỉ bắt đầu khi M0 đủ. Mỗi lát xưởng phải được cả ba xem/nghe/chơi, không đợi cả thế giới xong.

Main duy nhất; tree sạch mới pull --ff-only; xác nhận ownership/lock trước sửa, stage đúng file và meta, kiểm diff/secret/license, commit, kiểm remote rồi push khi đủ quyền. Có remote mới thì bảo toàn thay đổi và phối hợp Trug-Kin; không reset/clean/restore/force/branch phụ. Chỉ Trug-Kin tích hợp Investigation; MeDoon33 giữ UI/audio/narrative, anvodangiu giữ môi trường/model/material/animation.
