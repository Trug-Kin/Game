# UI prefab ownership

Owner: **MeDoon33**. Thư mục này đã được tạo trực tiếp bằng Unity Project Window cho #3, không phải path dự kiến. Chưa có prefab UI gameplay mới trong thư mục.

- Nhận Issue/lock từng prefab + meta trước tạo hoặc chỉnh; không hai người sửa cùng prefab. Đặt tên chức năng theo NamingConvention, không dùng mã checkpoint.
- Dựng prefab/Hierarchy/Component/Inspector/Button UnityEvent bằng Editor. N2 sở hữu view; Trug-Kin sở hữu logic scripts và tích hợp Investigation.unity.
- Contract thật: Docs/Technical/IntegrationGuide.md trên main (lát T4/T5 từ PR113). Không ghi dossier/grant observation qua UI, không thay validator hoặc ID.
- Nếu prefab có controller PuppetComparison, controller phải ở root riêng với Panel con (Panel khác gameObject controller); Button callback trỏ controller nội bộ. Prefab asset không lưu reference tới scene GameplaySystems hoặc world evidence; N1 gán host/binding/R03/R12/nguồn trên instance bằng Inspector sau khi nhận prefab.
- N1 kéo prefab vào scene và gán reference/UnityEvent/override thủ công; N2 không sửa Investigation trực tiếp. Giao commit/PR, đường dẫn/GUID/meta, field/callback và kết quả kiểm cùng giới hạn.
- T4/T5 contract đã có; HUD/Phone/Journal và module chưa có phải ghi PARTIAL/PLANNED và chờ đúng contract #13/#18/#15, không tự tạo API giả. Script chỉ logic; Unity authoring thủ công; Blender Python/procedural/Geometry Nodes/AI giữ nguyên.
