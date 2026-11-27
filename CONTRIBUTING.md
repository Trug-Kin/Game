# Đóng góp CON RỐI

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
