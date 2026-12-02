# Known Issues lượt ship baseline

- #105:sourceoffer files/groupclearance đã chuẩn bị;push/clone phải nghiệmthu thực tế trướcđóng.
- #12:Modelorigin đã có ownerdeclaration;sourceart/5WAV/4shaderlegacy ngoài scope giữlocal. Không gọi tài nguyênUNKNOWN làCC0.
- #2/#13/#74:runtime/Editor/IMGUI/viewer/bootstrap/manualauthoring cònPARTIAL;Editor baseline khôngphảireleasePlayer.
- #16:naming/namespace92file tiếp tụcdependency nhỏ,khôngrenamehàngloạt trướcpush.
- #34:Inspectorstaletarget lỗi lịch sử còn,khôngClear/filter;candidate shaderpointkeyword đãsửa,logtrialgiữ.
- #9:audioquality vàlegacyfoley tựthu/synthesis khi cần,nămWAV gốc không phát hành.
- #84/#94/#96:catalog/D/ending chưa nghiệmthu,giữgate/flags.
- #73:SaveLoad đĩachưa duyệt,IO-OPEN-01OPEN.

Các chi tiết/checkpoint cũ giữ phía dưới để truyvết;latestscope/Handoff thay thôngtinBlockerPublic/Model/Billing đãgiải quyết.

---

# Known Issues — hiện hành #105

| Vấn đề | Trạng thái / bằng chứng / xử lý tiếp | Issue |
|---|---|---|
| Asset source / public distribution | BLOCKED:Model creator/hand edits,5WAV,11shader;geo full derivative/source offer còn thiếu.188shader exact source-mapped,35payload trước giữ nguyên | #12 #105 |
| LFS | Được chủ duyệt free allowance với Budget0/Usage blocked;exact remaining quota không suy từ No usage found. Không còn hỏi Billing trước upload khi assets cleared;provider từ chối thì dừng | #105 |
| Scene/build entry khác nhau | Investigation9f6a9df69d947fc41b9511f7e89be802 là Editor dev entry;ConRoi_Chinhbd96b9f38ad090e4982987c9661f455f vẫn build entry cũ. Không đồng nhất buildPASS với Investigation runtime | #2 #13 #105 |
| Main scene references | Static main15GUID và scene build9GUID đều package resources hợp lệ;main live missing0/broken0 trong scope. r92 còn7GUID chưa resolve. Chưa clean clone/toàn project closure | #2 #105 |
| Inspector exceptions | OPEN:96entries trước build,3message/2stack families m_Targets stale/GameObjectInspector/Editor.CreateSerializedObject khi reload. Không fix source engine,header-selection workaround không đạt;không có errorCS. Build tự làm mới0không phải fix | #34 #74 |
| Triangle collision build warning | Log liệt kê nhiều mesh triangle collision disabled;buildSucceeded không thay Player collision test | #34 #74 |
| Manual authoring | PARTIAL:FullCaseSandboxPanel fixed IMGUI/viewer,PreviewLocalPlay.Boot,composition/UNITY_EDITOR còn. Không builder mới,YAML/reflection assignment | #2 #13 #74 |
| Naming | PARTIAL:PreviewLocal/LocalPreview/InvestigationV36R107/Mau_*_TEST_ONLY và namespace92 chưa migrate;giữ GUID/data/ID,chia dependency nhỏ | #16 |
| Portable inventory output | FIXED tại locale398a60;legacy export NOT RUN | #2 #105 |
| Catalog/D/ending | Nguồn và nội dung chưa nghiệm thu;không true flags/gate23/108/fixture | #84 #94 #96 |
| SaveLoad | DEFERRED,IO-OPEN-01 OPEN,không profile đĩa | #73 |
| Player | NOT RUN lượt này;WDAC blocker lịch sử;không bypass | #74 #104 |
| Art/UI/audio/performance | PARTIAL;không product-ready từ API/buildPASS | #4 #9 #10 #95 |

Asset/audio phương án trong AssetLicenseManifest;scene/GUID/nextup trong Handoff. Không sửa code/scene/asset/package ở lượt truy nguồn nên không lặp suite cũ còn hợp lệ. Evidence Baseline105_FinalDelivery_d832004b4548 và Baseline105_LastGates_20261203,full logs giữ nguyên. Clone chưa chạy vì chưa đủ quyền đưa game lên remote. Backup/hash/diff tài liệu được giữ.
