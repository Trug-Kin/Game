## UNITY EDITOR FIRST / SCRIPT LOGIC ONLY — handoff/PR, 09/12/2026

Áp dụng cả ba thành viên, [canonical authoring/Transform policy](../Technical/IntegrationGuide.md#unity-editor-first--script-logic-only--quy-định-hiện-hành-09122026). Trước migration: nhận artifact đúng module/version/owner, lock file/scene/prefab và backup/hash. Soft dependency cho phép phần độc lập, không cho phép tự nghiệm thu artifact chưa được bàn giao. #71 giữ OPEN/BLOCKED tại gate24/25, không chờ đóng toàn Issue và không sửa UI owner thay người giao.

PR phải nêu Transform đọc/ghi/caller/mục đích; không Empty/Anchor/ref dư, không fixed pose/layout/NPC/evidence setup trong startup/OnValidate. Fixed cấu trúc/ref/UnityEvent author GUI, có evidence before/after/linkage/diff; Instantiate động có manual template và lifecycle. Không generate rồi save hoặc resave để báo manual. Giữ identity/contract; không xóa field/Transform cần thiết để làm sạch số lượng.

Required checks và review metadata không chứng nhận manual authoring. Chỉ đóng Issue đủ AC chức năng+manual; partial policy/contract dùng Related to, giữ finding/Issue chưa đạt. Không mở lại Completed hàng loạt, không tự tạo Issue trùng; phần ngoài Issue hiện có chỉ đề xuất scope/owner trước. Gate/Roles/Rulesets/Lightweight checks/permissions không đổi. Chuyển đổi tiếp theo làm từng lát theo [ledger28finding](../Technical/ManualAuthoringAudit.md), không migrate toàn dự án.

# Git workflow: main ổn định, branch theo Issue và Pull Request

Quyết định chủ dự án ngày 03/12/2026 thay quy trình main-only. Repository: https://github.com/Trug-Kin/Game; project chính thức `D:/ConRoi_Game`; Unity **6000.6.2f1 / URP**. Không cần clone lại, không có develop/release. [Issue #14 / P1-004](https://github.com/Trug-Kin/Game/issues/14) theo dõi chuyển đổi; #105 giữ CLOSED, #1 giữ OPEN.

## Nhận việc và khóa tài nguyên

Đọc Issue, dependency, NEXT UP và NamingConvention. Ghi comment lock trước sửa scene/prefab: đường dẫn thật, owner, SHA nền, phạm vi, điều kiện bàn giao. Một scene/prefab chỉ một người chỉnh cùng thời điểm. CODEOWNERS chỉ định tuyến review, không khóa file hoặc cấp quyền sửa ngoài vai trò.

| Người | Phạm vi | Bàn giao |
|---|---|---|
| Trug-Kin | Gameplay/core/runtime, investigation/logic, scene tích hợp, build/test | Tích hợp `Assets/_Game/Scenes/Investigation.unity`; chốt contract #13/#18 |
| MeDoon33 | UI prefab, audio, narrative, font/icon | UI/audio theo contract; không sửa validator để đổi tên UI |
| anvodangiu | Environment/model/map/material/texture/animation, prefab vật chứng | Asset + .meta + thông số/source/license; không đổi observation ID |

UI prefab/font/icon thuộc N2 nhưng chưa có thư mục standalone được Git theo dõi để đặt rule riêng. `Assets/Art/UI` và `Assets/Art/Models` có ở local nhưng bị loại khỏi baseline Git; không giả chúng đã có trên remote. Khi bàn giao asset mới, chốt đường dẫn thật trên Issue rồi bổ sung CODEOWNERS có phạm vi. Các vùng art được Git theo dõi có rule riêng. Các thư mục legacy trộn UI/code/art như `Assets/PreviewLocal` cần lock chính xác từng file, không giao toàn thư mục cho artist. ProjectSettings/Packages chỉ đổi khi được duyệt riêng, không đổi trong chuyển workflow.

## Một vòng làm việc

Chỉ chạy lệnh chuyển branch/cập nhật khi `git status --short` sạch. Nếu bẩn: dừng cập nhật main, backup/hash và đưa WIP vào branch phù hợp trước; không reset/clean/restore hoặc ghi đè công việc.

```powershell
git status --short
git switch main
git fetch origin
git log --oneline main..origin/main
git diff --stat main..origin/main
git pull --ff-only origin main
git switch -c docs/4-ui-style-guide
```

Branch dùng tên chức năng ASCII: `feature/<issue-number>-<functional-name>`, `fix/<issue-number>-<functional-name>`, `docs/<issue-number>-<functional-name>`. Ví dụ tài liệu #4 có thể dùng `docs/4-ui-style-guide`; #9 dùng `docs/9-audio-direction`. Không tạo branch chỉ theo tên người.

Làm đúng scope/ownership, naming và thao tác Editor thủ công. Stage file đã kiểm riêng lẻ:

```powershell
git diff
git add -- <duong-dan-file> <duong-dan-meta-neu-co>
git diff --cached
git commit -m "docs(ui): define style guide for #4"
git push -u origin docs/4-ui-style-guide
```

Thay tên branch và danh sách file theo công việc thật; không nhập nguyên các placeholder đường dẫn. Không `git add .` thiếu kiểm soát. Không commit Library/Temp/Logs/UserSettings/Build/cache/profile/backup/evidence riêng/secret. Giữ LFS Budget $0; không tải lại toàn bộ payload hoặc migrate LFS trong lượt này.

Mở PR vào main, điền template; WIP giữ Draft, không tự đóng Issue chưa nghiệm thu. Trug-Kin kiểm soát merge: PR thành viên cần Trug-Kin review/Approve; PR của Trug-Kin được tự merge sau tự kiểm diff/kiểm thử đúng phạm vi và required checks PASS, không cần approval của người khác. Chỉ Trug-Kin quyết định merge main. MeDoon33/anvodangiu vẫn có quyền push branch, tạo/review PR nhưng không tự merge. Trug-Kin đọc staged diff và PR diff, kiểm dependency/ownership/naming/reference/kiểm thử và NOT RUN trước tự merge; không tạo approval giả. PR thành viên phải được duyệt lại khi diff thay đổi. Actions PASS không chứng minh Unity gameplay PASS.

## Cập nhật branch và xử lý conflict

Tree sạch và WIP đã bảo toàn trước khi cập nhật:

```powershell
git fetch origin
git log --oneline HEAD..origin/main
git diff --stat HEAD...origin/main
git merge --no-edit origin/main
```

Đọc file trùng và phối hợp owner trước merge. Branch đã chia sẻ không rebase cần force push. Conflict C# xử lý cùng owner, compile/test lại. Scene/prefab dùng SmartMerge để hỗ trợ; không chọn cả file ours/theirs để loại bỏ công việc người khác. Nếu chưa hòa giải an toàn, giữ nguyên conflict và backup rồi bàn giao Trug-Kin; không commit marker. Không sửa YAML để dựng gameplay hoặc dùng merge tool thay authoring thủ công.

## Trước và sau merge

Trước merge: branch tích hợp main hiện tại; staged diff đúng scope, metadata/GUID đúng, Actions thành công, conversation đã giải quyết, review của Trug-Kin còn hiệu lực cho PR thành viên; PR Trug-Kin có self-review đúng phạm vi. Unity PR kiểm compile/Console, Hierarchy/Inspector, UnityEvent, prefab override, missing script/broken reference và gameplay đúng phạm vi. Build/Player báo riêng; PR docs không giả lập gameplay PASS. Không Clear Console để che lỗi.

Merge bằng **Create a merge commit** khi đủ tiêu chí. Ba Ruleset active cùng áp dụng main: **MAIN QUALITY GATE** không bypass (PR, Lightweight checks strict, conversation resolution, không force/delete); **MAIN REVIEW GATE** yêu cầu một approval cho thành viên, dismiss stale approvals, không CODEOWNER approval toàn cục; **MAIN MERGE OWNERSHIP** Restrict updates. Chỉ RepositoryRole admin5, hiện chỉ Trug-Kin, có ngoại lệ For pull requests only ở Review Gate và Merge Ownership. Không Always allow, không ngoại lệ Quality Gate. Branch Protection cũ đã gỡ sau khi ba gate mới active/được xác minh; không yêu cầu linear history. GitHub đếm approval hợp lệ, còn quy trình bắt Trug-Kin review/Approve PR thành viên trước khi chính Trug-Kin merge; không tự suy approval của thành viên khác là Trug-Kin đã review.

Sau merge: người tích hợp xác nhận SHA main, mở Unity và smoke test đúng phần thay đổi. Ghi kết quả vào PR/Issue rồi mới đóng Issue đủ nghiệm thu. Tree sạch thì về main:

```powershell
git switch main
git pull --ff-only origin main
```

Chỉ xóa branch đã merge khi chắc không còn WIP hoặc người khác phụ thuộc; không xóa main. Nếu main đã diverge thì dừng và bàn giao, không force/reset. Hoàn tác thay đổi đã merge bằng một PR sửa/hoàn tác được review riêng; không rewrite lịch sử. Khôi phục file từ backup chỉ sau khi xác minh hash và bảo toàn phiên bản hiện tại.

## SmartMerge trên từng máy Windows

Hiện project đã Force Text và Visible Meta Files. Không đổi ProjectSettings/Packages. Xác minh executable:

```powershell
Test-Path 'D:/data_unity/6000.6.2f1/Editor/Data/Tools/UnityYAMLMerge.exe'
git config --local merge.unityyamlmerge.name 'Unity SmartMerge 6000.6.2f1'
git config --local merge.unityyamlmerge.driver '"D:/data_unity/6000.6.2f1/Editor/Data/Tools/UnityYAMLMerge.exe" merge -p %O %B %A %A'
git config --local merge.unityyamlmerge.recursive binary
git check-attr merge -- Assets/_Game/Scenes/Investigation.unity
```

Thay đường dẫn executable theo Unity 6000.6.2f1 thực tế của từng máy; không copy `.git/config`. Driver nhận base/remote/local/output theo cú pháp Unity; test trước bằng fixture biệt lập, không tạo conflict trên Investigation. `.gitattributes` chỉ gán driver cho `*.unity`/`*.prefab`; rule LFS chính xác đặt sau và được giữ nguyên. Không áp dụng mọi `.asset`, không renormalize repo. SmartMerge không bảo đảm semantic gameplay: sau merge kiểm lại Hierarchy/Inspector/GUID/.meta/UnityEvent/override/reference/gameplay.

## Actions nhẹ và chi phí

Workflow `PR hygiene`, job `Lightweight checks`, chạy `pull_request` trên Ubuntu tiêu chuẩn với `contents: read`, không secrets/Unity/license/service trả phí, checkout `lfs: false`. Kiểm branch, các mục PR, added-line whitespace/conflict marker, JSON/asmdef thay đổi, asset/meta mới/xóa và GUID mới trùng. Không coi lỗi baseline không liên quan là lỗi mới; không quét history/vendor/binary mù quáng. Không chứng minh authoring thủ công hay gameplay bằng text checks. Không upload artifact/cache.

Repository đang public; standard hosted runner dùng miễn phí. Nếu đổi visibility hoặc runner, kiểm lại billing trước khi chạy; giữ LFS Budget $0. Không bật required check cho đến khi xác minh run thật thành công; nếu GitHub chặn workflow mới trước merge, báo WAITING thay vì bypass Quality Gate.

## Bàn giao chuyển đổi

- Trug-Kin: bảo toàn `feature/2-runtime-contract`, [Draft PR #113](https://github.com/Trug-Kin/Game/pull/113); chưa phát triển gameplay tiếp hoặc merge WIP. PR #114 đã merge; PR #115 cập nhật chính sách Technical Lead, được Trug-Kin tự merge khi Quality Gate đạt.
- MeDoon33: dùng `docs/4-ui-style-guide` hoặc branch phù hợp #4; #9 độc lập; #7 sau draft #4. Prefab tích hợp vẫn chờ contract module #13/#18.
- anvodangiu: năm commit #12/#10/#11/#17/#33 trên main được giữ nguyên; công việc mới đi branch theo Issue. Draft #33 không đồng nghĩa contract tích hợp đã nghiệm thu.

NamingConvention vẫn bắt buộc. Script Unity chỉ logic/chức năng; cấu trúc cố định author trực tiếp bằng Editor. Blender Python/procedural/Geometry Nodes/AI/export được phép. Giữ GDD v3.7, GUID/fileID/ID/schema/rubric; không bật reviewed/fallChainReviewed, mở gate hoặc Save/Load đĩa. D/ending chưa nghiệm thu.


## Kết quả kiểm cấu hình chuyển đổi

SmartMerge cục bộ: PASS với executable Unity6000.6.2f1; fixture prefab biệt lập giữ cả thay đổi tên từ remote và trạng thái active từ local, exit 0. Rule .unity/.prefab dùng unityyamlmerge; FBX LFS vẫn merge=lfs. Fixture không nằm trong Assets hoặc scene gameplay.

Checker: PASS 9 ca end-to-end biệt lập (PR hợp lệ, branch sai, thiếu mục PR, thiếu meta, GUID bị đổi, GUID mới trùng, JSON lỗi, marker/whitespace mới, xóa meta còn asset). Ca hợp lệ có lỗi whitespace/GUID trùng sẵn trong baseline để kiểm không báo lỗi không liên quan. Actions thực tế đã PASS trên PR #114 (run47053481804); Lightweight checks đã là required check strict trên main.

Lượt này không chạy hồi quy gameplay/Build/Player mới. PR #114 đã được review thật và merge; CODEOWNERS/template/workflow đã có trên main. #14 còn mở cho xác nhận setup/test SmartMerge và bàn giao trên máy thành viên; không suy setup từ approval tài liệu.


## Technical Lead merge control — quyết định hiện hành

| Tình huống | Trug-Kin | MeDoon33 / anvodangiu |
|---|---|---|
| Push branch theo Issue / tạo PR / review PR | ALLOWED | ALLOWED |
| Merge main khi checks PASS, không conflict, conversation đã giải quyết | ALLOWED, kể cả PR của mình không cần người khác Approve | DENIED bởi Restrict updates |
| Merge khi required checks FAIL | DENIED, Quality Gate không bypass | DENIED |
| Push trực tiếp / force push / xóa main | DENIED | DENIED |

Đây là audit cấu hình và quyền; không giả đăng nhập thành viên hoặc thử push phá hoại. Ngoại lệ admin chỉ ở hai Ruleset review/update và chỉ qua PR. Tại thời điểm kiểm Trug-Kin là admin duy nhất; nếu sau này thêm admin, phải rà lại ngoại lệ vì vai trò admin5 cũng được hưởng quyền này. Repository public hỗ trợ branch Rulesets trên GitHub Free; không dùng push ruleset trả phí hoặc nâng plan.

#14 vẫn PARTIAL nếu setup máy thành viên chưa nghiệm thu; không cần chờ xác nhận SmartMerge của hai thành viên để tiếp tục gameplay khi có lượt phát triển được giao riêng. Lượt Technical Lead merge control này chỉ cấu hình/docs; không phát triển hoặc merge Draft #113. Naming/ownership/Unity authoring thủ công và ngoại lệ Blender giữ nguyên.

## Nghiệm thu và đóng Issue — áp dụng cho mọi Issue còn mở

PR phải khai báo Issue liên quan. Mặc định dùng `Related to #<issue-number>` khi làm một phần, WIP/Draft hoặc còn phải nghiệm thu sau tích hợp. Không dùng closing keyword trong commit WIP/Draft.

Chỉ khi **toàn bộ acceptance criteria áp dụng đã đạt trước merge**, Trug-Kin đã đọc sản phẩm/diff/bằng chứng và không còn phần bàn giao chưa kiểm, PR mới ghi `Closes #<issue-number>`; nhiều Issue ghi từng dòng. Không dùng Closes/Fixes/Resolves chỉ vì có commit, tài liệu draft, PR, merge một phần hoặc Actions xanh. Các mục Unity không áp dụng cho docs-only ghi N/A rõ, không giả kiểm gameplay.

Trug-Kin kiểm closing keyword và artifact gate trước merge. PR vào default branch **main** mới dùng cơ chế đóng tự động có sẵn của GitHub; không cần bot/workflow đóng Issue riêng. Trug-Kin tự merge PR của mình khi MAIN QUALITY GATE đạt; PR thành viên do Trug-Kin review/merge. Không đổi Rulesets hoặc quyền thành viên.

Sau merge kiểm main đúng phạm vi, xác minh state CLOSED và reason Completed, cập nhật NEXT UP/TaskBreakdown. Nếu còn cần nghiệm thu sau tích hợp: dùng Related to, chỉ đóng thủ công sau khi kiểm đạt. Nếu có hồi quy: mở lại Issue hoặc tạo bug phù hợp, giữ lịch sử và bằng chứng FAIL. #1 luôn OPEN; #105 giữ CLOSED nếu không hồi quy; #14 PARTIAL khi setup máy thành viên chưa xác nhận; #2/#13 và Draft #113 không tự đóng/merge.

Giữ owner, mã P1/P2/P3, milestone, dependency, naming và ownership. Tài nguyên trong Issue vẫn phải chuẩn hóa tên đúng phạm vi; Unity cấu trúc cố định dựng thủ công, script chỉ logic; Blender Python/procedural/Geometry Nodes/AI được phép. Issue hoàn thành không giao lại; ledger/guide đã đạt tiếp tục được dùng làm đầu vào, cập nhật gói mới trong Issue sản xuất tương ứng.

## PR Triage Automation — hàng đợi metadata

Automation chỉ phân loại, không review nội dung bằng AI, không Approve, merge, dismiss review, chuyển Draft/Ready hoặc đóng Issue. Trug-Kin vẫn kiểm diff, acceptance criteria, Unity khi áp dụng và Quality Gate trước khi tự quyết định merge. Label không phải giấy phép merge. Không thay Rulesets, Lightweight checks, quyền thành viên hoặc naming.

### Bộ lọc cho cả nhóm

Trug-Kin mở A/B/G mỗi phiên; G không bỏ sót PR mới khi bot chưa chạy. Thành viên mở C/E để xem phần cần sửa, D để xem trạng thái Draft/dependency.

| Bộ lọc | Link |
|---|---|
| A — cần review | [PR needs-review](https://github.com/Trug-Kin/Game/pulls?q=is%3Apr+is%3Aopen+label%3Apr%3Aneeds-review) |
| B — đủ bằng chứng để Lead xem xét merge | [PR ready-for-merge](https://github.com/Trug-Kin/Game/pulls?q=is%3Apr+is%3Aopen+label%3Apr%3Aready-for-merge) |
| C — chờ sửa tại HEAD đã review | [PR changes-requested](https://github.com/Trug-Kin/Game/pulls?q=is%3Apr+is%3Aopen+label%3Apr%3Achanges-requested) |
| D — Draft/chờ dependency | [PR waiting-dependency](https://github.com/Trug-Kin/Game/pulls?q=is%3Apr+is%3Aopen+label%3Apr%3Awaiting-dependency) |
| E — blocker kỹ thuật | [PR blocked](https://github.com/Trug-Kin/Game/pulls?q=is%3Apr+is%3Aopen+label%3Apr%3Ablocked) |
| F — đã merge | [Merged PRs](https://github.com/Trug-Kin/Game/pulls?q=is%3Apr+is%3Amerged) |
| G — mới/chưa được phân loại | [Unclassified PRs](https://github.com/Trug-Kin/Game/pulls?q=is%3Apr+is%3Aopen+-label%3Apr%3Aneeds-review+-label%3Apr%3Achanges-requested+-label%3Apr%3Aready-for-merge+-label%3Apr%3Awaiting-dependency+-label%3Apr%3Ablocked) |

Mỗi PR mở có một label chính trong năm label `pr:*` sau khi đối soát thành công; các label nghiệp vụ khác giữ nguyên. Draft đang phát triển cũng dùng D, với lý do “still in development”, không vào A. D không tự biến soft dependency thành hard dependency. `blocked` dành cho conflict hoặc required checks FAIL thật; pending/unknown/cancelled không được coi là FAIL hay READY. Lý do chi tiết nằm trong Actions job summary và một comment bot được cập nhật tại chỗ.

### Cách dùng hằng ngày

1. Thành viên push bản sửa vào branch cũ qua commit thường, giữ review thật và phản hồi từng finding. Push chỉ merge main cũng được đánh dấu cần review lại, không chứng minh finding đã sửa.
2. Trug-Kin xem A/G, kiểm diff mới với HEAD đã review. Request changes còn nguyên HEAD đi vào C; HEAD mới đi vào A. Không cần gửi review trùng nếu chưa sửa.
3. Khi nghiệm thu đủ toàn bộ phạm vi của PR, Trug-Kin ghi marker dưới đây trong **review hoặc comment do chính tài khoản Trug-Kin gửi**, dùng SHA đầy đủ thực tế. Không chép vào PR body để tự nhận nghiệm thu.
4. PR thành viên chỉ vào B khi có approval Trug-Kin còn hiệu lực đúng HEAD, marker nghiệm thu đúng HEAD, review decision APPROVED, các conversation đã giải quyết, dependency được nghiệm thu, không conflict, required checks đúng HEAD PASS và main mới nhất được tích hợp khi rule strict yêu cầu.
5. PR của chính Trug-Kin vẫn theo Technical Lead Merge Control: GitHub không cho tự Approve; bot giữ A khi không có approval hợp lệ. Lead có thể tự merge thủ công khi đã tự kiểm/nghiệm thu và Quality Gate cho phép. Không tạo approval giả để lấy label B.

```text
<!-- pr-triage:accepted sha=<FULL_40_CHARACTER_HEAD_SHA> -->
```

Marker chỉ được gửi sau nghiệm thu thật; không phải lệnh chạy test. Nếu cần rút xác nhận ở cùng HEAD, Trug-Kin ghi marker sau trong comment mới (review bị dismiss cũng không còn là bằng chứng approval):

```text
<!-- pr-triage:acceptance-revoked sha=<FULL_40_CHARACTER_HEAD_SHA> -->
```

Push mới làm approval/marker cũ không đủ điều kiện B. Nội dung Unity/gameplay chưa chạy phải ghi NOT RUN; Actions success hoặc tài liệu draft không thay nghiệm thu. Với PR partial vẫn `Related to`; bot không thay closing keyword hoặc đóng Issue.

### Khai báo dependency rõ ràng

Nguồn là PR description và Issue được liên kết bằng `Related to #n`/closing keyword. Bot đọc dòng hard dependency được khai báo rõ trong PR/Issue; không suy từ title, commit ancestry hoặc một tài liệu đã có. Với khai báo khó phân tích, dùng block JSON sau trong PR body (không chứa lệnh, URL ngoài repo hoặc dữ liệu bí mật):

```text
<!-- pr-triage {"dependencies":[{"kind":"issue","number":95}]} -->
```

`kind` nhận `issue` hoặc `pr`, `number` là số trong cùng repository. `dependencies: []` chỉ tuyên bố PR không thêm dependency; hard dependency từ Issue chính thức vẫn được đọc. Không sửa dependency/assignment/order chỉ để đổi label. Khai báo không hợp lệ giữ D và ghi lý do.

Issue dependency chỉ được coi đã nhận khi CLOSED/Completed và chính Trug-Kin đóng theo quy trình nghiệm thu của nhóm. PR dependency cần đã merge **và** có marker nghiệm thu Trug-Kin đúng HEAD. Chỉ có commit/tài liệu/merge chưa đủ. Draft có dòng soft dependency “còn chờ” được ghi nhận riêng; khi gate đạt, bot chỉ đổi lý do, owner vẫn quyết định khi nào chuyển Ready. #117/#125 giữ Draft trước baseline #95; #133 là WIP #15, không được bot merge/đóng.

### Events, quyền và ranh giới tin cậy

`PR Triage Signals` nhận opened/reopened/synchronize/ready_for_review/converted_to_draft/edited và review submitted/dismissed. Job này `permissions: {}`, không checkout và không chạy mã PR; chỉ phát tín hiệu hoàn tất.

`PR Triage Automation` nhận `workflow_run` khi Signals hoặc `PR hygiene` hoàn tất, `issue_comment` cho comment nghiệm thu của người dùng (bỏ qua comment bot), `workflow_dispatch` và cron mỗi giờ phút 17. Workflow ghi luôn checkout **default branch**, không dùng `workflow_run.head_sha`, PR HEAD, artifact hoặc cache từ PR. Không dùng `pull_request_target` và không nới event/security policy. Nếu event bị chặn hoặc không đến, chạy thủ công/cron và dùng G; không tuyên bố event đã thử thật chỉ vì fixture PASS.

Writer dùng `GITHUB_TOKEN`: `contents: read`, `issues: read`, `pull-requests: write`, `checks: read`, `statuses: read`; các quyền khác không được cấp. Quyền ghi chỉ phục vụ label PR và một comment quản lý. Issues chỉ đọc, không cấp quyền sửa/đóng Issue. Dispatch đầu với issues:write/pull-requests:read bị HTTP403 tại label của PR; đã chuyển quyền ghi sang Pull requests, không cộng thêm quyền ghi Issues. REST docs cho phép một trong hai permission sets cho label, còn kết quả runtime trên repo này phải kiểm riêng. Thiết lập repository `can_approve_pull_request_reviews=false` giữ nguyên; code không gọi API tạo/Approve/merge/dismiss review hoặc đóng Issue. Không PAT/admin token, contents:write, bypass, self-hosted runner hoặc AI service. Checkout pin full SHA; Python chỉ standard library. Chỉ chạy GitHub-hosted `ubuntu-latest` trên repo Public này, không runner trả phí; LFS false/skip smudge. Nếu repo chuyển Private, writer tự bỏ qua và cần đánh giá lại chi phí trước bật.

Code phân trang, retry lỗi API có giới hạn, đọc lại HEAD/review/checks/dependency trước và sau ghi. Global concurrency tuần tự hóa writer; event chỉ định PR bằng metadata số, event thiếu mapping được đối soát toàn bộ. Các cập nhật label chỉ add/delete năm label chính, không PUT đè danh sách nghiệp vụ. Có thể có khoảng chuyển tiếp hai label giữa hai API call; kết quả cuối được xác minh. API không cung cấp transaction chung cho review/checks/labels: đảm bảo là hội tụ sau retry/event/cron, không bảo đảm snapshot nguyên tử. Nếu dữ liệu không đủ, không cấp B; B cũ được hạ về A/D khi API còn cho phép. Nếu API hoàn toàn mất kết nối, job FAIL và có thể còn label cũ — Lead phải kiểm trực tiếp trước merge.

Không tạo commit/PR báo cáo mỗi lần chạy. Một comment bot có marker `conroi-pr-triage:v1` được tạo/cập nhật khi HEAD/trạng thái/lý do đổi; cùng trạng thái không ghi lại, không @tag. Dùng notification/subscription PR/review sẵn có của GitHub; không cam kết email từ một label/comment edit. Người cần theo dõi bật Watch phù hợp hoặc Subscribe PR; không Discord/Telegram/email riêng.

### Chạy thủ công, kiểm tra và rollback

Actions → **PR Triage Automation** → Run workflow → branch main. Bật `dry_run` để chỉ xem; bỏ bật để phân loại. Với CLI:

```shell
gh workflow run pr-triage.yml --repo Trug-Kin/Game --ref main -f dry_run=true
gh workflow run pr-triage.yml --repo Trug-Kin/Game --ref main -f dry_run=false
python -B .github/scripts/test_pr_triage.py
```

Trước triển khai: unit fixtures + syntax + read-only dry-run PR thật; sau merge chạy dispatch thật rồi đối chiếu labels/comment/run summary từng PR. Không tạo PR rác để test. Chỉ ghi PASS thực tế cho event đã quan sát được Actions run; event khác ghi fixture-only/NOT RUN.

Nếu phân loại sai: Actions → workflow → Disable workflow, hoặc `gh workflow disable pr-triage.yml --repo Trug-Kin/Game`. Giữ reviews, Issues và lịch sử; sửa code qua branch/PR, merge sau Quality Gate rồi enable workflow và dispatch đối soát lại. Nếu cần hoàn tác toàn bộ, dùng PR hoàn tác các file automation/hướng dẫn; không reset/force/rewrite hoặc sửa Issue để che lỗi bot. Label tồn tại sau disable không phải xác nhận còn hiệu lực.

Tài liệu chính thức đã đối chiếu: [Events và workflow_run](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows), [GITHUB_TOKEN permissions](https://docs.github.com/en/actions/security-for-github-actions/security-guides/automatic-token-authentication), [GitHub Actions billing](https://docs.github.com/en/billing/concepts/product-billing/github-actions).
