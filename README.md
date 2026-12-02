# Trạng thái repository — 03/12/2026

Public đã được chủ duyệt, bao gồm thiết kế/cốt truyện và lịch sử commit. Main hiện mới có Docs/workflow; chưa có Assets/Packages/ProjectSettings nên **chưa phải baseline Unity có thể clone chơi**. Xem Issue#105 và Docs/Production/Handoff.md. Chưa đóng105 khi chưa có game push và clean clone bằng Unity6000.6.2f1/URP.

---

## Quy trình nhóm — baseline 03/12/2026

Project chính thức D:/ConRoi_Game, Unity6000.6.2f1 URP, main duy nhất. Đọc Docs/Production/Handoff.md và Issue#1. Game baseline chưa push; không coi tài liệu/Issue là project clone được. Trug-Kin tích hợp scene/gameplay, MeDoon33 giữ UI/UX/narrative/audio, anvodangiu giữ environment/3D/animation assets. Chỉ một owner chỉnh mỗi scene/prefab và không hai người chỉnh Investigation.

Cấu trúc gameplay cố định phải dựng bằng Unity Editor/Inspector; script chỉ logic. Không builder/YAML/Reflection/SerializedObject để gán cấu trúc/reference. Backup/hash/diff, kiểm Play nguồn thật rồi Edit/reopen/reference. PASS API không thay gameplay, art/Player/nội dung. Main: tree sạch mới pull --ff-only; stage đúng file/meta, commit, kiểm remote rồi push khi đủ rights/dependency; có remote mới bảo toàn local và phối hợp N1, không force/reset/clean/restore/branch phụ.

GDD3.7 là canon; expansion PROPOSED. Không thay grader/schema/ID, reviewed/fallChainReviewed, SaveLoad đĩa hay ending gate. Public history/asset rights/LFS còn blocker; chủ tự quyết visibility, không tự mua quota/bypass WDAC. NEXT UP: N1#105/#2/#13; N2#4/#9/#7; N3#12/#10/#33.


# CON RỐI

Game điều tra, giải đố một người chơi góc nhìn thứ nhất, bối cảnh Đà Lạt. Mỗi tư thế là một ký tự; mỗi con rối giữ một phần sự thật.

Unity **6000.6.2f1**, **URP**, mục tiêu PC. Đang chuẩn hóa cấu trúc sản xuất, chưa game hoàn chỉnh. Các nhóm đầu đã qua native và 30/15/4/16; nhóm nhãn cuối native/UI đang BLOCKED do đọc ack chẩn đoán lỗi JSON. Ending chưa nghiệm thu nội dung; SaveLoad đĩa khóa.

Clone duy nhất `git clone --single-branch --branch main https://github.com/Trug-Kin/Game.git`, branch main khi baseline đã push. Trạng thái thực xem [Handoff](Docs/Production/Handoff.md); remote có thể chưa có game vì gate rights/tests. UnityHub mở đúng version, chờ import/compile rồi mở scene hiện tại `Assets/_Game/Scenes/Investigation.unity`, không menu dựng tự động/SaveLoad.

Scene và T4/T5 hiện ở Assets/_Game; các hệ thống khác còn migration. Đích Assets/_Game (sản phẩm), Assets/Tests (kiểm), ThirdParty (nguồn hợp lệ). Legacy giữ khi dependency chưa chuyển; xem [Migration](Docs/Technical/AssetMigrationPlan.md), [Unity guide](Docs/Technical/UnityProjectGuide.md), [Known issues](Docs/Technical/KnownIssues.md), [How to play](Docs/UserGuide/HowToPlay.md). Docs/GameDesign chứa spoiler, chờ quyền công khai.

| Người | Vai trò |
|---|---|
| Trug-Kin | Technical Lead & Gameplay Programmer |
| MeDoon33 | UI/UX, Narrative & Audio Designer |
| anvodangiu | Environment & 3D Artist |

Một branch, một chủ sửa file/scene. Đọc CONTRIBUTING và TeamRoles trước nhận Issue. Chưa quyết định license, không suy quyền phân phối asset.

Hướng dẫn hiện hành: [DevelopmentGuide](Docs/Technical/DevelopmentGuide.md), [NamingMigration](Docs/Technical/NamingMigration.md). Baseline game chưa push; chưa đủ điều kiện cho nhóm bắt đầu gameplay từ clone.

Báo cáo chi tiết: [NormalizationReport](Docs/Production/NormalizationReport.md).
