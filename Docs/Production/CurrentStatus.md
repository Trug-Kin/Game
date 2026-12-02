# Checkpoint #105 — 03/12/2026

Cập nhật 03/12/2026 — lượt giải quyết #105. **Chủ đã duyệt repository Public và công khai cốt truyện/đáp án cùng lịch sử commit. Blocker spoiler đã gỡ.** Quyền asset/chi phí LFS, dependency đầy đủ và clone sạch là điều kiện riêng.

Main từ xa đã được tạo bằng push hợp lệ tại `4b10d3c3f7178a20af6866c90f4360cecae95917`; đó chỉ là tài liệu/workflow. Commit cập nhật này cũng không chứa Assets/Packages/ProjectSettings. **Baseline Unity chưa phát hành; #105 vẫn OPEN.**

API T9/B4/RAM mới30/15/4 PASS, output `708cfa4d30f94489a0e0d03c3e3a2016`. Native T4/T5 mới PASS nguồn thật, thiếu/sai/đúng/lặp/mở lại và hai chu kỳ disable/enable; phone nguồn E/modal/close PASS. UI16 mới16/16 PASS, nonce `mg_08807f6727514060a97d6e506a5688f7`, có T9.return và cách ly T10. Esc/pause/resume kiểm bằng input thật PASS. Scene sau kiểm Edit Mode/dirty=false/missing0/broken0 trong scene chính. Native/full Player khác với API; build mới NOT RUN, Player BLOCKED theo WDAC lịch sử, không bypass.

Sau các domain reload, Console hiện 92errors/164warnings/81logs. 92error entries gồm {"MissingReferenceException: The variable m_Targets of Editor doesn't exist anymore.": 12, 'SerializedObjectNotCreatableException: Object at index 0 is null': 69, "MissingReferenceException: The variable m_Targets of GameObjectInspector doesn't exist anymore.": 11}. Stack đều thuộc GameObjectInspector/Editor.CreateSerializedObject khi Inspector reload; không có `error CS` trong toàn log đã đọc. Không mặc định mọi lỗi vô hại; giữ Known Issue Editor và bằng chứng trước/sau. UI16 có88errors trước/sau không tăng; reload sau đó tăng4. Không Clear/filter.

1. Quyền nguồn:9file Quaternius CC0 đã có ledger/hash;5.473payload còn UNKNOWN theo quyền source/derivation. Hồ sơ R104 nói map/nhà/cơ cấu/vật chứng tự dựng và có exporter/recipe hỗ trợ, nhưng chưa nối đủ chain tới toàn bộ49FBX/mesh/texture/audio và Model.blend. Cần chủ xác nhận nhóm nào tự tạo, nhóm nào nguồn ngoài/license; không coi UNKNOWN là infringement.
2. LFS:git-lfs3.5.1, đã khai báo chính xác17path trong .gitattributes và install --local trong .git độc lập. Preflight metadata HTTP200,17upload actions,0object errors,0asset upload. Billing404 là INCONCLUSIVE; cần xác nhận allocation/bandwidth và zero-spend limit, không mua/bật phí.
3. D còn khoảng3GB trong khi Assets2.855.180.129bytes; LFS riêng1.311.873.224bytes rồi còn checkout/Library độc lập. Chưa đủ safe headroom. Chủ giải phóng thêm dung lượng (đề nghị10–15GiB trống), không tự xóa Library/cache. Cũng cần hoàn thành setup/import/dependency verification khi clone được.

Bảng hệ thống phía dưới giữ phạm vi trước; mọi ghi chú Public chưa duyệt/remote main chưa có đã được thay bởi checkpoint này.

---

## Commit và GitHub thực tế — 03/12/2026

Đã commit local48file tài liệu/workflow theo hai nhóm: `045281e5e127f0c7a9e45b4b3b1fad8979d0fd0d` (production/technical/ownership) và `a702403a1e0a848fd1871ae053ec0d6506dfff22` (design/art/proposals). Commit biên nhận sau đó xem `git log -1`; đây không phải game baseline. Remote main vẫn chưa tồn tại, push chưa thực hiện vì quyền public lịch sử vụ án chưa chốt; asset/LFS/dependency còn gate riêng cho game. Không có Assets/Packages/ProjectSettings trong hai commit. Một số thay đổi/tài liệu có từ trước còn ngoài index; receipt ghi git status, không tự stage toàn project.

GitHub:104cũ cập nhật,8mới#105–112;112open,0closed/duplicate xác nhận. Seven milestonesM0–M6;28labels (tái dùng topic, đổi priority-high/medium thànhp1/p2). Blocked label#73/#84/#105; trạng thái sản phẩm61PARTIAL/41NOT STARTED/7PROPOSED/1DEFERRED/2BLOCKED. Assignment34Trug-Kin/41MeDoon33/37anvodangiu. Đã GET kiểm body/state/owner/labels/milestone đủ112. #84 catalog chặn nguồn thật; #73 SaveLoad DEFERRED, không kéo M0 theo IO; #74 runtime/Player là Known Issue, không đòi hoàn thiện trước baseline Editor.

Tài liệu định hướng có bốn layer và brief20mục cho10zone; chưa phải map thành phẩm. Nghiên cứu web bên ngoài NOT VERIFIED: DNS fetch thất bại, connector search MCP401; không giả nguồn hoặc copy asset/code/puzzle. Chủ cần quyết định Public/Private/public-spoiler, xác minh nguồn/license/LFS, Player hợp lệ, review người mới/hình/âm thanh/chuỗi D/ending và duyệt proposal. Tài liệu/reference/audio draft có thể bắt đầu ngay; gameplay clone chưa sẵn sàng.

## Biên nhận kiểm cuối — 03/12/2026

- API mới T9/B4/RAM30/15/4 PASS: `94ad95407acd4ddfa2c59679d611b1f8`.
- Native T4/T5 PASS: `teamnat-core-native-result-v2.json`; phone nguồn E/lock/close PASS: `teamph-core-phone-result.json`; không phải full phone app acceptance.
- UI16 mới PASS16/16, nonce `mg_93d904893f0b475987b96c18d6e033e4`; Console80errors/201warnings/72logs trước/sau không tăng trong suite. Không gọi Console sạch; lỗi Inspector tích lũy còn OPEN.
- Lần Ctrl+P đầu không thoát Play, assertion FAIL được giữ; sau kiểm trạng thái dùng Esc và Stop qua GUI, không phát lại diagnostic. Mở lại Investigation bằng GUI rồi snapshot mới xác minh **Edit Mode/dirty=false/missing0/broken0 trong scene kiểm**. Prefab override/all-scene runtime ngoài phạm vi NOT RUN.
- Scene SHA256 `2603bf36f1752f2c4e56ef54119b4dd68554e364435103eaf86477a51a1beb94`. Source groups125/1097/23/73, oldProfiles72/settings30 giữ nguyên;30Packages/ProjectSettings không đổi; GDD giữ SHA gốc. Source guide không sửa mới, giữ checkpoint report-only đã có.
- Build mới NOT RUN (không thay code trong lượt baseline; D còn khoảng2,85GiB); Player BLOCKED theo WDAC lịch sử, không launch/bypass. Player release/runtime migration không là hard gate để commit tài liệu hoặc phát hành baseline Editor nếu compile/scene/rights/dependency đạt.
- Game và docs push hiện BLOCKED: Public history chứa nội dung vụ án chưa được chủ duyệt; game thêm rights/LFS/dependency. Không tự visibility/mua quota/branch/rewrite. Local commit tài liệu hợp lệ được phép, SHA cuối theo Git receipt; không giả gọi game đã có remote.
- Backup/hash/diff của45tài liệu và bản amend: `TeamBaseline_20261202/documentation-manifest.json`, `final-amend-manifest.json`; Issue trước/sau và112directGET giữ riêng. Hoàn tác bằng backup đã kiểm SHA từng file, giữ bản mới riêng trước; không reset/clean/restore.


# Trạng thái toàn project

Cập nhật 02/12/2026. Phân loại sản phẩm tách riêng PASS kỹ thuật. Canon hiện hành: GDD v3.7; nội dung mở rộng dưới đây chưa thay canon.

**Baseline game: BLOCKED, chưa push. Tài liệu/thiết kế có thể làm song song ngay.** Không chờ mọi minigame/art hoàn tất để làm baseline; gate còn lại là khả năng mở/chạy/dependency và quyền phân phối. Main local trước lượt này `1b3bfba4a990bf510c41fda0aae5d8b93995a4be`; remote main chưa tồn tại theo kiểm mới. Xem Handoff và biên nhận Git cuối lượt cho SHA mới.

## Bảng tiến độ có phạm vi

| Hệ thống / chức năng | Trạng thái | Vị trí | Đã có / bằng chứng | Thiếu / lỗi / chất lượng | Owner | Issue | Ưu tiên | Tiêu chí tiếp tục |
|---|---|---|---|---|---|---|---|---|
| CORE / kiến trúc, state, input, player, camera | PARTIAL | Assets/_Game/Scenes/Investigation.unity; Assets/Scripts/NguoiChoi/DieuKhienGocNhin.cs | Controller/E/modal/pause hoạt động trong tuyến kiểm; camera Player/Eye/Journey đã gán Inspector sáu scene | Editor composition, camera viewer và scene/runtime boundary chưa production; năm scene phụ chưa native | Trug-Kin | #2 #13 #15 #70 #74 | P0 | Một flow runtime có component/reference trước Play; compile, native và Player riêng |
| Scene transition / settings | PARTIAL | Assets/ConRoi/Modules/Gameplay/Editor/FullCasePreviewPanel.cs | Có chuyển zone và menu trong gameplay Editor | Settings/transition production, persistence và recovery chưa nghiệm thu; không mở IO đĩa | Trug-Kin | #21 #73 #83 | P1 | Transition/cancel/input đúng; không đòi SaveLoad đĩa |
| Evidence collection / inspection / inventory | PARTIAL | Assets/ConRoi/Modules/Gameplay/Editor/FullCasePreviewPanel.cs; Assets/PreviewLocal | Nguồn thật dùng E, modal lock; T4/T5 bridge không grant sớm/trùng trong tuyến đã kiểm | Inspection/phone/inventory còn IMGUI; camera/light/material/fallback cube tự dựng trong Visual | Trug-Kin + MeDoon33 | #23 #24 #25 #71 | P1 | uGUI + viewer dựng tay, đọc dấu vết thật, không tự giải thích đáp án |
| Observation registry / session / RAM | FUNCTIONAL | Assets/_Game/Scripts/Investigation; Assets/Scripts/InvestigationV36R107 | API mới T9/B4/RAM30/15/4 đạt; ID hiện hành giữ nguyên; capture/restore RAM | Chưa chứng minh toàn bộ route/Player; IO-OPEN-01 OPEN, SaveLoad đĩa khóa | Trug-Kin | #18 #34 #35 #72 #73 | P1 | Nguồn thật→validator→observation đúng một lần, RAM không chấm T10 |
| Investigation catalog / staging-counter-fall | BLOCKED | Assets/PreviewLocal; cấu hình Investigation hiện hành | Có catalog và bridge một phần | Nguồn chứng cứ/clip và review D chưa đủ; không điền fixture/true/23/108 để mở gate | Trug-Kin | #79 #84 #85 | P1 | Nguồn thật, mapping truy vết; chủ duyệt chuỗi D |
| T1–T3 / T11 | PARTIAL | Docs/GameDesign/Minigames.md; FullCasePreviewPanel.cs | Có thiết kế/nhánh logic cũ | Chưa nghiệm thu minigame hoàn chỉnh qua nguồn thật + uGUI/runtime | Trug-Kin + MeDoon33 | #30 #80 #81 | P1 | Mỗi minigame có input/output, source và flow tự nhiên |
| T4 | FUNCTIONAL | Assets/_Game/Scripts/Minigames/Runtime/PuppetComparison.cs; GameplaySystems/T4_RepairMatch | Năm persistent event Inspector, native nguồn thật/missing/wrong/correct/reopen đạt | Cần asset/UX/audio sản phẩm và runtime tích hợp | Trug-Kin + MeDoon33 + anvodangiu | #27 #56 #75 | P1 | Người mới quan sát tự giải; không dùng text thay đặc điểm |
| T5 | FUNCTIONAL | Assets/_Game/Scripts/Minigames/Runtime/PhysicalEvidenceComparison.cs | Sáu persistent event Inspector; bỏ Button runtime listener; lifecycle/nguồn thật/không sớm-trùng đạt | Cần nâng vật chứng vải/giày, UX/audio và runtime | Trug-Kin + MeDoon33 + anvodangiu | #27 #57 #58 #75 | P1 | Giữ T5.fabric/T5.shoe; đọc mép vải/dấu giày không chỉ màu |
| T6 / T7 / T8 | NOT STARTED | Docs/GameDesign/Minigames.md; dữ liệu/nhánh legacy liên quan | Có thiết kế và dữ liệu lịch sử, chưa tương đương hệ thống sản phẩm | Implementation nguồn thật/scene authoring/UX/assets/tests chưa có nghiệm thu | Trug-Kin | #28 #76 #77 #78 | P1 | Duyệt contract từng T, không triển khai hàng loạt trong baseline |
| T9 | FUNCTIONAL | Assets/_Game/Scripts/UI/MechanismBoardUI.cs; UI/GameCanvas/T9_MechanismBoard | 29 GO,19 refs+binding,10 event dựng Inspector; tám tình huống và T9.return đã kiểm | Còn UNITY_EDITOR; field observations/catalog chưa đủ nguồn; polish/asset chưa đạt | Trug-Kin + MeDoon33 + anvodangiu | #29 #63 #79 | P1 | Giữ tám tình huống; panel parity khác với nghiệm thu chuỗi D |
| T10 | FUNCTIONAL | Assets/_Game/Scripts/UI/HypothesisBoardUI.cs; UI/GameCanvas/T10_HypothesisBoard | 24 GO,14 refs+binding,10 event Inspector; marks/pagination/RAM/cách ly đạt | Editor boundary, UI sản phẩm và test route page trực tiếp cần xử lý | Trug-Kin + MeDoon33 | #29 #35 | P1 | Chỉ ghi chú; không tham gia grader |
| Journal / hypothesis / conclusion / ending | PARTIAL | Assets/_Game/Scripts/UI/ConclusionPanelUI.cs; UI/GameCanvas/Claims_Dossier; FullCasePreviewPanel.cs | Claims24 GO/14 refs+binding/10 event dựng tay; bỏ DrawClaims; parity kỹ thuật đạt | Journal/ending còn legacy; ending/chốt chuỗi D chưa duyệt, không bật flags | Trug-Kin + MeDoon33 | #26 #31 #94 | P1 | Hồ sơ hiện căn cứ đã khám; chủ duyệt nội dung ending riêng |
| Story / characters / dialogue / timeline / objectives | PARTIAL | Docs/GameDesign/Story.md; Characters.md; Locations.md; Gameplay.md | Canon GDD3.7 và nội dung hiện hành có trong tài liệu; có route hội thoại Editor | Đối chiếu canon, thoại chi tiết, nhịp điều tra, tutorial và nghiệm thu người mới; expansion chỉ PROPOSED | MeDoon33 | #8 #36–41 #82 | P1 | Timeline có nguồn, không suy thời điểm/ý định ngoài chứng cứ |
| Environment / maps / models / props / evidence / lighting / animation | REWORK REQUIRED | Assets/Art; Assets/Model; scene Investigation; Docs/GameDesign/Locations.md | Có zone/config/asset/greybox; không phải toàn map thành phẩm | Map photorealistic, model xem cận, material/light/animation, rights và đo perf còn thiếu | anvodangiu | #10–12 #17 #33 #54–69 #86–93 #97–103 | P2 | Scale/PBR/ánh sáng thật, dấu vết đọc được, license/LOD/perf có bằng chứng |
| UI/UX / menu HUD settings phone dialogue inventory inspection journal minigames ending | PARTIAL | Assets/_Game/Scripts/UI; UI/GameCanvas; FullCasePreviewPanel.cs | T4/T5 và T9/T10/claims có lát uGUI; layout raycast/sidebar đã sửa | Nhiều panel còn IMGUI; style/flow, Việt hóa/font, accessibility/tutorial/controller chưa nghiệm thu | MeDoon33 | #4–7 #19–31 #49–53 | P1 | Flow nhập vai, focus/cancel/scaling và navigation kiểm thực tế |
| Audio / ambience music foley dialogue spatial/mixer | PARTIAL | Assets audio hiện có; Docs/ArtDirection/AudioDirection.md | Có payload audio, chưa xác minh đầy đủ quyền/chất lượng; không thấy asset .mixer | Cue sheet, Mixer Master/Music/Ambience/SFX/Dialogue/UI, spatial/mix/voice/timing còn thiếu | MeDoon33 | #9 #32 #42–48 | P2 | Cue có nguồn/license, mức âm phù hợp, dialogue rõ và subtitle |
| Tests / build / performance / Git / LFS / licenses | BLOCKED | Docs/Technical; Docs/Production; LocalPreviewEvidence (không public) | Tests mới có receipt; Git độc lập main; ba collaborator có quyền; LFS3.5.1 có sẵn | Public spoiler lịch sử, asset quyền chưa đủ, quota chưa rõ; clone chưa chạy; Player WDAC chặn lịch sử | Trug-Kin | #12 #14 #34 #74 #95 #96 #104 #105 | P0 | Push+remote SHA+clone compile/play có dependency; không đòi full game/release |
| Save/Load đĩa | DEFERRED | Issue #73; RAM API hiện hành | Chỉ RAM đã kiểm | Chưa duyệt IO, không thay schema/profile; IO-OPEN-01 OPEN | Trug-Kin | #73 | P3 | Chỉ bắt đầu sau duyệt riêng, profile mới |
| Expanded investigation / optional content | PROPOSED | Docs/GameDesign/ExpandedGameDesign.md; NarrativeExpansion.md | Có đề xuất bốn layer và Issue riêng | Chưa duyệt nội dung hoặc triển khai; không thay canon/case answer | Cả ba | #106 #107 #108 #109 #110 #111 #112 | P3/P4 | Pitch có giá trị/cost/risk/dependency; chọn một lát sau review |

Không đánh dấu COMPLETED ở cấp toàn hệ thống khi chỉ có bằng chứng API/greybox/Editor. IN PROGRESS chỉ dùng khi có người đang nhận triển khai cụ thể, không suy từ file tồn tại. Hồ sơ lịch sử ở backup và ManualGameplayConversion_20261202.md.

## Bằng chứng kiểm và giới hạn

API mới của lượt baseline: T9/B4/RAM30/15/4 PASS, output `ProductionBaseline/94ad95407acd4ddfa2c59679d611b1f8`. T4/T5 native mới `teamnat-core-native-result-v2.json`: PASS nguồn thật, thiếu/sai/đúng/lặp/mở lại trong tuyến đã chạy. Phone và trạng thái cuối ghi trong Handoff/receipt cuối, không suy PASS trước receipt.
Checkpoint claims trước lượt baseline: API30/15/4 và UI16 PASS với nonce `mg_a1087f2020574100b3c609fe4828a526`; tự nhiên claims/T9/T10 đã kiểm theo `claims-ugui/native-d.json`. Một Esc mất focus ở native-c giữ FAIL thao tác; tuyến guard mới đạt, không xóa bằng chứng lỗi. Không dùng checkpoint này giả làm test mới trong lượt baseline.
Console còn lỗi Inspector nội bộ tích lũy; compile API thành công không đồng nghĩa Console sạch. Ba message timestamp31.469 occurrence là lịch sử, nguyên nhân DB stale sâu INCONCLUSIVE. Build mới NOT RUN; Player BLOCKED theo WDAC lịch sử, không bypass. Prefab overrides ngoài phạm vi scene chính NOT RUN. Chuỗi D/ending chưa nghiệm thu nội dung.

## NEXT UP

| Thứ tự | Người | Issue | Đầu ra và lý do ưu tiên | Bắt đầu / dependency / người nhận |
|---|---|---|---|---|
| 1 | Trug-Kin | [#105](https://github.com/Trug-Kin/Game/issues/105) [B01] Baseline phát triển: quyền phát hành, dependency và clone acceptance | Quyền phát hành + dependency/clone | Chốt từng blocker; chưa push nếu chưa đủ |
| 2 | Trug-Kin | [#2](https://github.com/Trug-Kin/Game/issues/2) [F01] Kiến trúc chính thức | Ranh giới runtime/Editor | Bản sơ đồ hiện có; không viết framework lớn |
| 3 | Trug-Kin | [#13](https://github.com/Trug-Kin/Game/issues/13) [F02] Component interaction contract | Component contract | Sau bản #2; MeDoon33/anvodangiu đang chờ |
| 4 | MeDoon33 | [#4](https://github.com/Trug-Kin/Game/issues/4) [U01] UI Style Guide | UI Style Guide | Typography/state/màn điều tra mẫu |
| 5 | MeDoon33 | [#9](https://github.com/Trug-Kin/Game/issues/9) [S01] Audio Direction | Audio Direction | Cue/mixer/license; làm song song #4 |
| 6 | MeDoon33 | [#7](https://github.com/Trug-Kin/Game/issues/7) [U04] Wireframe toàn vòng chơi | Wireframe/flow | Sau draft #4; Trug-Kin nhận contract |
| 7 | anvodangiu | [#12](https://github.com/Trug-Kin/Game/issues/12) [A03] Asset inventory và redistribution rights | Asset rights | Nguồn/license/quyền public; baseline đang chờ |
| 8 | anvodangiu | [#10](https://github.com/Trug-Kin/Game/issues/10) [A01] Visual Direction | Photorealistic direction | Reference hợp pháp, tỷ lệ và vật liệu |
| 9 | anvodangiu | [#33](https://github.com/Trug-Kin/Game/issues/33) [A04] Asset contract | Asset contract | Draft song song; chốt với #13 |
