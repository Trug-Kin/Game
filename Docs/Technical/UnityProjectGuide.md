# Hướng dẫn Unity

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Clone repo duy nhất https://github.com/Trug-Kin/Game bằng git clone --single-branch; branch main. Remote chưa chắc đã có baseline, xem Handoff. Mở D:/ConRoi_Game qua Hub đúng6000.6.2f1, URP theo Packages/ProjectSettings giữ nguyên. Không nâng package hoặc sửa settings để bỏ warning.

Sau compile mở Assets/_Game/Scenes/Investigation.unity bằng Project window. Không mở checkpoint làm entry hoặc bấm menu tự dựng. Player/GameplaySystems/UI/World giữ refs; chọn object kiểm component/reference/Overrides/layer trước-sau. evidence.r12 root layer0 baseline, chi tiết R12 legacy layer30; không áp layer30 toàn cây.

Tạo minigame: N1 component với serialized fields; N2 Canvas/Panel/Button dựng Editor và gán refs/UnityEvent; N3 prefab nguồn thật có feature/provenance. N1 nối validator→bridge. Không script dựng scene/UI/AddComponent/reference hoặc YAML. Đổi tên asset/class đồng bộ bằng nhóm dependency nhỏ, file asset move/rename Project window giữ meta/GUID; không rename schema/field chỉ để đẹp.

Địa điểm: chốt scope§4, scene môi trường có owner riêng, dựng tay collision/spawn/tuyến. N1 tích hợp scene chung, không tự dịch vật chứng ý nghĩa. Tên English PascalCase, namespace chức năng; T/R/P/observation IDs giữ nguyên. _Game chỉ tạo folder khi có asset thật đủ điều kiện chuyển.

T4/T5: `Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs` và `PhysicalEvidenceComparison.cs`, namespace `ConRoi.Minigames`; không đổi serialized field. Canvas hiện là `UI/GameCanvas`. Chẩn đoán build ở Tools/CON ROI/Build Windows verification; output Builds/Verification, không vào Git. Không coi build thành công là gameplay Player đạt.
