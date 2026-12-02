# Performance budget — mục tiêu cần đo

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

1080p/60FPS là đích thiết kế tạm, không phải kết quả đạt. Máy mục tiêu/min/recommended của ba người chưa xác minh. Không đổi ProjectSettings/URP/package để chạy benchmark; N1 #95 đo, N3 #99–103 tối ưu asset, N2 kiểm readability/UI/audio. Player hiện còn gate WDAC, Editor chỉ hỗ trợ phân tích chứ không chứng nhận Player.

| Hạng mục | Budget/đích ban đầu | Cách chốt bằng đo |
|---|---|---|
| CPU/GPU frame | 16,67ms tổng mỗi frame ở60Hz; CPU/GPU không cộng cơ học | Frame timing/Profiler trên cùng hardware/quality, median và p95 |
| RAM/VRAM | Chưa chốt; để headroom OS, GPU và scene chuyển | Ghi peak/resident và target hardware trước chọn số GB |
| Draw calls/batches | Chưa áp số chung khi chưa có scene representative | Đo xưởng/interior/exterior/UI rồi đặt cap theo bottleneck |
| Triangles/characters | Theo khoảng cách và silhouette; evidence cận ưu tiên | LOD test trước/sau trên cùng camera, không giảm mất dấu vết |
| Texture memory | Theo texel density/cận và streaming nhu cầu thật | Ghi imported format/mips/size/residency; chữ/cloth detail đọc được |
| Lighting/shadows | Nguồn có lý do, hạn chế realtime trùng phạm vi | Đo shadow cost và bake/probe lợi ích, không tắt mù |
| Animation | NPC gần ưu tiên; set cần dùng | CPU skinning/Animator cost trong scene nhiều NPC |
| Audio | Voice/ambience/oneshot có giới hạn theo đo | Count voices/DSP memory/loop; dialogue không bị cắt |
| Loading | Chưa có SLA số giây | Cold/warm tách, ghi stutter/peak memory và scene transition |

## Protocol benchmark

Ghi SHA/build hash, OS/CPU/GPU/RAM/VRAM/storage, display resolution/quality, source scene, camera route, timestamp, tool; warmup nhất quán, chạy cùng route đủ dài và ghi variability. Cảnh: xưởng nhiều evidence, nội thất, ngoại thất, nhiều NPC, UI, load. Editor và Player báo riêng; build PASS không Player PASS. Không FPS số trống hoặc suy từ screenshot.
Tối ưu theo bottleneck: LOD/occlusion/culling, compression/mips/material reuse/batching, bake/shadow, animation/audio. Mỗi thay có trước/sau và ảnh kiểm dấu vết, source/hash và rollback. Asset streaming chỉ khi đo cho thấy cần, package mới cần duyệt riêng.
