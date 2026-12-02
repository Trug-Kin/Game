# Known Issues — baseline phát triển đã chia sẻ

| Phần | Hiện trạng / xử lý tiếp | Issue |
|---|---|---|
| Baseline/clone | Main đã có Unity game/LFS; clone độc lập Editor đạt theo Handoff. Pipeline root bị bỏ sót và test path guard đã sửa; lỗi thử trước được giữ log | #105 |
| Runtime/Player | Windows Investigation build54s có bằng chứng riêng trước sửa closure clone; Player chưa kiểm lượt này, WDAC lịch sử không bypass; Editor-dependent views còn | #2 #13 #74 #104 |
| Manual authoring | FullCaseSandboxPanel/IMGUI/viewer/bootstrap/composition/UNITY_EDITOR còn PARTIAL; không xây gameplay cố định bằng script mới | #2 #13 #74 |
| Naming | PreviewLocal/LocalPreview/InvestigationV36R107/Prototype37/TEST_ONLY và namespace chưa migration toàn diện; giữGUID/fileID/schema/ID nghiệp vụ | #16 |
| Console/engine | Inspector stale-target historical errors OPEN; không Clear/filter hoặc gọi build resetcounter là fix. Clone có warning Burst code integrity; không bypass. Không có lỗi C# compile trong lượt kiểm clone | #34 #74 |
| GPU khi setup | Hai Editor đồng thời trên RTX2050 VRAM4GB gây D3D11buffer0x8007000E/crash. Đóng sạch Editor thứ nhất rồi mở clone một mình đã chạy; không xóaLibrary/copycache/đổiquality | #34 |
| Asset ngoài baseline | Năm WAV,ba shader legacy và snapshot/dependents không cần baseline giữlocal,không tự gọiCC0;Modelsourceart chủ xác nhận giữlocalkhôngxóa. Tám shader baseline có implementation/source hợp lệ | #12 #9 |
| Chất lượng | Audio/foley/ambience,UIUX,map/material/lighting/animation/performance chưa final;không production-ready | #4 #9 #10 #12 #95 |
| Nội dung | T6–T8/catalog/nguồnT9/chuỗiD/ending còn theoIssue;D/endingchưanghiệmthu,khôngmởgate/flags | #79 #84 #94 #96 |
| IO/SaveLoad | IO-OPEN-01OPEN;SaveLoadprofileđĩachưaduyệt;giữstate/file/logkhiIOlỗi,khôngreplay | #73 |

Build/Editor/Player và nội dung được báo riêng. GDDv3.7 canon,khôngđổirubric/schema/IDs,khôngfixturelàmgameplay. [Handoff](../Production/Handoff.md) ghi receipt/nonce mới và NEXTUP. Checkpoint cũ được bảo toàn trong backup/evidence local;không phải trạng thái hiện hành.
