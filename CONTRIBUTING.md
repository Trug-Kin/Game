## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

### 1. Script Unity

Script chỉ thực hiện logic/chức năng: controller, interaction, minigame, validator, state, data, event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không dùng script tự dựng cấu trúc gameplay cố định.

### 2. Unity Editor thủ công

Thực hiện trực tiếp trong Unity Editor: tạo GameObject/Hierarchy/parent-child/Transform/Prefab; Add/Remove Component, gắn script, Inspector/reference, UnityEvent/Button OnClick; Canvas/Panel/UI; Collider/Rigidbody/Camera/Animator/AudioSource; Lighting/Volume/Material. Reference thiết kế phải được cấu hình trước Play Mode.

### 3. Không được

Không Editor Script dựng gameplay; không dựng toàn Hierarchy/Canvas/UI cố định bằng code; không AddComponent hàng loạt hoặc gán reference thiết kế tự động; không runtime bootstrap dựng cả scene; không sửa YAML, dùng reflection/SerializedObject hoặc tạo tool tạm rồi xóa để né thao tác Editor.

### 4. Ngoại lệ hợp lệ

Đối tượng thực sự phát sinh động trong gameplay, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán không dựng gameplay được phép. Không dùng ngoại lệ để tự tạo sẵn toàn bộ hệ thống.

### 5. Blender

Map/model/asset3D được dựng thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ, xử lý mesh/export tự động. Sau import Unity, bố trí môi trường, scene, gameplay component, Collider, reference và điểm tương tác phải thực hiện thủ công trong Editor; không tự ráp toàn map gameplay bằng script Unity.

### 6. Nghiệm thu

Nhiệm vụ Unity phải có scene/prefab/component được lưu và chỉnh sửa được trong Edit Mode; không cần chạy script dựng scene để tiếp tục. Kiểm Play, sau thoát Play, missing script/broken reference và lưu bằng chứng đúng phạm vi. Issue tài liệu/audio/Blender chỉ áp dụng phần liên quan, không bắt bằng chứng Unity nếu công việc không dùng Unity. Không báo PASS vượt bằng chứng.

Main duy nhất; giữ ownership, không nhiều người sửa cùng scene/prefab, tree sạch mới pull --ff-only. Kiểm Unity/diff/meta rồi commit/push main và ghi SHA Issue. Không force/reset bỏ công việc. GDD3.7 canon;D/ending chưa nghiệm thu,không đổi reviewed/fallChainReviewed/rubric/schema/observation IDs hoặc bật SaveLoad profile đĩa.

---

## Quy trình nhóm — baseline 03/12/2026

Project chính thức D:/ConRoi_Game, Unity6000.6.2f1 URP, main duy nhất. Đọc Docs/Production/Handoff.md và Issue#1. Game baseline chưa push; không coi tài liệu/Issue là project clone được. Trug-Kin tích hợp scene/gameplay, MeDoon33 giữ UI/UX/narrative/audio, anvodangiu giữ environment/3D/animation assets. Chỉ một owner chỉnh mỗi scene/prefab và không hai người chỉnh Investigation.

Cấu trúc gameplay cố định phải dựng bằng Unity Editor/Inspector; script chỉ logic. Không builder/YAML/Reflection/SerializedObject để gán cấu trúc/reference. Backup/hash/diff, kiểm Play nguồn thật rồi Edit/reopen/reference. PASS API không thay gameplay, art/Player/nội dung. Main: tree sạch mới pull --ff-only; stage đúng file/meta, commit, kiểm remote rồi push khi đủ rights/dependency; có remote mới bảo toàn local và phối hợp N1, không force/reset/clean/restore/branch phụ.

GDD3.7 là canon; expansion PROPOSED. Không thay grader/schema/ID, reviewed/fallChainReviewed, SaveLoad đĩa hay ending gate. Public history/asset rights/LFS còn blocker; chủ tự quyết visibility, không tự mua quota/bypass WDAC. NEXT UP: N1#105/#2/#13; N2#4/#9/#7; N3#12/#10/#33.


# Đóng góp CON RỐI

## Quy trình authoring bắt buộc — 30/11/2026

Áp dụng cho cả ba thành viên. Dựng và sửa Hierarchy/GameObject/Transform/prefab/component/Collider/Camera/Light/Canvas/uGUI/UnityEvent bằng chuột và bàn phím trong Unity Editor. Reference thiết kế phải được gán trong Inspector. Script chức năng chỉ điều khiển input, state, data, validator, event, UI/audio/animation đã author và chuyển cảnh. Không dùng bootstrap, YAML, reflection hoặc SerializedObject để tự dựng/gán cấu trúc thay Editor. Không dùng GameObject.Find hoặc AddComponent để che thiếu cấu hình; báo lỗi rõ. Không tạo IMGUI gameplay mới.

API Instantiate/Destroy/SetParent không tự là vi phạm: đối tượng động thật sự hoặc visual clone có lifecycle rõ phải giải thích mục đích; không dùng để dựng toàn bộ gameplay cố định. Test fixture/chẩn đoán phải biệt lập, Editor test assembly riêng; không dùng fixture làm bằng chứng gameplay tự nhiên. Công cụ Editor được giữ IMGUI nếu không tham gia luồng người chơi. Builder lịch sử không được dùng như workflow production.

Mỗi nhóm nhỏ: đọc dependency → backup/hash → script chức năng và compile/Console → author cấu trúc/ref/event trực tiếp trong Editor → lưu scene/prefab → kiểm Inspector/reference/override/layer/tag/world position → Play tự nhiên → thoát Play kiểm lại → hồi quy mới theo phạm vi. Chỉ bỏ đường tự dựng cũ khi đường mới tương đương, không chạy hai đường cùng lúc. Không Clear Console, đổi filter để che lỗi, xóa Library/cache, sửa timestamp hàng loạt hoặc tắt chính sách Windows.

DoD bắt buộc có ảnh Hierarchy/Inspector trước/sau, danh sách GO/component tạo/gắn, field kéo thả và UnityEvent, diff source/scene, nonce và kết quả mới, kiểm sau thoát Play. Có sẵn trong Edit Mode chưa chứng minh provenance thủ công; GameObject count không chứng minh uGUI nếu vẫn dùng IMGUI. Đọc Docs/Technical/ManualAuthoringAudit.md và DiagnosticTransportReview.md.

Trug-Kin tích hợp/scene chung; MeDoon33 UI/UX/narrative/audio, không grader; anvodangiu environment/3D, không gameplay logic hoặc vị trí vật chứng có nghĩa điều tra. Không hai người cùng sửa một scene/prefab. Giữ P0–P4 và NEXT UP #2→#13→#18; #4/#7/#9; #10/#12/#33 (#33 chờ #13). Chỉ main; status → pull --ff-only khi sạch → đúng ownership → test → diff → commit → kiểm remote → push → Issue/SHA. Bảo toàn local nếu xung đột, phối hợp N1; không force/reset/clean/restore.

Ending chưa nghiệm thu nội dung; reviewed/fallChainReviewed không bật; T10 chỉ ghi chú, T9 tám tình huống; IO-OPEN-01 OPEN; không Save/Load profile đĩa, không phát triển T6–T8. GDD v3.7 là căn cứ duy nhất. Không đổi ProjectSettings/package/URP.

| Người | GitHub | Vai trò | Ownership |
|---|---|---|---|
| 1 | Trug-Kin | Technical Lead & Gameplay Programmer | Gameplay/contracts/scripts/tests/catalog/scene tích hợp, review và tích hợp cuối |
| 2 | MeDoon33 | UI/UX, Narrative & Audio Designer | UI prefab/nội dung/font-icon hợp lệ/Audio-Mixer/UserGuide |
| 3 | anvodangiu | Environment & 3D Artist | Art/Materials/Animations/prefab art/scene môi trường/visual |

Phân công này thay mọi phân công cũ. N2 không sửa grader/validator/gameplay chung; N3 không đổi tình tiết/vị trí evidence ý nghĩa/điều kiện gameplay. Một file/scene/prefab và meta chỉ một chủ sửa tại một thời điểm. N1 sở hữu duy nhất scene tích hợp, nhận prefab từ N2/N3. Chuyển lock phải ghi Issue/file/người giao-nhận/thời gian/commit.

Repo duy nhất https://github.com/Trug-Kin/Game; branch mặc định main đã xác minh repo trống, không branch phụ/PR. Không force push/reset/clean/restore/viết lại history, không đổi remote/git của nguồn linked worktree.

1. Đọc Issue và ownership, nhận lock file, kiểm git status.
2. Tree sạch mới git pull --ff-only origin main. Không ff được thì giữ local, N1 điều phối, không reset/ghi đè scene.
3. Sửa đúng scope; asset move/rename Project window, meta/GUID đi cùng.
4. Compile/Console, hồi quy mới và native UI theo TestingGuide.
5. Review diff, stage đúng file, kiểm secret/rights/cache; commit có ý nghĩa.
6. Kiểm origin/branch/remote tip rồi push main bình thường sau gate.
7. Ghi SHA/evidence/giới hạn vào Issue, bàn giao output cho dependency.

Convention feat(gameplay/ui/audio/narrative/environment/art), fix(interaction), refactor(core), docs(design/production), test(investigation). Không commit Library/Temp/Logs/Obj/UserSettings/Profiles/cache/backup/LocalPreviewEvidence/secret. Không tự license. Quyền dùng asset trong build không đồng nghĩa quyền phát hành source. LFS đã cài nhưng quota/quyền chưa xác minh; không push file vượt giới hạn hoặc thiếu dependency. Spoiler chờ quyết định công khai.

Đọc DefinitionOfDone/TestingGuide/IntegrationGuide. Script chỉ chức năng/test; dựng và gán scene/UI qua Editor, không YAML/reflection lách. Kết thúc Edit Mode/scene sạch, giữ log lịch sử và ghi giới hạn. Không bật reviewed/fallChainReviewed hoặc sửa grader/schema/API để test đạt.


## Checkpoint authoring 02/12/2026

T5 persistent events và T10 uGUI đã kiểm; đây không phải manual compliance toàn project. Mọi thành viên tiếp tục author Hierarchy/component/reference/UnityEvent bằng Unity Editor; script chỉ chức năng, không builder/YAML/reflection wiring. Đọc Docs/Technical/ManualGameplayConversion_20261202.md cho phạm vi, evidence, backup và NEXT UP. Giữ main,104 Issue và ownership hiện có; không nhận fixture là gameplay thật.
