# Ownership ba thành viên

## Ownership thực tế cho lát sản xuất #2/#3/#13 — 03/12/2026

Gameplay đã được chủ duyệt tiếp tục; ghi nhận tạm dừng trong các checkpoint cũ bên dưới chỉ là lịch sử. Nền branch `b1f6f84`, main `7b62b28`. Mỗi dòng bao gồm `.meta` tương ứng; danh sách path đã kiểm có thật, không tự cấp quyền sửa cả cây mixed.

| File / scene / prefab thật | Owner chính | Phối hợp / tích hợp / điều kiện bàn giao |
|---|---|---|
| `Assets/_Game/Scenes/Investigation.unity` | Trug-Kin | N2/N3 gửi yêu cầu và prefab/metadata qua Issue/PR; chỉ N1 sửa scene, kéo reference và kiểm nhập liệu. Không hai người giữ scene cùng lúc |
| `_Game/Scripts/Gameplay/GameplaySessionHost.cs`, `InteractionTarget.cs`; `_Game/Scripts/Minigames/Runtime/PuppetComparison.cs`, `PhysicalEvidenceComparison.cs` (đều dưới Assets) | Trug-Kin | N2 dùng action/event theo IntegrationGuide, N3 cấp nguồn/art; không tự sửa validator |
| `Assets/_Game/Scripts/Investigation/Runtime/InvestigationSessionBinding.cs`, `InvestigationPresentationAdapter.cs`; ba controller `Assets/_Game/Scripts/UI/HypothesisBoardUI.cs`, `MechanismBoardUI.cs`, `ConclusionPanelUI.cs` | Trug-Kin | N2 sửa trình bày theo contract, yêu cầu API mới vào #13, không chỉnh data/grader |
| Hierarchy `UI/GameCanvas/T4_Panel`, `T5_Panel`, `T9_MechanismBoard`, `T10_HypothesisBoard`, `Claims_Dossier` **trong Investigation** | Trug-Kin giữ file scene; MeDoon33 sở hữu thiết kế/naming UI | N2 giao view bằng prefab độc lập sau khi đăng ký đường dẫn; N1 author tích hợp. Folder **Assets/_Game/UI/Prefabs** đã tạo tay trong Project Window và giao MeDoon33 (README/meta có thật); chưa có prefab gameplay mới, không giả đã tích hợp |
| `Docs/ArtDirection/UIUXGuide.md`, `AudioDirection.md`; `Assets/ConRoiGame/Audio` | MeDoon33 | #4/#9 độc lập, #7 sau draft4; chỉ gói/file cụ thể ghi trong Issue, không thêm cue/clip chưa rõ quyền |
| `Assets/PreviewLocal/Feedback07/Mau_fabric_TEST_ONLY.prefab`, `Mau_coat_TEST_ONLY.prefab` | anvodangiu | #33/#57: art/mesh/PBR/scale; N1 giữ InteractionTarget/ID và scene reference; rename theo Issue, không làm trong lát N1 |
| `Assets/PreviewLocal/Feedback07/Mau_shoe_TEST_ONLY.prefab`, `Mau_shoecontrol_TEST_ONLY.prefab` | anvodangiu | #33/#58: bảo toàn dấu mòn/khuyết/vân, nguồn/collider và ID do N1 duyệt |
| `Assets/PreviewLocal/Areas03/Khu_homestay.prefab`, `Khu_garden.prefab`, `Khu_station.prefab`, `Khu_theatre.prefab` | anvodangiu | Nhận từng prefab+meta theo Issue môi trường, không dời chứng cứ/spawn trong Investigation; N1 tích hợp, N2 đề xuất ambience |
| `Docs/ArtDirection/AssetRequirements.md`, VisualDirection/EnvironmentGuide/PhotorealisticArtBible | anvodangiu | N1 đọc/nhận art contract, không viết lại. Draft PR117 #98 chỉ sửa AssetRequirements; không trùng code/scene N1 |
| Architecture/IntegrationGuide/Handoff/NextUp và phần ownership của tài liệu chung | Trug-Kin điều phối | Owner gửi yêu cầu hẹp theo Issue, người đang lock tích hợp; tránh sửa đồng thời cùng file |

### Lock đang thực hành và receipt

Lock thật đã đăng ở #2/#3/#13: N1 giữ nhóm code/scene trên từ b1f6f84, mục tiêu typed runtime bridge T4/T5 và contract. Backup/hash 24 file/meta trước nhóm; scene author trực tiếp Editor (gán GameplayHost, đổi root PuppetComparison), không script/YAML dựng cấu trúc. N1 nhận tài liệu art `ca31f58` #33 và giữ nguyên, cùng năm commit N3 trong lịch sử main/branch. Đây là receipt **N3 tài liệu → N1 sử dụng**, không phải xác nhận N2/N3 đã thử prefab mới.

Bàn giao view/asset: (1) Issue ghi path + owner đang giữ + SHA nền + phạm vi + người nhận + điều kiện trả lock; (2) người khác gửi yêu cầu thay vì sửa cùng file; (3) commit/PR chứa file+meta, mapping/GUID và receipt test; (4) N1 kiểm phiên bản tích hợp, ghi SHA và kết quả vào Issue; (5) người nhận xác nhận đúng artifact rồi chuyển lock. Nếu cần sửa scene khi đang lock, chờ N1 chuyển quyền rõ, không dùng SmartMerge làm lý do sửa song song.

Thực hành/receipt #3 đã xác minh: N1 nhận nguyên AssetRequirements từ N3 commit ca31f58 (file trên main không đổi), dùng vào IntegrationGuide, giữ cả5commit N3 và scene N1 độc quyền; PR117 N3 sửa AssetRequirements trong khi PR113 N1 sửa nhóm code/scene/docs khác, hai danh sách path không trùng. PR113 merge f339985, hậu kiểm main T4→registry→UI→note PASS, GUID/fileID/Button giữ nguyên. N1 là người nhận xác nhận artifact/version; receipt local ownership-practice-receipt.json. Đây là bài kiểm nhận artifact/lock/không ghi đè thật, đủ phạm vi #3. **Setup/walkthrough prefab trên máy N2/N3 chưa được kiểm**, không giả đã chạy; đó là receipt cho nhiệm vụ sản phẩm tương ứng và #14 setup, không đặt thêm điều kiện máy thành viên để khóa ownership protocol. #3 được đóng sau PR tài liệu receipt này. Không chặn #4/#9/draft#7, #10/#98 độc lập.


## Checkpoint trước phiên sản xuất (giữ lịch sử)


## Technical Lead merge control — quy định hiện hành

Trug-Kin là người duy nhất merge main; được tự merge PR của mình sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần người khác Approve. PR MeDoon33/anvodangiu cần Trug-Kin review/Approve và merge. Không ai push trực tiếp main; Quality Gate không bypass. Review/Update gate chỉ miễn cho admin đã xác minh, chế độ For pull requests only; không force/delete/rewrite. Các ghi nhận review #114 trước đây là lịch sử, không phải yêu cầu mọi PR hiện tại cần người khác Approve.

#14 còn PARTIAL nếu setup máy thành viên chưa xác nhận, nhưng không chặn tiếp tục gameplay ở lượt được giao riêng. Lượt cấu hình này vẫn dừng gameplay, #113 giữ Draft. Naming/ownership/Unity thủ công và ngoại lệ Blender không đổi.

## Chuyển Git workflow — 03/12/2026

[PR #114](https://github.com/Trug-Kin/Game/pull/114), merge1236e945, đã đưa branch theo Issue/PR và cấu hình nền tảng vào main; approval của anvodangiu ở #114 được giữ làm bằng chứng lịch sử. Quyền review/merge hiện hành đã được thay bằng ba Ruleset Technical Lead nêu trên; required check Lightweight checks vẫn bắt buộc, Quality Gate không bypass. Xem [GitWorkflow](GitWorkflow.md) và [#14](https://github.com/Trug-Kin/Game/issues/14).

Gameplay đang tạm dừng. Năm file WIP #2/#13 đã được backup/hash và commit trên `feature/2-runtime-contract`, [Draft PR #113](https://github.com/Trug-Kin/Game/pull/113); không merge khi chưa nghiệm thu. Remote main ca31f584a9a16c73dbe7bb9dd4cb7800a309ee99 giữ nguyên năm commit của anvodangiu. Các ghi chú “hai file core chưa commit” bên dưới phản ánh thời điểm tổ chức Issue trước chuyển đổi, không phải trạng thái WIP hiện tại.

Giữ assignment, Execution Order, milestone, dependency, trạng thái Issue, naming và ownership. Unity cấu trúc cố định vẫn author thủ công; Blender Python/procedural/Geometry Nodes/AI được phép. Trug-Kin chỉ tiếp tục gameplay khi được phép; MeDoon33 dùng branch #4/#9, anvodangiu dùng branch theo công việc mới; không push trực tiếp main hoặc clone lại.

| Owner | Được sửa khi nhận lock | Không tự sửa |
|---|---|---|
| Trug-Kin — Người1 | Assets/_Game/Scripts; Assets/Scripts; Assets/Tests; logic trong Assets/PreviewLocal; Assets/ConRoi/Modules/Gameplay; scene Assets/_Game/Scenes/Investigation.unity; Docs/Technical và Docs/Production | Không làm toàn bộ UI/art/audio; không sửa nguồn gốc, schema/rubric/ID hoặc package/pipeline |
| MeDoon33 — Người2 | UI prefab/visual sau khi chốt folder mới trong#3; Assets/ConRoiGame/Audio; Docs/ArtDirection/UIUXGuide.md, AudioDirection.md; Docs/GameDesign nội dung được duyệt; Docs/UserGuide | Không đổi validator/logic gameplay, ProjectSettings, scene Investigation; prefab UI production chưa tách đầy đủ không được giả có path |
| anvodangiu — Người3 | Gói asset được giao trong Assets/Art; prefab art thật trong Assets/PreviewLocal/ArtPass02, Feedback07, Areas03 và gói môi trường được ghi trên Issue; Docs/ArtDirection trừ UI/audio; source Blender local thuộc phạm vi được giao | Không đổi observation/evidence ID, vị trí vật chứng có nghĩa điều tra, scene chung hoặc validator |

Không cấp quyền sửa toàn bộ thư mục mixed chỉ từ bảng này: Issue phải ghi path/file/prefab cụ thể trước nhận lock. File và .meta cùng owner. N1 là người duy nhất sửa/tích hợp Investigation; scene ConRoi_Chinh và scene checkpoint là asset khác, không tự xóa/đổi tên. Scene môi trường riêng mới phải có người sở hữu và scope trước tạo, không bịa path đã có.

N2 đổi tên UI/audio và nhãn; N3 đổi tên model/material/prefab/animation; N1 đổi field/callback/namespace và reference tích hợp. Không đẩy mọi rename cho#16. ProjectSettings/Packages không sửa ngoài quyền riêng; N1 điều phối. Tài liệu chung N1 giữ lock đợt tổ chức này; sau push owner tương ứng nhận phần của mình.

## Lock và bàn giao

Ghi Issue, owner, file+meta/scene/prefab, mục đích, SHA bắt đầu, người nhận và thời điểm chuyển lock. Chỉ một người sửa một file/prefab/scene tại một thời điểm. Người khác gửi yêu cầu, không sửa trực tiếp cùng file. N2/N3 giao prefab/art/cue; N1 kéo reference, nối UnityEvent và kiểm trong scene. Đầu ra kèm mapping tên cũ→mới, dependency, kiểm và giới hạn, commit SHA. Đọc [GitWorkflow](GitWorkflow.md) và [NamingConvention](../Technical/NamingConvention.md).

Năm file WIP thuộc Trug-Kin đã commit/push trên feature/2-runtime-contract, Draft PR #113 chưa merge. Không ghi đè hoặc commit lẫn tài liệu; vẫn cần nghiệm thu runtime/gameplay.

## NEXT UP

Đọc [NEXT UP hiện hành](NextUp.md), không giao lại ledger12/guide11/ArtBible17 đã nghiệm thu. Ownership và lock ở trên giữ nguyên.
