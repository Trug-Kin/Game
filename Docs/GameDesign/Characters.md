# Nhân vật và yêu cầu sản xuất

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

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


## Hợp đồng model/thoại
| Nhân vật | Đặc điểm/đạo cụ theo nội dung | Giới hạn |
|---|---|---|
| Khang | FP, người điều tra không năng lực | Không chốt tuổi/cấp bậc ngoài GDD |
| Khải | Áo thiếu cổ tay và giày mòn/khuyết gót | Không hiện tên như feedback xác nhận đáp án |
| Tư | Dụng cụ sửa R12, hộp đinh, vị trí P | Không tái diễn animation sự thật như nguồn chứng cứ |
| Bảo | Tựa lan can cầu | Không thay pose thành câu cá |
| Hà | Quầy, phiếu hàng, kênh trả giấy | Không tạo kênh liên lạc bí mật chưa giới thiệu |
| Mai | Bản dịch/biên bản/hộp đạo cụ lớp203 | Lời phản đối của Khải phải có trước chốt |
| Tùng | Hành lý ở nhà/dốc | Đi xa không là bằng chứng có tội |
| Lan | Sân/lối vào và thư cuối | Chỉ bà biết nơi cất rối còn lại |
| Henri | Sổ và bảng26 tư thế | Đã mất, không siêu nhiên |
| Phương/chủ homestay | Liên lạc/quyền thu mẫu | Cấp quyền không tự thu mẫu |

Assets/Art/Characters và Assets/Art/Models chỉ là ứng viên tái dùng, chưa duyệt art/redistribution. Không gán model với nhân vật mới theo tên folder legacy. N3 model/rig/idle/walk/talk/interact, N2 thoại/phụ đề, N1 animation logic. Bàn giao editable/FBX/meta/material/collider/nguồn license/ảnh nhìn gần. Không tự đặt thêm ngoại hình mang ý nghĩa chứng cứ.

---

# AUDIT NHÂN VẬT — PHASE 1 (`#8` / `P2-006`, 04/12/2026)

> **Quy tắc truy xuất & Phân loại:** Chỉ giữ nguyên canon tại GDD v3.7 ([GameDesignDocument.md](GameDesignDocument.md)), [Story.md](Story.md), [Locations.md](Locations.md) và bảng gốc phía trên. Mọi nhận xét phân tích được gắn nhãn `[CONTRACT]`, `[INFERENCE]`, `[PROPOSAL]` hoặc `[UNKNOWN]`; **không** nâng suy luận/đề xuất chưa duyệt thành canon.

## 3. Character Consistency Matrix (Ma trận đối chiếu nhân vật)

| Nhân vật | Vai trò & Mối quan hệ (Canon) | Động cơ (Canon) | Thông tin nhân vật BIẾT (Canon) | Thông tin nhân vật CHƯA BIẾT / Giới hạn (Canon) | Lời khai & Quyền hạn gameplay hiện hành | Hành động & Thời điểm xuất hiện (Canon) | Mức độ liên quan & Phân loại chứng cứ |
|---|---|---|---|---|---|---|---|
| **Khang** | Người điều tra (nam, FP, không siêu năng lực). Đồng nghiệp của **Trung úy Phương**. *(GDD §2.1)* | Thực hiện điều tra, lập hồ sơ dựa trên quan sát/chứng cứ; không đặt sẵn việc bắt người trái hồ sơ. *(GDD §2.1, §8)* | Toàn bộ vật chứng, lời khai, tài liệu thu được theo tiến trình người chơi; không biết sẵn sự thật tác giả. | Không biết trước nội dung 5 thư, thủ phạm hay ý định chủ quan của Khải. Tuổi/cấp bậc không tham gia câu đố. *(GDD §2.1)* | Không có lời khai NPC; là chủ thể ghi `ObservationRecord`, `notes` (T10) và chọn 4 kết luận (2 trong prototype). | Từ sáng hôm sau (`06:30+`) tại Văn phòng → Xưởng → 5 khu đầu mối → Nhà hát/Homestay → Vườn Lan → Ga. *(GDD §4)* | **Nhân vật chính (PC).** Hành động kết thúc chạy theo hồ sơ đã chốt. |
| **Ông Tư** | Chủ gánh rối cũ, **nạn nhân** tại xưởng. Quen biết cả nhóm gánh cũ; là người duy nhất Bà Lan còn chịu nghe. *(GDD §2.2)* | 12 năm trước: khởi xướng chuyển bán 3 rối cổ để **trả nợ cho gánh**. Tối án: duy trì xưởng, sửa `R-12`, từ chối thuyết phục Lan cho Khải. *(GDD §3.1, §3.2)* | Biết vụ chuyển bán 3 rối cổ 12 năm trước, việc đuổi Khải, và cách vận hành/bảo dưỡng cơ cấu `L/C/D/M` (thử lúc `~18:00`). | **KHÔNG biết chỗ cất hiện tại** của bộ rối còn lại (chỉ Bà Lan biết). Khi quay lên `P` sửa `R-12`, hai tay bận việc; không thấy mặt người ở `ĐK` hay ý định sau lưng (nếu Khải mở trước). *(GDD §2.2, §3.3)* | **Đã chết** (chỉ để lại dấu vết hiện trường, sổ nghề bảo dưỡng `~18:00`, thẻ sửa `R-12`). | `~18:00`: ghi thử nhả–hồi–cài đạt & quét sàn. `~20:25–20:40`: đối thoại với Khải tại hậu đài, từ chối, lên gác `P` đặt hộp đinh lên `L`, sửa `R-12` rồi ngã xuống sân khấu (`~20:40`). *(GDD §3.4, §3.6)* | **Nạn nhân trung tâm.** Tuyệt đối không dùng animation tái diễn sự thật thay chứng cứ. |
| **Khải** | Cựu thành viên gánh rối cũ trở về, lưu trú tại **Homestay**. Bị nhóm cũ đổ oan 12 năm trước. *(GDD §2.2, §3.1)* | **Bức xúc/oán giận** vì bị gán tội mất rối và đuổi; sau nhiều năm ra nước ngoài coi bộ rối cổ là **"khoản bù cho 12 năm"** (`Đ6`); muốn minh oan lẫn chiếm bộ rối. Không thiết kế sẵn kế hoạch giết người từ trước. *(GDD §3.1, §3.2)* | Biết mật mã tư thế A–Z của Henri (`STAND BY`); biết ai từng giữ vai trò gì 12 năm trước (`Đ1–Đ5`); biết mình tới xưởng, giữ `D` khi Tư dựa `L` (`~20:40`), quấn dây và đặt `R-03`. | **Không biết chỗ Lan cất bộ rối** nên phải hỏi trực tiếp rồi gửi 5 thư dò manh mối và ép Tư thuyết phục Lan. *(GDD §2.2, §3.2)* | Phủ nhận từng tới xưởng *(GDD §3.7 Chuỗi 2)*. **[Nhận xét kiểm toán]:** Trong runtime code `FullApprovedStatements` hiện **chưa** có thoại của Khải tại xưởng/homestay (`#36/#37` phải viết thoại phủ nhận nhưng không gắn nhãn "nói dối = hung thủ"). | Xuất hiện sớm để người chơi nhớ **áo sờn cổ tay & giày khuyết gót** *(GDD §2.3)*. Trước án: hỏi Lan bị từ chối → gửi 5 thư (`letter.*`). Tối án: `17:30–20:05` ăn tối homestay; `20:05` giao chìa; `~20:25` tới xưởng; `~20:40` giữ `D` làm `C` nhả, thả `D`, dàn dựng `R-03`; `~21:00` rời hẻm; `22:15` nhận chìa. *(GDD §3.6)* | **Hung thủ vận hành `D`, người gửi thư & dàn dựng.** Chỉ kết luận vai trò thao tác & dàn dựng; ý định/thời điểm nhả chốt là `Chưa đủ chứng minh`. |
| **Bà Lan** | Từng giữ kho gánh rối; nay sống trong khu vườn có hàng rào kín. Chỉ còn chịu nghe mỗi Ông Tư. *(GDD §2.2)* | 12 năm trước: ký xuất kho 3 rối bán rồi **giấu phần còn lại** khỏi Kho Sáu để giữ phần rối cổ còn lại; nay sợ hãi trước thư đe dọa công khai vụ bán cũ. *(GDD §2.2, §3.1, §3.2)* | `[CANON]` Biết vụ bán 3 rối cổ, biết Khải phản đối rồi bị đổ oan (`Đ4`), **người duy nhất biết chỗ cất bộ rối còn lại**, biết Khải từng tới hỏi kho và nhận thư cuối (`NINE AT NIGHT. OR THE OLD SALE COMES OUT.`). `~21:00` thấy **bóng người** rời hẻm về hướng homestay. | **Không thấy mặt** bóng người lúc `~21:00` *(GDD §3.6)*. Không có mặt tại xưởng nên không biết thao tác ở `ĐK`. Ngày dương lịch cụ thể của thư hẹn là `UNKNOWN` ngoài câu chữ `GDD §5.2`. | Lời khai trước chốt (`Đ4` — Khải hỏi kho, gây sức ép, sự thật lõi về vụ chuyển rối & xác nhận đối chiếu `Đ3`); bóng người `~21:00`; chi tiết thanh toán và vai trò riêng của Lan có thể nói đầy đủ tại ending C. *(GDD §3.7)* | Sống ẩn trong vườn; được mở tuyến sau khi giải thư Bảo/được Bảo chỉ đường (`bao.direction.lan`); cần được bảo vệ và xuất hiện liên quan cuộc hẹn tại ga ở ending. *(GDD §4, §8)* | **Nhân chứng cốt lõi & người cần bảo vệ.** `[CONTRACT / PLANNED]` Lời `Đ4` xác nhận Khải phản đối **bắt buộc** phải có trước chốt ở `#37`, hiện chưa có producer thoại trên `main`. |
| **Ông Bảo** | Từng tháo và kéo rối; nay thường tựa lan can **cầu Ông Đạo / Hồ Xuân Hương**. *(GDD §2.2, §4)* | Đóng thùng 3 rối cổ 12 năm trước; chọn **im lặng** vì nghĩ nói ra cũng không thay đổi được gì. *(GDD §2.2)* | Biết việc đóng thùng 3 rối 12 năm trước, biết quy ước chữ rối, biết chỗ ở hiện tại của Bà Lan (`bao.direction.lan`). | Không biết chỗ Lan giấu rối; không chứng kiến vụ ngã ở xưởng. | Nhận thư `letter.bao` (`WHO KEEPS THE STORE KEY? ASK LAN. KEEP QUIET.`); chỉ vị trí vườn Bà Lan sau khi người chơi giải xong `letter.bao` (`FullInvestigationProducers.cs`). | Đứng tựa lan can cầu Ông Đạo xuyên suốt các lượt ghé Hồ/cầu (giữ nguyên pose, không đổi thành câu cá). *(Characters.md)* | **Nhân chứng tuyến mật thư & đầu mối tới Lan.** Không phải hung thủ. |
| **Chị Hà** | Từng phụ trách hậu cần; nay bán hàng tại **Chợ đêm**. *(GDD §2.2, §4)* | Tổ chức vận chuyển 3 gói hàng 12 năm trước (`Đ2`), giữ im lặng chung để che chuyện cũ. *(GDD §2.2)* | Biết 3 gói hàng và ngày giao (`Đ2`), biết nhận thư `letter` (`WHERE DID THE THREE CRATES GO? SEND WORD.`) và kênh nhận/trả giấy tại quầy mình. | Không biết nội dung trong thùng nếu chỉ nhìn phiếu `Đ2` *(GDD §3.7)*; không biết chỗ cất rối mới của Lan hay việc ở xưởng tối án. | Xác nhận phiếu giao 3 gói & ngày giao (`ha.receipt.facts`) và hướng dẫn kênh nhận/trả giấy (`ha.channel.paper`) trong `FullInvestigationProducers.cs`. | Đứng bán tại quầy chợ đêm; hỗ trợ nhận bản trả lời mật mã `STAND BY. AGREED. STATION. NINE AT NIGHT.` ở cuối vòng điều tra (`TrySendReply`). *(GDD §5.2)* | **Nhân chứng hậu cần & điểm phát hồi đáp.** Không phải hung thủ. |
| **Cô Mai** | Từng dịch thư cho gánh; nay dạy học tại **Trường Đà Lạt / lớp 203**. *(GDD §2.2, §4)* | Che giấu việc từng **dịch bản thỏa thuận bán rối** và giữ bản nháp (`Đ5`) cùng biên bản gánh (`Đ3`). *(GDD §2.2)* | Biết nội dung thỏa thuận bán 3 rối cổ (`Đ5`), giữ biên bản quy lỗi Khải (`Đ3`), **biết Khải từng phản đối vụ bán**, biết chỗ tìm sổ Henri ở hậu đài nhà hát (`mai.direction.theatre`), giữ thư `letter.mai` lẫn trong hộp đạo cụ cũ & sổ nhận hộp. | Chưa xác nhận việc thanh toán có hoàn tất hay không (`Đ5` *"chưa xác nhận thanh toán"*, *GDD §3.7*); không chứng kiến vụ ngã. | Chỉ đường tới hậu đài nhà hát (`mai.direction.theatre`), giao/cho xem `Đ3`, `Đ5`, hộp đạo cụ có thư `letter.mai` và lời khai về việc **Khải phản đối** trước chốt. *(GDD §3.7, §4)* | Xuất hiện tại lớp 203 Trường Đà Lạt khi người chơi điều tra tuyến trường học. | **Nhân chứng tài liệu cũ & người xác nhận oan ức của Khải trước chốt.** |
| **Anh Tùng** | Thành viên trẻ ngày trước; nay chuẩn bị rời Đà Lạt, nhà ở **Dốc lấy cảm hứng Dốc Nhà Bò**. *(GDD §2.2, §4)* | Từng đi cùng chuyến giao hàng cũ (`Đ2`); rời Đà Lạt là việc cá nhân (không phải chạy trốn). *(GDD §2.2, §4)* | Biết chuyến giao hàng cũ và việc mình nhận thư `letter.tung` (`DO YOU STILL SEE LAN? SEND WORD.`). | Không biết chỗ Lan giấu rối; không chứng kiến vụ ngã tại xưởng. | Khai về chuyến giao hàng cũ khi được hỏi lại (`T11`). **[Nhận xét kiểm toán]:** Trong runtime code hiện chưa có lời khai của Tùng; thuộc phạm vi viết thoại `#37`. | Xuất hiện tại nhà trên dốc cùng hành lý chuẩn bị rời Đà Lạt *(Characters.md §Hợp đồng)*. | **Nhân chứng bổ trợ (red herring hợp lý nhưng vô tội).** Rời thành phố **không** là bằng chứng có tội. |
| **Ông Henri** | Người thầy cũ của gánh rối; **đã mất**. *(GDD §2.2)* | Truyền nghề rối quốc tế; để lại ý nguyện *"không bán, không chia"* bộ rối cổ (`Đ1`). *(GDD §3.1)* | Nắm toàn bộ sổ nghề, khẩu lệnh `STAND BY` và bảng 26 tư thế A–Z. | Đã mất trước sự kiện chính; **không có bí mật siêu nhiên**. *(GDD §2.2)* | Không có thoại; hiện diện qua sổ nghề và bảng tư thế tại phòng hậu đài **Nhà hát**. | Xuất hiện gián tiếp qua tài liệu tại hậu đài nhà hát (`henri`, `Đ1`). *(GDD §4)* | **Nguồn lịch sử & công cụ giải mã.** Không là nhân vật hành động trong vụ án. |
| **Trung úy Phương** | Đồng nghiệp của Khang tại **Văn phòng điều tra**. *(GDD §2.3, §4)* | Hỗ trợ đúng thủ tục điều tra, nhắc Khang phân biệt điều quan sát được với kết luận; không đưa đáp án. *(GDD §2.3)* | Biết quy trình liên lạc và yêu cầu thu mẫu (`test.samples`) tại phòng Khải; chỉ đầu mối kiểm tra nơi Khải lưu trú (`phuong.direction.homestay`). | Không tự thu mẫu thay Khang; chưa có tên văn bản/thẩm quyền nghiệp vụ cứng (`GDD §7.4`). | Trong `FullInvestigationProducers.cs`: `phuong.direction.homestay` và `phuong.samples.origin` (giải thích áo/giày thu tại phòng Khải). | Xuất hiện tại Văn phòng điều tra / liên lạc qua điện thoại. | **Đồng nghiệp hỗ trợ thủ tục & chốt nguyên tắc điều tra.** Không bao giờ trở thành hung thủ. |
| **Chủ homestay** | Chủ nhà trọ nơi Khải lưu trú; **nhân chứng độc lập**. *(GDD §2.3)* | Làm ăn bình thường, cung cấp sổ ra vào và quan sát thực tế cho cơ quan điều tra. | Biết Khải ăn tối `17:30–20:05`, giao chìa `20:05`, nhận lại chìa `22:15` qua sổ ra vào (`log.homestay`). | Không biết Khải đi đâu trong khoảng `20:05–22:15`, và sổ chìa không chứng minh mọi phút trước `20:05`. *(GDD §3.6)* | Lời khai bữa tối & giao/nhận chìa (`#37` phải viết đầy đủ và nhấn mạnh giới hạn không chứng minh từng phút). | Tại quầy tiếp tân Homestay khi Khang tới xác minh lưu trú. | **Nhân chứng mốc thời gian ngoại phạm / rời trọ.** Không trở thành hung thủ. |

## 4. Phát hiện mâu thuẫn & ghi nhận kiểm toán nhân vật (`#8`)

1. **[MINOR — `CHAR-KHAI-APPEAR`]** GDD §2.3 / `Characters.md` ghi *"Khải xuất hiện sớm. Người chơi nhìn thấy áo khoác có phần cổ tay sờn và đế giày có chỗ mòn"*, đồng thời trong `Catalog_PREVIEW_TEST_ONLY.asset` tồn tại item `khai` ở `location: workshop`. Nếu đưa Khải xuất hiện tại xưởng ngay đầu game (`#36`), cần làm rõ ngữ cảnh hợp lý (Khải tới xưởng sáng hôm sau như người quen cũ hoặc người giao tin) và **tuyệt đối không để `khai` thành vật có thể "nhặt"** (`Collected`) mới mở quyền `test.samples` như bug cấu hình trong `Catalog_PREVIEW_TEST_ONLY.asset` (`requires: Collected("khai")`).
2. **[MAJOR — `CHAR-MOTIVE-GATE`]** GDD §3.7 yêu cầu: *"Lời Mai về việc Khải phản đối và lời Lan xác nhận đối chiếu với Đ3; không để câu 'bị đổ oan vì phản đối' chỉ có trong bản dành cho tác giả."* Hiện tại trong runtime `FullApprovedStatements`, cả Mai và Lan đều chưa có lời khai này. Đây là **đầu vào bắt buộc** phải hoàn chỉnh trong Issue `#37`.
3. **[UNKNOWN / PROPOSAL — `CHAR-NAMING-ANON`]** "Chủ homestay" và "người giao hộp đạo cụ" cho Cô Mai (`GDD §4`) hiện chưa có tên riêng trong canon (`UNKNOWN`); giữ nguyên danh xưng mô tả nghề nghiệp (`Chủ homestay`, `người giao`) trong `#37`, mọi tên riêng bổ sung nếu đề xuất phải đánh dấu `PROPOSAL` chờ Chủ dự án duyệt.
4. **[PROPOSAL — `CHAR-TUNGLING`]** Gợi ý làm rõ trong thoại `#37` lý do Tùng rời Đà Lạt (tìm việc nơi khác / dọn nhà bình thường) để người chơi hiểu rõ vì sao hành lý không phải dấu hiệu bỏ trốn, tránh ngộ nhận trước khi có dữ kiện cơ cấu. *(Trạng thái: `PROPOSAL`, chưa tự đưa vào canon.)*
