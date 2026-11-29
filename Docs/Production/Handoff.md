# Bàn giao migration CON RỐI — 29/11/2026

Chưa hoàn tất toàn bộ chuyển đổi project. **Push baseline game BLOCKED; nhóm chưa được bắt đầu sửa gameplay từ clone.** GDD v3.7, Unity 6000.6.2f1/URP, chỉ main. Lịch sử trước lượt này đã backup, không viết lại GDD.

## Project và mapping thực tế

Nguồn đối chứng `C:/ConRoi_PREVIEW_LOCAL_20261111`; bản chính thức `D:/ConRoi_Game`; repo duy nhất https://github.com/Trug-Kin/Game. Nguồn linked worktree với D:/ConRoi được giữ nguyên. Không sửa Assets/Packages/ProjectSettings/Git nguồn.

| Cũ | Mới thực tế |
|---|---|
| Assets/PreviewLocal/CON_ROI_PREVIEW_LOCAL.unity | Assets/_Game/Scenes/Investigation.unity |
| Assets/PreviewLocal/Investigation37/Runtime/PreviewT4RepairMatch37.cs | Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs |
| Assets/PreviewLocal/Investigation37/Runtime/PreviewT5PhysicalMatch37.cs | Assets/_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs |
| ConRoi.PreviewLocal.Investigation37 | ConRoi.Minigames, MovedFrom cho hai type |
| Gameplay | GameplaySystems |
| T5_PhysicalMatch | PhysicalEvidenceComparison |
| Canvas_PREVIEW_1920x1080 | GameCanvas |
| TestOnly warning | DevelopmentNotice |

Folder/asset/file rename bằng Project Window; tên GameObject/text/active bằng Inspector. MonoScript/scene/meta GUID nguyên. Bốn caller path cập nhật: PreviewLocalEditor, PreviewLocalWorkshopVisualChecks, PreviewFunctionalMechanismTests, MechTestEditModeTests trong bản chính thức. Không đổi assert/API/schema/serialized field.

Hierarchy đang có World, GameplaySystems, Player, UI/GameCanvas, Ending, PhysicalEvidenceComparison. Scene chứa nhiều khu, không giả đã tách Workshop. Diff trước UI chỉ 3 trường tên; nhóm UI chỉ 6 document (tên/text/active), giữ toàn bộ fileID/reference/Transform/layer/tag/geometry khác. Save/Load/Debug sidebar inactive qua Inspector; các nút IMGUI RAM ở bàn cơ cấu vẫn là debt, chưa thay thành prefab uGUI.

Đã chuẩn hóa một phần nhãn CON RỐI/T4/T5/T9/T10. Không gọi đã rà hết Main Menu/Phone/Ending; các view và tên legacy còn coupling Editor/IMGUI/reflection. Prototype37Mechanism/API/kernel/serializer giữ nguyên; FullCaseHost/session partial và adapter cần typed contract trước migration tiếp. Theo #2/#13/#18, không xóa legacy vì tên xấu. Chưa tạo MainMenu/Workshop/UI prefab giả để đủ danh sách.

## Kiểm thử đúng bản

Sau mỗi nhóm T4/T5 → scene/Hierarchy → UI đều có compile/Console, kiểm GUID/reference và lượt mới. Lượt cuối API/RAM ở `LocalPreviewEvidence/ProductionBaseline/4835b87ff6dc4aca83df1f4848c05942`: T9 30/30, B4 TEST ONLY 15/15, RAM 4/4, UI16/16 (nonce `ui29_6d902ba0d6ac44f48d959e7e6a4e690c`).

T4 tự nhiên: tiếp cận R-03 và R-12, E; thiếu/sai không ghi; đúng ghi đúng 1 R03R12; đóng/mở và ghi lại không trùng. T5: quan sát fabric/shoeprint, chọn/xoay/phóng/đặt; thiếu/sai/thiếu nguồn không ghi; gặp Khải thật, xin mẫu từ Phương qua hội thoại, đi Homestay thật tới giày/áo; T5.shoe và T5.fabric độc lập, không cấp sớm/trùng; W trong modal không di chuyển. Script route chỉ gửi OS input và đọc snapshot, không fixture/teleport/state writes. Bằng chứng `ui-migration-native-result.json` và ui29_*.

T9.return: chọn tình huống/thả dây/tua/Ghi bằng UI, chỉ ghi sau hồi hữu hạn, repeat giữ một ID. T10 ba mark giữ nguyên gradeInputSignature/claims/observationRecords/reviewed/ending; fixture UI16 chạy sau native và không dùng làm native proof. Điện thoại/gamepad/toàn vòng xưởng chưa có nghiệm thu mới đầy đủ; không PASS toàn game. T6–T8 không phát triển. IO-OPEN-01 OPEN, không SaveLoad đĩa, reviewed/fallChainReviewed false, ending TEST ONLY.

## Windows Player

Build `PASS`; báo cáo `LocalPreviewEvidence/WindowsBuild/613fa9d106964c2e84c3490a39438c80/result.json`. Result: `Succeeded`, errors=0, warnings=31. Output `D:\ConRoi_Game\Builds\Verification\613fa9d106964c2e84c3490a39438c80\ConRoi.exe`, không vào Git. Guard lần đầu từ chối trước BuildPipeline do path chưa normalize; đã giữ lỗi, sửa một phép so sánh và compile mới. Không sửa ProjectSettings/Packages/Build Profile để ép build. Chạy Player `BLOCKED`; chi tiết `Windows Start-Process: An Application Control policy has blocked this file. Player did not start; no bypass or policy change attempted.`. Build PASS nếu có chỉ là tạo executable, không chứng minh vòng gameplay Player hoạt động.

## Console và bảo toàn

Đối chiếu nội dung 173 compiler unique khớp 173 lịch sử, 0 unmatched; 327 unique cảnh báo MainObjectName/filename là import asset cũ, không cộng thành counter. Nguồn 2 lỗi/179 cảnh báo giữ nguyên; bản độc lập phiên cũ 0/471, phiên 29/11 có counter thay theo phạm vi compile. CDP telemetry/CancellationTokenSource được giữ trong log môi trường, Unknown … missing INCONCLUSIVE. Lỗi guard build mới và lỗi build/runtime (nếu có) tách khỏi lỗi nguồn. Không Clear/filter Console.

Hash nguồn 125/1097/MechTest23/profiles73 nguyên theo ngoại lệ scene T5 đã ghi. 30 file Packages/ProjectSettings bản chính thức nguyên. Kiểm reference cuối và Console xem final-verification.json. Không coi cảnh báo đếm giảm là đã sửa lỗi.

## GitHub, LFS, quyền phát hành

GET xác minh 104 Issue, không tạo thêm/đóng/xóa; assign Trug-Kin30/MeDoon33=38/anvodangiu=36, pending0. 5 mốc P0–P4; NEXT UP và dependency ở NextUp.md; Roadmap [#1](https://github.com/Trug-Kin/Game/issues/1) đã cập nhật migration nhưng không đóng F01. Remote kiểm vẫn Public, branch mặc định main, chưa có branch/commit remote. Local HEAD trước bàn giao b7c00b5b794a7903a5de7bd279bd887d582d39d8; SHA cuối ghi trong biên nhận bên dưới/evidence, không suy đã push.

LFS 3.5.1 đã có, chưa track/upload. 17 file ≥50MiB tổng **1.311.873.224 byte**, danh sách/hash trong `lfs-file-requirements.csv`. 4 file vượt 100MiB:

- Assets/Art/Environment/JourneyV48/ExportPolicyR20/RouteSurfaces.fbx — 134.137.164 byte.
- Assets/Art/Environment/LakeGateMarketV33/RouteSurfaces.fbx — 132.534.684 byte.
- Assets/Art/Environment/JourneyV48/MarketGroundR95/M95_P0921_BoundR95.asset — 125.837.867 byte.
- Assets/Art/Environment/JourneyV48/MarketGroundR95/M95_P0083_BoundR95.asset — 112.313.044 byte.

Billing usage/shared-storage đều 404; quota **chưa xác định**, không kết luận hết quota, không mua. Asset classification từng file/nguồn/byte tại `asset-rights-classification.csv`; kiểm kê ban đầu A3/C5931, chưa xác lập B/D. C nghĩa chưa đủ chứng từ, không phải kết luận vi phạm. Di chuyển/đổi tên không tạo quyền mới; xem delta migration để đối chiếu đường dẫn. Build/diagnostic mới thuộc source tự viết, không làm thay đổi quyền art. Không public spoiler khi chưa duyệt; repo Private nếu chủ tự đổi cho phép docs nội bộ nhưng không tự cấp asset rights. Secret pattern scan không thấy tên file khớp, không thay xác minh license/privacy. Không bỏ dependency để push thiếu game, không đổi visibility/license/history.

## NEXT UP và cách bắt đầu

Repo clone sau khi baseline thực sự có: `git clone --single-branch --branch main https://github.com/Trug-Kin/Game.git`; hiện chưa đủ game trên remote. Mở Unity 6000.6.2f1 và scene Investigation, không menu builder cũ.

| Thành viên | Đọc trước / NEXT UP | Ownership và bàn giao |
|---|---|---|
| Trug-Kin | Handoff, Architecture, IntegrationGuide, SystemConversionPlan, KnownIssues; [#2](https://github.com/Trug-Kin/Game/issues/2) → [#13](https://github.com/Trug-Kin/Game/issues/13) → [#18](https://github.com/Trug-Kin/Game/issues/18) | Giữ scene tích hợp, Scripts/Tests; giao typed interaction/component/data/event contract cho N2/N3; sau đó mới T6–T9/catalog ở lượt được mở |
| MeDoon33 | UIUXGuide, AudioDirection, Gameplay, TeamRoles; [#4](https://github.com/Trug-Kin/Game/issues/4), [#7](https://github.com/Trug-Kin/Game/issues/7), [#9](https://github.com/Trug-Kin/Game/issues/9) | Style/wireframe/audio direction làm song song; chưa có UI prefab production tách riêng để mở; xem UI/GameCanvas chỉ đọc, nhận #13/#18 rồi giao prefab dựng tay/ref/event cho N1, nhận feature/provenance từ N3; không grader/validator |
| anvodangiu | VisualDirection, AssetRequirements, EnvironmentGuide, Locations, TeamRoles; [#10](https://github.com/Trug-Kin/Game/issues/10), [#12](https://github.com/Trug-Kin/Game/issues/12), [#33](https://github.com/Trug-Kin/Game/issues/33) | Visual/inventory/rights độc lập; xem World/Xưởng, chưa có scene Workshop tách riêng; #33 chờ #13; giao asset/meta/feature/license/ảnh cho N1/N2, không dịch evidence ý nghĩa hoặc sửa gameplay |

P0 baseline/contracts/rights → P1 vertical slice xưởng → P2 game/map còn lại → P3 polish → P4 nghiệm thu. Mỗi người tối đa 3 NEXT UP; task đang chờ dependency không tự mở. Không 3 người cùng sửa scene/prefab. Git: status → pull --ff-only khi sạch → ownership/kiểm thử/diff → stage đúng file/commit → kiểm remote → push main → ghi Issue/SHA. Có xung đột giữ local, phối hợp N1, không reset/force.

## Backup, diff, hoàn tác và việc của chủ

Tất cả bằng chứng riêng dưới `LocalPreviewEvidence/ProductionMigration_20261127`, không push raw: minigame-migration-before/after, scene-migration-before, scene-inspector-audit/diff, ui-text-migration/diff, source-locks, settings-packages-unchanged, warning CSV, native/UI/Issue/LFS/rights manifests, backup docs. Diff scene lớn được kiểm theo từng fileID, chỉ đọc YAML; không sửa YAML. Guide preview và Docs D:/ConRoi/Docs cập nhật có backup/hash, không xóa lịch sử.

Hoàn tác: về Edit Mode; kiểm hash backup; dùng Project Window chuyển scene/file/folder ngược mapping và giữ meta; phục hồi đúng bytes C# caller/class từ backup trong cùng nhóm, không mix nửa nhóm; với thay đổi Inspector dùng backup scene đã xác minh khi đóng scene hiện hành, mở lại Unity và compile/reference/native regression. Nếu có lỗi IO giữ state/file/log, không thử lại. Không git reset/clean/restore hoặc đụng .git chung nguồn.

Chủ dự án: sao lưu thủ công toàn worktree; tự quyết Public/Private; xác nhận quyền chia sẻ từng nguồn asset và chi phí/quota LFS nếu cần; review hình/âm thanh, Alt-Tab khi cần, tổ chức người chưa biết đáp án, review chuỗi D/rubric và duyệt phạm vi mới. Không nhận đã làm thay các việc này. Chuẩn hóa module còn lại, Phone/full flow và Player runtime boundary chưa hoàn tất; chưa tuyên bố dự án production-ready.

Chuỗi vận hành D chưa duyệt đủ (gate chốt hỏng gián đoạn INCONCLUSIVE); ending là TEST ONLY; preview không dùng làm bằng chứng nội dung.

## Bổ sung kiểm cuối sau build

Console cuối snapshot 0 lỗi/31 cảnh báo/4 log sau quá trình build; trước build guard từng tạo một lỗi mới, vẫn giữ nguyên Unity log và ảnh Console làm bằng chứng. Không thao tác Clear hoặc đổi filter; không dùng counter cuối để nói lỗi lịch sử biến mất hay đã sửa. Build có cảnh báo pre-baked collision disabled trên 378 mesh được Mesh Collider tham chiếu; không tự đổi import/collider/settings, chưa kiểm va chạm Player do hệ điều hành chặn thực thi.

R12_Rig và R12_Body hiện layer0; bốn chi tiết R12_suspension_head/left/right và R12_repair_string giữ layer30. Đã xem Inspector hai phạm vi và đối chiếu serialized diff, không áp layer30 toàn cây. Kết thúc Editor Edit Mode, scene sạch, missingScripts/brokenReferences rỗng trong validation cuối; không mở rộng kết luận sang Player.

Kiểm byte cuối phát hiện Unity build đổi CRLF → LF của GraphicsSettings.asset; nội dung cấu hình giống hoàn toàn. Đã giữ bản sau build, xác minh baseline hash cc10d8f2f5f23b941ed9c7c6d5b1adab124c31ad3357d9ee87d48518bbb07586 rồi phục hồi đúng bytes từ backup. Không thay giá trị setting/pipeline. Bằng chứng graphics-settings-byte-restore.json; lần kiểm cuối đầu tiên bị assertion chặn trước khi gửi inbox, kết quả được giữ, lượt xác minh sau phục hồi có nonce riêng.
