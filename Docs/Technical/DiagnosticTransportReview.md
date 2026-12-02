## Biên nhận kiểm cuối — 03/12/2026

- API mới T9/B4/RAM30/15/4 PASS: `94ad95407acd4ddfa2c59679d611b1f8`.
- Native T4/T5 PASS: `teamnat-core-native-result-v2.json`; phone nguồn E/lock/close PASS: `teamph-core-phone-result.json`; không phải full phone app acceptance.
- UI16 mới PASS16/16, nonce `mg_93d904893f0b475987b96c18d6e033e4`; Console80errors/201warnings/72logs trước/sau không tăng trong suite. Không gọi Console sạch; lỗi Inspector tích lũy còn OPEN.
- Lần Ctrl+P đầu không thoát Play, assertion FAIL được giữ; sau kiểm trạng thái dùng Esc và Stop qua GUI, không phát lại diagnostic. Mở lại Investigation bằng GUI rồi snapshot mới xác minh **Edit Mode/dirty=false/missing0/broken0 trong scene kiểm**. Prefab override/all-scene runtime ngoài phạm vi NOT RUN.
- Scene SHA256 `2603bf36f1752f2c4e56ef54119b4dd68554e364435103eaf86477a51a1beb94`. Source groups125/1097/23/73, oldProfiles72/settings30 giữ nguyên;30Packages/ProjectSettings không đổi; GDD giữ SHA gốc. Source guide không sửa mới, giữ checkpoint report-only đã có.
- Build mới NOT RUN (không thay code trong lượt baseline; D còn khoảng2,85GiB); Player BLOCKED theo WDAC lịch sử, không launch/bypass. Player release/runtime migration không là hard gate để commit tài liệu hoặc phát hành baseline Editor nếu compile/scene/rights/dependency đạt.
- Game và docs push hiện BLOCKED: Public history chứa nội dung vụ án chưa được chủ duyệt; game thêm rights/LFS/dependency. Không tự visibility/mua quota/branch/rewrite. Local commit tài liệu hợp lệ được phép, SHA cuối theo Git receipt; không giả gọi game đã có remote.
- Backup/hash/diff của45tài liệu và bản amend: `TeamBaseline_20261202/documentation-manifest.json`, `final-amend-manifest.json`; Issue trước/sau và112directGET giữ riêng. Hoàn tác bằng backup đã kiểm SHA từng file, giữ bản mới riêng trước; không reset/clean/restore.


# Kiểm tra ack và import — 30/11/2026

## Checkpoint mới — 02/12/2026

T5: sáu listener cố định đã chuyển sang Inspector, bỏ runtime AddListener/RemoveListener tương ứng; giữ OnDisable.Close/validator/bridge. T10: panel uGUI24 GO author trong Editor, reference qua Object Picker Inspector, mười persistent callback; lưu/mở lại, native và API30/15/RAM4/UI16 đạt, đã bỏ DrawNotes IMGUI sau parity. Hai nhóm này không chứng nhận manual toàn project. Camera/Bootstrap/IMGUI các panel khác/runtime Editor/legacy/namespace92/Player/push còn chưa hoàn tất. Bằng chứng mới: `LocalPreviewEvidence/ManualGameplay_20261130/`; chi tiết module/ref/event/diff/hoàn tác/A–D: [báo cáo checkpoint](../Technical/ManualGameplayConversion_20261202.md).

Console lỗi Inspector nội bộ reload còn INCONCLUSIVE, không có compiler error mới, không Clear/filter. Nguyên nhân sâu cảnh báo timestamp lịch sử vẫn INCONCLUSIVE. Sửa nhận định30/11: 21 RectTransform UI tính toán khác do CanvasScaler/Game View; serialized Transform và non-UI Transform giữ nguyên. Không tuyên bố toàn bộ14.407 computed Transform bất biến. Không áp namespace92, commit/push mới hoặc launch/bypass Player. Ending chưa nghiệm thu; chuỗi D INCONCLUSIVE; reviewed flags không bật; IO-OPEN-01 OPEN.

Project kiểm: `D:/ConRoi_Game`. Bằng chứng: `LocalPreviewEvidence/ManualAuthoring_20261130/`. Đây là báo cáo mới; không sửa log, XML hoặc biên nhận cũ.

## Ack lịch sử và đường chẩn đoán mới

Command lỗi được bảo toàn: `pm_v6e6d82_native_v2_30_before_walk_b351a477fd6c4a1a90340d6ada49b560`. Python reader cũ đọc `LocalPreviewEvidence/ack.json` và gặp JSONDecodeError. Writer cũ dùng File.WriteAllText ghi đè cùng một file; reader có thể quan sát file sau truncate nhưng trước khi nội dung JSON hoàn tất. Đây là race trong thiết kế công bố đã xác minh bằng source, khác lỗi command.json trước đó.

**Nguyên nhân chính xác của incident cũ: INCONCLUSIVE.** Không còn raw bytes lúc reader lỗi để chứng minh nội dung đọc khi đó. Ack hoàn tất về sau không tái hiện lỗi. Không đồng nhất sự cố này với IO-OPEN-01. Không replay command lỗi.

Đã sửa riêng công cụ kiểm thử:

- Ngắt đăng ký EditorApplication.update của dispatcher mailbox chung cũ. Code lịch sử giữ nguyên để truy vết, không dùng để dựng scene hay gửi lệnh mới.
- InvestigationDiagnostics hỗ trợ snapshot world/authoring chỉ đọc, qua inbox nonce bất biến. Phase dựng scene không được chấp nhận.
- Writer ghi `.pending`, đóng handle rồi File.Move công bố result; sau đó mới công bố ack. Không ghi đè output đã tồn tại.
- Ack DONE chứa nonce, phase, độ dài byte và SHA256 result. Client xác minh tất cả trước đọc kết quả; lưu ack raw trước parse. Nonce/receipt riêng, không nhận kết quả lượt khác.
- Nếu IO hoặc parse lỗi: giữ state/file/log và dừng command; không retry parse hoặc replay. Guard ackAttempted ngăn công bố ack lần hai. Không dùng exception làm PASS.

`diagnostics-fix/verification.json`: 12 snapshot Edit mới đạt kiểm tra transport/reference; phase `assemble` bị từ chối; receipt đã hoàn tất bất biến; hash mailbox lỗi cũ không đổi; scene không đổi; không profile IO. Các lượt hồi quy tiếp theo dùng nonce mới và kiểm hash cùng cơ chế này.

SerializedObject ở snapshot chỉ duyệt property để đọc object reference. Không ApplyModifiedProperties, không gán reference hoặc tạo component. Reflection đọc Console/adapter không phải công cụ authoring. Gameplay, grader, rubric, serializer và schema không bị sửa để che lỗi chẩn đoán.

## 31.645 cảnh báo của phiên trước

Nguồn đối chiếu: `ProjectNormalization_20261129/console-copied-current.txt`, `console-warning-final-summary.json`, log Editor/import được sao lưu trước khi mở Editor mới. Counter cũ 1 lỗi / 31.645 cảnh báo / 49 log không phải số lỗi riêng biệt.

| Nhóm | Kết quả đã xác minh | Giới hạn |
|---|---|---|
| Compiler | 163 warning unique trong Console copy khớp lịch sử sau mapping identity/path | Unique không phải tổng occurrence; không suy rằng 10 warning lịch sử còn lại đã được sửa |
| Import timestamp | 31.469 occurrence, ba message SourceAssetDB/disk mtime không khớp | Không đổi nhãn thành compiler warning lịch sử; lỗi nằm trong phiên migration |
| Error giữ lại | Missing Prototype37Definition tại baseline attempt `a17967d22f3948cf9a2c89c2ce621958/T9-FAIL.txt` | Khác hai lỗi nguồn lịch sử; các lượt sau sửa resource lookup đã đạt; không xóa entry |
| Unknown … missing | INCONCLUSIVE | Chưa tìm đủ nguồn; không gộp với error trên |
| Burst / chính sách hệ điều hành | Log phiên mới dòng 735: DLL BurstCache bị Windows code integrity policy chặn | Không tắt WDAC/Smart App Control, không xóa cache hay đổi package |
| Môi trường | Có Curl error 7 với endpoint telemetry Unity trong log mới | Không quy mọi warning còn lại là lịch sử; không đổi mạng/policy để ép kết quả |

Ba message timestamp thực tế:

| File | Số lần | Mtime DB → disk trong message cũ (UTC) |
|---|---:|---|
| `Assets/_Game/Scripts/Gameplay/InteractionTarget.cs` | 31.425 | 2026-11-11T04:59:21.1480181Z → 2026-11-29T13:39:31.2592197Z |
| `Assets/PreviewLocal/ActorPresentation.cs` | 24 | 2026-11-29T13:39:31.2771947Z → 2026-11-29T15:17:57.3065731Z |
| `Assets/_Game/Scripts/Investigation/Tests/Editor/InvestigationRamTests.cs` | 20 | 2026-11-29T12:27:36.880936Z → 2026-11-29T15:32:53.3107263Z |

Handoff trước ghi nhầm GameplaySessionHost là file thứ ba. Bảng này hiệu chỉnh dựa trên message thực, không viết lại bằng chứng cũ.

**Nguyên nhân trực tiếp:** phiên Asset Pipeline so phiên bản asset trong SourceAssetDB với timestamp disk khác nhau. Thời điểm khớp những nhóm copy/move/sửa source khi migration. **Vì sao DB giữ phiên bản cũ, có writer trùng với import hay không:** chưa có trace file-handle/timeline đầy đủ, giữ INCONCLUSIVE; không quy trách nhiệm chính xác cho một tool chỉ từ mtime.

Trước mở Editor mới đã sao lưu 61 file log/settings/package tại `before-editor-start-manifest.json`. Editor lúc đầu không chạy; heartbeat cũ là stale. Việc mở lại tạo phiên Console mới một cách tự nhiên, không Clear Console. Không dùng counter mới thấp hơn để tuyên bố đã sửa căn nguyên.

Biện pháp tối thiểu đã chạy: chọn riêng ba script trong Project Window → Assets/Reimport, từng file một. `import-before.json` ghi mtime/source/meta hash; `import-targeted-check.json` ghi ba nonce world snapshot mới. Source và `.meta` không đổi bytes; không missing/broken reference trong scope snapshot. Không Reimport All, không sửa timestamp, không xóa Library/cache hoặc thay chính sách. Log mới tại thời điểm kiểm sau nhóm binding chưa ghi message Build asset version error; chỉ chứng minh tình trạng quan sát của phiên này.

## Gate hiện hành

Transport mới đã có bằng chứng hoạt động, khác với việc xác minh căn nguyên incident lịch sử. Tình trạng import hiện tại được theo dõi qua log và reimport riêng; căn nguyên sâu giữ INCONCLUSIVE. Namespace 92 file vẫn chưa áp dụng, candidate cũ đã stale sau sửa diagnostics; không dùng khối đó để tiếp tục migration.

Windows build cũ tạo được binary; gameplay Player chưa chạy/được nghiệm thu do chính sách chặn. Lượt này không đổi policy hoặc thử bypass. Có thể gửi event/binary qua quy trình ký/phê duyệt hợp lệ của quản trị viên để chủ dự án xem xét riêng; chưa thực hiện.

IO-OPEN-01 OPEN. Save/Load profile đĩa khóa. Ending chưa nghiệm thu nội dung; chuỗi D/gate chốt hỏng gián đoạn INCONCLUSIVE. Kết quả kỹ thuật không thay nghiệm thu nội dung.
