# TIÊU CHÍ Y5 – ASSIGNMENT (ASM02)

**Tên:** Framework: cấu hình & Data-Driven  
**Trọng số:** 12%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y5 (Bài 5).

## Nguyên văn đề

```text
Y5: Framework: cấu hình & Data-Driven (Bài 5)
  ● Tách cấu hình ra appsettings.json (URL, trình duyệt, timeout, headless); có lớp đọc cấu hình.
  ● Data-Driven: đưa dữ liệu test ra file JSON, chạy qua [TestCaseSource]; có BaseTest lo khởi tạo/đóng driver.
  ● Nâng cao: bộ dữ liệu phủ được ca thường, ca biên và ca lỗi (tối thiểu 6 ca).
```

## Bài làm và trạng thái

- [x] **Y5.1:** `Config/appsettings.json` (BaseUrl, Browser, TimeoutSeconds, Headless, WindowWidth, WindowHeight) + lớp đọc `Config/ConfigReader.cs` (ghi đè được bằng biến môi trường TEST_*, có kiểm tra giá trị).
- [x] **Y5.2:** `Core/DriverFactory.cs` tạo chrome / edge / firefox theo cấu hình; headless khi Headless=true hoặc chạy trên CI.
- [x] **Y5.3:** `Core/BaseTest.cs` lo khởi tạo/đóng driver, mở BaseUrl; test chỉ kế thừa.
- [x] **Y5.4:** Dữ liệu test ở JSON: `Data/test_data.json` (dùng chung), `Data/dang_nhap_cases.json` (7 ca), `Data/checkout_cases.json` (5 ca); đọc bằng `Data/DuLieuTest.cs`.
- [x] **Y5.5:** `[TestCaseSource]`: Y5_DangNhapDataDrivenTests, Y5_ThanhToanDataDrivenTests – mỗi dòng JSON là 1 ca trong Test Explorer.
- [x] **Y5.6:** Phủ ca Thường (3), Biên (4), Lỗi (5) = 12 ca dữ liệu (≥ 6 theo đề).
- [x] **Y5.7:** Thư mục Tests/ không còn viết cứng tài khoản, sản phẩm, thông báo (đã tìm "standard_user", "secret_sauce", "Sauce Labs": 0 kết quả).
- [ ] **Y5.8:** Chạy thật: 19/19 Passed (chờ chạy).

| Loại | Đăng nhập (dang_nhap_cases.json) | Thanh toán (checkout_cases.json) |
|---|---|---|
| Thường | 01 standard_user, 02 problem_user | 01 thông tin hợp lệ |
| Biên | 03 trống Username, 04 trống Password, 05 Username viết hoa | 02 tiếng Việt + ký tự đặc biệt |
| Lỗi | 06 tài khoản bị khóa, 07 sai mật khẩu | 03 trống Tên, 04 trống Họ, 05 trống Mã bưu chính |

## Tệp liên quan / minh chứng

- `SauceDemoTests/Config/appsettings.json`, `ConfigReader.cs`, `TestConfig.cs`
- `SauceDemoTests/Core/DriverFactory.cs`, `BaseTest.cs`
- `SauceDemoTests/Data/*.json`, `DuLieuTest.cs`
- `SauceDemoTests/Tests/Y5_DangNhapDataDrivenTests.cs`, `Y5_ThanhToanDataDrivenTests.cs`

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
