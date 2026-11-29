# Hợp đồng tích hợp

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Owner Trug-Kin; MeDoon33 review presentation, anvodangiu review geometry. Không người khác tự đổi validator/rubric.

| Biên | Input | Output |
|---|---|---|
| Prefab→interaction | stable ID/location/collider/model/permission | E đúng nguồn, không collect khi spawn |
| UI→validator | Thao tác thật/lựa chọn/nguồn | Typed accepted/rejected; TryCompare.Success không chứng minh đúng |
| Validator→session | Canonical ID đã xác minh+provenance | Dedupe, không cấp khi mở/sai/fixture |
| T9→hồ sơ | Hoàn tất hồi hữu hạn+tự Ghi | T9.return, không Mdust/Dmark/nowedge hiện trường |
| T10→notes | Observation thật+mark | Chỉ ghi chú, không grader |
| Gameplay→audio | Event state+stable ID | Cue/chú thích/tín hiệu hình tương đương |

Asset: editable/FBX/meta/material/texture, scale/pivot/axes/UV/collision/LOD,≥2 feature phân biệt mẫu gần, hồ sơ quyền public source khác quyền dùng trong build, ảnh cận. N3 không đổi feature sau mapping mà không phối hợp validator.
UI: uGUI prefab dựng tay, refs Inspector, focus/tab/cancel/confirm/chọn–đặt keyboard/gamepad; không Find đường Hierarchy để che thiếu cấu hình. Giao prefab+Inspector+UnityEvent/API+data contract cho N1 tích hợp.
Bàn giao Issue gồm output/file/meta/hash/diff/source license/test evidence/giới hạn, SHA sau commit. Một chủ sửa scene/prefab một thời điểm. Không chuyển cả17hệ thống cùng lúc.

Điểm tích hợp hiện hành: scene Investigation do Trug-Kin giữ lock; T4/T5 dùng component mới trong ConRoi.Minigames, GUID/meta không đổi, Host/Context/UnityEvent giữ nguyên. MeDoon33 chỉ giao UI prefab riêng sau contract; anvodangiu giao asset kèm provenance/feature manifest. Chưa có prefab UI production độc lập để tự sửa scene chung.
