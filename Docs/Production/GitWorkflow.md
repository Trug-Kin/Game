# Git một branch

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Repo duy nhất https://github.com/Trug-Kin/Game; branch mặc định main đã xác minh repo trống, không branch phụ/PR. Không force push/reset/clean/restore/viết lại history, không đổi remote/git của nguồn linked worktree.

1. Đọc Issue và ownership, nhận lock file, kiểm git status.
2. Tree sạch mới git pull --ff-only origin main. Không ff được thì giữ local, N1 điều phối, không reset/ghi đè scene.
3. Sửa đúng scope; asset move/rename Project window, meta/GUID đi cùng.
4. Compile/Console, hồi quy mới và native UI theo TestingGuide.
5. Review diff, stage đúng file, kiểm secret/rights/cache; commit có ý nghĩa.
6. Kiểm origin/branch/remote tip rồi push main bình thường sau gate.
7. Ghi SHA/evidence/giới hạn vào Issue, bàn giao output cho dependency.

Convention feat(gameplay/ui/audio/narrative/environment/art), fix(interaction), refactor(core), docs(design/production), test(investigation). Không commit Library/Temp/Logs/Obj/UserSettings/Profiles/cache/backup/LocalPreviewEvidence/secret. Không tự license. Quyền dùng asset trong build không đồng nghĩa quyền phát hành source. LFS đã cài nhưng quota/quyền chưa xác minh; không push file vượt giới hạn hoặc thiếu dependency. Spoiler chờ quyết định công khai.
