# CON RỐI

Game điều tra, giải đố một người chơi góc nhìn thứ nhất, bối cảnh Đà Lạt. Mỗi tư thế là một ký tự; mỗi con rối giữ một phần sự thật.

Unity **6000.6.2f1**, **URP**, mục tiêu PC. Đang chuyển từ preview sang sản xuất, chưa game hoàn chỉnh. T4/T5 greybox đã kiểm tự nhiên mới sau migration; API/RAM/UI mới đạt 30/15/4/16. Ending TEST ONLY; SaveLoad đĩa khóa.

Clone duy nhất `git clone --single-branch https://github.com/Trug-Kin/Game.git`, branch main khi baseline đã push. Trạng thái thực xem [Handoff](Docs/Production/Handoff.md); remote có thể chưa có game vì gate rights/tests. UnityHub mở đúng version, chờ import/compile rồi mở scene hiện tại `Assets/_Game/Scenes/Investigation.unity`, không menu dựng tự động/SaveLoad.

Scene và T4/T5 hiện ở Assets/_Game; các hệ thống khác còn migration. Đích Assets/_Game (sản phẩm), Assets/Tests (kiểm), ThirdParty (nguồn hợp lệ). Legacy giữ khi dependency chưa chuyển; xem [Migration](Docs/Technical/AssetMigrationPlan.md), [Unity guide](Docs/Technical/UnityProjectGuide.md), [Known issues](Docs/Technical/KnownIssues.md), [How to play](Docs/UserGuide/HowToPlay.md). Docs/GameDesign chứa spoiler, chờ quyền công khai.

| Người | Vai trò |
|---|---|
| Trug-Kin | Technical Lead & Gameplay Programmer |
| MeDoon33 | UI/UX, Narrative & Audio Designer |
| anvodangiu | Environment & 3D Artist |

Một branch, một chủ sửa file/scene. Đọc CONTRIBUTING và TeamRoles trước nhận Issue. Chưa quyết định license, không suy quyền phân phối asset.
