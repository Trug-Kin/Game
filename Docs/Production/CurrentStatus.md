## Kiểm thực tế trước game commit

Đã đổi scene list bằng Unity GUI+SaveProject:chỉ Investigation.unity GUID9f6a9df69d947fc41b9511f7e89be802 bật,index0;ConRoi_Chinh file vẫn giữ. Build Windows mới **Succeeded54s**,log xác nhậnscene/packed assets Investigation,không Shadererror/errorCS. Không BuildAndRun;Player NOT RUN/WDAC lịch sử. Chỉ scene list đổi ngữ nghĩa;Graphics line ending tựghi được bảo toàn/khôi phục đúngbackup.

Hồi quy mới sau7shader:T9/B4/RAM30/15/4,UI16,nativeT4T5/bridgeR03R12,T5.shoe/T5.fabric,phone,pause/Esc đạt. NonceUI mg_e50e524b405a4d76a861422c4cb530c6;APIoutputef34ad63f38d4349af3b9083a3655881. Không nhận runtime/endingmanualauthoring toàn diệnPASS. Game push/clone sẽ ghi riêng sau thực hiện.

# Trạng thái lượt ship baseline

Quyết định mới:nguồnModel đã được chủ xác nhận,dừngaudit sâu;5WAV/4shaderlegacy/sourceart không bắtbuộc giữngoài commit theo dependency;7shader cầnbaseline đã viết/tái dùngsource rõ;sourceoffer actualfiles đã chuẩn bị.112Issue và5template đã có quy trình Unity thủ công/Blender linh hoạt. Kết quả commit/push/clone thực tế xem Handoff và biên nhận cuối. Naming/manualauthoring/art/audio chưa hoàn thiện không chặn baseline nếu clone/compile/setup đạt. Các checkpointdưới là lịch sử,không hỏi lạiPublic/Billing/Modeltừngmesh.

---

# Trạng thái mới nhất #105

## Kiểm chứng mới #105 — Final Delivery, 03/12/2026

**Game push BLOCKED bởi clearance asset/source offer; #105 OPEN. Không có game commit mới hoặc clone sạch.** Public/spoiler đã duyệt; dung lượng D đã đạt. Local main `e398a60988b73d0cdaebd4b05343b5ffa2b2a220`; remote main `400afaa95b08252921b7e7fc3ba3d538920892ab` chỉ có tài liệu/cấu hình Git. Không tạo thêm branch, Issue hoặc docs-only commit.

**LFS được phép thực hiện sau clearance asset**, theo chủ kiểm trực tiếp Billing:Budget$0.00,Spent$0.00,Usage blocked bật,Included usage alerts On,Metered usage12/2026 No usage found. Giữ budget0/stop-usage; không thêm payment/mua quota/phát sinh phí. Không suy quota còn chính xác10GiB; đây là bằng chứng chủ cung cấp, không phải API usage độc lập. Khi asset đủ quyền được upload trong allowance; nếu provider từ chối quota, dừng và giữ dữ liệu, báo lỗi chính xác. Không hỏi lại LFS/Public/dung lượng.17file1.311.873.224byte;3clone3.935.619.672byte. Chưa upload payload.

### Scene chính — phân biệt bắt buộc

| Vai trò | Asset hiện có | GUID |
|---|---|---|
| Điểm vào **phát triển Editor** và kiểm T4/T5/UI hiện hành | `Assets/_Game/Scenes/Investigation.unity` | `9f6a9df69d947fc41b9511f7e89be802` |
| Scene tích hợp cũ đang bật trong Build Settings; scene đã build Windows | `Assets/ConRoi/Modules/TichHop/Scenes/ConRoi_Chinh.unity` | `bd96b9f38ad090e4982987c9661f455f` |
| Snapshot presentation lịch sử, tắt trong Build Settings | `Assets/Scenes/JourneyPresentation_v48_r92.unity` | `585eaf593a41f7b4b98b88c49e3495bf` |

Không phải cùng asset hoặc chỉ đổi tên. Investigation có GameplaySessionHost/GameplayConfiguration cùng component T4/T5 hiện hành;ConRoi_Chinh có InvestigationSession/ReturnGateMechanism và cấu trúc tích hợp cũ. Build log xác nhận ConRoi_Chinh được mở/build và có trong packed assets. **Build Succeeded64s trước chỉ áp dụng cấu hình ConRoi_Chinh**, không chứng nhận Investigation runtime. Không thay ProjectSettings/Build Profile trong lượt này. Người phát triển mở Investigation rõ ràng qua Project Window; không dùng nút build cấu hình cũ để tuyên bố gameplay hiện hành được đóng gói.

Main static closure đã đối chiếu package:15GUID của Investigation và9GUID của ConRoi_Chinh đều resolve trong package cache hiện có, không phải missing script. Snapshot r92 còn7GUID chưa resolve sau package lookup và dùng trực tiếp Model.blend/5WAV; không công bố toàn scene lịch sử đạt. Source→runtime/Resources/code paths và clean clone/import vẫn cần xác minh đầy đủ, không gọi static GUID là closure toàn project PASS.

### Bằng chứng asset mới

- Model.blend đọc bằng Blender5.2.0LTS/background/auto-exec tắt, không lưu:2.281objects/2.074meshes,10script nhúng đầy đủ cho bed/character/chợ/dốc/hồ/lịch/phone/puppet/trường. AST không có load/import asset/network/file external; không linked library, không image texture node, không packed texture;2image chỉ viewer, font Bfont builtin. Script chứa recipe primitive/material và tên object hiện có. Đây là bằng chứng procedural mạnh, **chưa đủ để tự xác nhận tác giả toàn file/phần chỉnh tay**. Chờ chủ xác nhận nhóm tạo hay input ngoài; không còn hỏi mù chỉ theo đuôi blend.
- Năm WAV đã kiểm RIFF/SHA/PCM/caller. V39_Step0,130s,V39_Wire0,320s (22050Hz);PaperRustle0,65s,ParcelCloth0,8s,Watering1,6s (48000Hz),mono16bit. Không metadata tác giả/license, chưa recipe khớp. Chỉ r92 là scene consumer trong3scene được đối chiếu; không trực tiếp trong Investigation/ConRoi_Chinh. Script loaders lịch sử có;không suy unused toàn project hoặc tự xóa. Nguồn hỏi chủ theo nhóm; phương án #9 bên dưới, chưa thay.
- **188/199shader CLEARED theo source mapping**:187khớp nguyên template/compiler route+biến thể ambient/cavity đã ghi trong script;1LakeReflection khớp biến đổi ConRoiLakeMarketV34 và gainR39. Unity URP/Core17.6.0 dùng includes/UsePass, license Unity Companion trong package hiện có; không copy Library/PackageCache. Còn11shader chưa chứng minh creator/source, trong đó7được main dùng; cần khai báo nguồn hoặc duyệt viết lại độc lập. Không tự thay material/shader.
- Địa lý:hash input OSM/DEM khớp registry;đã nối6processor nguồn,Blender v32/v33 hiện có,3FBX hash khớp,186material batches/4.011source objects trong record v33 và các scene consumer. Scope3FBX có bằng chứng cụ thể;mapping toàn bộ mesh chỉnh tay đời sau/source offer đầy đủ vẫn thiếu. Không blanket-clear mọi JourneyV48.

Evidence riêng: `LocalPreviewEvidence/Baseline105_FinalDelivery_d832004b4548` — Model-blend-readonly/Model-embedded-source/Model-source-static-map,shader-provenance-reviewed,shader-package-license,scene-identity-and-dependencies,scene-package-reference-classification,audio-current-and-alternatives,geographic-chain-and-source-offer,license-verification,copernicus-license-normalized,source-git-history-search. Git nguồn chỉ đọc để tìm generator; không sửa .git/safe.directory. Lịch sử chỉ tìm lần import dependencies, không nhận đó là tác quyền.

Xem Handoff cho NEXT UP/kiểm cuối. Các checkpoint dưới đây là lịch sử;LFS authorization và scene identity được thay bằng kết quả phía trên.

---

# Trạng thái project — baseline #105

## Kết quả mới — 03/12/2026, sau Windows build

Repository **Public**, spoiler/cốt truyện/đáp án/history đã được chủ duyệt. Không hỏi lại. **#105 OPEN; chưa commit/push baseline Unity, chưa clone xác minh.** Remote `400afaa95b08252921b7e7fc3ba3d538920892ab` chỉ có Docs/README/CONTRIBUTING và cấu hình Git/LFS; local main `e398a60988b73d0cdaebd4b05343b5ffa2b2a220`. Không stage/upload payload hoặc tạo commit tài liệu mới trong lượt này.

- D đã đủ: đo trước build **62.512.599.040 byte** trống; sau build **61.104.603.136 byte**. C sau build 3.719.303.168 byte, không chọn để clone. Candidate checkout2.859.833.285byte; Git zlib estimate331.059.849; local LFS1.311.873.224; Library đo3.381.483.834. Ngân sách commit6.637.000.946; clone/import12.878.318.065; tổng cả hai với reserve dùng chung15.220.351.715byte. Không xóa/di chuyển dữ liệu. Clone D:/ConRoi_CloneVerification chỉ sau khi rights/LFS/push đủ điều kiện và đường dẫn chưa tồn tại.
- **Windows build PASS** qua Unity GUI: scene cấu hình hiện hành `Assets/ConRoi/Modules/TichHop/Scenes/ConRoi_Chinh.unity`, Windows Intel64; kết quả Succeeded64s. Output `Builds/Baseline_LastGates_7024a7926727`,1.305.088.075byte. Không thay scene list/target/package, không Build And Run. Player NOT RUN; WDAC lịch sử vẫn BLOCKED. Không chứng nhận Investigation runtime bằng build scene khác.
- Build tự đổi line ending GraphicsSettings, không đổi nội dung chuẩn hóa; đã giữ bản hậu build, khôi phục backup byte chính xác, kiểm lại **74/74 file**. Hash nguồn125/1097/23/73 (cùng oldProfiles72/settings30) không lệch;30Packages/ProjectSettings trở lại hash gốc. GDD3.7 giữ nguyên. Failed assertion và lần GUI foreground guard đều giữ bằng chứng, không replay diagnostic.
- Hồi quy mới: T9/B4/RAM **30/15/4 PASS**, output `99e88d5cafc844d39ae44cc3a13e55a9`; native T4/T5 `lg105nat-core-native-result-v2.json` PASS; phone `lg105ph-core-phone-result.json` PASS. UI **16/16 PASS**, nonce `mg_9405ce2196a84f07b334932fc3b6c853`; T9.return và T10 cách ly. Esc/pause/resume input thật PASS. Chưa chứng nhận mọi scene/override ngoài phạm vi suite.
- Sau build: Investigation **Edit/dirty=false/missing0/broken0**, nonce world `mg_e69f49410bc84e70b4e1501deab339c6`. Console trước build96errors/165warnings/90logs;92entry checkpoint cũ có3message,2stack families GameObjectInspector stale target/Editor.CreateSerializedObject. Chọn scene header không ngăn4error mới, không nhận workaround PASS. Build tự làm mới Console còn0errors/31warnings/4logs; **không dùng số0 để nói lỗi cũ đã sửa**. Không bấm Clear/filter hoặc xóa cache. Full log/build log được giữ; không errorCS, build thành công.
- 10Settings GUID:2config EditorBuildSettings tùy chọn/lịch sử (App UI vắng, project-wide Input Actions cũ);8resource VFX Graph vắng, không .vfx baseline. 400reference/5asset:HDRP profile17/global settings365 dormant trong URP;DefaultVolumeProfile4orphan serialized (live19/null0);hai Renderer cũ7+7APV obsolete. Không tự xóa/gán lại. Main scene closure đã kiểm trong phạm vi; **clean-import/toàn project closure chưa PASS**, clone còn chờ gate phát hành.
- Manual authoring toàn diện chưa PASS: FullCaseSandboxPanel.DrawPreviewUI/Visual, viewer camera/light/material, PreviewLocalPlay.Boot, composition và view UNITY_EDITOR còn nợ #2/#13/#74. Naming92file namespace và PreviewLocal/LocalPreview/InvestigationV36R107/Mau_*_TEST_ONLY còn #16; không migration hàng loạt để chặn baseline.

### Quyền nguồn và điều kiện còn thiếu

Đã tìm lại recipe trong Docs/Archives/ToolsBeforeRestructure, Tools/TaiTao/Legacy và nguồn liên quan D:/DaLatMap. **35payload đủ bằng chứng** gồm9CC0 cũ +13PNG noise/Pillow seed2522 +13WAV synthesis (8Tone,3LakeR37,2JourneyV40). 199shader có tên ConRoi và recipe liên quan nhưng chưa map chính xác từng template: giữ pending, không tự clear chỉ từ namespace. Bản review đính chính phép đếm tự động225, giữ nguyên scan gốc. Trong5473payload cũ,26mới CLEARED;5447chưa đủ clearance từng payload, không đồng nghĩa5447nguồn độc lập hoặc vi phạm.

Nguồn địa lý đã xác định và hash khớp: OSM7.079.729byte/ODbL1.0 và Copernicus GLO-30 40.056.051byte/license Copernicus. Ba FBX LakeGateMarketV32/LakeGateMarketV33/JourneyV48 ExportPolicyR20 khớp nguồn lưu; derivatives cần mapping và hoàn tất attribution/source offer ODbL. Chuyển từ UNKNOWN source sang RESTRICTED theo điều kiện công bố; không gọi tất cả map CC0. Manifest hiện có ghi notice chính xác; chưa tự công bố dataset/derivative package hoặc cấp license toàn repo theo ODbL.

Chủ chỉ cần bổ sung ba nhóm thông tin đã hỏi:
1. Model.blend do nhóm dựng hoàn toàn hay có model/texture nhập? Nếu nhập, nguồn/license. Chưa tìm creator, có r92 và4Editor callers, không xóa.
2. Nguồn/generator/license của5WAV: ConRoiGame/Audio/V39_Step.wav,V39_Wire.wav;Art/Environment/JourneyV41/PaperRustle.wav,ParcelCloth.wav,Watering.wav.13WAV khác đã truy được recipe, không hỏi lại.
3. Billing LFS account: storage/bandwidth còn trong tháng và budget có stop usage để không phát sinh phí. GitHub Free policy hiện hành10GiB/10GiB đã kiểm từ docs chính thức; không chứng minh tài khoản còn nguyên quota. Billing API404 INCONCLUSIVE.17file LFS1.311.873.224byte (~1,22GiB) storage;2member clone2.623.746.448byte;clone kiểm1.311.873.224byte;3download tổng3.935.619.672byte (~3,67GiB). Mỗi full changed version tăng1.311.873.224byte storage. Metadata preflight200/17actions không phải upload hoặc xác nhận miễn phí. **Chưa upload payload.**

Sau khi input đủ, tiếp tục hoàn tất mapping/điều kiện license (không bắt chủ xác nhận5473file), stage Assets/meta/Packages/ProjectSettings hợp lệ, kiểm pointers17/secret/dependency, commit và push main, rồi clone/import/test độc lập. Không đóng #105 trước clone thực tế.

Evidence: `LocalPreviewEvidence/Baseline105_LastGates_20261203`: capacity-measured, payload-proofs + payload-proof-review, dependency-classification, lfs-budget/lfs-history-verification, post-build-verification, graphics-line-ending-restoration, build-editor-log, lg105postrestoreconsole/world, github-before-final. Backup/hash/diff trong handoff-before + documentation-update-manifest. Khôi phục từng file từ backup sau so SHA, giữ bản mới riêng; không reset/clean/restore/force. Source history giữ nguyên.

## Bắt đầu cho ba thành viên

| Người | NEXT UP | Bàn giao / dependency |
|---|---|---|
| Trug-Kin — Technical/Gameplay/Integration | #105 → #2 / #13 | Baseline clone thực tế; ranh giới runtime/Editor; component contract. Chỉ N1 tích hợp scene chính. |
| MeDoon33 — UI/UX/Narrative/Audio | #4 / #9 → #7 | Style Guide, Audio Direction; wireframe/flow #7 chờ draft #4. |
| anvodangiu — Environment/3D | #12 / #10 → #33 | License ledger theo nguồn, art reference, asset contract #33 phối hợp #13. |

Tài liệu/thiết kế độc lập bắt đầu ngay. **Chưa bắt đầu chỉnh gameplay chung từ clone Unity** vì remote chưa có game. Main duy nhất; ownership/lock scene-prefab, working tree sạch mới pull --ff-only; kiểm Unity/diff/meta rồi commit/push và ghi SHA Issue. Không nhiều người sửa cùng scene/prefab; không branch phụ/force/reset bỏ công việc.

Chuỗi D và ending **chưa nghiệm thu nội dung**. T9 tám tình huống, T10 chỉ ghi chú, flags reviewed/fallChainReviewed false, không gate23/108/fixture/tự cấp evidence; IO-OPEN-01 OPEN, SaveLoad profile đĩa khóa. Kết quả kỹ thuật không thay nghiệm thu nội dung.


---

## Lịch sử checkpoint — không phải trạng thái hiện hành

Các số liệu, blocker Public/dung lượng và build NOT RUN dưới đây chỉ phản ánh thời điểm cũ; được thay bởi phần hiện hành phía trên.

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
