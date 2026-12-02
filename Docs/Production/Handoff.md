# Bàn giao baseline Unity — 03/12/2026

**Game đã được push lên main, clone độc lập mở Unity 6000.6.2f1, compile và kiểm gameplay Editor đạt.** Game commit `4b3ab61d8258e29b831c69824b5df7fa49036c17`; bản sửa dependency/test portable đã kiểm `e61d47b5a447b858acff0ca7f1a66f0f0941e921`. Đây là baseline phát triển, chưa production-ready.

## Clone và scene

Thực hiện [README](../../README.md) bằng Git + Git LFS; mở `Assets/_Game/Scenes/Investigation.unity`, GUID `9f6a9df69d947fc41b9511f7e89be802`. Investigation là scene index0 duy nhất được bật. ConRoi_Chinh là asset khác, vẫn giữ để đối chiếu, không phải điểm vào phát triển.

Clone kiểm độc lập: `D:\ConRoi_CloneVerification_LfsSetup_ed0df4de3bc9`. Không copy Library, package cache hay asset từ project chính. 17 LFS payload tải thực tế, đúng SHA/byte. Clone đầu bị Git chặn active post-checkout hook; bảo toàn thư mục. Clone thứ hai dùng bộ lọc LFS tắt riêng lệnh clone, sau đó `git lfs install --local` và `git lfs pull`; không tắt clone protection. Không cần Blender cho baseline.

## Kết quả thực tế

- Clone import/compile: không có lỗi C#; Investigation mở được. Pipeline SceneryR22 bị bỏ sót trong commit đầu đã được bổ sung nguyên GUID/settings và pull từ GitHub; material màu hồng đã hết. WorldMist viết mới từ hợp đồng tham số; không đổi package/URP/ProjectSettings.
- Lượt clone mới: T9/B4/RAM **30/15/4**, UI **16**; native T4/T5, sai/thiếu/đúng/lặp/mở lại, R03R12, T5.shoe/T5.fabric, điện thoại, camera/controller, modal và Esc/pause đạt theo receipt. UI-check có T9.return, cách ly T10/bridge/layer30 theo assertion hiện hành. Không dùng fixture làm gameplay.
- Cuối lượt: Edit Mode, scene sạch, missing script0/broken reference0 trong scene kiểm. Không gọi toàn bộ scene legacy đã được nghiệm thu.
- Windows build Investigation **Succeeded54s** ở lượt trước sửa closure clone; không gọi đó là lượt build mới sau mọi sửa. Player **NOT RUN**, WDAC lịch sử giữ nguyên, không bypass. Editor PASS không thay Player PASS.
- Máy kiểm RTX2050 VRAM4GB: mở đồng thời hai Editor từng làm clone hết tài nguyên D3D11/crash. Đã đóng Editor chính sạch và mở một Editor clone, không đổi chất lượng hoặc xóa cache. Burst JIT bị code-integrity cảnh báo nhưng gameplay Editor đã kiểm vẫn chạy; không bypass.

## Quyền phân phối và LFS

Model.blend được ghi đúng xác nhận chủ: map đầu tiên Codex hỗ trợ từ ảnh tham khảo Đà Lạt. Dừng audit từng object. Source art không cần cho Investigation giữ local, không xóa. Năm WAV và ba shader legacy chưa rõ nguồn cùng snapshot/dependents không cần baseline giữ ngoài phát hành. 188 shader đã đối chiếu không audit lại; tám shader cần baseline đã có implementation/source hợp lệ, gồm WorldMist mới. Xem [manifest](AssetLicenseManifest.md).

Source/Geography đã public input OSM/DEM, license, attribution/disclaimer và database geometry/layout máy đọc được theo ODbL4.6(a); Copernicus GLO30-F có license/notice riêng. Không áp ODbL cho toàn game.

LFS upload thực tế **17/17, 1.311.873.224 byte**. Budget$0/Usageblocked theo bằng chứng chủ, giữ nguyên; không mua quota/payment/tăngbudget. Hai clone kiểm đã tải khoảng2,44GiB; thêm hai thành viên khoảng2,44GiB, tổng dự kiến4,89GiB. Không suy quota còn chính xác10GiB hoặc tự nhận số Spent mới.

## Phát triển nhóm

112 Issue hiện có đã được cập nhật quy trình bắt buộc và phân loại A–G theo hiện trạng nghiệm thu; năm template Gameplay/UIUX/Environment/AudioNarrative/BugTechnicalDebt và CONTRIBUTING/UnityProjectGuide/DefinitionOfDone/IntegrationGuide đã có quy định. Không tạo Issue trùng. #105 chỉ đóng sau receipt clone, không đóng nhiệm vụ còn dở từ sự tồn tại của code.

| Thành viên | NEXT UP | Ownership |
|---|---|---|
| Trug-Kin | #2/#13 | Logic/runtime/contract, chỉ Người1 tích hợp Investigation |
| MeDoon33 | #4/#9/#7 | UI thủ công/narrative/audio; #7 chờ draft#4 |
| anvodangiu | #12/#10/#33 | Environment/3D/material; #33 phối hợp#13 |

Main duy nhất; ownership/lock scene-prefab; working tree sạch mới pull --ff-only; kiểm Unity/diff/meta, stage đúng file, commit/push main/ghi SHA. Không branch phụ/force/reset/clean. Unity cố định Hierarchy/component/reference/UI dựng trực tiếp trong Editor; script chỉ logic/chức năng. Blender Python/procedural/GeometryNodes/AI được phép.

## Việc tiếp tục sau bàn giao

#2/#13/#74: runtime/Editor separation, IMGUI/FullCaseSandboxPanel/viewer/PreviewLocalPlay.Boot/composition/manual authoring. #16: naming/namespace migration theo dependency. #9: foley/ambience/mixer và chất lượng audio. #12/#10/#33: art/map gần đời thật, shader polish. T6–T8/catalog/điều tra/hội thoại/UI/performance theo Issue hiện có, proposal chưa duyệt giữ PROPOSED.

Chuỗi D và ending **chưa nghiệm thu nội dung**; reviewed/fallChainReviewed không bật, T9 đúng tám tình huống, T10 chỉ ghi chú; không tự cấp observation, không mở gate23/108. IO-OPEN-01 OPEN; SaveLoad profile đĩa khóa. Không đổi GDD3.7/schema/rubric/ID.

## Bằng chứng và hoàn tác

LocalPreviewEvidence/Baseline105_Ship_ed0df4de3bc9 giữ push/tree/LFS receipts, CloneTests với nonce/log/screenshot mới, backup/hash/diff và lỗi thử trước đó; không public bằng chứng riêng. Các receipt chính: game-push.json, clone-download-verified.json, pipeline-fix-push.json, test-portability-push.json, CloneTests/clone105_api_c-api.json, clone105nat-core-native-result-v2.json, clone105ph-core-phone-result.json, ui16-new.json, world-final.json. Source125/1097/23/73 và GDD được đối chiếu riêng cuối lượt.

Hoàn tác từng file từ backup đã đối chiếu SHA, giữ bản sau thay đổi riêng và kiểm import/compile/reference; không reset/clean/restore/force hoặc xóa nguồn/cache/backup. Source project không sửa.
