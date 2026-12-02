# Hợp đồng T1–T11

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

## Nguyên tắc
Owner logic/validator: Trug-Kin; UI/narrative/audio: MeDoon33; model/prefab vật chứng: anvodangiu. Không timer/trừ điểm/gameover; chọn–đặt chính, drag tùy chọn, retry vô hạn. T-code là mã nội bộ, không đáp án cho người chơi.

## T1 — Giải tư thế

- Mục tiêu/giới hạn: Chuỗi thư, không định danh vì biết bảng.
- Địa điểm/nguồn: Hồ/chợ/trường/dốc/vườn; Thư và bảng Henri.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Gán A–Z, đọc thử, sửa, ngắt từ.
- Asset: 26 silhouette rõ, giấy/bảng chú giải; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Ánh xạ và ngắt từ, không đèn đúng từng chữ.
- ID thực tế: Chưa xác minh canonical ID. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: NOT RUN.

## T2 — Ghép giấy/nháp

- Mục tiêu/giới hạn: Nguồn thư, giấy cùng loại không đủ.
- Địa điểm/nguồn: Homestay; Nháp sửa câu và phần giấy thật.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Chọn–phóng–xoay–đặt mép và nếp gấp.
- Asset: Ba mẫu giấy gần giống; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Mép xé và nếp gấp khớp nguồn đã thu.
- ID thực tế: Chưa xác minh canonical ID. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: NOT RUN.

## T3 — Đường ba thùng

- Mục tiêu/giới hạn: Đ2/Đ5 không thay thao tác D.
- Địa điểm/nguồn: Chợ/trường/hồ sơ; Phiếu hàng/ký hiệu rối/bản dịch.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Đặt phiếu/ký hiệu trên tuyến, đối chiếu ngày.
- Asset: Phiếu/nhãn/sơ đồ gọn; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Ba gói theo tài liệu, không suy thanh toán.
- ID thực tế: Chưa xác minh canonical ID. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: NOT RUN.

## T4 — Đối chiếu rối

- Mục tiêu/giới hạn: Hỗ trợ P2, không tự cấp P2.staged.
- Địa điểm/nguồn: Xưởng; R03/R12/thẻ sửa/dây treo/nhãn.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Chọn đích cho ba nguồn rồi đối chiếu.
- Asset: uGUI thẻ chữ có sẵn; art thật cần làm; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Đủ ba lựa chọn đúng, source thật.
- ID thực tế: R03R12. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: PASS lịch sử preview; copy mới NOT RUN.

## T5 — Vải và giày

- Mục tiêu/giới hạn: Khớp vật thể, không thời điểm/ý định/định danh tuyệt đối.
- Địa điểm/nguồn: Xưởng/homestay; fabric/coat và shoeprint/shoe; permission test.samples.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Hai phần chọn–phóng–xoay–đặt độc lập.
- Asset: Greybox mép/chỉ/dệt, mòn/gót/vân; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Đúng feature, nguồn thật E và record viewed/permission, không chỉ màu.
- ID thực tế: T5.fabric; T5.shoe. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: PASS lịch sử preview; copy mới NOT RUN.

## T6 — Lớp dấu sàn

- Mục tiêu/giới hạn: P1/P2 không tự chứng minh người gây ngã.
- Địa điểm/nguồn: Xưởng; Vệt trượt/dấu giày/đinh vãi thật.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Bật/tắt lớp, xem giao/đè, chọn quan hệ.
- Asset: Mesh/decal lớp riêng; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Thứ tự thật, không viewed thay validated.
- ID thực tế: P1.open/P2.order là key grader, chưa producer đầy đủ. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: BLOCKED.

## T7 — Hộp đinh/vòng bụi

- Mục tiêu/giới hạn: L đóng khi đặt, không giờ mở.
- Địa điểm/nguồn: Xưởng L/sân khấu; Vòng sạch/ba hộp/đinh/sổ quét sàn.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Ghép đế/vết mòn rồi đối chiếu lớp sàn.
- Asset: Ba hộp khác>=2 chi tiết; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Nguồn+ghép đúng+thứ tự có căn cứ.
- ID thực tế: T7.box là key grader/fixture, chưa nguồn main. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: BLOCKED.

## T8 — Bước sửa/tầm với

- Mục tiêu/giới hạn: Không chứng minh Tư không chủ động dựa.
- Địa điểm/nguồn: Xưởng P–ĐK; Thẻ/nút dở/dụng cụ/dây.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Xếp bước rồi chọn vị trí hình nộm.
- Asset: Thẻ/dụng cụ/sơ đồ P–L–ĐK; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Bước hai tay và P không với ĐK; model08 không thay nguồn.
- ID thực tế: T8.busy/T8.reach là key grader, chưa producer. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: BLOCKED.

## T9 — Bàn cơ cấu

- Mục tiêu/giới hạn: Không danh tính/thời điểm; gate gián đoạn INCONCLUSIVE.
- Địa điểm/nguồn: Xưởng/bản sao; Luật D/C/L/M/chèn; nguồn hiện trường riêng.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Tám ca, thả đủ hồi, tua không đổi kết quả, tự ghi.
- Asset: Rig/sơ đồ và vật khám bụi/dây/chốt/sổ; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Kernel xác định/finite return; model không cấp ID hiện trường.
- ID thực tế: model.T9-01…08; T9.return; Mdust/Dmark/nowedge còn thiếu nguồn. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: PASS model lịch sử; field BLOCKED.

## T10 — Bảng loại trừ

- Mục tiêu/giới hạn: Ghi chú không tự xác nhận giả thuyết.
- Địa điểm/nguồn: Hồ sơ sau T9; Observation đã có.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Chọn quan sát/thẻ/ba marks.
- Asset: Thẻ giả thuyết/focus; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Chỉ notes, marks không đổi grade input/ending.
- ID thực tế: KHÔNG cấp observation hay dữ liệu chấm. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: PASS ghi chú lịch sử; copy mới NOT RUN.

## T11 — Hỏi lại NPC

- Mục tiêu/giới hạn: Động cơ không thay cơ cấu.
- Địa điểm/nguồn: Theo đầu mối; Lời khai đã nghe/tài liệu đã thu.
- Mở: tiếp cận nguồn thật đúng location và quyền; chưa có source thì BLOCKED, không seed.
- Gameplay/thao tác: Gắn tài liệu vào câu hỏi rồi hỏi lại.
- Asset: Thoại/phụ đề/thẻ nguồn; mẫu gần giống ít nhất hai khác biệt khi phóng, không chỉ màu.
- Component: source interaction→validator riêng→state→event hợp lệ→registry/session; references nối Inspector, không bootstrap tạo gameplay.
- UI: vùng quan sát/đối chiếu/chọn–đặt/đóng/cất, focus keyboard/gamepad và mô tả; dựng uGUI bằng Editor.
- Validator: Chỉ mở câu hỏi có căn cứ.
- ID thực tế: Chưa xác minh canonical ID. Không tự đặt ID chưa xác minh.
- Ghi hồ sơ: đúng+nguồn+quyền mới canonical, dedupe; mở/sai/thiếu/fixture không cấp; RAM riêng, đóng/mở nhất quán.
- Dependency: N1 contract, N3 source art, N2 presentation/cue; không thay chuỗi khác theo §7.3.
- Owner: Trug-Kin; phối hợp MeDoon33/anvodangiu.
- Nghiệm thu: UI thật sai/thiếu/đúng/lặp/RAM/input lock, screenshot và snapshot; hồi quy30/15/4/16; người mới hiểu giới hạn.
- Hiện trạng: NOT RUN.

### 7.1. Bàn cơ cấu và thử giả thuyết

Bản v3.6 cho người chơi dựng lại tự do bằng hình nộm. Bản v3.7 thay bằng **bàn cơ cấu rút gọn (T9)**: một sơ đồ cơ cấu gồm L, C, D, M, P và ĐK, với các công tắc người chơi bật/tắt: giữ D hoặc thả D; có lực dựa vào L hoặc không; dùng M hoặc không; có vật chèn hoặc không; thả D khi L đang mở. Mỗi tổ hợp có kết quả xác định ghi sẵn trong dữ liệu, không do vật lý ngẫu nhiên quyết định.

Phản hồi gồm: trạng thái D (căng/chùng), C (cài/nhả), L (đóng/mở) và vị trí hình nộm ở mỗi bước. **Nút “thả dây” phải chạy đủ chuyển động hồi hữu hạn**; có nút tua nhanh nhưng kết quả không đổi, và không có lựa chọn đóng tức thời. Không hiện chữ “hung thủ đúng” hoặc chấm xanh ngay khi chọn Khải. Mô hình là công cụ kiểm giả thuyết, không là camera tua lại sự thật.

Bảng tình huống hữu hạn tối thiểu cho prototype:

| Tình huống | Kết quả cần hiển thị |
|---|---|
| D chùng, có lực dựa | C cài, L không mở |
| D căng, có lực dựa | C nhả, L mở, hình nộm trượt qua mép |
| D căng, không có lực dựa | C nhả, L hồi về đóng; C chưa cài cho tới khi D chùng |
| Thả D khi L mở, không có lực giữ | L hồi đóng đủ thời gian hồi, C cài |
| Thả D khi L mở, Tư còn dựa | L bị lực của Tư giữ; mô phỏng lực đó, không hồi xuyên người |
| Dùng M | D căng không cần người; kết quả giống “giữ D”, nhưng M ghi dấu bụi bị xáo và dây D ghi vết móc; hiện trường cả hai đều nguyên |
| Có vật chèn | L mở bền; hiện trường không có vật chèn |
| Người ở P với tới ĐK | Không thể (tầm với); chỉ M thay người giữ D |

Kết quả không được phụ thuộc ngẫu nhiên ragdoll. Dùng trạng thái xác định để tái lập cơ cấu; chuyển động hình nộm chỉ minh họa có kiểm soát. Kiểm riêng để bảo đảm minh họa không mâu thuẫn hình học. Mô hình đúng theo code không tự xác nhận vật lý hoặc suy luận đúng ngoài đời.

Bảng loại trừ giả thuyết (T10) đi sau T9: người chơi chọn một quan sát đã có trong hồ sơ rồi chọn thẻ giả thuyết ở mục 3.5 để đánh dấu “mâu thuẫn”, “phù hợp” hoặc “chưa phân biệt”. Đánh dấu không biến giả thuyết thành sự thật hay loại nó khỏi hồ sơ; chỉ là ghi chú của người chơi. Giả thuyết “mở trước rồi ngã sau” luôn còn ở trạng thái “chưa phân biệt” và không bị chấm sai khi người chơi để nguyên như vậy.

**Ranh giới chấm điểm:** dữ liệu T10 chỉ là ghi chú của người chơi, được lưu để load và hiển thị lại. Nó không là đầu vào của hàm kiểm kết luận (mục 7.3) hay của việc chọn ending. Kết luận chỉ được chấm trên căn cứ gắn ở bước chốt.
