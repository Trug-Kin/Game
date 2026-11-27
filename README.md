# CON RỐI

Game điều tra, giải đố một người chơi góc nhìn thứ nhất, bối cảnh Đà Lạt. Mỗi tư thế là một ký tự; mỗi con rối giữ một phần sự thật.

Unity **6000.6.2f1**, **URP**, mục tiêu PC. Đang chuyển từ preview sang sản xuất, chưa game hoàn chỉnh. T4/T5 greybox và T9/T10 có kiểm lịch sử, bản mới kiểm riêng. Ending TEST ONLY; SaveLoad đĩa khóa.

Clone duy nhất `git clone --single-branch https://github.com/Trug-Kin/Game.git`, branch main khi baseline đã push. Trạng thái thực xem [Handoff](Docs/Production/Handoff.md); remote có thể chưa có game vì gate rights/tests. UnityHub mở đúng version, chờ import/compile rồi mở scene hiện tại `Assets/PreviewLocal/CON_ROI_PREVIEW_LOCAL.unity`, không menu dựng tự động/SaveLoad.

Đích Assets/_Game (sản phẩm), Assets/Tests (kiểm), ThirdParty (nguồn hợp lệ). Legacy giữ khi dependency chưa chuyển; xem [Migration](Docs/Technical/AssetMigrationPlan.md), [Unity guide](Docs/Technical/UnityProjectGuide.md), [Known issues](Docs/Technical/KnownIssues.md), [How to play](Docs/UserGuide/HowToPlay.md). Docs/GameDesign chứa spoiler, chờ quyền công khai.

| Người | Vai trò |
|---|---|
| Trug-Kin | Technical Lead & Gameplay Programmer |
| MeDoon33 | UI/UX, Narrative & Audio Designer |
| anvodangiu | Environment & 3D Artist |

Một branch, một chủ sửa file/scene. Đọc CONTRIBUTING và TeamRoles trước nhận Issue. Chưa quyết định license, không suy quyền phân phối asset.
