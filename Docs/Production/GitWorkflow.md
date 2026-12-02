## Main-only workflow hiện hành

Main duy nhất; tree sạch mới pull --ff-only; xác nhận ownership/lock trước sửa, stage đúng file và meta, kiểm diff/secret/license, commit, kiểm remote rồi push khi đủ quyền. Có remote mới thì bảo toàn thay đổi và phối hợp Trug-Kin; không reset/clean/restore/force/branch phụ. Chỉ Trug-Kin tích hợp Investigation; MeDoon33 giữ UI/audio/narrative, anvodangiu giữ môi trường/model/material/animation.

M0 chỉ phát hành baseline phát triển khi có Unity compile/play, dependency/meta/rights rõ, KnownIssues trung thực và remote/clone kiểm. Không đòi full game release. Bốn commit lịch sử hiện chứa spoiler; sửa file hiện tại không xóa lịch sử. Không tự visibility/rewrite để vượt chặn.


---

# Lịch sử trước checkpoint (không dùng thay trạng thái hiện hành)

# Git một branch

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Repo duy nhất https://github.com/Trug-Kin/Game; branch mặc định main đã xác minh repo trống, không branch phụ/PR. Không force push/reset/clean/restore/viết lại history, không đổi remote/git của nguồn linked worktree.

1. Đọc Issue và ownership, nhận lock file, kiểm git status.
2. Tree sạch mới git pull --ff-only origin main. Không ff được thì giữ local, N1 điều phối, không reset/ghi đè scene.
3. Sửa đúng scope; asset move/rename Project window, meta/GUID đi cùng.
4. Compile/Console, hồi quy mới và native UI theo TestingGuide.
5. Review diff, stage đúng file, kiểm secret/rights/cache; commit có ý nghĩa.
6. Kiểm origin/branch/remote tip rồi push main bình thường sau gate.
7. Ghi SHA/evidence/giới hạn vào Issue, bàn giao output cho dependency.

Convention feat(gameplay/ui/audio/narrative/environment/art), fix(interaction), refactor(core), docs(design/production), test(investigation). Không commit Library/Temp/Logs/Obj/UserSettings/Profiles/cache/backup/LocalPreviewEvidence/secret. Không tự license. Quyền dùng asset trong build không đồng nghĩa quyền phát hành source. LFS đã cài nhưng quota/quyền chưa xác minh; không push file vượt giới hạn hoặc thiếu dependency. Spoiler chờ quyết định công khai.

29/11: remote kiểm vẫn Public/trống, chưa baseline game. LFS 3.5.1 có sẵn; 17 file ≥50MiB tổng 1.311.873.224 byte, 4 file >100MiB. Billing 404 nên quota chưa biết. Danh sách chính xác nội bộ ở LocalPreviewEvidence/ProductionMigration_20261127/lfs-file-requirements.csv. Không tự track/upload hoặc bỏ dependency khi chưa đủ quyền. Một commit tài liệu local không đồng nghĩa game đã push.
