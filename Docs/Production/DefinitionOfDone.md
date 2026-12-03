# Definition of Done

Trạng thái COMPLETED yêu cầu sản phẩm đã kiểm đúng phạm vi, không suy từ code tồn tại. Áp dụng từ giai đoạn mới, không hồi tố #105; giữ giới hạn baseline Editor và D/ending chưa nghiệm thu.

- [ ] Hoàn thành sản phẩm và checklist riêng của Issue; người nhận xác nhận contract/version/SHA.
- [ ] Tài nguyên cũ/mới liên quan mang tên chức năng, file và nội dung nhất quán; không còn tên thử không phù hợp trong phạm vi đã thực hiện.
- [ ] Có mapping tên cũ→mới hoặc phạm vi “Không phát hiện tên cần sửa”; giữ GUID/meta/fileID/ID/schema và caller.
- [ ] Reference/dependency/UnityEvent/prefab override vẫn hoạt động; serialized field migration giữ dữ liệu nếu có.
- [ ] Cấu trúc Unity author thủ công, phần đã chuyển không còn builder cố định; Edit Mode chỉnh sửa được và thiết kế gán trước Play.
- [ ] Compile, missing script/broken reference và gameplay liên quan đạt; số lỗi Console/log cũ không bị Clear/filter để che.
- [ ] Kiểm mới theo phạm vi; T9/B4/RAM/UI30/15/4/16 khi đổi logic chung, native kiểm riêng; nonce/inbox mới, không replay hoặc log/XML cũ làm kết quả mới.
- [ ] Build/Player/nội dung/thiết bị thật báo riêng PASS/FAIL/BLOCKED/NOT RUN/INCONCLUSIVE; không bypass WDAC.
- [ ] Stage/commit/push đúng ownership, SHA/evidence/giới hạn và tài liệu/Issue được cập nhật.

Tài liệu/audio/Blender chỉ áp dụng tiêu chí liên quan, không tạo Unity evidence giả. Naming/quality chưa xong không đóng Issue; nếu tách phần chờ phải chỉ rõ đầu ra/người nhận/Issue còn theo dõi. Proposal chưa duyệt và Save/Load đĩa vẫn khóa.

## QUY TRÌNH PHÁT TRIỂN BẮT BUỘC

Script Unity chỉ dùng cho logic/chức năng: controller, interaction, validator, state/data/event, UI/audio/animation logic; Save/Load chỉ khi được duyệt. Không tự dựng cấu trúc gameplay cố định.

GameObject, Hierarchy, parent/child, Transform, Prefab, Add/Remove Component, gắn script, serialized reference, Inspector, UnityEvent/Button OnClick, Canvas/Panel/Button/Text/Image, Camera, Collider/Rigidbody, Animator, AudioSource, Lighting/Material/Volume phải tạo và cấu hình trực tiếp bằng Unity Editor. Reference thiết kế có trước Play và sản phẩm chỉnh sửa được trong Edit Mode.

Không Editor Script dựng scene/gameplay, runtime bootstrap dựng cả hệ thống, AddComponent/gán reference thiết kế hàng loạt, sinh UI cố định bằng code, YAML editing, reflection/SerializedObject hoặc tool tạm để né thao tác thủ công. Runtime object động thật sự cần thiết, hiệu ứng runtime, script chức năng, automated test biệt lập và chẩn đoán chỉ đọc được phép; không dùng ngoại lệ dựng sẵn cả gameplay.

**Blender:** được dùng thao tác thủ công, Blender Python, procedural generation, Geometry Nodes, AI hỗ trợ và tự động export/xử lý mesh. Sau import Unity, bố trí scene/gameplay, component, collider và reference vẫn cấu hình thủ công.

Nhiệm vụ tài liệu/audio/Blender chỉ áp dụng phần liên quan; không yêu cầu Unity evidence nếu không dùng Unity. Kiểm Play, thoát Play, missing/broken reference theo phạm vi; không nhận screenshot/fixture là gameplay tự nhiên. Lượt tổ chức Issue này không thực hiện bất kỳ migration hoặc đổi tên asset/script thực tế nào.

GDD v3.7 là canon; proposal chưa duyệt không triển khai. Giữ Unity6000.6.2f1/URP, GUID/.meta/fileID, schema, evidence/observation ID, rubric và điều kiện chấm. Giữ T5.fabric, T5.shoe, T9.return, R03R12, R-03/R-12; T9 đúng tám tình huống, T10 chỉ ghi chú; không tự cấp observation hoặc mở gate23/108. D/ending chưa nghiệm thu, reviewed/fallChainReviewed không bật. IO-OPEN-01 OPEN; Save/Load profile đĩa khóa. Không đổi package/pipeline, không bypass Windows Application Control, không phát sinh phí LFS; Budget$0/Usage blocked giữ nguyên.
