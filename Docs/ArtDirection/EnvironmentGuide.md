# Environment production guide

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Owner anvodangiu. Index map và brief20 mục ở Docs/GameDesign/LevelDesignGuide.md và Maps/. Không tạo bản map trùng khi cùng chức năng. Mỗi khu có kiến trúc/cao độ/địa hình/đường/vỉa hè/nhà/mái/cửa/biển/cây/nội thất/ánh sáng/thời tiết/material/palette/đặc trưng địa phương và source ledger.

Photogrammetry chỉ khi có quyền chụp/tái phân phối; PBR/modular/terrain/decal/vertex variation/LOD/bake/probe/occlusion chỉ chọn theo URP hiện có, cost và số đo. Không cài thêm package, không chuyển HDRP. Modular kit không làm mọi địa điểm giống nhau: mỗi map có silhouette, material và đời sống khác biệt theo reference.

Workflow: reference rights → brief/sơ đồ → scale blockout tay → route/collision → hero evidence → material/light mẫu → art/audio/UI tích hợp → review/benchmark. Giữ source editable, GUID khi move/rename qua Unity Project Window, contract prefab với #33. Bàn giao Environment scene/prefab riêng có owner; N1 duy nhất tích hợp main. Không dùng script để dựng world/collider/light/material/camera/reference.

Acceptance: đúng mét/pivot/collision/LOD/UV/normal; không z-fight/floating/missing material; landmark/route có lý do; trace có contract N1/N2; license rõ; ảnh trước/sau + đo trên route phù hợp. Map nền/greybox chưa là đồ họa photorealistic hoàn chỉnh.
