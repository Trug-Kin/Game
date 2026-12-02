# Bàn giao #105 — baseline phát triển nhóm

Cập nhật 03/12/2026 — lượt giải quyết #105. **Chủ đã duyệt repository Public và công khai cốt truyện/đáp án cùng lịch sử commit. Blocker spoiler đã gỡ.** Quyền asset/chi phí LFS, dependency đầy đủ và clone sạch là điều kiện riêng.

Main từ xa đã được tạo bằng push hợp lệ tại `4b10d3c3f7178a20af6866c90f4360cecae95917`; đó chỉ là tài liệu/workflow. Commit cập nhật này cũng không chứa Assets/Packages/ProjectSettings. **Baseline Unity chưa phát hành; #105 vẫn OPEN.**

## Đã xử lý thực tế

- Push main hợp lệ, đã đối chiếu remote SHA; không đổi visibility/branch/rewrite/force.
- Sửa local `Assets/Scripts/Editor/ConRoiR29Inventory.cs`: output dùng Path.GetTempPath thay hardcode user. Là công cụ kiểm kê Editor có caller ConRoiR29Finalize; không chạy builder/finalizer hoặc đổi scene để kiểm tool lịch sử. Compile và gameplay hiện hành đạt, export tool cũ NOT RUN.
- Thêm audit chỉ đọc `BaselinePublicationAudit.cs`, phase baseline-audit trong InvestigationDiagnostics; lấy toàn Console/dependency, không tạo GO/component/UI hoặc gán reference.
- Rà112Issue hiện có: không tìm mẫu credential/user-path trong body/comment hiện tại; không chứng nhận mọi revision lịch sử. Issue vốn đã Public trước quyết định mới; không nói chưa từng công khai. Toàn lịch sử commit chuẩn bị push không tìm mẫu credential/user-path; spoiler đã được chủ cho phép.
- LFS17path đã cấu hình/preflight; chưa upload các payload còn thiếu quyền.

## Kiểm mới

API T9/B4/RAM mới30/15/4 PASS, output `708cfa4d30f94489a0e0d03c3e3a2016`. Native T4/T5 mới PASS nguồn thật, thiếu/sai/đúng/lặp/mở lại và hai chu kỳ disable/enable; phone nguồn E/modal/close PASS. UI16 mới16/16 PASS, nonce `mg_08807f6727514060a97d6e506a5688f7`, có T9.return và cách ly T10. Esc/pause/resume kiểm bằng input thật PASS. Scene sau kiểm Edit Mode/dirty=false/missing0/broken0 trong scene chính. Native/full Player khác với API; build mới NOT RUN, Player BLOCKED theo WDAC lịch sử, không bypass.

Sau các domain reload, Console hiện 92errors/164warnings/81logs. 92error entries gồm {"MissingReferenceException: The variable m_Targets of Editor doesn't exist anymore.": 12, 'SerializedObjectNotCreatableException: Object at index 0 is null': 69, "MissingReferenceException: The variable m_Targets of GameObjectInspector doesn't exist anymore.": 11}. Stack đều thuộc GameObjectInspector/Editor.CreateSerializedObject khi Inspector reload; không có `error CS` trong toàn log đã đọc. Không mặc định mọi lỗi vô hại; giữ Known Issue Editor và bằng chứng trước/sau. UI16 có88errors trước/sau không tăng; reload sau đó tăng4. Không Clear/filter.

AssetDatabase: Investigation có4.736dependencies; static check scene closure không có GUID không giải quyết/file thiếu, duplicate GUID0; Assets thiếu meta0. Đây chưa là clone/import proof. Kiểm mở rộng ProjectSettings thấy10GUID không resolve:2m_configObjects cũ trong EditorBuildSettings và8resource VFXManager; chưa thay Settings/package. Static toàn Assets có400reference không resolve ở5asset:2HDRP default resources (dormant),2Renderer.asset chứa APV debug resources obsolete và DefaultVolumeProfile có4custom/test script GUID cũ. Profile live có19component hợp lệ/null0 do VolumeProfile.OnEnable lọc null trong RAM; serialized orphan vẫn còn. Không gọi toàn project sạch/broken-reference0. Giữ nguyên profile/pipeline, không dùng YAML/script để xóa dấu vết; cần phân loại/cleanup thủ công theo phạm vi được phép và xác minh clean import.

Assets/Art/Models/Model.blend được JourneyPresentation_v48_r92 tham chiếu và có bốn caller Editor lịch sử; không được kết luận unused hoặc xóa chỉ vì Investigation không dùng trực tiếp. Import .blend có dependency công cụ Blender cần xác minh/setup trên máy clone. Registry/builtin package lock có54entries, không file:/git: package ngoài repo; package resolution sạch chưa chạy.

## Blocker còn lại / chủ cần cung cấp

1. Quyền nguồn:9file Quaternius CC0 đã có ledger/hash;5.473payload còn UNKNOWN theo quyền source/derivation. Hồ sơ R104 nói map/nhà/cơ cấu/vật chứng tự dựng và có exporter/recipe hỗ trợ, nhưng chưa nối đủ chain tới toàn bộ49FBX/mesh/texture/audio và Model.blend. Cần chủ xác nhận nhóm nào tự tạo, nhóm nào nguồn ngoài/license; không coi UNKNOWN là infringement.
2. LFS:git-lfs3.5.1, đã khai báo chính xác17path trong .gitattributes và install --local trong .git độc lập. Preflight metadata HTTP200,17upload actions,0object errors,0asset upload. Billing404 là INCONCLUSIVE; cần xác nhận allocation/bandwidth và zero-spend limit, không mua/bật phí.
3. D còn khoảng3GB trong khi Assets2.855.180.129bytes; LFS riêng1.311.873.224bytes rồi còn checkout/Library độc lập. Chưa đủ safe headroom. Chủ giải phóng thêm dung lượng (đề nghị10–15GiB trống), không tự xóa Library/cache. Cũng cần hoàn thành setup/import/dependency verification khi clone được.

## Nhóm bắt đầu

| Người | NEXT UP | Đầu ra / dependency |
|---|---|---|
| Trug-Kin | #105, #2, #13 | Rights/LFS/capacity và clone; runtime/Editor boundary; component contract. Draft #2/#13 làm song song khi #105 chờ input. |
| MeDoon33 | #4, #9, #7 | UI Style Guide, Audio Direction; #7flow chờ draft #4. |
| anvodangiu | #12, #10, #33 | License/source ledger, reference/art direction; #33 chốt với #13. |

Tài liệu/thiết kế làm ngay từ repo; chưa bắt đầu gameplay chung từ clone Unity. Chỉ N1 tích hợp Investigation, N2 UI/audio/narrative, N3 environment/3D/animation asset. Main duy nhất, tree sạch mới pull --ff-only, lock trước sửa, stage đúng file/meta, kiểm/test/diff rồi commit; push chỉ phần đủ quyền/dependency, không force/reset/clean/restore.

## Manual authoring / nội dung giữ nguyên

T4/T5/T9/T10/claims đã đạt các lát thủ công theo audit trước; không dựng thêm cấu trúc trong lượt này. FullCaseSandboxPanel.DrawPreviewUI/Visual, PreviewLocalPlay.Boot và UNITY_EDITOR còn; namespace92/naming debt chưa chuyển hàng loạt. Đây là baseline Editor đang chuẩn bị, không runtime/Player/release-ready. Source125/1097/23/73 và30Packages/ProjectSettings/GDD hash không đổi; scene SHA2603bf36f1752f2c4e56ef54119b4dd68554e364435103eaf86477a51a1beb94. Chuỗi D/ending chưa nghiệm thu, flags false, T10 không chấm, IO-OPEN-01 OPEN, SaveLoad đĩa khóa.

## Backup / giới hạn bằng chứng / hoàn tác

Evidence `LocalPreviewEvidence/Baseline105_20261203`: source-change/source-v2 manifests, documentation backup, lfs-current, console-classification, engine-audit-a/b và receipts. Một audit vượt client deadline60s nhưng original nonce hoàn tất; đã kiểm ack/bytes/SHA, không replay. Một helper hash ghi đè prior final receipt ở TeamBaseline_20261202; ghi evidence-path-incident.json, original source hash baselines không đổi, không coi receipt mới là bằng chứng lịch sử cũ. Raw inbox/native snapshots vẫn giữ.
Phục hồi đúng file từ backup sau xác minh SHA, giữ bản mới riêng; scene/asset đóng trước khôi phục, mở lại/compile/test. Không reset/clean/restore. Không hoàn tác remote bằng force; phối hợp N1 dùng commit bổ sung. Không chỉnh project nguồn/.git dùng chung.
