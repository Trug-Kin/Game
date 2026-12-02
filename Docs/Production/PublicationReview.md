## Kiểm public bổ sung — dữ liệu đường dẫn máy cá nhân

`Assets/Scripts/Editor/ConRoiR29Inventory.cs:10` có đường dẫn người dùng cục bộ được xác minh bằng đọc source. Chưa chỉnh code trong lượt baseline; cần Trug-Kin xử lý dữ liệu máy cá nhân và kiểm lại trước public. Không đăng giá trị đường dẫn vào Issue. Đây là gate privacy riêng với asset license và spoiler history; Issue#105. Không gọi regex secret của48tài liệu là kiểm secret/privacy toàn game.

## Quyền công khai — checkpoint 03/12/2026

Repo Public, default main, push/admin có quyền; không có remote main theo kiểm trước commit. Bốn local commit đã chứa nội dung vụ án/ending trong Docs/GameDesign/Gameplay.md; push main công khai cả lịch sử. Chưa có quyết định chủ công khai nội dung hoặc tự chuyển Private. Không push dù đã redact HEAD. Manifest mới:5.473payload chưa rõ nguồn,457source,6.141metadata,9ledgerCC0;17file lớn1.311.873.224bytes/bốn>100MiB. Không coi unverified là infringement. LFS3.5.1 có sẵn; quota INCONCLUSIVE. Không tự mua/đổi visibility/cắt dependency. Local docs commit hợp lệ được làm, game baseline chưa phát hành.


---

# Lịch sử trước checkpoint (không dùng thay trạng thái hiện hành)

# Gate quyền công khai và file lớn

Căn cứ: GDD v3.7; cập nhật sản xuất 27/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Repo xác minh Public, không tự đổi visibility hoặc đặt license. Không in token. Kiểm kê dưới đây là danh sách cần chứng từ, không kết luận pháp lý rằng asset vi phạm. Quyền dùng trong game khác quyền phân phối file nguồn trong public Git. ASSET_SOURCES cũ không có sổ quyền đầy đủ cho asset sẵn có.

Câu hỏi trước có nêu hoodie.zip/Model.rar/ảnh tham chiếu ở repo gốc; các ví dụ đó chưa được xác nhận nằm trong bản preview sao chép. Danh sách thực tế dưới đây mới là căn cứ gate của bản chính thức. Không cắt dependency để đẩy project thiếu.

| File thực tế | Bytes | Gate |
|---|---|---|
| Assets\ConRoiGame\Audio\Chợ vắng.wav | 176444 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\Drone.wav | 176444 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\Gió mặt hồ.wav | 176444 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\Gió trên dốc.wav | 176444 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\Gỗ va.wav | 3570 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\Phòng trọ.wav | 176444 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\Thông báo.wav | 7098 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\V39_Step.wav | 5776 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\V39_Wire.wav | 14156 | Chưa đối chiếu chứng từ redistribution |
| Assets\ConRoiGame\Audio\Đồng hồ lớp.wav | 176444 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Gameplay\LakeR37\Close.wav | 5776 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Gameplay\LakeR37\Paper.wav | 10186 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Gameplay\LakeR37\Place.wav | 7100 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV40\PageTurn.wav | 62444 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV40\Receiver.wav | 23084 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV41\PaperRustle.wav | 62444 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV41\ParcelCloth.wav | 76844 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV41\Watering.wav | 153644 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\LakeGateMarketV32\LakeGateMarketContext.fbx | 58499660 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\LakeGateMarketV33\RouteSurfaces.fbx | 132534684 | Chưa đối chiếu chứng từ redistribution; vượt100MiB, cần LFS/quota |
| Assets\Art\Environment\JourneyV48\DamR100\D99_FLOWERS_Red_2_BoundR100.asset | 60913271 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\DamR98\L98_35_BoundR98.asset | 55271426 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\DamR99\C95_0653_FootwayOverShoulder_Garden_Bank_Return_Walk_Surface_125_BoundR99.asset | 80329903 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\DamR99\C95_0654_FootwayOverShoulder_Garden_Bank_Return_Walk_Surface_153_BoundR99.asset | 61930645 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ExportPolicyR20\RouteSurfaces.fbx | 134137164 | Chưa đối chiếu chứng từ redistribution; vượt100MiB, cần LFS/quota |
| Assets\Art\Environment\JourneyV48\FinitePineNormals\SlopeFoliage_1.asset | 94191109 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\FinitePineNormals\SlopeFoliage_2.asset | 70644229 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\MarketGroundR95\M95_P0083_BoundR95.asset | 112313044 | Chưa đối chiếu chứng từ redistribution; vượt100MiB, cần LFS/quota |
| Assets\Art\Environment\JourneyV48\MarketGroundR95\M95_P0088_BoundR95.asset | 52842123 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\MarketGroundR95\M95_P0089_BoundR95.asset | 52811111 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\MarketGroundR95\M95_P0090_BoundR95.asset | 52821151 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\MarketGroundR95\M95_P0091_BoundR95.asset | 52785581 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\MarketGroundR95\M95_P0888_BoundR95.asset | 58396155 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\MarketGroundR95\M95_P0921_BoundR95.asset | 125837867 | Chưa đối chiếu chứng từ redistribution; vượt100MiB, cần LFS/quota |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Aged_White.mat | 4059 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Bank_Grass.mat | 4066 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Clay_Tile.mat | 4067 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Dark_Window.mat | 4070 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Garden_Bank_Return_Walk_Bank.mat | 4083 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Garden_Bank_Return_Walk_R24_SideOnly.asset | 9496224 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Garden_Green.mat | 4067 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Ivory_Trim.mat | 4051 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Lake_Bank_Return_Walk_Bank.mat | 4080 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Lake_Bank_Return_Walk_R24_SideOnly.asset | 9496221 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Peach_Plaster.mat | 4064 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Rust_Fence.mat | 4067 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\school_Clay_Tile_True.asset | 4225 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\school_Dark_Window_False.asset | 34917 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\school_Ivory_Trim_False.asset | 66099 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\school_Ivory_Trim_True.asset | 7238 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\school_Peach_Plaster_False.asset | 7076 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\school_Peach_Plaster_True.asset | 33286 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Aged_White_True.asset | 4489 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Bank_Grass_True.asset | 43677 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Dark_Window_False.asset | 12013 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Garden_Green_False.asset | 23678 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Ivory_Trim_False.asset | 12524 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Rust_Fence_False.asset | 617638 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Turquoise_Plaster_True.asset | 4488 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Upper_Gray_True.asset | 5081 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Weathered_Concrete_False.asset | 5424 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\slope_Weathered_Concrete_True.asset | 82455 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Turquoise_Plaster.mat | 4065 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Upper_Gray.mat | 4066 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ReferenceR24\Weathered_Concrete.mat | 4074 | Chưa đối chiếu chứng từ redistribution |
| Assets\Art\Environment\JourneyV48\ShoreRepairR50\FootwayOverShoulder_Garden_Bank_Return_Walk_Surface_125_R50.asset | 55614101 | Chưa đối chiếu chứng từ redistribution |

Spoiler: Docs/GameDesign/GameDesignDocument.md, Story.md, Characters.md, Gameplay.md, Minigames.md, EvidenceAndInvestigation.md và dữ liệu game chứa đáp án; chưa có quyết định public. Kiểm secret theo fingerprint không in giá trị, log audit nội bộ. Asset chưa được phân loại mọi quyền không mặc định public-safe. Commit/push game dừng tới khi gate và native UI đạt.
