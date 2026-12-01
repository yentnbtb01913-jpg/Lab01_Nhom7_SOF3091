# TIÊU CHÍ PHẦN A – LAB 8

**Tên:** Framework hoàn chỉnh  
**Trọng số:** 25%  
**Nguồn:** `Lab8/DeBai.pdf` — mục 2, Phần A.

## Nguyên văn đề

```text
Phần A — Framework hoàn chỉnh (25%)
  ● Kiến trúc đúng chuẩn Bài 4–5: Pages/, Tests/, Core/, Config/, Data/, Utilities/; namespace khớp thư mục.
  ● Có BasePage (hàm tìm phần tử kèm chờ) và BaseTest (khởi tạo/đóng driver); test chỉ kế thừa, không tự tạo driver.
  ● Cấu hình (URL, trình duyệt) và dữ liệu test tách ra file riêng — không hard-code trong test.
  ● Bật chạy song song (Bài 6) và KHÔNG còn Thread.Sleep ở bất cứ đâu trong dự án.
```

## Bài làm và trạng thái

- [x] **A1:** Đủ 6 thư mục Pages/ Tests/ Core/ Config/ Data/ Utilities/; namespace FirstTests.<TênThưMục>.
- [x] **A2:** BasePage có Tim(), TimCoTheClick(), ClickChoDenKhi(), NhapChu() đều dùng WebDriverWait.
- [x] **A3:** BaseTest tạo/đóng driver, chụp ảnh, ghi log; 4 class test chỉ kế thừa BaseTest.
- [x] **A4:** URL/browser/timeout/headless ở Config/appsettings.json; tài khoản, sản phẩm, thông báo mong đợi ở Data/*.json.
- [x] **A5:** AssemblyInfo.cs: Parallelizable(ParallelScope.Fixtures) + LevelOfParallelism(4).
- [x] **A6:** grep "Thread.Sleep" toàn dự án: 0 kết quả.
- [ ] **A7:** dotnet build trên máy thật không lỗi (chờ chạy).

## Tệp liên quan / minh chứng

- `FirstTests/Pages/BasePage.cs`
- `FirstTests/Core/BaseTest.cs`
- `FirstTests/Config/appsettings.json`
- `FirstTests/Data/`
- `FirstTests/AssemblyInfo.cs`

**Chú ý:** `[x]` = đã có trong mã/tài liệu; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
