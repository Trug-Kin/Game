# Known Issues hiện hành — 03/12/2026

Cập nhật 03/12/2026 — lượt giải quyết #105. **Chủ đã duyệt repository Public và công khai cốt truyện/đáp án cùng lịch sử commit. Blocker spoiler đã gỡ.** Quyền asset/chi phí LFS, dependency đầy đủ và clone sạch là điều kiện riêng.

Main từ xa đã được tạo bằng push hợp lệ tại `4b10d3c3f7178a20af6866c90f4360cecae95917`; đó chỉ là tài liệu/workflow. Commit cập nhật này cũng không chứa Assets/Packages/ProjectSettings. **Baseline Unity chưa phát hành; #105 vẫn OPEN.**

| Phạm vi | Trạng thái / tái hiện / xử lý | Issue |
|---|---|---|
| Public spoiler | RESOLVED theo chủ duyệt public nội dung/history. Không tự đổi visibility. | #105 |
| Inventory user path | FIXED LOCAL: ConRoiR29Inventory output dùng OS Temp; compile/native hiện hành đạt; tool export cũ NOT RUN. | #105 #2 |
| Asset rights | BLOCKED: source/derivation UNKNOWN,9CC0 được xác minh; không tự cho license toàn package. | #12 #105 |
| LFS/capacity | PARTIAL:17path/preflight200; quota/zero-cost chưa rõ; D chưa đủ clone/import. | #105 |
| Inspector exceptions | OPEN:92error hiện tại,3message/2stack families Editor stale Inspector; không errorCS trong full log. Không clear/filter. | #34 #74 |
| Dependency toàn project | PARTIAL:10Settings GUID unresolved và400serializedrefs ở5legacy/config asset; main scene live0missing/broken không chứng minh toàn project. | #2 #105 |
| .blend import/setup | UNKNOWN: Model.blend dùng scene r92 và4Editor callers; cần Blender/setup/quyền gốc, không tự bỏ. | #12 #105 |
| Editor/runtime | PARTIAL: FullCaseSandboxPanel.DrawPreviewUI/Visual còn gameplay IMGUI/fixed viewer; PreviewLocalPlay.Boot composition; view UNITY_EDITOR. | #2 #15 #74 |
| Naming/namespace | PARTIAL: PreviewLocal,InvestigationV36R107,Mau_*_TEST_ONLY; namespace92 chưa áp. | #16 |
| T9 route | INCONCLUSIVE: direct target sau T10 từng giữ page; sidebar đúng, chưa sửa ngoài phạm vi. | #79 #35 |
| Catalog / D | BLOCKED nguồn/review: staging/counter/fall; không fixture/true/23/108 mở gate. | #84 #94 |
| Ending | Chưa nghiệm thu nội dung; không reviewed/fallChainReviewed. | #94 #96 |
| SaveLoad | DEFERRED, IO-OPEN-01 OPEN; chỉ RAM, không disk profile. | #73 |
| Player | BLOCKED WDAC theo lịch sử; build mới NOT RUN, không bypass. | #74 #104 |
| Import timestamp | Ba message31.469occurrence lịch sử; DB stale sâu INCONCLUSIVE. Không xóa cache/sửa timestamp hàng loạt. | #34 |
| Art/UI/audio/perf | PARTIAL; chưa art final/mixer/FPS Player; proposal giữ PROPOSED. | #4 #9 #10 #95 |

## Dependency bằng chứng mới

AssetDatabase: Investigation có4.736dependencies; static check scene closure không có GUID không giải quyết/file thiếu, duplicate GUID0; Assets thiếu meta0. Đây chưa là clone/import proof. Kiểm mở rộng ProjectSettings thấy10GUID không resolve:2m_configObjects cũ trong EditorBuildSettings và8resource VFXManager; chưa thay Settings/package. Static toàn Assets có400reference không resolve ở5asset:2HDRP default resources (dormant),2Renderer.asset chứa APV debug resources obsolete và DefaultVolumeProfile có4custom/test script GUID cũ. Profile live có19component hợp lệ/null0 do VolumeProfile.OnEnable lọc null trong RAM; serialized orphan vẫn còn. Không gọi toàn project sạch/broken-reference0. Giữ nguyên profile/pipeline, không dùng YAML/script để xóa dấu vết; cần phân loại/cleanup thủ công theo phạm vi được phép và xác minh clean import.

Assets/Art/Models/Model.blend được JourneyPresentation_v48_r92 tham chiếu và có bốn caller Editor lịch sử; không được kết luận unused hoặc xóa chỉ vì Investigation không dùng trực tiếp. Import .blend có dependency công cụ Blender cần xác minh/setup trên máy clone. Registry/builtin package lock có54entries, không file:/git: package ngoài repo; package resolution sạch chưa chạy.

## Kiểm mới

API T9/B4/RAM mới30/15/4 PASS, output `708cfa4d30f94489a0e0d03c3e3a2016`. Native T4/T5 mới PASS nguồn thật, thiếu/sai/đúng/lặp/mở lại và hai chu kỳ disable/enable; phone nguồn E/modal/close PASS. UI16 mới16/16 PASS, nonce `mg_08807f6727514060a97d6e506a5688f7`, có T9.return và cách ly T10. Esc/pause/resume kiểm bằng input thật PASS. Scene sau kiểm Edit Mode/dirty=false/missing0/broken0 trong scene chính. Native/full Player khác với API; build mới NOT RUN, Player BLOCKED theo WDAC lịch sử, không bypass.

Sau các domain reload, Console hiện 92errors/164warnings/81logs. 92error entries gồm {"MissingReferenceException: The variable m_Targets of Editor doesn't exist anymore.": 12, 'SerializedObjectNotCreatableException: Object at index 0 is null': 69, "MissingReferenceException: The variable m_Targets of GameObjectInspector doesn't exist anymore.": 11}. Stack đều thuộc GameObjectInspector/Editor.CreateSerializedObject khi Inspector reload; không có `error CS` trong toàn log đã đọc. Không mặc định mọi lỗi vô hại; giữ Known Issue Editor và bằng chứng trước/sau. UI16 có88errors trước/sau không tăng; reload sau đó tăng4. Không Clear/filter.
