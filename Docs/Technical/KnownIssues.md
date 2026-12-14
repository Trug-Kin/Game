# Known Issues — baseline phát triển đã chia sẻ

| Phần | Hiện trạng / xử lý tiếp | Issue |
|---|---|---|
| Baseline/clone | Main đã có Unity game/LFS; clone độc lập Editor đạt theo Handoff. Pipeline root bị bỏ sót và test path guard đã sửa; lỗi thử trước được giữ log | #105 |
| Runtime/Player | #74 fresh Build464b1ff6/147assemblies/noEditorleaks + native full/restart/Burstload/CodeIntegrity0 PASS trên máy hiện tại. Xem PlayerRuntimeBoundary74; không toàn game/content/performance/manualPASS | #74 #104 |
| Manual authoring | 28finding còn theo ManualAuthoringAudit;74 không sửa cấu trúc hoặc nâng phân loại. Fixed viewer/scaffold/provenance giải quyết theo owner/Issue, không builder mới | #71 #24 #25 #33 #75 |
| Naming | PreviewLocal/LocalPreview/InvestigationV36R107/Prototype37/TEST_ONLY và namespace chưa migration toàn diện; giữGUID/fileID/schema/ID nghiệp vụ | #16 |
| Console/engine | #74 cuối Edit0errors/3warnings,missing0/broken0,khôngClearConsole. LỗiInspector/nativecrash lịch sử không tái hiện trong scope này,rootcausekhôngkếtluận; SACblock cũ không còn trong cửa sổ mới | #34 #74 |
| GPU khi setup | Hai Editor đồng thời trên RTX2050 VRAM4GB gây D3D11buffer0x8007000E/crash. Đóng sạch Editor thứ nhất rồi mở clone một mình đã chạy; không xóaLibrary/copycache/đổiquality | #34 |
| Asset ngoài baseline | Năm WAV,ba shader legacy và snapshot/dependents không cần baseline giữlocal,không tự gọiCC0;Modelsourceart chủ xác nhận giữlocalkhôngxóa. Tám shader baseline có implementation/source hợp lệ | #12 #9 |
| Chất lượng | Audio/foley/ambience,UIUX,map/material/lighting/animation/performance chưa final;không production-ready | #4 #9 #10 #12 #95 |
| Nội dung | T6–T8/catalog/nguồnT9/chuỗiD/ending còn theoIssue;D/endingchưanghiệmthu,khôngmởgate/flags | #79 #84 #94 #96 |
| IO/SaveLoad | IO-OPEN-01OPEN;SaveLoadprofileđĩachưaduyệt;giữstate/file/logkhiIOlỗi,khôngreplay | #73 |

Build/Editor/Player và nội dung được báo riêng. GDDv3.7 canon,khôngđổirubric/schema/IDs,khôngfixturelàmgameplay. [Handoff](../Production/Handoff.md) ghi receipt/nonce mới và NEXTUP. Checkpoint cũ được bảo toàn trong backup/evidence local;không phải trạng thái hiện hành.
