---
name: Bug Technical Debt
about: Công việc Bug Technical Debt có ownership, dependency và nghiệm thu cụ thể
title: '[Bug Technical Debt] '
assignees: 'Trug-Kin'
---

## Mục tiêu và hiện trạng

Mô tả hành vi/sản phẩm thực tế;phân biệt phần đã có chức năng và phần chưa nghiệm thu.Ý tưởng chưa duyệt triển khai giữ PROPOSED.

## Phạm vi, owner và dependency

- Owner:Trug-Kin;phối hợp ai/Issue# nào?
- File/scene/prefab thật được chỉnh:
- File/hệ thống không được chỉnh:
- Dependency/contract/input-output/Inspector/event:

## Checklist và sản phẩm bàn giao

- [ ] Các bước công việc cụ thể
- [ ] File/sản phẩm,nguồn/license nếu có asset
- [ ] Kiểm chức năng/hình/âm thanh/UI theo phạm vi

## Tiêu chí nghiệm thu và cách kiểm

Nêu thao tác có thể kiểm chứng,Play/Edit/reference nếu dùng Unity;ghi PASS/FAIL/BLOCKED/NOT RUN/INCONCLUSIVE,kèm evidence và SHA.Không đóng Issue chỉ vì có code.

## Ước tính và bàn giao

Nhỏ/vừa/lớn hoặc thời gian có căn cứ;người chờ kết quả;commit/SHA.

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

### 1. Script Unity

Script chỉ thực hiện logic/chức năng: controller, interaction, minigame, validator, state, data, event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không dùng script tự dựng cấu trúc gameplay cố định.

### 2. Unity Editor thủ công

Thực hiện trực tiếp trong Unity Editor: tạo GameObject/Hierarchy/parent-child/Transform/Prefab; Add/Remove Component, gắn script, Inspector/reference, UnityEvent/Button OnClick; Canvas/Panel/UI; Collider/Rigidbody/Camera/Animator/AudioSource; Lighting/Volume/Material. Reference thiết kế phải được cấu hình trước Play Mode.

### 3. Không được

Không Editor Script dựng gameplay; không dựng toàn Hierarchy/Canvas/UI cố định bằng code; không AddComponent hàng loạt hoặc gán reference thiết kế tự động; không runtime bootstrap dựng cả scene; không sửa YAML, dùng reflection/SerializedObject hoặc tạo tool tạm rồi xóa để né thao tác Editor.

### 4. Ngoại lệ hợp lệ

Đối tượng thực sự phát sinh động trong gameplay, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán không dựng gameplay được phép. Không dùng ngoại lệ để tự tạo sẵn toàn bộ hệ thống.

### 5. Blender

Map/model/asset3D được dựng thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ, xử lý mesh/export tự động. Sau import Unity, bố trí môi trường, scene, gameplay component, Collider, reference và điểm tương tác phải thực hiện thủ công trong Editor; không tự ráp toàn map gameplay bằng script Unity.

### 6. Nghiệm thu

Nhiệm vụ Unity phải có scene/prefab/component được lưu và chỉnh sửa được trong Edit Mode; không cần chạy script dựng scene để tiếp tục. Kiểm Play, sau thoát Play, missing script/broken reference và lưu bằng chứng đúng phạm vi. Issue tài liệu/audio/Blender chỉ áp dụng phần liên quan, không bắt bằng chứng Unity nếu công việc không dùng Unity. Không báo PASS vượt bằng chứng.

Main duy nhất; giữ ownership, không nhiều người sửa cùng scene/prefab, tree sạch mới pull --ff-only. Kiểm Unity/diff/meta rồi commit/push main và ghi SHA Issue. Không force/reset bỏ công việc. GDD3.7 canon;D/ending chưa nghiệm thu,không đổi reviewed/fallChainReviewed/rubric/schema/observation IDs hoặc bật SaveLoad profile đĩa.
