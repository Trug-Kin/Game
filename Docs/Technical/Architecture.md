# Kiến trúc thực tế

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Scene baseline Assets/_Game/Scenes/Investigation.unity. GameplaySystems/PreviewLocalConfiguration giữ Data/Catalog, host/controller/camera; FullCasePlayHost/Target và FullInvestigationRuntime hỗ trợ interaction/records. T4/T5 MonoBehaviour uGUI gắn tay hiện là PuppetComparison/PhysicalEvidenceComparison trong ConRoi.Minigames; T9 kernel/adapter/bridge namespace ConRoi.PreviewLocal.Prototype37. Chưa coi là architecture production đã chuyển đổi. Assembly inventory tại ProjectInventory.json.

Input E→stable ID/location→inspection/permission→validator→dossier canonical→grader TEST ONLY. FullCase records và prototype dossier là hai lớp; viewed không phải matched. T9 raw model rồi finite-return validator mới cấp T9.return; T10 notes không nằm grade signature. Save serializer RAM/ProfileStore có sẵn, đĩa KHÓA.

T4/T5 host/context bọc UNITY_EDITOR, Windows build PASS; chạy Player BLOCKED. Đích: Hierarchy/Prefab giữ cấu trúc, Inspector giữ cấu hình/reference, component chức năng; typed source→validator→registry tách khỏi Editor host trước bỏ adapter. Không coi đổi tên Runtime folder là player-ready.

Debt: IMGUI phone/journal/T9/T10, builder Editor cũ, test hardcoded paths, catalog clip, checkpoint dependency. Không chạy builder hoặc xóa theo tên. Giữ kernel/grader/serializer/API/schema; migration theo nhóm nhỏ sau baseline, GUID/caller/reference/UnityEvent/asmdef/Resources/reflection audit.

Migration 29/11 chỉ hoàn tất nhóm T4/T5, scene và một phần presentation. FullCasePlayHost/Runtime, Prototype37PlayAdapter, live binding vẫn có dependency Editor/IMGUI/reflection. F01 #2 → F02 #13 → F03 #18 phải chốt typed boundary; không dùng rename để giả đã chuyển architecture runtime. T6–T8 khóa trong lượt này.
