# CON RỐI — Unity development baseline

Đợt hiện hành: **tổ chức Issue, tạm dừng gameplay**. Mở [NEXT UP](Docs/Production/NextUp.md) để biết FIRST/NEXT/PARALLEL/WAITING của mình; [thứ tự đầy đủ](Docs/Production/TaskBreakdown.md), [quy chuẩn tên chung](Docs/Technical/NamingConvention.md). #105 vẫn đóng, baseline đã có; hai file gameplay local dở không thuộc commit quản lý.

First-person detective/puzzle adventure tại Đà Lạt,Unity **6000.6.2f1**,URP. Đây là baseline phát triển nhóm,chưa production/release-ready. GDDv3.7 giữ canon;chuỗiD và ending **chưa nghiệm thu nội dung**.

## Clone và mở project

Clone vào thư mục mới bằng Git và Git LFS đã cài:

```powershell
git -c filter.lfs.process= -c filter.lfs.smudge= -c filter.lfs.required=false clone --branch main https://github.com/Trug-Kin/Game.git ConRoi
cd ConRoi
git lfs install --local
git lfs pull
git lfs fsck
```

Quy trình này đã kiểm thực tế, tránh lỗi Git từ chối active post-checkout hook ở máy kiểm. Bộ lọc chỉ tắt trong lệnh clone; bước install/pull tải đủ17payload trước mở Unity. Không tắt clone protection; không bỏ qua lỗi LFS/quota hoặc copyasset/Library để chữa clone.

Mở checkout bằng UnityHub/Unity **6000.6.2f1**,đợi UPMresolve/import/compile rồi mở **Assets/_Game/Scenes/Investigation.unity**,GUID`9f6a9df69d947fc41b9511f7e89be802`,rồi Play. Đây là scene phát triển chính;không đổi package/URP. Trên GPU4GB,mở một Editor mỗi lần;máy kiểm từng hết tài nguyên D3D11 khi mở đồng thời project chính và clone.

Source-art Model.blend và snapshotr92/audio/shader legacy chưa rõ quyền không thuộc phạm vi baseline,không phải prerequisite để mở Investigation. Chúng vẫn được bảo toàn local/source;không cần cài Blender để import baseline hiện hành. ConRoi_Chinh là scene khác,giữ lại làm integration history,không phải entry thay thế cho scene chính.

## Phạm vi hiện hành

T4/T5/interaction/controller/camera/phone/pause có kiểm chức năng theo Handoff. Runtime/Editor separation,manual authoring,naming,art/audio/UI polish và các minigame còn thiếu tiếp tục qua112Issue. Có view phụ thuộcEditor;EditorPASS/buildPASS không thay Player hoặc nội dungPASS. SaveLoad profile đĩa khóa;IO-OPEN-01OPEN;không đổi grader/rubric/IDs/flags.

## Nhóm và quy trình

- Trug-Kin:Technical/Gameplay/Integration;NEXTUP#2/#3/#13;chỉ N1 tích hợp scene chính.
- MeDoon33:UIUX/Narrative/Audio;NEXTUP#4/#9/#7;#7chờ draft#4.
- anvodangiu:Environment/3D;NEXTUP#12/#10/#11;#33phối hợp#13.

Main ổn định; branch theo Issue (`feature/<issue-number>-<functional-name>`, `fix/<issue-number>-<functional-name>`, `docs/<issue-number>-<functional-name>`). Nhận ownership/lock có path, owner, SHA nền, phạm vi và điều kiện bàn giao; tree sạch mới cập nhật main bằng `pull --ff-only`, sau đó tạo branch. Kiểm thử, stage đúng file/.meta, xem staged diff, commit/push branch và mở PR; Trug-Kin kiểm soát merge: PR thành viên cần Trug-Kin review/Approve; PR của Trug-Kin được tự merge sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần approval của người khác, PR thành viên phải được Trug-Kin duyệt lại khi diff thay đổi, giải quyết conversation/conflict, kiểm bản tích hợp trước merge và kiểm lại main sau merge. Không push trực tiếp main, force push, rewrite lịch sử, bypass Quality Gate hay xóa main; không reset/clean/restore làm mất local. Không hai người sửa cùng scene/prefab; N1 tích hợp Investigation.unity. Giữ naming, Unity authoring thủ công và ngoại lệ Blender Python/procedural/Geometry Nodes/AI. Chi tiết tại [GitWorkflow](https://github.com/Trug-Kin/Game/blob/main/Docs/Production/GitWorkflow.md).

## License và attribution

[AssetLicenseManifest](Docs/Production/AssetLicenseManifest.md) mô tả quyền theo nhóm,không cấp CC0/MIT cho toàn game. [Geographic source/database offer](Source/Geography/README.md) và [machine-readable manifest](Source/Geography/DatabaseManifest.json) cung cấp dữ liệu thực tế/modified layouts cùng license. © OpenStreetMap contributors,ODbL1.0. Copernicus GLO30 giữ license riêng:

> produced using Copernicus WorldDEM-30 © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

> The organisations in charge of the Copernicus programme by law or by delegation do not incur any liability for any use of the Copernicus WorldDEM-30.

Không official endorsement;người phân phối tiếp giữ nghĩa vụ licenceArticle6. DOI:https://doi.org/10.5270/ESA-c5d3d65 . Không publish raw reference photos/Library/cache/backup/profile/private evidence.

Trạng thái xác minh/commit/clone:[Handoff](Docs/Production/Handoff.md). Các giới hạn:[KnownIssues](Docs/Technical/KnownIssues.md).
