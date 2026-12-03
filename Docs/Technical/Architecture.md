# Kiến trúc hiện hành — lát T4/T5 và investigation binding

Phiên sản xuất 03/12/2026, #2/#13; PR113 đã merge `f33998559ee5f8c1e7c29070b617e17a305594da`, nền WIP `b1f6f84`. #2 đã nghiệm thu/đóng cho sơ đồ, ranh giới/API và lát chuyển tối thiểu; #13 còn PARTIAL theo module. Các kết quả bên dưới chỉ áp dụng module đã kiểm, không công nhận toàn game hoặc Player sẵn sàng.

## Luồng component và state

```mermaid
flowchart LR
  Input[WASD / chuột / E / P / Esc] --> Host[GameplaySessionHost]
  Target[InteractionTarget + collider đã author] --> Host
  Host --> Runtime[FullInvestigationRuntime]
  Runtime --> Modal[Modal / pause / CanMove]
  Sources[Nguồn scene T4/T5 và nút uGUI] --> Producer[PuppetComparison / PhysicalEvidenceComparison]
  Producer --> Binding[InvestigationSessionBinding]
  Binding --> Session[InvestigationSession.dossier]
  Session --> UI[Adapter / view hiện hành]
```

`Runtime` giữ location, quyền, records đã xem và modal; `Session.dossier` giữ observation/claim/notes chính thức của lát investigation. Hai state khác nhau, không suy `viewed` thành `matched`. N1 sở hữu dữ liệu và tích hợp; N2 sở hữu trình bày, N3 sở hữu art/export theo [contract](IntegrationGuide.md).

| Nhóm | File thật / trách nhiệm | Ranh giới |
|---|---|---|
| Runtime gameplay | `_Game/Scripts/Gameplay/GameplaySessionHost.cs`, `InteractionTarget.cs` | Host nhận runtime qua `Initialize`, không tạo cấu trúc; target giữ ID/action/location. Host yêu cầu Movement/controller/Look/Eye gán sẵn; rebind bỏ handler cũ; thiếu Inspect không thu evidence |
| Runtime minigame | `_Game/Scripts/Minigames/Runtime/PuppetComparison.cs`, `PhysicalEvidenceComparison.cs` | Logic open/close/chọn/kiểm, tham chiếu uGUI và nguồn author tay; không còn guard Editor quanh logic |
| Runtime bridge | `_Game/Scripts/Investigation/Runtime/InvestigationSessionBinding.cs` | Host Inspector + `Bind(runtime, Func<InvestigationSession>)`; source đã xác thực → record một lần; provider giữ đúng session sau RAM restore |
| Domain/data | `Assets/Scripts/InvestigationV36R107/FullInvestigationRuntime.cs`; các model/validator dưới `Assets/_Game/Scripts/Investigation` | Giữ ID/schema/grader. Namespace cũ còn dependency, không kéo toàn bộ migration #16 vào #2 |
| Editor presentation | `Assets/PreviewLocal/GameplayConfiguration.cs`, `_Game/Scripts/Investigation/Runtime/InvestigationPresentationAdapter.cs`; ba view `_Game/Scripts/UI` | Vẫn `UNITY_EDITOR`. Binding chỉ bọc Config/Parameters/views/Adapter/TryBind ở Editor; không giả loại bỏ dependency chỉ vì thư mục Runtime |
| Editor composition | `Assets/PreviewLocal/Editor/PreviewLocalPlay.cs` → `Boot`; `Assets/ConRoi/Modules/Gameplay/Editor/FullCaseSandbox.cs`, `FullCasePreviewPanel.cs` | Boot còn tạo managed panel/runtime và gán delegates từ dữ liệu scene; không phải production Player composition. Không chạy builder để dựng lại scene |
| IMGUI / viewer legacy | `FullCaseSandboxPanel.DrawPreviewUI`, các phần DrawVisual/viewer legacy; Host.OnGUI | Host.OnGUI nay chỉ compile Editor; T4/T5 suppress legacy body khi mở panel. Phone/journal/pause/inspection còn đường legacy, chưa gọi READY Player |
| Automated tests | `Assets/Tests/Editor/ProductionBaselineChecks.cs`, `_Game/Scripts/Investigation/Editor/InvestigationValidationChecks.cs`, RAM test assembly | Test biệt lập/chẩn đoán, không gameplay thật, không làm nguồn observation native |

Các script gameplay nêu trên thuộc assembly mặc định `Assembly-CSharp`; Editor folder thuộc `Assembly-CSharp-Editor`. Không thêm asmdef/framework hoặc package trong lát này. Tên thư mục không quyết định compile boundary; dùng guard và dependency thực tế.

## API bàn giao tối thiểu

- `GameplaySessionHost.Initialize(runtime)` chỉ sau khi reference Inspector sẵn sàng; host sở hữu input, raycast, movement/look/cursor theo `Runtime.CanMove` và visibility.
- `InvestigationSessionBinding.IsBound`, `Session`, `Bind(...)`: nhận session canonical do composition cung cấp, không lookup camera/host, không file IO.
- `TryRecordPuppetComparison(source)` / `TryRecordPhysicalComparison(source)` kiểm cùng host/binding, component hoạt động, cấu hình, modal, pause và producer đủ điều kiện. Không cung cấp API grant observation tùy ID.
- `PuppetComparison` / `PhysicalEvidenceComparison`: public action và read-only state cho view, field/event cụ thể tại IntegrationGuide. UI không sửa dossier hoặc gọi bridge để bỏ validator.

## Cấu hình scene và migration đã thực hiện

`Assets/_Game/Scenes/Investigation.unity` là scene tích hợp do Trug-Kin giữ. `GameplaySystems` có host/config/binding; host Movement/Look/Eye và binding GameplayHost gán trong Inspector. Binding được đổi tên/di chuyển bằng Project Window, GUID `cba001b3d8e4d1c4493725797099d1cf` giữ nguyên, `MovedFrom` giữ typename cũ. Root `GameplaySystems/T4_RepairMatch` đổi thành `PuppetComparison` trong Editor; persistent Button target theo fileID vẫn giữ. Field T4/T5 `Host` → `GameplayHost`, `Context` → `InvestigationBinding` giữ `FormerlySerializedAs`. Panel/Button/art naming của N2/N3 không bị đổi thay.

## Phần tiếp theo đã giới hạn

#15 tiếp tục production composition và đường presentation còn Editor; #16 tiếp tục namespace/menu/tên legacy theo nhóm caller; không kéo toàn debt vào lát #2 này. HUD/prompt/pause/phone/journal/inspection Player còn PARTIAL. #13 chốt contract theo module thực, #18 chốt source→registry→UI khi có receipt native. #2 đã đạt phạm vi tối thiểu, #13 giữ OPEN cho contract module còn thiếu; Windows build và Player báo riêng, Actions không thay gameplay.

Bằng chứng phiên: `LocalPreviewEvidence/Production02_20261203_164129` (local, không commit backup). API mới T9/B4/RAM 30/15/4 PASS; UI16 PASS sau adapter readiness; native T4/T5 PASS (thiếu/sai/đúng/lặp, nguồn thật/quyền, hai vòng disable/enable); T9.return/pause/Esc/P và T10 notes-isolation PASS. Windows build mới PASS 0 lỗi/31 cảnh báo; Player NOT RUN. Lần UI gọi trước bind và lần chọn sai bộ lọc Hierarchy giữ nguyên log FAIL, không replay command/nonce.

---

# Lịch sử trước checkpoint (không dùng thay trạng thái hiện hành)

# Kiến trúc thực tế

> Trạng thái mới 29/11: các nhóm Investigation/Core/presentation đã kiểm; nhóm nhãn cuối native/UI BLOCKED vì đọc ack chẩn đoán lỗi JSON, chưa rõ nguyên nhân; namespace world runtime chưa áp dụng. Xem CurrentStatus/Handoff/NamingMigration. Các kết quả cũ bên dưới chỉ đúng phiên/phạm vi.

Căn cứ: GDD v3.7; cập nhật sản xuất 29/11/2026. Thiết kế không đồng nghĩa đã triển khai.

Scene baseline Assets/_Game/Scenes/Investigation.unity. GameplaySystems/GameplayConfiguration giữ Data/Catalog, host/controller/camera; GameplaySessionHost/InteractionTarget và FullInvestigationRuntime hỗ trợ interaction/records. T4/T5 MonoBehaviour uGUI gắn tay hiện là PuppetComparison/PhysicalEvidenceComparison trong ConRoi.Minigames; T9 kernel/adapter/bridge namespace ConRoi.Investigation. Chưa coi là architecture production đã chuyển đổi. Assembly inventory tại ProjectInventory.json.

Input E→stable ID/location→inspection/permission→validator→dossier canonical→grader chưa nghiệm thu nội dung. FullCase records và prototype dossier là hai lớp; viewed không phải matched. T9 raw model rồi finite-return validator mới cấp T9.return; T10 notes không nằm grade signature. Save serializer RAM/ProfileStore có sẵn, đĩa KHÓA.

T4/T5 host/context bọc UNITY_EDITOR, Windows build PASS; chạy Player BLOCKED. Đích: Hierarchy/Prefab giữ cấu trúc, Inspector giữ cấu hình/reference, component chức năng; typed source→validator→registry tách khỏi Editor host trước bỏ adapter. Không coi đổi tên Runtime folder là player-ready.

Debt: IMGUI phone/journal/T9/T10, builder Editor cũ, test hardcoded paths, catalog clip, checkpoint dependency. Không chạy builder hoặc xóa theo tên. Giữ kernel/grader/serializer/API/schema; migration theo nhóm nhỏ sau baseline, GUID/caller/reference/UnityEvent/asmdef/Resources/reflection audit.

Migration 29/11 chỉ hoàn tất nhóm T4/T5, scene và một phần presentation. GameplaySessionHost/Runtime, InvestigationPresentationAdapter, live binding vẫn có dependency Editor/IMGUI/reflection. F01 #2 → F02 #13 → F03 #18 phải chốt typed boundary; không dùng rename để giả đã chuyển architecture runtime. T6–T8 khóa trong lượt này.
