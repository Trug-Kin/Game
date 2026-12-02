## Commit và GitHub thực tế — 03/12/2026

Đã commit local48file tài liệu/workflow theo hai nhóm: `045281e5e127f0c7a9e45b4b3b1fad8979d0fd0d` (production/technical/ownership) và `a702403a1e0a848fd1871ae053ec0d6506dfff22` (design/art/proposals). Commit biên nhận sau đó xem `git log -1`; đây không phải game baseline. Remote main vẫn chưa tồn tại, push chưa thực hiện vì quyền public lịch sử vụ án chưa chốt; asset/LFS/dependency còn gate riêng cho game. Không có Assets/Packages/ProjectSettings trong hai commit. Một số thay đổi/tài liệu có từ trước còn ngoài index; receipt ghi git status, không tự stage toàn project.

GitHub:104cũ cập nhật,8mới#105–112;112open,0closed/duplicate xác nhận. Seven milestonesM0–M6;28labels (tái dùng topic, đổi priority-high/medium thànhp1/p2). Blocked label#73/#84/#105; trạng thái sản phẩm61PARTIAL/41NOT STARTED/7PROPOSED/1DEFERRED/2BLOCKED. Assignment34Trug-Kin/41MeDoon33/37anvodangiu. Đã GET kiểm body/state/owner/labels/milestone đủ112. #84 catalog chặn nguồn thật; #73 SaveLoad DEFERRED, không kéo M0 theo IO; #74 runtime/Player là Known Issue, không đòi hoàn thiện trước baseline Editor.

Tài liệu định hướng có bốn layer và brief20mục cho10zone; chưa phải map thành phẩm. Nghiên cứu web bên ngoài NOT VERIFIED: DNS fetch thất bại, connector search MCP401; không giả nguồn hoặc copy asset/code/puzzle. Chủ cần quyết định Public/Private/public-spoiler, xác minh nguồn/license/LFS, Player hợp lệ, review người mới/hình/âm thanh/chuỗi D/ending và duyệt proposal. Tài liệu/reference/audio draft có thể bắt đầu ngay; gameplay clone chưa sẵn sàng.

## Biên nhận kiểm cuối — 03/12/2026

- API mới T9/B4/RAM30/15/4 PASS: `94ad95407acd4ddfa2c59679d611b1f8`.
- Native T4/T5 PASS: `teamnat-core-native-result-v2.json`; phone nguồn E/lock/close PASS: `teamph-core-phone-result.json`; không phải full phone app acceptance.
- UI16 mới PASS16/16, nonce `mg_93d904893f0b475987b96c18d6e033e4`; Console80errors/201warnings/72logs trước/sau không tăng trong suite. Không gọi Console sạch; lỗi Inspector tích lũy còn OPEN.
- Lần Ctrl+P đầu không thoát Play, assertion FAIL được giữ; sau kiểm trạng thái dùng Esc và Stop qua GUI, không phát lại diagnostic. Mở lại Investigation bằng GUI rồi snapshot mới xác minh **Edit Mode/dirty=false/missing0/broken0 trong scene kiểm**. Prefab override/all-scene runtime ngoài phạm vi NOT RUN.
- Scene SHA256 `2603bf36f1752f2c4e56ef54119b4dd68554e364435103eaf86477a51a1beb94`. Source groups125/1097/23/73, oldProfiles72/settings30 giữ nguyên;30Packages/ProjectSettings không đổi; GDD giữ SHA gốc. Source guide không sửa mới, giữ checkpoint report-only đã có.
- Build mới NOT RUN (không thay code trong lượt baseline; D còn khoảng2,85GiB); Player BLOCKED theo WDAC lịch sử, không launch/bypass. Player release/runtime migration không là hard gate để commit tài liệu hoặc phát hành baseline Editor nếu compile/scene/rights/dependency đạt.
- Game và docs push hiện BLOCKED: Public history chứa nội dung vụ án chưa được chủ duyệt; game thêm rights/LFS/dependency. Không tự visibility/mua quota/branch/rewrite. Local commit tài liệu hợp lệ được phép, SHA cuối theo Git receipt; không giả gọi game đã có remote.
- Backup/hash/diff của45tài liệu và bản amend: `TeamBaseline_20261202/documentation-manifest.json`, `final-amend-manifest.json`; Issue trước/sau và112directGET giữ riêng. Hoàn tác bằng backup đã kiểm SHA từng file, giữ bản mới riêng trước; không reset/clean/restore.


# Bàn giao nhóm

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

## Trạng thái bắt đầu

Project chính thức `D:\ConRoi_Game`, repo https://github.com/Trug-Kin/Game, duy nhất main. Unity6000.6.2f1/URP/PC/first-person/single-player. Scene kiểm `Assets/_Game/Scenes/Investigation.unity`; scene BuildSettings khác, chưa đổi ProjectSettings. Nguồn `C:\ConRoi_PREVIEW_LOCAL_20261111` giữ nguyên; mirror tài liệu `D:\ConRoi\Docs`.
**Game baseline chưa push; chưa thể bắt đầu gameplay từ clone GitHub.** N2/N3 bắt đầu style/reference/audio/license và bản nháp độc lập ngay. Các commit local và remote chính xác ghi trong biên nhận kết thúc; không dùng HEAD cũ làm SHA cuối.

## Phần kế thừa đã thực hiện

T4/T5 persistent events; explicit binding2; camera Player/Eye/Journey6 scene. T9/T10/claims có uGUI author tay, callback/reference Inspector; loại bỏ các renderer tương ứng trong adapter sau parity. Claims mới24 GO/14refs+binding/10events; shared raycast/bounds đã sửa bằng Inspector. Không có prefab mới cho các panel scene-specific. Báo cáo chi tiết ManualGameplayConversion_20261202 và ManualAuthoringAudit.
API30/15/4 mới đạt; T4/T5 natural mới đạt; UI16 checkpoint claims đạt (không gọi là test mới baseline). Phone/scene cuối theo receipt cuối. Scope còn thiếu: phần lớn legacy gameplay IMGUI, viewer camera/light, composition Editor, namespace92, Player, source catalog/chuỗi D/ending. Không hoàn thành toàn diện manual authoring.

## Bắt đầu công việc

1. Đọc CurrentStatus, Issue của mình, TaskDependencies, UnityProjectGuide, manual authoring và KnownIssues.
2. Kiểm quyền phân phối/clone trước nhận asset; chưa tự copy asset chưa rõ quyền sang repo khác.
3. Xác nhận owner/lock, input/output và nơi bàn giao; N2/N3 không sửa Investigation.
4. Backup/hash; thay từng lát; kiểm thực tế, commit đúng file và cập nhật SHA khi được phép.

| Thứ tự | Người | Issue | Đầu ra và lý do ưu tiên | Bắt đầu / dependency / người nhận |
|---|---|---|---|---|
| 1 | Trug-Kin | [#105](https://github.com/Trug-Kin/Game/issues/105) [B01] Baseline phát triển: quyền phát hành, dependency và clone acceptance | Quyền phát hành + dependency/clone | Chốt từng blocker; chưa push nếu chưa đủ |
| 2 | Trug-Kin | [#2](https://github.com/Trug-Kin/Game/issues/2) [F01] Kiến trúc chính thức | Ranh giới runtime/Editor | Bản sơ đồ hiện có; không viết framework lớn |
| 3 | Trug-Kin | [#13](https://github.com/Trug-Kin/Game/issues/13) [F02] Component interaction contract | Component contract | Sau bản #2; MeDoon33/anvodangiu đang chờ |
| 4 | MeDoon33 | [#4](https://github.com/Trug-Kin/Game/issues/4) [U01] UI Style Guide | UI Style Guide | Typography/state/màn điều tra mẫu |
| 5 | MeDoon33 | [#9](https://github.com/Trug-Kin/Game/issues/9) [S01] Audio Direction | Audio Direction | Cue/mixer/license; làm song song #4 |
| 6 | MeDoon33 | [#7](https://github.com/Trug-Kin/Game/issues/7) [U04] Wireframe toàn vòng chơi | Wireframe/flow | Sau draft #4; Trug-Kin nhận contract |
| 7 | anvodangiu | [#12](https://github.com/Trug-Kin/Game/issues/12) [A03] Asset inventory và redistribution rights | Asset rights | Nguồn/license/quyền public; baseline đang chờ |
| 8 | anvodangiu | [#10](https://github.com/Trug-Kin/Game/issues/10) [A01] Visual Direction | Photorealistic direction | Reference hợp pháp, tỷ lệ và vật liệu |
| 9 | anvodangiu | [#33](https://github.com/Trug-Kin/Game/issues/33) [A04] Asset contract | Asset contract | Draft song song; chốt với #13 |

## Việc cần chủ dự án

Quyết định Public/Private tự thực hiện hoặc duyệt công khai lịch sử tài liệu đã có nội dung vụ án; việc che file hiện tại không xóa spoiler trong bốn commit. Cung cấp nguồn/receipt/quyền chia sẻ và public của từng nhóm asset; xác nhận17 file lớn và quota LFS, không mua tự động. Giải phóng dung lượng theo quyết định của chủ (không xóa cache hàng loạt); cấp phương án Player hợp lệ theo WDAC, tự Alt-Tab. Duyệt hình/âm thanh, người mới chơi, chuỗi D/rubric/ending; chọn proposal và phạm vi mới. IO-OPEN-01 OPEN, SaveLoad đĩa chưa duyệt.

## Git và hoàn tác

Main duy nhất; tree sạch mới pull --ff-only; xác nhận ownership/lock trước sửa, stage đúng file và meta, kiểm diff/secret/license, commit, kiểm remote rồi push khi đủ quyền. Có remote mới thì bảo toàn thay đổi và phối hợp Trug-Kin; không reset/clean/restore/force/branch phụ. Chỉ Trug-Kin tích hợp Investigation; MeDoon33 giữ UI/audio/narrative, anvodangiu giữ môi trường/model/material/animation.

Backup/hash/diff trong evidence TeamBaseline_20261202/documentation-manifest.json (không public). Phục hồi đúng file từ backup đã kiểm hash, giữ bản mới riêng trước khi chép; đối với scene thoát Play/đóng scene trước rồi mở lại kiểm. Không dùng reset/clean/restore. Không hoàn tác GitHub bằng đóng/xóa hàng loạt: dùng snapshot issues-before và đối chiếu từng thay đổi, giữ lịch sử.
