# Địa điểm và phạm vi

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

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


## Map contract
Tên scene là đề xuất, chưa tạo file mới. Hiện khu dùng chung scene tích hợp preview, không tạo scene rỗng cho đủ danh sách.

### Xưởng — Workshop (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Cơ cấu/P1–P3/T4–T10 |
| Phạm vi/địa hình/kiến trúc | Gác/sân khấu/hậu đài nhỏ; giữ dấu trước thử; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Tư/Khải theo nội dung; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Cơ cấu/P1–P3/T4–T10; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | World/Xưởng; Art/InvestigationV36, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 1; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Hồ/cầu Ông Đạo — XuanHuongLake (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Thư và T1 |
| Phạm vi/địa hình/kiến trúc | Tuyến hồ/cầu hiện có, pose tựa lan can; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Bảo; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Thư và T1; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | Map_r107_reused_LOCAL; Art/Environment/LakeGateMarket*, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 3; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Chợ đêm — DaLatNightMarket (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Thư/phiếu/nhận-trả giấy/T1/T3 |
| Phạm vi/địa hình/kiến trúc | Quầy/tuyến đã có, không cả chợ; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Hà; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Thư/phiếu/nhận-trả giấy/T1/T3; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | Art/Environment/JourneyV48, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 3; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Trường/lớp203 — DaLatSchool (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Bản dịch/biên bản/thư/hộp/sổ nhận |
| Phạm vi/địa hình/kiến trúc | Hành lang và lớp đủ nguồn; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Mai; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Bản dịch/biên bản/thư/hộp/sổ nhận; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | Map_r107_reused_LOCAL/JourneyV48, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 4; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Dốc/nhà Tùng — NhaBoSlope (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Hành lý/lời khai chuyến giao/T1/T11 |
| Phạm vi/địa hình/kiến trúc | Dốc lấy cảm hứng, không tái dựng đo đạc; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Tùng; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Hành lý/lời khai chuyến giao/T1/T11; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | Map_r107_reused_LOCAL/JourneyV48, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 4; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Vườn/nhà Lan — LanGarden (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Thư cuối/lời khai/bảo vệ |
| Phạm vi/địa hình/kiến trúc | Sân/lối vào nhỏ, không vườn lớn; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Lan; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Thư cuối/lời khai/bảo vệ; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | World/Vườn và map cũ cần audit, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 4; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Nhà hát/hậu đài — PuppetTheatre (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Sổ nghề/bảng tư thế/Đ1 |
| Phạm vi/địa hình/kiến trúc | Một phòng hậu đài, không toàn nhà hát; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Nguồn Henri; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Sổ nghề/bảng tư thế/Đ1; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | Proxy nguồn sổ cần kiểm nội dung, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 4; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Homestay — Homestay (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Sổ/nháp/áo/giày/T2/T5 |
| Phạm vi/địa hình/kiến trúc | Tiếp tân+một phòng, không chuyển mẫu sang xưởng; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Chủ/Khải; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Sổ/nháp/áo/giày/T2/T5; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | World/Homestay; Feedback07/Mau_*, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 2; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Văn phòng — InvestigationOffice (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Mục tiêu/quyền/hồ sơ/chốt |
| Phạm vi/địa hình/kiến trúc | Một phòng hub, không tự đáp án; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Phương/Khang; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Mục tiêu/quyền/hồ sơ/chốt; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | World/Văn phòng; Gameplay/ModalRoot, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 2; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |

### Ga Đà Lạt — DaLatRailwayStation (đề xuất)

| Mục | Nội dung |
|---|---|
| Vai trò/mục tiêu | Khu hẹn và hành động ending |
| Phạm vi/địa hình/kiến trúc | Một khu hẹn, không toàn ga; tỷ lệ FP phù hợp, không mở rộng thành phố |
| Vào/ra/tuyến | Location permission/spawn theo N1, có lối quay lại an toàn và thông tin mới |
| Mốc nhận diện | Kiến trúc/đạo cụ địa phương theo ảnh nguồn được phép, ghi phần ước lượng |
| NPC/hội thoại | Theo hồ sơ; N2 speaker/điều kiện hỏi lại/nguồn GDD, không tình tiết mới |
| Vật chứng/minigame | Khu hẹn và hành động ending; nguồn thật đúng location, không fixture |
| Trigger/mở | Đầu mối/quyền theo IntegrationGuide; không tự cấp bằng spawn |
| Asset hiện có | Proxy hẹn chưa nghiệm thu scene, chỉ ứng viên, chưa duyệt hình/quyền |
| Model/asset thiếu | N3 đối chiếu geometry/collision/đạo cụ/NPC/chi tiết cận cảnh theo Minigames; mapping thiếu thì BLOCKED |
| Texture/material | PBR/UV/pivot đúng, density vật chứng ưu tiên, không màu đáp án |
| Lighting | Có động cơ, đọc dấu; baseline§10.8 trước nâng cấp |
| Audio | Ambience/foley theo AudioDirection, không âm chứng cứ ngoài GDD |
| UI | Prompt/thoại/inspection/hồ sơ/transition, không lộ chưa xem |
| Owner | anvodangiu môi trường; Trug-Kin tích hợp; MeDoon33 nội dung/UI/audio |
| Dependency/thứ tự | Nhóm 5; contract và xưởng trước, không xây mới trong lượt chuẩn hóa |
| Nghiệm thu | Native đi không kẹt/xuyên, E đúng nguồn, permission/return/input đúng, license hồ sơ, ảnh đọc dấu và perf cùng phiên |
