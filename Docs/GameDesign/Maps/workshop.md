# Brief Xưởng rối

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

**PARTIAL — brief sản xuất, chưa nghiệm thu map.** Config ID `workshop`, zone thuộc Investigation; chưa xác minh một scene environment riêng đã hoàn thiện. N3 anvodangiu owner scene/art; N1 integration; N2 narrative/UI/audio. #54–64 #75 #79 #85.

1. Vai trò: Core vertical slice điều tra và đối chiếu.
2. Cốt truyện: đọc Locations/Story/GDD3.7, N2 xác nhận nội dung thật; không tự thêm event/case answer.
3. Gameplay: người chơi phải trả lời được câu hỏi điều tra cụ thể của route; N1/N2 ghi source/ID trước dựng.
4. Phạm vi: Nội thất/không gian nghề có tuyến kiểm vật chứng. Ngoài vùng khám có ranh giới tự nhiên, không mở map lớn mặc định.
5. Sơ đồ: chưa bàn giao layout đo kích thước. N3 vẽ sơ đồ giấy có entrance/exit/landmark/interaction/occlusion; N1 duyệt route trước blockout tay.
6. Di chuyển: route chính và nhánh optional ngắn; kiểm collision/camera/cancel, tránh backtracking không thông tin mới.
7. Landmark: N3 chọn điểm nhận diện dựa kiến trúc/reference hợp pháp, ghi trên sơ đồ; chưa chốt vị trí.
8. NPC: chỉ dùng nhân vật theo canon hiện hành; N2 liệt kê topic/state, N3 rig/pose theo khoảng cách.
9. Vật chứng: danh sách source/observation do N1 ký contract; không đặt dấu ngẫu nhiên hoặc tự grant.
10. Minigame: theo canon/mapping, không thêm khóa số để kéo thời lượng; ghi input/output/validator ở Issue.
11. Không gian phụ: chỉ khi kể chuyện/giải câu hỏi; nội dung mới PROPOSED chờ duyệt.
12. Asset: Rối, dây, thẻ, vải, giày, cơ cấu và trace theo contract. Ledger nguồn/license và scale/pivot/UV/collider/LOD đi cùng từng gói.
13. Material: palette PBR theo địa điểm, weathering có lý do; evidence cận ưu tiên đọc được.
14. Lighting: mood/time/weather/exposure/palette/source-light chưa chốt; N3 tạo board hợp pháp và mẫu trước/sau, không phủ tối mọi vùng.
15. Audio: N2 lập ambience/foley/dialogue/music cue với trigger/stop/spatial/mixer/license; không mặc định đã có audio thật.
16. UI: prompt/inspection/dialogue/journal theo flow chung, N2 dựng prefab tay, N1 gán reference.
17. Trigger: authored volume/target + serialized refs trước Play; N1 logic eligibility/transition, không runtime bootstrap.
18. Dependency: #54–64 #75 #79 #85, #13/#33 và narrative route N2; quyền asset #12 trước chia sẻ. Chưa có clone baseline nên tài liệu có thể làm trước.
19. Tối ưu: benchmark route sau tích hợp, texture/LOD/shadow/culling theo bottleneck; không giảm evidence đến mức không giải được.
20. Nghiệm thu: sơ đồ+rights+source editable; scene/prefab mở lại giữ refs, không missing/broken; route người mới hiểu, hình/âm thanh được review; perf có hardware/đo, Player riêng. Những mục chưa kiểm ghi NOT RUN.
