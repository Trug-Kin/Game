# Dependency và điểm tích hợp

Cập nhật 03/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

| Chặng | Điều kiện trước | Công việc song song | Điểm tích hợp / người nhận |
|---|---|---|---|
| M0 baseline | #105 đã có gamepush/LFS/cloneEditorPASS;assetngoàiscopegiữlocal; #34/#74 runtime là Known Issue, không hard gate M0 | N2 #4/#9, N3 #10/#12; N1 #2 | N1 commit/push+clone; không sửa scene chung khi chưa lock |
| Contract | #2 sơ đồ runtime → #13 component → #18 data; #33 asset chốt với #13 | N2 #7 flow; N3 #17 art bible/#33 bản nháp | N1 nhận prefab/model/cue và gán Inspector |
| Xưởng | #75 T4/T5; #79 nguồn T9; #84 catalog | N2 #27/#29/#32; N3 #55–64 | #85 tích hợp loop; không dùng mock/fixture mở gate |
| Nghiệm thu xưởng | Flow và vật chứng đủ nguồn | #96 người mới; #49–53 UX; #95 đo perf | Cả ba; chủ duyệt chuỗi D/nội dung |
| Toàn game | #71/#72 investigation, #82 dialogue, #83 transition | N2 #36–48; N3 #65–69/#86–93 | Từng map/prefab có contract, không chờ toàn map mới test |
| Mở rộng | Proposal được chủ duyệt nội dung/phạm vi | Prototype giấy, không build hệ thống hàng loạt | Layer3/4 chưa thành bắt buộc chỉ vì có Issue |
| Release | Runtime, quyền phân phối, QA/perf và Player hợp lệ | #97–103 polish có đo | #104; build khác Player; không vượt WDAC |

## Quy tắc dependency

Dependency trên Issue là đầu ra phải chốt trước tích hợp. Audit/reference/wireframe/draft có thể bắt đầu trước; không gắn blocked cho mọi tài liệu. #33 có thể soạn scale/pivot/UV sớm nhưng field/ID cuối chờ #13. #73 DEFERRED chờ quyền riêng; không kéo toàn bộ M0 theo SaveLoad. Ending content không chặn commit local tài liệu trung thực nhưng không được bật gate.

Main duy nhất; tree sạch mới pull --ff-only; xác nhận ownership/lock trước sửa, stage đúng file và meta, kiểm diff/secret/license, commit, kiểm remote rồi push khi đủ quyền. Có remote mới thì bảo toàn thay đổi và phối hợp Trug-Kin; không reset/clean/restore/force/branch phụ. Chỉ Trug-Kin tích hợp Investigation; MeDoon33 giữ UI/audio/narrative, anvodangiu giữ môi trường/model/material/animation.
