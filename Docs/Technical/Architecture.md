## Hiện trạng kiến trúc 03/12/2026

Functional slices: T4/T5 logic trong _Game/Scripts/Minigames/Runtime; adapter điều phối T9/T10/claims qua serialized view binding. Các view vẫn UNITY_EDITOR; FullCaseSandboxPanel.DrawPreviewUI/Visual là đường gameplay legacy. PreviewLocalPlay.Boot composition managed không phải production runtime cuối. Đừng đổi tên Bootstrap rồi giữ hành vi. #2/#13/#15/#74 chốt runtime boundary theo lát; component/Inspector hợp đồng rõ, không framework tổng thể trước nhu cầu. Namespace92 chờ dependency nhỏ và kiểm engine; không thay grader/schema.


---

# Lịch sử trước checkpoint (không dùng thay trạng thái hiện hành)

# Kiến trúc thực tế

> Trạng thái mới 29/11: các nhóm Investigation/Core/presentation đã kiểm; nhóm nhãn cuối native/UI BLOCKED vì đọc ack chẩn đoán lỗi JSON, chưa rõ nguyên nhân; namespace world runtime chưa áp dụng. Xem CurrentStatus/Handoff/NamingMigration. Các kết quả cũ bên dưới chỉ đúng phiên/phạm vi.

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Scene baseline Assets/_Game/Scenes/Investigation.unity. GameplaySystems/GameplayConfiguration giữ Data/Catalog, host/controller/camera; GameplaySessionHost/InteractionTarget và FullInvestigationRuntime hỗ trợ interaction/records. T4/T5 MonoBehaviour uGUI gắn tay hiện là PuppetComparison/PhysicalEvidenceComparison trong ConRoi.Minigames; T9 kernel/adapter/bridge namespace ConRoi.Investigation. Chưa coi là architecture production đã chuyển đổi. Assembly inventory tại ProjectInventory.json.

Input E→stable ID/location→inspection/permission→validator→dossier canonical→grader chưa nghiệm thu nội dung. FullCase records và prototype dossier là hai lớp; viewed không phải matched. T9 raw model rồi finite-return validator mới cấp T9.return; T10 notes không nằm grade signature. Save serializer RAM/ProfileStore có sẵn, đĩa KHÓA.

T4/T5 host/context bọc UNITY_EDITOR, Windows build PASS; chạy Player BLOCKED. Đích: Hierarchy/Prefab giữ cấu trúc, Inspector giữ cấu hình/reference, component chức năng; typed source→validator→registry tách khỏi Editor host trước bỏ adapter. Không coi đổi tên Runtime folder là player-ready.

Debt: IMGUI phone/journal/T9/T10, builder Editor cũ, test hardcoded paths, catalog clip, checkpoint dependency. Không chạy builder hoặc xóa theo tên. Giữ kernel/grader/serializer/API/schema; migration theo nhóm nhỏ sau baseline, GUID/caller/reference/UnityEvent/asmdef/Resources/reflection audit.

Migration 29/11 chỉ hoàn tất nhóm T4/T5, scene và một phần presentation. GameplaySessionHost/Runtime, InvestigationPresentationAdapter, live binding vẫn có dependency Editor/IMGUI/reflection. F01 #2 → F02 #13 → F03 #18 phải chốt typed boundary; không dùng rename để giả đã chuyển architecture runtime. T6–T8 khóa trong lượt này.
