# Contract hệ thống điều tra

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Hiện có observation/session/RAM, T4/T5 và một phần bridge. Các thay đổi mở rộng dưới đây PROPOSED; không sửa schema/serializer/grader trong baseline.

| Hệ thống | Trách nhiệm / input | Output / event | Component/Inspector | Lỗi và kiểm |
|---|---|---|---|---|
| Interaction hiện hành | Ray input, target ID, quyền modal | Request inspect/compare; chưa grant observation | Player/camera/target reference gán tay | Missing ref báo rõ, không Find/fallback camera; E/modal/pause |
| Evidence inspection nâng cấp | Selected evidence + feature definitions hiện hành | Pose/zoom và request validate; chỉ validator cấp ID | Authored camera, pivot, bounds, light, panel, close target | Null data giữ state; mở/đóng lặp, controller lock, đọc detail |
| Session/registry | Validated business ID/source | Unique observation record hiện hành | Explicit context/binding, không tự nối scene | Source thiếu/sai không grant; duplicate không thêm |
| Journal đề xuất | Discovered facts/testimony | Read-only index, player notes trong RAM | Panel/list references; event chọn item | Không hiện undiscovered answer; page/cancel giữ state |
| Evidence link đề xuất | Hai fact IDs + reason người chơi | Hypothesis riêng không sửa facts/grade | Authored card/connection UI, context | Dangling ID báo rõ; không biến mọi liên kết thành đúng |
| Timeline đề xuất | Facts có provenance/certainty | Thứ tự giả định phân biệt verified | Card slots/UI view gán tay | Không tự bịa giờ; test hai giả thuyết cùng thiếu dữ kiện |
| Dialogue | Topic request + discovered evidence | Testimony/eligible follow-up | NPC/dialogue context/UI refs gán tay | Nói dối không chứng tội; cancel không grant |
| Hint đề xuất | Current objective + known sources + requested tier | Objective/area/source/method hint | Content do N2, view contract N1 | Không hint bằng fact chưa khám hoặc full answer mặc định |
| Conclusion hiện hành | Chosen claim + discovered grounds | Evaluation giữ nguyên, khóa finalization theo điều kiện cũ | ConclusionDossier/Claims_Dossier;14refs+binding10events | Reviewed flags false; ending chưa duyệt; T10 cách ly |

Mỗi component mới phải ghi serialized field type, required/optional, owner runtime state, event caller, error text, tests. Trước viết framework: dùng hai nhu cầu thực tế kiểm reuse. Không dùng factory/bootstrap tự dựng hierarchy. Model clone động cho selected evidence chỉ cho phép nếu có lifecycle rõ và không thay fixed viewer camera/light.
