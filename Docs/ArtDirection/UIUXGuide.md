# Immersive Investigation UI / UX Guide

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

Owner MeDoon33; N1 contract/state/validation, N3 model/texture inspection. UI tối giản, rõ và nhất quán; phone/journal/dossier có tính nhập vai khi giúp sử dụng, không ép diegetic gây khó đọc. T4/T5/T9/T10/claims có lát uGUI hoạt động; phần legacy vẫn Editor/IMGUI, không gọi toàn bộ chuyển xong.

## Flow chuẩn

Explore → prompt E → inspect/so sánh → close về explore. Journal/phone mở riêng; chọn fact đã khám → xem nguồn → ghi giả thuyết. Conclusion chọn claim + grounds → confirm → hiển thị giới hạn kết luận; finalization giữ khóa chưa duyệt. Esc đóng lớp trên cùng trước, pause/resume không mất RAM; input movement/camera khóa theo modal. Không hiện nhiều panel che nhau, không lộ ID/namespace/debug labels.

| Màn | Input/state | UI output / điều hướng | Acceptance |
|---|---|---|---|
| Main Menu/Settings/Pause | Start/settings/pause | Focus có thứ tự, back/confirm/cancel; volume/subtitle/reduced effects theo phạm vi duyệt | Font Việt/scaling và không mất state |
| HUD/Prompt/Tutorial | Target/eligibility/objective | Gợi thao tác ngắn, chỉ thông tin đã biết; tutorial theo ngữ cảnh | Không spam, không tự giải puzzle |
| Phone/Dialogue | Topic/known evidence/call | Đọc rõ, history, skip/cancel, subtitle timing | Không topic lộ đáp án; keyboard/mouse |
| Inventory/Journal | Discovered evidence / notes RAM | Card/filter/source; empty state hữu ích | Không hiển thị evidence chưa khám |
| Inspection/Comparison | Model pose/zoom/feature | Xoay/zoom/reset/compare cùng scale/lighting | Dấu vết đọc được không chỉ màu |
| Timeline/Hypothesis | Facts + unverified links | Phân biệt verified/hypothesis bằng chữ/icon, không màu duy nhất | PROPOSED, không đổi grader |
| Minigames | Input validator / feedback | Missing/wrong/correct có giải thích phạm vi, không đáp án | T4/T5 source, T9 tám scenario, T10 notes only |
| Conclusion/Ending/Hint | Claim/grounds / requested hint tier | Kiểm căn cứ và chưa đủ chứng minh, hint theo phương pháp | Ending khóa cho tới content approval |

## Style và accessibility

#4 chốt typography/màu/khoảng cách/normal-hover-focus-disabled; #5 font Việt có license và glyph test đầy đủ dấu; #6 icon không màu duy nhất. Thử 1080p, scaling và cỡ chữ thực tế, contrast mục tiêu tham khảo4.5:1 văn bản thường/3:1 lớn cần đo, không tuyên bố đạt trước đo. Subtitle size/background/speaker, volume tách nhóm, reduced motion/effects và remap/controller là kế hoạch #111 cần contract N1, không thêm package tự động.

## Handoff wireframe/prefab

Mỗi màn: wireframe + flow normal/empty/error/back/pause, focus order, callback names, data fields, input lock, refs required/optional, observation scope, art/audio deps. Cấu trúc cố định phải dựng trực tiếp trong Unity Editor: Hierarchy, parent/Transform, component, prefab, UI, camera/collider/light/audio và reference/UnityEvent. Script chỉ thực thi chức năng. Không builder script, YAML, Reflection hoặc SerializedObject gán cấu trúc. Runtime object động phải ghi lý do, vòng đời và owner; không dùng để dựng cả gameplay.

Keyboard/mouse walkthrough rồi Play Mode; kiểm mở/đóng lặp, disable/enable, Esc, RAM, scene reopen; ảnh Hierarchy/Inspector/persistent listeners và GameView. N1 tích hợp vào Investigation, không N2 cùng sửa scene. UI16 API không thay người mới dùng giao diện.
