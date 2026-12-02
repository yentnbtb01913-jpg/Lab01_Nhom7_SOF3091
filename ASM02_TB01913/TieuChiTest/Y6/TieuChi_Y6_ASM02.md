# TIÊU CHÍ Y6 – ASSIGNMENT (ASM02)

**Tên:** Test Runner, báo cáo, logging & song song  
**Trọng số:** 10%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y6 (Bài 6).

## Nguyên văn đề

```text
Y6: Test Runner, báo cáo, logging & song song (Bài 6)
  ● Bật chạy song song theo class (ParallelScope.Fixtures); ghi log tiến trình từng test.
  ● Xuất báo cáo .trx (và/hoặc HTML); tự chụp ảnh màn hình khi test rớt.
  ● Nâng cao: so sánh thời gian chạy tuần tự vs song song (đính kèm số liệu).
```

## Bài làm và trạng thái

- [x] **Y6.1:** `SauceDemoTests/AssemblyInfo.cs`: `[assembly: Parallelizable(ParallelScope.Fixtures)]` + `LevelOfParallelism(4)`.
- [x] **Y6.2:** Log tiến trình từng test: `Utilities/Log.cs` ghi BẮT ĐẦU / OK / RỚT kèm thời gian vào `TestReport/NhatKy_*.log` (có khóa vì nhiều luồng cùng ghi).
- [x] **Y6.3:** Báo cáo HTML/Excel/PDF tự xuất mỗi lượt (`TestReport/TestReport*.html|xlsx|pdf`); báo cáo .trx xuất bằng `--logger trx` vào `TestReport/trx/`.
- [x] **Y6.4:** Tự chụp ảnh mỗi ca trong `BaseTest.TearDown` (tên ảnh có chữ Passed/Failed) → ca rớt luôn có ảnh.
- [ ] **Y6.5:** Ảnh của một ca rớt thật: chạy ca [Explicit] MinhChung_KhongCho_PhanTuTaiDong_Rot → ảnh tên có chữ Failed (chờ chạy).
- [x] **Y6.6:** So sánh thời gian tuần tự / song song – số liệu lấy từ thẻ `<Times start/finish>` trong 2 file .trx (03/12/2026).

| Cách chạy | Lệnh | Số ca | Thời gian |
|---|---|---|---|
| Tuần tự | `dotnet test ASM02.slnx --settings tuantu.runsettings` | 19/19 Passed | **62,4 giây** (02:02:03 → 02:03:05) |
| Song song (4 luồng, theo class) | `dotnet test ASM02.slnx --settings songsong.runsettings` | 19/19 Passed | **25,1 giây** (02:08:03 → 02:08:28) |

**Nhận xét:** chạy song song nhanh hơn khoảng **2,5 lần** (giảm khoảng 60% thời gian) mà kết quả vẫn 19/19 Passed. Không nhanh đúng 4 lần vì: số luồng bị giới hạn bởi số class (class có nhiều ca vẫn chạy lần lượt bên trong), class Y5 có 12 ca nên trở thành "đuôi" dài nhất, và mở 4 Chrome cùng lúc tốn CPU/RAM hơn.

## Tệp liên quan / minh chứng

- `SauceDemoTests/AssemblyInfo.cs`
- `tuantu.runsettings`, `songsong.runsettings`
- `SauceDemoTests/Utilities/Log.cs`, `ReportExporter.cs`, `ScreenshotHelper.cs`
- `TestReport/` (log, HTML/Excel/PDF), `TestReport/trx/` (.trx)

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
