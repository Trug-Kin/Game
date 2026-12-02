# Kiểm thử

> Trạng thái mới 29/11: các nhóm Investigation/Core/presentation đã kiểm; nhóm nhãn cuối native/UI BLOCKED vì đọc ack chẩn đoán lỗi JSON, chưa rõ nguyên nhân; namespace world runtime chưa áp dụng. Xem CurrentStatus/Handoff/NamingMigration. Các kết quả cũ bên dưới chỉ đúng phiên/phạm vi.

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Mỗi migration có backup/hash trước, mapping GUID/caller/serialized refs, compile/Console và chạy mới T9 30/B4 (kiểm định)15/B5 RAM4/UI16. B5 XML đúng lượt,4passed0failed0skipped; không ProfileStore đĩa. Fixture/API chỉ chứng minh logic, không thay native UI.
DIAG-IO-01: inbox mới trong working copy, nonce duy nhất; đóng .pending rồi rename cùng filesystem, không overwrite/replay receipt hoặc command lỗi. UI check chỉ khi adapter sẵn sàng. IO lỗi giữ command/log/state và dừng, không retry. Không gộp IO-OPEN-01.
Native: RAM sạch sau fixture, không seed/teleport/injectID; E nguồn thật; sai/thiếu khôngID, đúng đúngID,lặp dedupe,RAM đóng/mở,inputlock,E/P/pause/Esc; T4/T5 độc lập,T9.return chủ động ghi,T10 marks không đổi grade input. GameView/Hierarchy/Inspector+snapshot trước/sau.
Player build và gamepad thật kiểm riêng, không kế thừa Editor PASS. Performance§10.8 cùng máy/camera/settings/phiên, meanframetime/1%low/VRAM; chưa minhardware không tự ngưỡng. Người mới/D/rubric/thẩm mỹ do chủ tổ chức/review. Chỉ PASS bằng engine evidence đúng bản; đọc code/hash/ảnh không gameplayPASS. Không dùng log/XML nguồn làm bản chính thức.

## Bản kiểm 29/11/2026

Mở scene Assets/_Game/Scenes/Investigation.unity. Lượt cuối T9/B4/RAM ở ProductionBaseline/4835b87ff6dc4aca83df1f4848c05942, UI16 nonce ui29_6d902ba0d6ac44f48d959e7e6a4e690c; native riêng ui-migration-native-result.json và ui-t9-t10-result.json. Không phát lại các inbox này. Windows BuildPipeline Succeeded 0 lỗi/31 cảnh báo, Player launch BLOCKED bởi Windows Application Control; chưa nghiệm thu Player gameplay. Build output không Git; không tắt chính sách.
