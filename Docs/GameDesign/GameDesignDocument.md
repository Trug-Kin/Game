# Đặc tả hiện hành — CON RỐI

Bản sao nguyên nội dung GDD v3.7, không phải v3.8. Trạng thái triển khai đọc tại ../Production/CurrentStatus.md. Bản gốc giữ nguyên, SHA256 d9feebf0976867e341b93f3a40a2215a446a37a357c4132425132bf329e48402. SPOILER — chưa push công khai khi chưa có quyết định riêng.

# CON RỐI
## Tài liệu thiết kế game v3.7 — Bỏ đoạn quay, thay bằng chuỗi minigame đối chiếu; bổ sung yêu cầu đồ họa và âm thanh

Ngày: 24/11/2026. Thể loại: điều tra, giải đố. Nền tảng: PC, một người chơi, góc nhìn thứ nhất.

**Trạng thái:** đây là bản chốt thiết kế nội dung, thay v3.6 làm căn cứ cho hướng game điều tra. Chưa phải xác nhận đã triển khai hoặc đã playtest. Những điều cần kiểm bằng phần mềm và người chơi được tập trung ở mục 14; không được ghi thành kết quả đã đạt. Các tham số đồ họa và âm thanh ở mục 10 là tham số khởi tạo, chưa được kiểm trên phần cứng hay người chơi.

**Phạm vi thay đổi so với v3.6:**

1. Bỏ hoàn toàn đoạn quay sửa rối và việc điện thoại quay cảnh sửa. Không còn nguồn quan sát trực tiếp khoảnh khắc nhả chốt.
2. Phần mà đoạn quay từng gánh được tách ra cho các minigame mới (T7, T8, T9) cùng chứng cứ vật thể (hộp đinh và vòng bụi trên thanh L, trạng thái buổi sửa R-12, luật hồi của cơ cấu). Bàn dựng lại hình nộm tự do ở v3.6 được thay bằng bàn cơ cấu rút gọn có bảng tình huống hữu hạn (mục 7.1), và thêm bảng loại trừ giả thuyết (T10).
3. **Giới hạn đã chấp nhận:** khoảng giữa lúc nhả chốt và lúc Tư ngã không còn đo được bằng quan sát. Giả thuyết “Khải giữ D để mở trước, rồi Tư ngã sau đó” không còn bị loại. Giả thuyết này vẫn buộc Khải là người vận hành D, nên kết luận về vai trò thao tác không đổi; phần “ai chủ động mở và mở lúc nào” chuyển xuống tầng ý định, nơi lựa chọn “Chưa đủ chứng minh” là hợp lệ.
4. Đổi cách phát biểu và chấm kết luận “Vai trò trong cú ngã”: từ “nhả cơ cấu khi Tư ở mép” sang “vận hành D khi Tư ở P và dựa vào L, rồi che giấu”; không còn đòi chứng minh khoảnh khắc nhả. Gate “duyệt chuỗi” chỉ chặn các diễn biến làm đổi người vận hành D.
5. Mở rộng mục 10 thành yêu cầu đồ họa, âm thanh và tài nguyên.
6. Giữ nguyên vụ án, nhân vật, bối cảnh, mật mã tư thế, P2, đối chiếu mảnh vải và giày, chuỗi thư, sáu nguồn động cơ, bốn kết luận khi chốt và ba ending C/A-treo/A-sai.

**Không tác động sản phẩm cũ:** tài liệu này không sửa project Unity, scene r98 hoặc các checkpoint trước; không đổi save, source, asset hay ZIP hiện có. Việc tích hợp phải thực hiện ở nhánh/scene dẫn xuất riêng. GDD v2.2 và v3.0–v3.6 là lịch sử tham chiếu, không đồng thời là đặc tả đang có hiệu lực.

---

## 0. Tóm tắt sản phẩm

**Câu giới thiệu:** Mỗi tư thế là một ký tự. Mỗi con rối giữ một phần sự thật.

Khang điều tra cái chết của chủ một gánh rối cũ ở Đà Lạt. Những người từng trong gánh lần lượt nhận các mật thư viết bằng tư thế rối. Giải mã chúng dẫn anh qua hồ, chợ, trường và dốc, tới một vụ chuyển bán rối cổ bị che giấu từ mười hai năm trước. Người từng bị đổ oan nay trở về, dùng chính quy ước của người thầy để ép cả nhóm trả món nợ mà anh cho rằng họ còn thiếu mình.

Người chơi phải phân biệt ba việc: ai gửi thư, ai có mặt tại xưởng, và ai thực hiện thao tác liên quan trực tiếp đến cú ngã. Tìm ra người đáng nghi chưa đủ để hoàn tất hồ sơ.

Chốt bản đầu: **một vụ án lớn, hai mã ending A/C; A có hai diễn biến A-treo và A-sai**. Không thêm chuỗi vụ án, siêu năng lực, kinh dị hoặc giấc mơ trong đợt triển khai này.

## 1. Chủ đề và vai trò con rối

- Ai đang giật dây ai: con người bị chi phối bởi tiếng xấu, sự im lặng và ý nghĩ mình có quyền đòi lại.
- Di sản và lòng tham: gìn giữ một kỷ vật có thể biến thành chiếm hữu nó.
- Sự thật và chứng cứ: quan sát, suy luận và mức chắc chắn là ba điều khác nhau.
- Thông điệp: **Biết sự thật chưa đủ; phải chứng minh đúng điều mình biết.**

Con rối là vật thật: di sản bị tranh chấp, dấu hiệu nhận mật thư, bảng chữ bằng tư thế, đạo cụ dàn dựng và vật dùng để minh họa trạng thái ở bàn cơ cấu. Trong vụ đầu, **cơ cấu lan can là phương tiện gây ngã**, không gọi con rối rơi cạnh nạn nhân là hung khí. Rối không có ý thức, không truy đuổi và không tự bắt chước người chơi. Mọi minh họa ở bàn cơ cấu là mô hình do người chơi điều khiển, được phân biệt rõ với sự kiện thật.

Không giữ Minh, Vy, Compliance, bốn giai đoạn bắt chước, mặt Minh trên rối, hiệu ứng nhòe mặt hay trạng thái ngủ của hướng cũ.

## 2. Nhân vật

### 2.1. Khang

Tên làm việc chính thức trong bản triển khai: **Khang**, nam, người điều tra. Không có năng lực đặc biệt. Thông tin đến từ vật chứng, lời khai, tài liệu và thử giả thuyết. Tính cách thể hiện qua cách người chơi kết luận; không đặt sẵn việc bắt người trái với hồ sơ họ đã lập.

Tuổi và cấp bậc không tham gia câu đố, không cần chốt để lập trình prototype. Quy trình và tên nghiệp vụ cần được kiểm nguồn trước khi phát hành; bản này không mô tả các thao tác game như quy trình pháp lý đã xác thực.

### 2.2. Nhóm gánh rối cũ

| Nhân vật | Quá khứ và vai trò hiện tại | Điều họ che giấu |
|---|---|---|
| Ông Tư | Chủ gánh, nạn nhân ở xưởng | Khởi xướng chuyển bán ba rối cổ để trả nợ |
| Ông Bảo | Từng tháo và kéo rối; nay thường tựa lan can cầu Ông Đạo | Đóng thùng rối; im lặng vì nghĩ nói ra không thay đổi được gì |
| Chị Hà | Từng phụ trách hậu cần; nay bán hàng ở chợ | Tổ chức vận chuyển ba gói hàng |
| Cô Mai | Từng dịch thư cho gánh; nay dạy học | Dịch bản thỏa thuận bán rối và giữ bản nháp |
| Anh Tùng | Thành viên trẻ ngày trước; đang chuẩn bị rời Đà Lạt | Đi cùng chuyến giao hàng |
| Bà Lan | Từng giữ kho; sống trong khu vườn có hàng rào kín | Ký xuất kho và giấu phần rối còn lại |
| Khải | Cựu thành viên trở về, ở homestay | Gửi mật thư, thao tác dây nhả lan can và dàn dựng hiện trường |
| Ông Henri | Người thầy đã mất | Để lại bộ rối, sổ nghề và bảng tư thế; không có bí mật siêu nhiên |

**Chỉ Bà Lan biết chỗ cất hiện tại của bộ rối còn lại. Ông Tư không biết.** Ông Tư là người Lan còn chịu nghe nên Khải tìm ông để gây sức ép.

### 2.3. Nhân vật hỗ trợ

Trung úy Phương là đồng nghiệp, yêu cầu tách điều quan sát được khỏi kết luận; không đưa đáp án. Chủ homestay giữ sổ ra vào và làm nhân chứng. Nhân vật phụ không xuất hiện cuối để bất ngờ trở thành hung thủ.

Khải xuất hiện sớm. Người chơi nhìn thấy áo khoác có phần cổ tay sờn và đế giày có chỗ mòn; đây là chi tiết để quay lại đối chiếu, không hiện nhãn “đáng nghi”.

## 3. Cốt truyện và sự thật dành cho đội phát triển

### 3.1. Gánh rối và vụ cũ

Henri dạy nhóm biểu diễn cho khách trong và ngoài nước. Khẩu lệnh hậu đài của ông dùng tiếng Anh. Bảng tư thế A–Z được nhóm dùng để đánh vần ngắn qua màn, làm ký hiệu tập diễn và ghi chú đạo cụ. Mật mã là quy ước cũ hữu ích trong phạm vi gánh, không phải phương pháp bảo mật tuyệt đối.

Mười hai năm trước, gánh nợ nặng. Tư cùng nhóm chuyển bán ba rối cổ dù Henri ghi ý nguyện “không bán, không chia”. Khải phản đối. Nhóm gán cho anh chuyện làm mất rối và đuổi anh khỏi gánh. Sau đó Lan chuyển phần còn lại khỏi Kho Sáu tới một nơi chỉ mình biết.

Khải ra nước ngoài. Nhiều năm mang tiếng khiến anh dần coi bộ rối là khoản bù mà cả nhóm nợ mình. Anh muốn được minh oan, nhưng cũng muốn chiếm bộ rối. Đây là biến chuyển đạo đức của nhân vật, không phải lý do bào chữa cho hành vi hiện tại.

Người chơi phát hiện vụ cũ để hiểu vụ hiện tại; không mở thêm một chiến dịch điều tra độc lập. Người mua và số tiền không là đáp án câu đố; không cần dựng thêm nhân vật hoặc địa điểm cho họ.

### 3.2. Mật thư và cuộc đối đầu

Khải hỏi Lan trực tiếp nhưng bị từ chối. Anh gửi năm thư bằng quy ước Henri: dò chìa kho, đường chuyển hàng, giấy tờ và người còn liên lạc với Lan; thư cuối ép Lan giao bộ rối tại ga. Hình thức gợi quá khứ khiến cả nhóm lo sợ; nội dung cụ thể còn chứa lời thúc ép, không chỉ là một hình rối vô hại.

Tối xảy ra án, Khải tới xưởng yêu cầu Tư thừa nhận vụ cũ và thuyết phục Lan giao rối. Tư từ chối rồi quay lên gác sửa dây một rối sân khấu lớn. Khải thực hiện thao tác nhả lan can khi Tư đang dựa vào. Tư ngã xuống sân khấu. Sau đó Khải dàn dựng thành tai nạn vướng dây và rời đi.

**Sự thật tác giả:** Khải chủ động nhả chốt trong cơn tức giận, biết Tư đang dựa vào lan can. Không thiết kế một kế hoạch giết người chuẩn bị từ trước. **Phạm vi hồ sơ:** chứng minh vai trò vận hành D và việc dàn dựng; không buộc người chơi chứng minh Khải mong muốn nạn nhân chết, không buộc chứng minh khoảnh khắc nhả so với lúc ngã, không suy ra tội danh chỉ bằng minigame.

### 3.3. Cơ cấu: lan can tự hồi

Cơ cấu dùng trong game là thiết kế hư cấu cần dựng thử; không phải hướng dẫn xây một thiết bị an toàn thực tế.

| Mã nội bộ | Bộ phận | Hành vi cần thể hiện |
|---|---|---|
| G | Gác thao tác | Có cầu thang, mặt sàn giữ dấu và đoạn lan can L |
| L | Cánh lan can | Có cơ cấu hồi về vị trí đóng sau khi không còn lực giữ mở; không có nấc khóa mở |
| C | Chốt giữ đóng | Bình thường cài; nhả khi dây D căng; tự cài khi L hồi đóng và D đã chùng |
| D | Dây nhả tại hậu đài | Người giữ tay nắm ở ĐK có thể nhả C; không trực tiếp đẩy cánh L |
| M | Móc giữ dây khi thao tác một mình | Là cách giữ D căng không cần người; có lớp bụi còn nguyên ở hiện trường; đoạn dây D chỗ móc vào không có vết mòn hay lõm do móc |
| ĐK | Điểm điều khiển | Tách khỏi gác, người đứng đây không đồng thời đẩy L bằng tay |
| P | Vị trí sửa rối | Trên gác, gần L; người chơi nhìn rõ quan hệ P–L–ĐK |

Luật trạng thái cho prototype:

1. D chùng và L đóng: C cài, lực dựa thông thường không mở L.
2. D căng: C nhả. L mở khi có lực từ phía gác thắng lực hồi, chẳng hạn Tư đang dựa vào.
3. D được thả khi L còn mở: L hồi đóng theo chuyển động hữu hạn, C bắt lại khi cánh về đúng vị trí. Cơ cấu này không giữ L mở thụ động.
4. D còn căng nhưng không có lực đẩy L: L vẫn hồi về đóng; C chưa cài cho tới khi D chùng.
5. Nếu muốn để lối mở lâu phải có lực giữ hoặc vật chèn; không mặc định một khe đã mở sẽ tồn tại mãi. Nếu Tư còn đè lên cánh sau khi D được thả, phải mô phỏng lực đó; không bắt cánh hồi xuyên người bằng luật lập trình. Trạng thái đóng của L trước khi Tư bắt đầu làm việc dựa vào vật đặt trên thanh L (T7) và trạng thái buổi sửa (T8), không dựa riêng vào lực hồi hay việc cơ cấu hoạt động bình thường lúc khám.
6. Trong hiện trường chốt: không có vật chèn; móc M không được dùng; cơ cấu hồi và chốt hoạt động bình thường khi khám trước thử nghiệm. Trạng thái chốt lúc ngã dựa vào hai quan sát độc lập: dòng thử nhả–hồi–cài đạt trong sổ bảo dưỡng khoảng 18:00, và dấu vật lý trên C cùng lò xo hồi (không nứt, cong hay mòn bất thường). Cả hai đều gián tiếp và không quan sát nào chứng minh trạng thái lúc ngã: dòng thử trong sổ chỉ cho biết chốt tốt tại mốc 18:00, cách lúc ngã (khoảng 20:40) hơn hai giờ; dấu vật lý chỉ cho biết không có hỏng bền để lại dấu. Một hỏng gián đoạn xảy ra sau 18:00 mà không để dấu thì chưa loại được, nên chuỗi chịu gate “Chốt hỏng gián đoạn” (mục 14) và được coi là INCONCLUSIVE cho tới khi test người mới trong gate đó chạy xong. Không dùng lập luận chỉ từ việc “không thấy hỏng”.
7. Trạng thái mở rồi bỏ đi được chạy thử, kể cả khoảng hồi ngắn ngay sau khi thả. **Không bỏ qua thời gian hồi để tuyên bố mở sẵn là bất khả thi.** Đo diễn biến hồi và đường đi thực tế trong prototype; nếu còn một cửa thời gian hợp lý cho kịch bản thay thế làm đổi người vận hành D thì chưa được duyệt cơ cấu.
8. **Tầm với:** P cách ĐK khoảng 6 m, nên người đang đứng ở P không đồng thời giữ D tại ĐK. D chỉ được giữ căng liên tục bởi người ở ĐK hoặc bởi móc M.
9. **Hệ quả của luật 3–5:** L chỉ mở bền khi có lực giữ (người dựa hoặc vật chèn). Đây là luật cơ cấu, không phải chứng cứ về thời điểm.

Kích thước khởi tạo: gác khoảng 3 m trên sân khấu, lối gác rộng khoảng 1,2 m, cánh L rộng khoảng 1,5 m và cao khoảng 1,1 m, P cách L khoảng 0,5 m, ĐK cách vùng thao tác khoảng 6 m. Đây là tham số dựng thử, không phải kích thước thực địa hoặc thông số đã được xác thực. Không dùng công thức vận tốc làm đáp án.

### 3.4. Diễn biến và dấu vết hiện trường

Khải và Tư nói chuyện tại hậu đài. Tư lên gác tiếp tục sửa R-12. Trước khi sửa, theo thói quen làm một mình, ông đặt hộp đinh nhỏ lên thanh trên của L, lúc này L đang đóng. Khải tới ĐK. Khải giữ D làm C nhả, sức dựa của Tư làm L mở. Tư trượt khỏi gác; hộp đinh rơi theo xuống sân khấu và đinh vãi quanh vùng ngã. Khải buông D, L hồi đóng và C cài. Khải đi lên gác, quấn dây đạo cụ quanh lan can, rồi đặt rối tập cạnh nạn nhân để gợi hình ảnh vướng dây kéo rối rơi.

Con rối được đặt cạnh nạn nhân là **rối tập R-03 của xưởng**, không thuộc ba rối cổ đã chuyển đi. Tư đang sửa **rối sân khấu lớn R-12**. Thẻ buổi sửa, dây treo còn tại chỗ và nhãn đạo cụ cho phép phân biệt hai con; không để chuỗi sở hữu ở trạng thái chưa quyết định.

Ba phát hiện dành cho người chơi:

| Phát hiện | Chứng cứ chính | Kết luận được phép |
|---|---|---|
| P1 — Lối mở lúc ngã | Vệt trượt từ P tới mép, lực dựa vào L (T6, T9) và thử cơ cấu | L đã mở trong sự kiện ngã; trạng thái đóng lúc khám không tự chứng minh L đóng lúc ngã |
| P2 — Can thiệp sau ngã | Dấu giày khác đè lên vệt trượt; dây dàn dựng và R-03 không khớp buổi sửa R-12 (T4, T6) | Có người tới mép sau cú ngã và có căn cứ về việc dàn dựng; không dùng riêng dấu giày để kết luận họ gây ngã |
| P3 — Vận hành D và người liên quan | Hộp đinh và vòng bụi trên L (T7); trạng thái buổi sửa R-12 và tầm với từ P (T8); luật hồi, móc M nguyên bụi và dây D không vết móc, không vật chèn (T9); dấu tay nắm D và mảnh vải khớp chỗ thiếu ở áo thật (T5) | L đóng khi Tư bắt đầu làm việc ở P; Tư ở P bận tay và không với tới ĐK; L mở trong sự cố cần D căng và có lực giữ; người vận hành D nối với Khải qua mảnh vải. Mỗi nguồn trả lời một câu hỏi, không thay thế nhau |

Chi tiết P3:

- **Hộp đinh và vòng bụi (T7).** Thanh trên của L có một vòng sạch hình đế nơi hộp từng nằm trong lớp bụi. Đáy hộp tìm thấy dưới sân khấu có bụi khớp bụi trên thanh. Người chơi ghép đúng hộp (ba hộp gần giống, khác nhau ở hình đế và vết mòn) với vòng bụi, rồi đối chiếu vị trí hộp và đinh vãi với dấu giày ở P2 để biết hộp rơi trước khi người đến sau bước tới mép. Sổ nghề ghi việc quét sàn sân khấu lúc bảo dưỡng khoảng 18:00, nên đinh vãi nằm trên sàn là sau mốc đó. Kết luận được phép: hộp được đặt khi L đang đóng và sau đó L di chuyển; không cho biết giờ nào, và không phân biệt “L mở lúc ngã” với “L mở ngay trước ngã”.
- **Trạng thái buổi sửa R-12 (T8).** Thẻ buổi sửa ghi bước đang làm; nút thắt dở, dụng cụ nằm cùng thân R-12 và dây treo còn mắc vào dụng cụ cho thấy bước đó cần cả hai tay. Người chơi xếp các bước sửa theo thẻ, tìm bước đang dở, rồi chọn vị trí hình nộm (tại P hoặc ĐK) trên sơ đồ tầm với. Kết luận được phép: Tư đang bận tay ở P và không với tới ĐK, nên D không do Tư giữ trừ khi dùng M. Không chứng minh Tư không chủ động dựa vào L. Việc Tư tự mở L bằng tay hoặc thân mình mà không cần D bị loại bởi luật cơ cấu, không bởi T8: C chỉ nhả khi D căng (luật 1–2), nên mở L luôn cần D căng, do người ở ĐK giữ hoặc do M.
- **Bàn cơ cấu (T9).** Cho người chơi kiểm luật hồi, tác dụng của M và vật chèn bằng bảng tình huống hữu hạn (mục 7.1). Móc M còn nguyên lớp bụi, đoạn dây D chỗ móc vào không có vết mòn hay lõm, và không có vật chèn tại hiện trường. Hai dấu về M là hai quan sát độc lập nhưng đều là bằng chứng âm, nên T9 cho người chơi tự kiểm cả hai trên bản sao. Với chốt C và lò xo hồi, người chơi xem cận dấu vật lý (không nứt, cong, mòn bất thường) và đọc dòng thử nhả–hồi–cài đạt trong sổ khoảng 18:00. Kết luận được phép: L mở bền chỉ khi D căng và có lực giữ; người rời đi không thể để L mở sẵn.
- **Mảnh vải và dấu tay nắm D (T5).** Thay sợi nylon đại trà bằng **mảnh mép vải có đường may bị xé**, mắc vào khe tay nắm. Người chơi đối chiếu hình mép rách, đoạn chỉ và họa tiết dệt với phần thiếu ở cổ tay áo Khải. Màu tương tự không đủ. Cần xem được áo thật trong bước thu vật chứng, không chỉ nhìn áo từ xa rồi coi là đã khớp. Đây là sự khớp vật thể của mảnh rách với chỗ thiếu, không là “vân tay”, không là bằng chứng tự xác định thời điểm. Giám định có thể xác nhận thêm; không phải một đáp án bí mật xuất hiện cuối.
- **Dấu giày (T5).** Dấu giày có chỗ mòn và vết khuyết gót được đối chiếu với giày thu ở homestay. Đó là một nguồn hỗ trợ độc lập với mảnh vải, không được mô tả thành nhận diện tuyệt đối chỉ vì cùng loại giày.
- Giữ dấu dầu và vết kéo như dấu tiếp xúc; không gọi chúng là đồng hồ xác định lúc gây án. Ghi chú bảo dưỡng chỉ thu hẹp khoảng tiếp xúc. Không suy thời điểm gây án từ mảnh vải hoặc dấu dầu.
- Trước khi thử, người chơi chụp/ghi vật chứng. Bàn cơ cấu dùng bản sao của cơ cấu cho các lần thử. Nếu cần kiểm trực tiếp, hiển thị dấu thử mới tách biệt; không cho Khang bước lên phá dấu cũ rồi dùng dấu đã nhiễu làm căn cứ.
- Hai chén trà là bối cảnh. Vết xước chốt không còn là chứng cứ ai đó lên đóng lan can: **lan can mới tự đóng**. Bỏ yêu cầu kiểm kê toàn xưởng, lớp 0 và dấu âm tính về người thứ hai như chìa khóa bắt buộc của P3.

**Phần không đo được (giới hạn đã chấp nhận ở v3.7):** khoảng giữa lúc nhả chốt và lúc Tư ngã. Chứng cứ vật thể chỉ cho biết L đóng khi Tư bắt đầu làm, Tư ở P không giữ được D, L mở cần D căng cộng lực giữ, và Khải là người vận hành D. Không có chứng cứ nào cho biết Khải nhả chốt sớm hơn bao lâu so với lúc ngã, hay ai chủ động đẩy cánh. Nội dung đó thuộc tầng ý định và được xử lý bằng “Chưa đủ chứng minh” ở mục 7.3, không được ghi thành kết luận.

### 3.5. Các giả thuyết bắt buộc được thử

| Giả thuyết | Cách kiểm và giới hạn |
|---|---|
| Vấp dây qua lan can đóng | So đường trượt (T6) và thử tư thế ở bàn cơ cấu (T9); không bác bằng một ngưỡng vận tốc tự đặt |
| Chốt hỏng hoặc cơ cấu hồi hỏng | Khám cơ cấu trước thử nghiệm, thử nhả–hồi–cài ở T9; hai quan sát độc lập: dòng thử đạt trong sổ ~18:00 và dấu vật lý trên C cùng lò xo hồi (không nứt, cong, mòn bất thường). Cả hai đều gián tiếp; dòng thử ~18:00 chỉ cho biết chốt tốt tại mốc đó, không phải lúc ngã (~20:40). Vì vậy thuộc gate “Chốt hỏng gián đoạn” ở mục 14, ở trạng thái INCONCLUSIVE cho tới khi test người mới chạy |
| Tư tự dùng móc M | Chạy ở T9; khác hai quan sát ở hiện trường: móc M nguyên bụi và dây D không vết móc |
| Tư tự mở L bằng tay hoặc thân mình, không cần D | Loại bằng luật cơ cấu: C chỉ nhả khi D căng nên không có đường mở L khi D chùng; thử ở T9 với D chùng. Nếu tồn tại đường nhả khác (chốt hỏng) thì thuộc hàng “Chốt hỏng” |
| Mở sẵn rồi buông dây, rời đi | T9 chạy đủ thời gian hồi; L mở bền chỉ khi có lực giữ nên người rời đi không thể để L mở sẵn; không còn trạng thái mở đứng yên của v3.5 |
| Khải giữ D để mở trước, Tư dựa/giữ cánh rồi ngã sau đó | **Không còn loại được bằng quan sát về thời điểm.** Giả thuyết vẫn buộc Khải ở ĐK giữ D, và T9 cho thấy L chỉ mở bền khi Tư giữ hoặc dựa. Kết luận vai trò vận hành D vẫn đứng; phần “ai chủ động, lúc nào” rơi vào “Chưa đủ chứng minh”. Chưa chứng minh ý định giết người |
| Người chỉ tới sau ngã | Giải thích được một phần P2, chưa giải thích cú ngã và các vật chứng thao tác. Không tự đồng nhất người dàn dựng với người vận hành D nếu thiếu P3 |
| Khải giữ D khi Tư dựa, rồi dàn dựng | Là diễn biến thật; phải phù hợp cả cơ cấu, dấu vết và đối chiếu vật chứng |
| Vật chèn, nút giữ khác hoặc đồng phạm | Chỉ loại bằng khám vật chèn/điểm giữ và đường tiếp cận có thể kiểm tra; không dùng quy tắc “không có trong danh sách thì sai”. Nếu prototype bộc lộ một cách hợp lý chưa giải đáp, ngừng chốt mắt xích vận hành D |

**Ranh giới kết luận:** có người sửa hiện trường không đồng nghĩa cú ngã chắc chắn là một vụ cố ý giết người. Một sự cố khi hai người cùng vận hành vẫn là giả thuyết phải phân biệt với ý định; hồ sơ bản này không yêu cầu kết luận ý định. Mục tiêu là xác định vai trò vận hành D và việc dàn dựng bằng chuỗi chứng cứ, không tạo ra chứng cứ tuyệt đối.

### 3.6. Thời gian thật và thông tin người chơi biết

| Thời điểm thật | Sự kiện | Nguồn người chơi có thể thu |
|---|---|---|
| 17:30–20:05 | Khải ở homestay, ăn tối | Chủ homestay, khách cùng bàn; không coi sổ chìa tự chứng minh mọi phút |
| Khoảng 18:00 | Tư ghi bảo dưỡng cơ cấu (gồm dòng thử nhả–hồi–cài đạt) và quét sàn sân khấu | Sổ nghề và đồ bảo dưỡng; không tự chứng minh chính xác giờ một vết tiếp xúc |
| 20:05 | Khải giao chìa rồi ra ngoài | Sổ ra vào |
| Khoảng 20:25 | Khải tới xưởng | Sự thật tác giả; người chơi phải ghép chứng cứ, không tự được ghi giờ này |
| Khoảng 20:40 | Cú ngã | Thời điểm tác giả; thông tin khám chỉ cho khoảng 20:00–22:00 |
| Khoảng 21:00 | Lan thấy bóng người rời hẻm về hướng homestay | Bà không thấy mặt; chỉ hỗ trợ |
| 22:15 | Khải nhận lại chìa | Sổ ra vào |
| 06:30 hôm sau | Hàng xóm phát hiện | Lời khai mở đầu |

### 3.7. Ba chuỗi chứng cứ và động cơ

**Chuỗi 1 — gửi mật thư.** Nhóm người biết bảng tư thế chỉ thu hẹp phạm vi. Người nhận không được tự loại khỏi người gửi. Đối chiếu nét vẽ là gợi ý. Tại homestay, người chơi tìm các bản tập vẽ cùng câu thư bị sửa và phần giấy còn lại có mép xé khớp một dải đã thu (T2). Nội dung nháp và khớp mép giấy là chứng cứ chính; giấy cùng loại hoặc phong cách giống nhau chỉ bổ trợ. Vị trí này thay việc buộc phải so nét của mọi thành viên trên tường nhà hát.

**Chuỗi 2 — hiện diện và can thiệp sau ngã.** Dấu giày đè vệt trượt xác định thứ tự (T6), giày thu ở homestay hỗ trợ nhận diện (T5), R-03/R-12 và dây dàn dựng hỗ trợ hành vi (T4). Sổ ra vào, bóng người Lan thấy và lời Khải phủ nhận từng tới xưởng chỉ hỗ trợ; cơ hội và lời nói dối không tự chứng minh vận hành D.

**Chuỗi 3 — vận hành D.** P1 + hộp đinh/vòng bụi (T7) + trạng thái buổi sửa và tầm với (T8) + khám cơ cấu, M và vật chèn (T9) + mảnh vải/dấu tay nắm D/áo (T5) + giày và P2 hình thành chuỗi suy luận về Khải. Hộp đinh cho biết L từng đóng khi Tư bắt đầu làm; trạng thái buổi sửa cho biết Tư bận tay ở P; cơ cấu và M cho biết D phải do người ở ĐK giữ; mảnh vải và giày nối người đó với Khải. Mảnh vải chỉ chứng minh tiếp xúc cụ thể; không phải đồng hồ hay hình ảnh người kéo. Độ nhận diện là kết luận tổng hợp của vật chứng, sự hiện diện và hành vi che giấu, không là định danh tuyệt đối từ một mẩu vải. Không gọi một vật riêng lẻ là “chứng cứ trực tiếp Khải kéo đúng giây nạn nhân ngã”. Kết luận chỉ được chấm đủ khi giả thuyết đối chiếu làm đổi người vận hành D đã được giải đáp bằng quan sát người chơi có, không bằng tri thức của đội viết.

**Động cơ và quá khứ:** giữ sáu nguồn sau, mã chỉ dùng trong nội dung/kiểm thử.

| ID | Nguồn | Cho biết và giới hạn |
|---|---|---|
| Đ1 | Sổ Henri ở nhà hát | Bộ rối nguyên bản, ý nguyện và Kho Sáu; không tự nói có rối bị bán |
| Đ2 | Phiếu hàng của Hà | Ba gói vận chuyển đúng ngày trong bản thỏa thuận; không tự nói hàng trong thùng |
| Đ3 | Biên bản gánh do Mai giữ | Khải bị quy tội mất rối và bị đuổi; không tự chứng minh anh oan |
| Đ4 | Lời Lan trước chốt hồ sơ | Khải hỏi kho và gây sức ép; Lan nói phần cốt lõi của vụ chuyển rối |
| Đ5 | Bản nháp thỏa thuận và bản dịch | Ba rối được định danh, ngày giao, giá; chưa xác nhận thanh toán |
| Đ6 | Sổ phác Khải | Tính giá và dòng “bù cho mười hai năm”; động cơ, không chứng minh vận hành D |

Trước chốt, người chơi có đủ căn cứ rằng ba rối đã được chuyển đi theo thỏa thuận mua bán và Khải có sự oán giận. Lời Mai về việc Khải phản đối và lời Lan xác nhận đối chiếu với Đ3; không để câu “bị đổ oan vì phản đối” chỉ có trong bản dành cho tác giả. Việc thanh toán và vai trò riêng của Lan có thể được nói đầy đủ ở kết thúc, không là chứng cứ thiếu mà ending tự cung cấp để hợp thức hóa hồ sơ.

## 4. Địa điểm và nhịp điều tra

Giữ bối cảnh hiện có: Hồ Xuân Hương/cầu Ông Đạo, chợ đêm, Trường Đà Lạt/lớp 203, dốc lấy cảm hứng Dốc Nhà Bò. Chúng là nơi sống và dấu tích nghề cũ của các nhân vật, không còn là khu mơ.

| Địa điểm | Nội dung cần có | Phạm vi dựng |
|---|---|---|
| Hồ/cầu | Bảo, thư, bệ xem vật | Tái dùng khu đã có; không đổi pose tựa lan can thành câu cá |
| Chợ | Hà, phiếu hàng, thư, nhận/trả thông điệp | Tái dùng quầy và tuyến đi đã có |
| Trường/lớp 203 | Mai, bản dịch, biên bản, thư | Thư lẫn trong hộp đạo cụ cũ Khải gửi lại qua người giao; sổ nhận hộp cung cấp đường kiểm tra |
| Dốc/nhà Tùng | Tùng, hành lý, lời khai chuyến giao cũ | Không dùng việc định rời thành phố làm chứng cứ có tội |
| Xưởng | Cơ cấu, vật chứng, bàn cơ cấu, hộp đinh và vòng bụi trên L | Không gian mới gọn, ưu tiên đầu tiên |
| Vườn Lan | Thư cuối, lời khai và nhu cầu được bảo vệ | Một khoảng sân/lối vào; không cần mở khu vườn lớn |
| Nhà hát | Sổ Henri, nguồn bảng tư thế | Một phòng hậu đài; không xây toàn nhà hát |
| Homestay | Sổ ra vào, nháp thư, áo và giày | Quầy tiếp tân và một phòng |
| Văn phòng điều tra | Mục tiêu, hồ sơ, chốt kết luận | Một phòng, thay chức năng hub cũ |
| Ga | Giao nhận, hành động kết thúc | Một khu vực hẹn; không dựng toàn ga |

Luồng chính: văn phòng → xưởng → các đầu mối hồ/chợ/trường/dốc theo thứ tự linh hoạt → nhà hát/homestay khi có đầu mối → Lan → chốt hồ sơ → cuộc hẹn tại ga theo điều đã kết luận.

Không buộc người chơi nhặt đủ năm thư mới giải. Mỗi lần trở lại một nơi phải có câu hỏi hoặc phản hồi mới. Không kéo thời lượng bằng chờ hoặc đi bộ không có thông tin. Bốn khu cũ được giữ; các nội thất mới giới hạn như bảng trên.

## 5. Mật mã tư thế

### 5.1. Quy tắc chốt

Một tư thế ứng với một chữ A–Z. Dấu ngắt từ là **chấm đặc ở giữa chiều cao dòng**, không là tư thế, không kiêm chữ. Một con rối nhỏ làm dấu nhận biết gánh; dải giấy mang chuỗi ký tự. Không bắt người chơi đoán một tư thế duy nhất là cả từ.

Giao diện tiếng Việt. Từ vựng tiếng Anh có bản chú giải tiếng Việt luôn tra được; thử thách là ánh xạ ký hiệu và ngữ cảnh, không là bài kiểm tra trình độ Anh ngữ.

Mỗi thư mở bằng STAND BY, được giới thiệu qua bảng tập hoặc lời Mai để làm điểm bắt đầu. Tần suất là gợi ý bổ sung, không cam kết chữ E nhiều nhất trên một dải ngắn. Người chơi gán chữ, xem bản đọc thử, được sửa; không có đèn báo đúng từng chữ.

### 5.2. Nội dung thư dùng cho bản đầu

| Người nhận | Bản rõ tiếng Anh | Nghĩa trong game |
|---|---|---|
| Bảo | STAND BY. WHO KEEPS THE STORE KEY? ASK LAN. KEEP QUIET. | Ai giữ chìa kho? Hỏi Lan. Giữ kín. |
| Hà | STAND BY. WHERE DID THE THREE CRATES GO? SEND WORD. | Ba thùng đã đi đâu? Gửi câu trả lời. |
| Mai | STAND BY. FIND THE OLD STORE NOTE. SEND WORD. | Tìm ghi chú kho cũ. Gửi câu trả lời. |
| Tùng | STAND BY. DO YOU STILL SEE LAN? SEND WORD. | Còn gặp Lan không? Gửi câu trả lời. |
| Lan | STAND BY. BRING THE OLD PUPPETS TO THE STATION. NINE AT NIGHT. OR THE OLD SALE COMES OUT. | Mang rối cũ tới ga lúc chín giờ tối, nếu không chuyện bán rối sẽ bị phơi ra. |

Dấu chấm câu trong bảng trên phục vụ người viết. Khi mã hóa, chỉ A–Z và dấu ngắt từ; bản chép dễ đọc khôi phục câu. Không mã hóa chữ số chưa có bảng. “Chín giờ” là giờ của ngày hẹn sau điều tra, không là bộ đếm thời gian thực; nếu đi chậm, game không âm thầm làm lỡ vụ án.

Nhắn lại: **STAND BY. AGREED. STATION. NINE AT NIGHT.** Người chơi ghép các cụm đã hiểu và xếp vài tư thế then chốt trên bàn; không phải kéo chính xác mọi khớp cho cả đoạn. Bản giả lời đồng ý được gửi qua điểm nhận/trả giấy tại quầy Hà đã được giới thiệu bằng lời khai và phiếu nhận. Không để người chơi tự biết một kênh liên lạc chưa từng xuất hiện.

### 5.3. Tư thế và quyền trợ giúp

Bảng đủ 26 tư thế là tài nguyên nội dung phải hoàn thành trước demo đầy đủ. Prototype chỉ cần tập ký tự của thư Hà và đáp án rút gọn. Đầu, hai tay, hai chân có hình bóng rõ; không phân biệt chỉ bằng màu hoặc sai lệch góc rất nhỏ. Dùng cùng pose ID cho giấy, rối và sổ để tránh lệch ánh xạ.

Hai đường giải đều hợp lệ: tự suy ra từng phần; hoặc tìm bảng Henri để hỗ trợ/tra cứu. Tìm sổ không làm mất điểm hay ending. Có ba mức gợi ý tự mở: nhắc chi tiết đã thấy → gợi quan hệ → chỉ dẫn một bước cụ thể. Không tự điền cả vụ án vào hồ sơ.

## 6. Vòng lặp và minigame

Vòng lặp: có câu hỏi → khám/xem → hỏi lời khai → đối chiếu → thử giả thuyết → cập nhật suy luận → quyết định còn thiếu gì.

Mỗi minigame phải cung cấp hoặc kiểm đúng một quan sát cho vụ án và ghi quan sát đó vào hồ sơ. Chấm kết luận (mục 7.3) dựa trên bộ chứng cứ, không dựa trên điểm hay số lần thử minigame. Mã T chỉ dùng nội bộ. **Quy ước mã:** P1–P3 là phát hiện (điều người chơi suy ra), T1–T11 là minigame (cách thu quan sát), Đ1–Đ6 là nguồn động cơ, M là móc giữ dây. Trong bảng, T-code chỉ cách thu và P-code chỉ phát hiện; không dùng thay nhau.

| Mã | Minigame | Quan sát đưa vào hồ sơ | Chuỗi/phát hiện |
|---|---|---|---|
| T1 | Giải mật mã tư thế | Nội dung thư, mở đầu mối | Chuỗi 1 |
| T2 | Ghép mép giấy và bản nháp | Nguồn thư | Chuỗi 1 |
| T3 | Đối chiếu phiếu hàng, ký hiệu rối và bản dịch; dựng đường đi ba thùng | Ba gói theo thỏa thuận | Động cơ Đ2, Đ5 |
| T4 | Ghép thẻ buổi sửa, dây treo, nhãn đạo cụ vào đúng con rối | R-03 không khớp buổi sửa R-12 | P2 |
| T5 | Xoay và ghép mép vải vào cổ tay áo thật; chọn giày khớp chỗ mòn/khuyết gót | Khớp vật thể; chưa là định danh tuyệt đối | P2, P3 |
| T6 | Bật/tắt lớp mặt sàn (vệt trượt, dấu giày, đinh vãi) và xem lớp nào nằm trên | Dấu giày đè vệt trượt; hộp rơi trước người đến sau | P1, P2 |
| T7 | Ghép vòng bụi trên thanh L với đúng hộp đinh (ba hộp gần giống) | L đóng khi hộp được đặt; L di chuyển sau đó | P3 |
| T8 | Xếp thẻ bước sửa R-12, rồi chọn vị trí hình nộm trên sơ đồ tầm với P–L–ĐK | Tư bận tay ở P, không với tới ĐK | P3 |
| T9 | Bàn cơ cấu D/C/L với bảng tình huống hữu hạn (mục 7.1) | Luật hồi, vai trò M, vật chèn, L mở bền khi nào | P1, P3 |
| T10 | Bảng loại trừ: gắn quan sát vào từng thẻ giả thuyết ở mục 3.5 | Chuỗi suy luận trước khi chốt | Tổng hợp |
| T11 | Đối chiếu lời khai và tài liệu để hỏi lại NPC | Câu hỏi mới cho NPC | Động cơ |

Nguyên tắc chung:

- Không thêm khóa số, trò phản xạ hoặc trò nối hình chỉ để đủ số minigame. Nếu một minigame không ghi được quan sát vào hồ sơ thì bỏ.
- Sai trong thử nghiệm không game over, không trừ điểm ẩn và không làm mất vật chứng. Cho thử lại không giới hạn.
- Ở các minigame ghép (T2, T5, T7), phản hồi chỉ nói “ghép được” hoặc “không ghép được”, không nói “đúng đáp án” hay nhắc tên Khải. Các vật gần giống phải khác nhau ở ít nhất hai chi tiết nhìn thấy được khi phóng.
- Hình nộm chỉ xuất hiện ở T8 và T9 dưới dạng ký hiệu vị trí và lực, không là mô phỏng ngã tự do.
- Không dùng timer. Mọi thao tác có thể thực hiện bằng chọn–đặt; kéo thả chỉ là tùy chọn (mục 9).

## 7. Dựng lại và hồ sơ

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

### 7.2. Hồ sơ vật chứng và ghi chú

Ghi tách: quan sát; lời người khác kể; giả thuyết người chơi. Mã P/T/Đ chỉ là nội bộ. Chưa xem nội dung thì sổ không tiết lộ nó. Vật chứng có ID bền vững, ảnh/mô tả, nơi thu và quan hệ trước–sau khi có căn cứ.

Bảng liên hệ cho xem hai mục cạnh nhau và ghi nhận quan hệ. Đánh dấu một quan hệ không tự biến nó thành sự thật đã xác nhận.

### 7.3. Bốn kết luận khi chốt

| Kết luận | Đáp án nội dung | Nhóm chứng cứ chống đỡ |
|---|---|---|
| Người gửi và yêu cầu thư | Khải dò bộ rối và ép Lan giao nhận | Bản rõ liên quan + nháp và mép giấy khớp (T1, T2); kiến thức bảng chỉ hỗ trợ |
| Có mặt và dàn dựng | Khải tới xưởng, lên sau ngã và bố trí lại | P2 (T4, T6) + đối chiếu giày (T5) + R-03/R-12; lời khai và sổ ra vào bổ trợ |
| Vai trò trong cú ngã | Khải vận hành D khi Tư ở P và dựa vào L, rồi che giấu | P1 + hộp đinh và vòng bụi (T7) + trạng thái buổi sửa và tầm với (T8) + bàn cơ cấu, M và vật chèn (T9) + mảnh vải/dấu tay nắm D khớp áo thật (T5) + hiện diện/P2. Không kết luận ý định, không kết luận ai chủ động mở hay mở lúc nào |
| Động cơ | Oán giận vì bị đổ oan, tự coi rối là khoản bù | Nguồn quá khứ Đ1/Đ3/Đ5 và lời đối chiếu + Đ6; Đ2/Đ4 nối vận chuyển và sức ép |

Người chơi chọn “Kết luận” và gắn căn cứ, hoặc “Chưa đủ chứng minh”. Không yêu cầu gắn đúng thứ tự hay mọi chứng cứ bổ trợ. Chấp nhận các bộ chứng cứ tương đương được đặc tả trong dữ liệu, không chấm theo số vật nhặt hay điểm minigame, cũng không chấm theo đánh dấu ở bảng loại trừ (T10).

Các tuyên bố về ý định và về khoảng giữa lúc nhả chốt và lúc ngã không có lựa chọn “kết luận”; chỉ có thể nằm ở “Chưa đủ chứng minh”. Chọn như vậy không bị chấm sai và không đẩy ending sang A-treo, vì đó là phạm vi hồ sơ đã chốt ở mục 3.2.

Trước chốt chỉ báo đã gắn/chưa gắn và nội dung lựa chọn, không báo đáp án. Có xác nhận trung tính và save riêng ngay trước chốt. Sau kết thúc, giải thích được quan hệ nào chưa đủ. Không trừ điểm cho đi chậm, tra bảng, đọc nhiều lần hoặc chọn chưa đủ.

**Điều kiện duyệt chuỗi vận hành D là gate nội dung:** nếu prototype còn một diễn biến hợp lý dùng vật đã có mà người vận hành D không phải Khải (Tư tự dùng M, vật chèn, đồng phạm, người khác ở ĐK) và phù hợp toàn bộ chứng cứ, đội phát triển chưa được gán bộ chứng cứ đó thành đủ. Diễn biến chỉ khác ở thời điểm nhả hoặc ở người chủ động đẩy cánh mà Khải vẫn là người vận hành D thì không chặn gate, nhưng không được ghi thành kết luận. Đây là kiểm trước phát hành, không đưa thành thông báo kỹ thuật cho người chơi.

### 7.4. Quy trình và hành động

Thu áo, giày và giấy trong phòng Khải qua một bước cho phép truy cập được thể hiện rõ trong truyện. Phương xử lý liên lạc và yêu cầu thu vật chứng. Chưa kiểm nguồn nghiệp vụ nên không đóng cứng tên văn bản, thẩm quyền hay thời hạn như quy trình thật. Không dùng một thao tác lỡ bấm để vô hiệu toàn bộ chứng cứ mà không báo trước.

## 8. Ending và quyền quyết định

Chốt quy tắc ưu tiên: có kết luận khẳng định sai hoặc không đủ căn cứ → A-sai; nếu không có khẳng định sai/thiếu căn cứ nhưng còn mục “Chưa đủ chứng minh” → A-treo; nếu cả bốn kết luận đúng và được chống đỡ → C. Việc để ý định hoặc khoảng giữa lúc nhả chốt và lúc ngã ở “Chưa đủ chứng minh” (mục 7.3) không tính là mục còn thiếu.

**C — Hồ sơ được hoàn tất.** Khang và đồng nghiệp ngăn cuộc ép giao rối tại ga, bảo vệ Lan và bộ rối. Chuỗi vận hành cơ cấu dẫn tới cú ngã và việc dàn dựng được đưa vào hồ sơ để tiếp tục xử lý; phần ý định và diễn biến chi tiết được ghi là chưa kết luận. Lan nói đầy đủ vai trò của mình. Không dùng màn kết thúc để tuyên một tội danh hoặc bản án mà gameplay chưa chứng minh.

**A-treo — Điều tra còn mở, kết luận trung thực.** Khang không bắt ai vì điều mình ghi chưa đủ chứng minh. Lan được bảo vệ, bộ rối được giữ an toàn; những đầu mối đã có được tiếp tục theo dõi. Hồ sơ chỉ ra câu hỏi chưa khép. Kết này không gọi người chơi thất bại đạo đức và không làm mất rối để phạt sự thận trọng.

**A-sai — Khẳng định vượt chứng cứ hoặc sai người.** Khang hành động theo khẳng định cụ thể đã lập. Nếu chỉ sai người gửi thư, hậu quả trước hết là hướng điều tra và niềm tin bị tổn hại; **không tự bắt người về gây chết vì một lỗi ở mục động cơ**. Nếu người chơi khẳng định sai người vận hành D và đề nghị xử lý trên hồ sơ ấy, kết thúc thể hiện việc cáo buộc bị bác/đình lại, tổn hại người bị nghi và vụ án chưa khép. Lan vẫn được bảo vệ theo nguy cơ đã biết; không mặc định Khải được thả là bộ rối chắc chắn bị mất.

Hành động phải theo đúng loại kết luận đã chọn, không gom mọi sai sót thành cùng một vụ bắt oan. Không có Yes/No “chọn kết đẹp”; diễn biến đến từ hồ sơ. Có thể load save trước chốt để thử lại, không ghi đè save cũ của hướng game trước.

## 9. Vật phẩm, UI và điều khiển

Giữ hệ cầm–xem–đặt–cất. Điện thoại chứa liên lạc, việc trước mắt và hồ sơ, không quay hay phát lại sự kiện, và không tự phát đáp án chưa khám. E hiển thị động từ theo vật; R trả/cất theo ngữ cảnh đã thống nhất. Nhãn pause/save/load phải đọc từ cấu hình đang dùng, không chép phím cũ không còn đúng.

Khi xem vật: xoay, phóng, đặt lại, cất; ngừng input đi/nhìn. Khi so hai vật: khóa góc xem hữu ích nhưng cho đổi góc. Có bản chép chữ và mô tả hình; không chỉ phân biệt bằng màu.

Các minigame T2, T5, T7, T8 và T10 dùng thao tác **chọn rồi đặt** (chọn vật, chọn vị trí hoặc thẻ đích), có phương án bàn phím và tay cầm. Kéo thả là tùy chọn, không bắt buộc và không đòi độ chính xác. Không có thao tác nhanh hoặc timer.

Vật chứng được ghi vào hồ sơ và đặt ở vị trí hợp lệ; không cho quăng mất ra ngoài map. Không áp giới hạn ba vật mỗi khu của hướng cũ.

## 10. Hình ảnh, âm thanh và tài nguyên

Mục này là yêu cầu cho sản xuất. Các con số ghi “khởi tạo” là điểm bắt đầu để kiểm, không phải thông số đã xác thực.

### 10.1. Phong cách hình ảnh

Hướng chọn: **Cinematic Realism, u ám**. Vật liệu, ánh sáng và tỉ lệ theo hướng thực tế, nhìn như cảnh phim điều tra: thành phố nhỏ ẩm, cũ, ít màu, nhiều lớp ánh sáng thực tế. Quyết định này theo hướng đã chọn của dự án và thay đề xuất “bán thực tế cách điệu” ở bản trước.

- **“U ám” nghĩa là:** bầu trời xám, sương và ẩm, độ tương phản thấp ngoài trời, ánh sáng đêm có điểm ấm cục bộ, màu giảm bão hòa. Không nghĩa là tối đặc hay kinh dị: không nhòe mặt, không jump scare, không hình ảnh gây sốc. Không khí là điều tra tĩnh, nặng và buồn.
- **Ưu tiên chi tiết theo thứ tự:** vật chứng và vùng người chơi dừng lại xem, rồi nơi đi qua, rồi nền xa. Cinematic Realism tốn ngân sách, nên dồn vào hai nhóm đầu.
- **Đọc được chứng cứ luôn thắng không khí.** Khi u ám làm khó đọc vật chứng, tăng nguồn sáng có động cơ ở vùng đó, không làm sáng cả cảnh (mục 10.3).
- Bốn khu cũ (hồ, chợ, trường, dốc) và asset hiện có phải được nâng theo cùng hướng, theo lộ trình mục 10.8.
- Vật liệu PBR (base color, normal, roughness; metallic khi cần). Số poly vừa đủ cho góc nhìn thứ nhất, ưu tiên chi tiết ở vật gần mắt.

### 10.2. Vật chứng và hình bóng rối

- **Hình bóng rối:** 26 tư thế phải phân biệt được chỉ bằng silhouette ở độ phân giải thấp (kiểm ở khoảng 128 px chiều cao). Tỉ lệ theo rối gỗ thật (đầu và bàn tay hơi lớn so với thân, như rối chạm cho sân khấu), không phóng đại kiểu hoạt hình; khớp và dây rõ; không bộ phận lơ lửng. Cùng pose ID cho giấy, rối và sổ.
- **Vật chứng cần so sánh** (mép vải so với áo, dấu giày, mép giấy, hộp đinh và vòng bụi, thẻ buổi sửa): texture rõ, độ phân giải cao hơn nền (khởi tạo: gấp đôi texel density của môi trường quanh vật). Mỗi bộ vật gần giống có ít nhất hai khác biệt nhìn thấy được khi phóng, nằm ở hình và texture, không chỉ ở màu.
  - Vải: hình mép rách, đoạn chỉ, họa tiết dệt.
  - Giày: chỗ mòn, vết khuyết gót.
  - Giấy: hình mép xé, vệt gấp.
  - Hộp đinh: hình đế, vết mòn góc, vết bẩn.
- **Dấu vết trên sàn:** vệt trượt, dấu giày, đinh vãi và bụi có lớp thị giác riêng để T6 bật/tắt được. Các lớp phải thật sự chồng lên nhau đúng thứ tự đã đặc tả.
- **Chế độ xem vật:** nền trung tính, ánh sáng đều và trung tính, không bóng đổ che chi tiết, để so sánh công bằng giữa các vật.

### 10.3. Ánh sáng, màu và hậu kỳ

- **Nguyên tắc:** mọi nguồn sáng có động cơ trong cảnh (đèn bóng tròn, đèn bàn, cửa sổ, đèn chợ). Không dùng ánh sáng phẳng toàn cục làm nguồn chính.
- **Ngoài trời ban ngày:** bầu trời xám phủ, ánh sáng khuếch tán, bóng mềm, sương dày hơn ở nền xa; có thể mưa phùn nhẹ. Sương chỉ làm xa mờ, không che vật cần nhìn.
- **Ban đêm:** tông lạnh xanh–xám cho môi trường; vàng ấm chỉ ở nguồn sáng thực (đèn nhà, đèn chợ); mặt ướt phản chiếu nhẹ.
- **Xưởng:** low-key. Nền tối, xám lạnh; một đến hai nguồn sáng ấm có động cơ (đèn treo, đèn làm việc) chiếu vào vùng cơ cấu và mặt sàn. Dùng ánh sáng xiên để làm nổi vệt trượt và dấu giày. Tránh bóng đổ che đúng chỗ cần xem.
- **Vùng chứng cứ:** sáng hơn nền xung quanh khoảng 1–2 stop (khởi tạo) bằng nguồn sáng có động cơ. Chế độ xem vật dùng ánh sáng đều, trung tính, nền xám.
- **Bảng màu:** giảm bão hòa; nền xanh–xám và nâu bẩn (gỗ ẩm, vải cũ, giấy ố, kim loại xỉn, sơn bong). Tránh màu phẳng bão hòa mạnh như xanh ngọc và đỏ gạch của scene greybox hiện tại. Vật tương tác nổi bằng độ tương phản và chi tiết; viền sáng nhẹ là tùy chọn.
- **Hậu kỳ:** color grading giảm bão hòa, sương thể tích nhẹ, bloom cho nguồn sáng, film grain và vignette rất nhẹ. Không dùng motion blur mạnh, chromatic aberration, rung màn hình hay nhấp nháy. DOF chỉ ở cảnh dẫn truyện, không trong lúc chơi. Mọi hiệu ứng có công tắc tắt.
- **Tùy chọn cần duyệt (không vào prototype):** đèn pin của Khang làm công cụ soi ánh sáng xiên. Đây thêm một vật dụng làm đổi thao tác người chơi, nên chỉ làm nếu playtest cho thấy vùng u ám khó đọc. Thứ tự xử lý: tăng nguồn sáng có động cơ ở vùng chứng cứ trước; đèn pin chỉ xét khi cách đó không đủ.
- Ngân sách hiệu năng đặt sau khi chốt phần cứng tối thiểu; chưa có số. Sương thể tích, đèn thực tế và vật liệu PBR tốn hơn greybox nên cần đo sớm: đo đường cơ sở ngay trên greybox hiện tại, rồi đo lại sau mỗi bước nâng cấp (mục 10.8).

### 10.4. UI

Sổ ghi chú, hồ sơ vật chứng và điện thoại có chất giấy, mực, ảnh cũ. Mọi minigame ở mục 6 dùng cùng bảng màu và font với sổ, để người chơi không thấy mình rời thế giới game khi mở chúng. Cỡ chữ điều chỉnh được. Tương phản chữ/nền đủ đọc ở cả cỡ nhỏ.

### 10.5. Truy cập (hình ảnh)

- Không phân biệt chỉ bằng màu; mọi vật nhìn được có bản chép chữ và mô tả hình.
- Tùy chọn giảm chuyển động camera (head bob) và tắt hiệu ứng hậu kỳ.
- Tùy chọn bật viền nổi cho vật tương tác.
- Bản chép chữ của vật chứng và bản đọc thử mật thư luôn có sẵn.

### 10.6. Âm thanh

**Nguyên tắc:**

1. Âm thanh giúp hiểu thao tác, vật và nơi chốn; không dùng để dọa và không là nguồn đáp án.
2. Mọi âm thanh mang thông tin có tín hiệu thị giác tương đương và chú thích chữ tùy chọn. Không có thông tin chỉ nằm trong âm hoặc thoại; mọi chứng cứ đọc được bằng hình và chữ.
3. Không phát lại âm thanh của cú ngã như chứng cứ. Cú ngã không có bản ghi; sự kiện chỉ được suy ra qua vật chứng. Âm ở bàn cơ cấu (T9) là âm của mô hình, tách biệt về sắc thái với hiện trường thật.
4. Không có tiếng tích tắc hay âm gợi áp lực thời gian, vì game không có timer. Không jump scare, không âm tần số cao đột ngột.
5. Âm thanh và nhạc không phản hồi đúng/sai của minigame hay của kết luận.

**Các lớp âm:**

| Lớp | Nội dung | Ghi chú |
|---|---|---|
| Môi trường | Theo khu (xem dưới) | Giảm khi xem vật để nghe rõ âm vật |
| Hiệu ứng thao tác | Bước chân theo chất sàn, cửa, cầm đặt vật | Cùng ID với vật và vật liệu |
| Vật chứng (foley) | Giấy, vải, giày trên sàn gỗ, kim loại, dây, đinh vãi | Âm chạm nhẹ khi xoay hoặc đặt |
| Cơ cấu | Xem bảng dưới | Phải đọc được bằng cả nghe và nhìn |
| Nhạc | Tối giản, ít | Không đổi theo đúng/sai |
| Thoại | Phụ đề tiếng Việt đầy đủ | Lồng tiếng chưa chốt |
| UI | Mở sổ, gắn căn cứ, xác nhận trung tính | Âm “ghép được” và “không ghép được” trung tính, không như thưởng/phạt |

**Môi trường theo khu:**

- Hồ/cầu: gió mặt hồ, nước vỗ nhẹ, chim, xe máy ở xa, lan can kẽo kẹt rất nhẹ.
- Chợ: đám đông và rao hàng ở mức nền, tiếng gấp giấy và túi.
- Trường/lớp 203: yên, quạt hoặc gió qua cửa, sàn gỗ.
- Dốc/nhà Tùng: xe máy lên dốc ở xa, gió, tiếng nhà ở.
- Xưởng: yên hơn các khu khác; gỗ co, dây thừng, bụi. Không nhạc căng.
- Văn phòng: tiếng giấy, tiếng nền nhẹ.
- Homestay, ga: âm đời thường ở mức nền, không dựng hẳn cảnh lớn.

**Âm cơ cấu** (mỗi trạng thái một âm riêng, phân biệt được khi chỉ nghe; đồng thời luôn có chỉ báo hình ở T9):

| Trạng thái | Âm |
|---|---|
| D căng | Dây kéo căng, cọt kẹt nhẹ |
| C nhả | Tiếng kim loại ngắn, hơi cao |
| L mở | Gỗ và bản lề chịu lực |
| L hồi | Lò xo hoặc đối trọng giảm tốc, kéo dài đúng bằng thời gian hồi hiển thị |
| C cài | Tiếng click thấp và đục hơn tiếng nhả |
| Dựa khi chốt cài | Gỗ chịu lực, không có tiếng chốt |

**Nhạc:** tối giản, chủ yếu ở văn phòng, lúc di chuyển giữa khu và ở kết thúc. Âm sắc gợi nghề rối và Đà Lạt xưa (guitar mộc, piano nhẹ, bộ gõ gỗ). Giai điệu giản dị, hơi hoài niệm. Ba ending khác sắc thái nhưng không thưởng/phạt: C nhẹ nhõm, A-treo lửng, A-sai nặng nhưng không giễu.

**Thoại:** bản đầu bắt buộc có phụ đề tiếng Việt đầy đủ. Lồng tiếng là quyết định sản xuất chưa chốt. Nếu có, ưu tiên giọng tiếng Việt; cụm tiếng Anh như STAND BY được đọc rõ và có chú giải. Các bản rõ của mật thư là chữ, không cần phát âm.

**Mix và truy cập:**

- Bus: Master, Nhạc, Môi trường, Hiệu ứng, Thoại, UI; thanh trượt riêng cho từng bus.
- Ducking môi trường và nhạc khi có thoại hoặc khi xem vật.
- Chú thích âm thanh bật/tắt được; chú thích cả âm cơ cấu và âm vật chứng quan trọng.
- Mục tiêu độ to khởi tạo khoảng −16 LUFS, cần kiểm bằng nghe thử.
- Pause dừng mô phỏng và hạ âm nền.

**Kỹ thuật:** nguồn WAV 48 kHz 24-bit; bản build nén. Dùng hệ audio có sẵn của Unity; chỉ thêm middleware sau review. Âm vật 3D dùng mono; ambience dùng stereo. Âm vật chứng có ID bền vững cùng vật chứng.

### 10.7. Tài nguyên và quy trình

Đà Lạt đời thường, ánh sáng đọc được; chợ có âm đám đông phù hợp. Tiếng gỗ, dây, giấy, vải và cơ cấu hỗ trợ việc hiểu thao tác. Không dùng thiếu âm thanh hoặc nhòe mặt như dấu hiệu siêu nhiên cũ.

Rối có khớp và điểm gắn dây rõ, không bộ phận lơ lửng. Có thể tái dùng rig/dây nếu kiểm đáp ứng tư thế; không giữ mặt Minh như bắt buộc. Danh tính vật chứng ổn định giữa Blender, prefab và scene.

Asset mới theo trình tự: nguồn Blender editable → lưu/mở lại → FBX → Unity prefab/material/collider → scene dẫn xuất → kiểm hiển thị và controller. Không gọi model ước lượng là tái dựng thực địa chính xác.

Không tiếp tục sửa terrain, nhà hoặc bridge chỉ vì chuyển GDD. Giữ các vùng map đã chốt và checkpoint. Bản dựng kỹ thuật chỉ dùng nội thất cần cho prototype; không dựng cả ga hoặc nhà hát trước khi vòng chơi xưởng đạt.

Cần làm trước khi chốt phong cách: một cảnh thử ở xưởng với đúng ba vật khó nhất (mép vải so với cổ tay áo, dấu giày, mép giấy) cho người chưa đọc GDD xem. Nếu họ không phân biệt được vật khớp với vật gần giống, tăng độ tương phản hoặc chi tiết, không đổi phong cách.

### 10.8. Lộ trình nâng cấp từ greybox

Hiện trạng (ảnh scene ngày 24/11/2026): cầu thang, sàn và lan can là khối phẳng màu bão hòa (nâu đỏ, xanh ngọc) dưới ánh sáng đều; hình người và rối rất ít chi tiết. Đây là greybox dùng để kiểm cơ cấu, đúng mục đích, nhưng chưa đạt Cinematic Realism u ám.

**Bước 0 — đo đường cơ sở:** trước khi đổi gì, đo hiệu năng greybox hiện tại bằng đúng quy tắc đo ở cuối mục này.

Thứ tự đề xuất, từ ít tốn mà đổi nhiều nhất:

1. **Ánh sáng và khí quyển:** bỏ ánh sáng phẳng, dựng nguồn có động cơ, sương, grading giảm bão hòa (mục 10.3). Làm trước vì đổi được không khí mà chưa cần model mới.
2. **Vật liệu:** thay màu phẳng bằng PBR (gỗ ẩm, sơn bong, sắt gỉ, sàn bê tông) cho xưởng, gác, cầu thang, lan can.
3. **Vật chứng:** làm kỹ theo mục 10.2 (vải, giày, giấy, hộp đinh và vòng bụi, dấu sàn).
4. **Dress và hình khối:** thêm chi tiết xưởng (giá, dây, dụng cụ, bụi) và hình khối thật cho lan can, cầu thang.
5. **Nhân vật và rối:** model và rig đủ chi tiết cho góc nhìn thứ nhất; rối có khớp và dây rõ.
6. **Khu cũ:** nâng hồ, chợ, trường, dốc sau khi xưởng đạt, không dựng lại cùng lúc.

Sau mỗi bước chạy kiểm hiệu năng và kiểm đọc chứng cứ (mục 14) trước khi sang bước sau.

**Quy tắc đo hiệu năng (khởi tạo, chưa là ngân sách):** đo sớm và trong cùng phiên làm việc với bước nâng cấp, không dồn về cuối. Mỗi lần đo dùng cùng máy, cùng độ phân giải và cài đặt, cùng scene xưởng, cùng một đường camera cố định (đứng ở vùng cơ cấu, vùng sàn có vệt, và chế độ xem vật), cùng cấu hình build. Ghi frame time trung bình, 1% low và bộ nhớ GPU vào một bảng theo từng bước. Khi chưa có phần cứng tối thiểu, chỉ ghi số đo và so với đường cơ sở; không tuyên bố đạt hay không đạt. Nếu một bước làm tụt rõ so với bước trước, hạ theo thứ tự: (1) sương thể tích; (2) số đèn thực và bóng đổ động; (3) texel density nền xa; (4) độ phân giải render. Không hạ chất lượng vật chứng và ánh sáng ở vùng chứng cứ để lấy khung hình; mọi hạ cấp phải qua lại gate đọc được trong cảnh u ám (mục 14). Nâng cấp làm ở nhánh/scene dẫn xuất (mục 11); không sửa scene r98.

## 11. Lưu/tải và cách ly hướng cũ

Dùng schema/save namespace riêng, không migration tự động save v2.2. Lưu: ID vật chứng, trạng thái xem/thu/đặt, mục đang cầm, lời khai đã nghe, ánh xạ mật mã, quan hệ ghi chú, giả thuyết đã thử, căn cứ gắn, đánh dấu trên bảng loại trừ (chỉ để hiển thị lại, không vào logic chấm) và trạng thái kết luận. Load giữa minigame trở lại trạng thái an toàn không nhân đôi hoặc mất đồ.

Phân biệt sự thật vụ án cố định, quan sát đã mở và kết luận người chơi; không dùng cờ đã xem thay cho cờ đã chứng minh. Ending không làm thay đổi dữ liệu sự thật. Pause dừng mô phỏng và input phù hợp; load bàn cơ cấu phải tái lập được trạng thái.

Không tuyên bố kế thừa PASS của r90–r98 cho gameplay mới. Không sửa save gốc, migration Bảo hoặc ZIP cũ trong công việc làm tài liệu này.

## 12. Phạm vi chốt và thứ tự thực hiện

1. Prototype tách biệt: xưởng → quầy Hà → quay lại xưởng; có một cảnh gặp Khải và vật mẫu để đối chiếu.
2. Kiểm cơ cấu và suy luận trước; sau đó kiểm người mới hiểu được vòng chơi và chuỗi suy luận khi không còn đoạn quay.
3. Làm lát cắt chơi xuyên suốt: văn phòng, xưởng, hồ/chợ, tiếp tân/phòng homestay tối thiểu, khu hẹn gọn; có hồ sơ và ba diễn biến ending. Các chứng cứ của lát cắt phải nằm trong những nơi thật sự được dựng; không tham chiếu tài liệu chỉ có ở khu đã cắt.
4. Mở đầy đủ trường, dốc, vườn và hậu đài nhà hát theo luồng chính; bổ sung tất cả thư và lời khai.
5. Sau hồi quy và review mới quyết định build chơi thử. Không tự tạo runner/build mới chỉ vì chốt GDD.

**Phạm vi prototype xưởng:** chỉ làm T4–T10. Không làm T1–T3 và T11; thư Hà, quầy Hà và bản nháp giấy mẫu chỉ là vật tĩnh kèm quan sát ghi sẵn, không có minigame. Hệ quả: prototype chỉ kiểm được hai kết luận “Có mặt và dàn dựng” và “Vai trò trong cú ngã” (mục 7.3); “Người gửi và yêu cầu thư” và “Động cơ” để cho lát cắt ở bước 3. Âm thanh prototype chỉ gồm bus Master, Môi trường và Hiệu ứng cùng âm cơ cấu có chú thích; các bus còn lại, nhạc và thoại làm sau. Đồ họa prototype chỉ cần cảnh xưởng và vật chứng đạt mục 10.2–10.3. Đo hiệu năng (đường cơ sở và sau mỗi bước nâng cấp) thuộc phạm vi prototype, theo mục 10.8. Không có đèn pin của Khang trong prototype.

Không đặt mục tiêu số giờ bằng cách kéo dài đường đi. Số phút cần đo sau prototype. Không thêm vụ thứ hai hoặc kết thúc mới trước khi vụ đầu hoạt động trọn vẹn.

## 13. Prototype đầu tiên — đầu vào và tiêu chí

Đầu vào nội dung: một câu chuyện mở đầu; cảnh Khải để nhớ áo/giày; thư Hà và bản nháp/giấy mẫu chỉ như vật tĩnh (không minigame, xem mục 12); R-03 và R-12 cùng thẻ buổi sửa; hộp đinh và vòng bụi trên L; lớp dấu vết mặt sàn; bàn cơ cấu T9 với bảng tình huống ở mục 7.1; cơ cấu mới; chứng cứ P1–P3; một bảng loại trừ và bảng hồ sơ nhỏ có lựa chọn chưa đủ.

Những nơi chưa dựng không xuất hiện như yêu cầu ẩn. Mẫu áo/giày trong prototype được thu qua bước điều tra rút gọn có giải thích; không giả vờ đã kiểm homestay của game đầy đủ.

Người chơi cần tự nói bằng lời thường:

- Vì sao lan can đóng lúc khám không có nghĩa nó đóng lúc ngã.
- Vì sao L mở không bền nếu không có lực giữ, và vì sao người rời đi không thể để L mở sẵn.
- Vì sao Tư ở P không thể tự giữ D (trừ khi dùng M) và vì sao M còn nguyên bụi là điều đáng chú ý.
- Vì sao có căn cứ dàn dựng sau ngã.
- Mảnh vải và giày nối với Khải thế nào, và chúng chưa chứng minh điều gì.
- Vì sao kết luận vai trò vận hành D không đồng nghĩa tự chứng minh ý định giết người, và không cho biết nhả chốt lúc nào.
- Vì sao sổ bảo dưỡng 18:00 và dấu trên chốt chưa chứng minh chốt tốt lúc ngã.

Không kiểm bằng việc nhớ mã P/T/Đ. Không yêu cầu người chơi nói lại đúng câu đội viết.

## 14. Gate kiểm chứng trước khi triển khai rộng

Tất cả các mục dưới đây đang ở trạng thái **CHƯA CHẠY** trong tài liệu này.

| Nhóm | Ca kiểm | Điều kiện đạt |
|---|---|---|
| Cơ cấu | Cài, kéo, thả, hồi, dùng móc; lặp nhiều lần | Trạng thái tái lập, không có mở thụ động ngoài luật |
| Thời gian hồi | T9: mở rồi thả, đổi vị trí rồi ngã; có và không có lực giữ | Kiểm thời gian hữu hạn; L không mở bền khi thiếu lực giữ; không còn cửa hợp lý bị bỏ sót làm đổi người vận hành D |
| Khoảng giữa nhả chốt và ngã (test chủ động) | Chạy T9 với kịch bản Khải giữ D trước, Tư ngã sau; rồi chạy ba hồ sơ: (a) đủ ba kết luận đúng, giả thuyết này để “chưa phân biệt”; (b) như (a) nhưng đánh “mâu thuẫn”; (c) như (a) nhưng đánh “phù hợp” | Cả ba cho cùng ending C, không A-sai hay A-treo; không chứng cứ nào gắn nhãn loại giả thuyết; phần giải thích sau kết thúc nêu giả thuyết này chưa phân biệt được và ghi chú của người chơi (nếu có) không được xác nhận |
| Cách ly T10 khỏi chấm | Kiểm bằng code: với cùng một hồ sơ chốt, đổi mọi đánh dấu T10 (bỏ trống, tất cả “mâu thuẫn”, tất cả “phù hợp”, ngẫu nhiên); rà để hàm kiểm kết luận và chọn ending không tham chiếu dữ liệu T10 | Ending và kết quả từng kết luận không đổi; không có tham chiếu T10 trong logic chấm |
| Vật trên L (T7) | Ba hộp gần giống; vị trí hộp và đinh vãi so với dấu giày | Chỉ một hộp ghép được; thứ tự “hộp rơi trước người đến sau” đọc được từ lớp sàn; không bị đọc thành đồng hồ giờ gây án |
| Trạng thái buổi sửa (T8) | Xếp thẻ, chọn vị trí hình nộm | Rút ra được “Tư bận tay ở P, không với tới ĐK”; không bị đọc thành bằng chứng Tư không chủ động |
| Vật chèn/điểm giữ | Thử các vật có thật, các điểm buộc trong phạm vi cơ cấu, và đối chiếu bụi trên M với vết trên đoạn dây D | Có câu trả lời quan sát được; nếu tồn tại cách phù hợp chưa giải đáp làm đổi người vận hành D thì chuỗi chưa đạt |
| Chốt hỏng gián đoạn | Dựng biến thể cơ cấu có hỏng gián đoạn cố ý (chốt kẹt, lò xo yếu) rồi cho người chưa biết đáp án khám | Biến thể hỏng để lại dấu người chơi nhìn ra (nứt, cong, mòn bất thường) và khác chốt bình thường; nếu một hỏng gián đoạn không để dấu thì thêm dấu hoặc chặn chuỗi vận hành D, không dùng “khám không thấy hỏng” làm căn cứ. Trạng thái: INCONCLUSIVE tới khi ca này chạy với người chưa biết đáp án. INCONCLUSIVE là trạng thái nội bộ của gate, không phải lựa chọn “Chưa đủ chứng minh” của người chơi; trong lúc còn INCONCLUSIVE, chuỗi vận hành D chưa được gán là đủ. Hỏi riêng người mới: “sổ 18:00 cho biết gì về chốt lúc ngã?” |
| Hiện trường | L hồi đóng nhưng người đến sau dàn dựng | P2 vẫn đọc được; không còn dựa vào vết cài chốt để nói có người đóng L |
| Đối chiếu | Áo cùng màu, vải cùng loại nhưng không khớp mép; giày gần giống | Không coi tương tự chung là cùng một vật |
| Suy luận | Chỉ P2; chỉ P3; đủ chuỗi; suy ý định | Không đủ thì cho chưa đủ; không tự suy chủ ý gây chết |
| Kết thúc | Đủ bốn mục; bỏ ngỏ; sai thư; sai động cơ; sai người vận hành D | Hành động đúng loại kết luận, không tự bắt người cho mọi lỗi; để ý định ở “chưa đủ” không đẩy sang A-treo |
| Cầm/xem | Mở UI, trả vật, đặt sai, đổi khu; chọn–đặt bằng bàn phím và tay cầm | Không mất hoặc nhân đôi chứng cứ, input rõ, không bắt buộc kéo thả |
| Lifecycle | Pause, save/load giữa T9, ghép giấy, bảng loại trừ, chốt hồ sơ | Tái lập trạng thái, không lộ nội dung chưa xem, không đụng save cũ |
| Người mới | Chơi mà chưa đọc GDD, được phép phản biện | Hiểu ba phát hiện và nêu được căn cứ dù không có đoạn quay; hỏi riêng “hộp đinh cho biết giờ nào” và “Tư tự mở L được không”; ghi lỗi thực thay vì mặc định đạt |
| Hình ảnh | Silhouette 26 tư thế ở độ phân giải thấp; ba mảnh vải/giày gần giống; chế độ xem vật | Người mới phân biệt đúng; nếu không, tăng chi tiết hoặc tương phản chứ không đổi phong cách |
| Đọc được trong cảnh u ám | Xưởng ở ánh sáng u ám mặc định, màn hình không hiệu chỉnh, độ sáng thường | Người mới thấy và phân biệt dấu giày, vệt trượt, vòng bụi mà không chỉnh gamma; nếu không, tăng nguồn sáng có động cơ ở vùng chứng cứ, không làm sáng cả cảnh |
| Hiệu năng | Đo đường cơ sở trên greybox rồi sau mỗi bước ở mục 10.8; cùng máy, cùng đường camera, cùng phiên | Có bảng số đo theo bước; mỗi lần hạ cấp vẫn qua gate đọc được; chưa có phần cứng tối thiểu thì chỉ ghi nhận, không ghi PASS |
| Âm thanh | Chú thích; bus riêng; ba âm C nhả, C cài, L hồi | Mọi âm mang thông tin có tín hiệu hình tương đương; nghe riêng phân biệt được; không jump scare; mức to đạt mục tiêu |
| Nguồn quy trình | Tên thủ tục và cách xử lý cuối | Chỉ dùng nghiệp vụ đã kiểm nguồn; nếu chưa thì giữ mô tả trung tính |

Nếu gate cơ cấu/suy luận không đạt, sửa đúng cơ cấu hoặc vật chứng liên quan và kiểm lại. Không tự thêm hàng loạt đồ, NPC hay nhánh để che mâu thuẫn. Thay đổi ảnh hưởng lời giải phải cập nhật cùng lúc cơ cấu, vật chứng, hồ sơ và ending.

## 15. Khác biệt quan trọng với v3.6

- **Bỏ hoàn toàn đoạn quay sửa rối** và việc điện thoại quay cảnh sửa. Điện thoại chỉ còn liên lạc, việc trước mắt và hồ sơ.
- Phần đoạn quay từng gánh được chuyển cho T7 (L đóng khi bắt đầu làm), T8 (Tư bận tay và tầm với), T9 (luật hồi, M, vật chèn) và luật cơ cấu mới ở mục 3.3 (luật 8 và 9).
- **Mất khả năng loại** giả thuyết “Khải giữ D mở trước, Tư ngã sau”. Giả thuyết đó chuyển xuống tầng ý định và “Chưa đủ chứng minh”; vai trò vận hành D vẫn đứng.
- Kết luận “Vai trò trong cú ngã” đổi từ nhả cơ cấu khi Tư ở mép sang vận hành D khi Tư ở P và dựa vào L, rồi che giấu. Gate duyệt chuỗi chỉ chặn diễn biến làm đổi người vận hành D.
- Bàn dựng lại hình nộm tự do được thay bằng bàn cơ cấu rút gọn (T9) với bảng tình huống hữu hạn và bảng loại trừ (T10). Thêm minigame T6, T7, T8, T10; đánh số T1–T11.
- Thêm thao tác chọn–đặt song song với kéo thả; sửa quy tắc “không yêu cầu drag chính xác” cho khớp với các minigame mới.
- Mục 10 mở rộng thành đồ họa, âm thanh và tài nguyên; thêm gate hình ảnh và âm thanh ở mục 14.
- Thêm “quét sàn sân khấu khoảng 18:00” vào bảng thời gian mục 3.6 để đinh vãi có mốc trước.
- Bản rà sau review: thêm nguồn thứ hai loại “Tư dùng M” (dây D không vết móc), làm rõ Tư không tự mở L khi D chùng, giới hạn prototype ở T4–T10, sửa lỗi gõ ở luật 8, đổi mã nguồn động cơ M1–M6 thành Đ1–Đ6 để khỏi trùng móc M. Rà lần hai: thêm hai quan sát độc lập và gate riêng cho giả thuyết chốt hỏng gián đoạn, thêm test chủ động cho khoảng giữa nhả chốt và ngã, chốt hướng Cinematic Realism u ám thay hướng cách điệu, bỏ mã V/R không còn định nghĩa.
- Rà lần ba: làm rõ luật 6 (dòng thử 18:00 chỉ chứng minh chốt tốt tại mốc đó; chuỗi ở INCONCLUSIVE tới khi test người mới chạy), tách T10 khỏi logic chấm và thêm ca kiểm bằng code, thêm quy tắc đo hiệu năng sớm (bước 0 ở mục 10.8) cùng hàng gate hiệu năng, ghi rõ đèn pin không vào prototype.
- Giữ nguyên các thay đổi của v3.6 so với v3.5: cơ cấu lan can tự hồi, P2 dựa dấu sau ngã, mảnh vải và mép giấy, tách vai trò gây ngã/dàn dựng/ý định, bốn kết luận và quy tắc C/A-treo/A-sai. Bản v3.5 giữ riêng để tra cứu.

## 16. Quyết định cuối cùng và việc còn lại

**Đã chốt để làm:** hướng điều tra thuần thực; một vụ án; Khang; gánh rối và vụ chuyển bán; Khải; năm khu đầu mối; bảng tư thế; cơ cấu tự hồi; P1–P3 không có đoạn quay; chuỗi minigame T1–T11; hồ sơ bốn mục; C/A-treo/A-sai; namespace save mới; phong cách Cinematic Realism u ám; prototype xưởng trước khi mở rộng.

**Cần sản xuất, không còn là lựa chọn cốt truyện bỏ ngỏ:** hình 26 tư thế, lời thoại theo từng NPC, bản ghi vật chứng, scene xưởng, hộp đinh và vòng bụi, ba bộ vật gần giống (vải, giày, hộp), asset cơ cấu, bảng tình huống T9, bộ âm thanh cơ cấu và vật chứng, nhạc, và UI. Các tài nguyên này phải theo đáp án đã chốt, được kiểm khả năng đọc và tính nhất quán trước tích hợp.

**Cần kiểm chứng trước phát hành:** kích thước và hồi cánh trong engine; giả thuyết thay thế; độ đọc dấu vết và chuỗi T7–T9 khi không có đoạn quay; trạng thái chốt lúc ngã (gate “Chốt hỏng gián đoạn”, đang INCONCLUSIVE); hiểu của người mới; nghiệp vụ và trình bày cuối; phong cách hình ảnh và âm thanh; hiệu năng và lifecycle. Không gọi chúng là PASS bằng việc tài liệu đã hoàn thành.

**Quyết định còn bỏ ngỏ:** lồng tiếng hay chỉ phụ đề; phần cứng tối thiểu và ngân sách hiệu năng; đèn pin của Khang (giữ là tùy chọn cần duyệt, chỉ xét nếu gate đọc được trong cảnh u ám không đạt sau khi đã tăng nguồn sáng có động cơ).

Chốt nội dung có nghĩa ngừng mở rộng hoặc đổi hướng theo từng vòng góp ý chung. Từ đây chỉ sửa khi prototype, kiểm nguồn hoặc playtest chỉ ra vấn đề cụ thể có thể mô tả và kiểm lại.
