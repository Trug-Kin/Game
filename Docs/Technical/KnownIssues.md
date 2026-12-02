## Kiểm public bổ sung — dữ liệu đường dẫn máy cá nhân

`Assets/Scripts/Editor/ConRoiR29Inventory.cs:10` có đường dẫn người dùng cục bộ được xác minh bằng đọc source. Chưa chỉnh code trong lượt baseline; cần Trug-Kin xử lý dữ liệu máy cá nhân và kiểm lại trước public. Không đăng giá trị đường dẫn vào Issue. Đây là gate privacy riêng với asset license và spoiler history; Issue#105. Không gọi regex secret của48tài liệu là kiểm secret/privacy toàn game.

# Known Issues và technical debt

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

| Mã / phạm vi | Trạng thái / cách tái hiện | Vị trí / hướng xử lý | Issue |
|---|---|---|---|
| BASELINE-PUBLIC | BLOCKED: remote chưa có main/game; lịch sử local chứa chi tiết vụ án | Owner quyết định quyền public history; không tự visibility/rewrite | #105 |
| ASSET-RIGHTS/LFS | BLOCKED:5.473 payload chưa rõ nguồn;17 lớn/4>100MiB; quota chưa rõ | AssetLicenseManifest/LargeAssetManifest; duyệt theo package, không cắt dependency | #12 #105 |
| EDITOR-BOUNDARY | REWORK REQUIRED: gameplay qua UNITY_EDITOR, không chứng minh Player | FullCasePreviewPanel.cs / FullCaseSandboxPanel; PreviewLocalPlay.Boot; tách composition khỏi chức năng theo lát | #2 #15 #74 |
| IMGUI-REMAINING | PARTIAL: inspection/phone/inventory/journal/dialogue/cipher/comparison/pause/travel/ending vẫn legacy | FullCaseSandboxPanel.DrawPreviewUI/Visual; dựng uGUI và fixed viewer tay, parity trước retire | #21 #23–26 #30 #31 #71 |
| CAMERA-VIEWER | REWORK REQUIRED: Visual tạo PreviewRenderUtility camera/light/material, fallback cube | Fixed viewer phải có authored camera/light/reference; clone model động cần giải thích lifecycle | #15 #24 #71 |
| NAMESPACE-NAMING | PARTIAL: namespace92 chưa áp; PreviewLocal/V36R107/TEST_ONLY còn | NamingMigration và inventory mới; dependency nhỏ, GUID/schema giữ | #16 |
| T9-PAGE-ROUTE | INCONCLUSIVE: checkpoint thấy target Page mở sau T10 có thể giữ Session.page T10; sidebar đúng | Reproduce nguồn target thật, so page và observation; chưa sửa khi chưa kiểm lại | #79 #35 |
| UI-FOCUS-ESC | FAIL lượt thao tác claims-native-c sau modal focus rỗng; guard route sau đạt | Giữ failed artifact, reproduce mất focus; không quy thành validator regression | #19 #49 |
| CONSOLE-INSPECTOR | OPEN: tích lũy GameObjectInspector.m_Targets/SerializedObjectNotCreatableException | Không Clear/filter/restart để che; tách khỏi C# compile; đọc log theo timestamp | #34 #74 |
| IMPORT-TIMESTAMP | INCONCLUSIVE sâu:31.469 occurrence/3 message lịch sử, không31.469 lỗi độc lập | InteractionTarget31425,ActorPresentation24,InvestigationRamTests20; targeted3 đã giữ hash; không xóa Library | #34 |
| IO-OPEN-01 | OPEN; SaveLoad đĩa khóa | Không retry/replay/profile IO; chỉ RAM; duyệt riêng trước triển khai | #73 |
| PLAYER-WDAC | BLOCKED theo lịch sử3077/3033,0xc0e90002 | Chủ chọn Player hợp lệ, không disable/bypass Application Control | #74 #104 |
| D-CONTENT/ENDING | BLOCKED nội dung; gate chốt hỏng gián đoạn INCONCLUSIVE | Không bật reviewed/fallChainReviewed hoặc tự grant/chỉnh grader để đạt | #84 #94 #96 |
| AUDIO/PERF/ART | PARTIAL/NOT RUN: chưa mixer; không Player FPS; map chưa photoreal | Cue/rights, reference chuẩn và số đo cùng cảnh/phần cứng trước/sau | #9 #10 #32 #95 |

T4/T5 listener và T9/T10/claims renderer đã xử lý đúng phạm vi, không tiếp tục liệt kê như chưa làm. Các scene phụ chỉ Edit refs; override/prefab toàn project chưa kiểm hết. Build mới NOT RUN; build cũ không phải Player PASS. Source lock/scene cuối theo receipt kết thúc.
