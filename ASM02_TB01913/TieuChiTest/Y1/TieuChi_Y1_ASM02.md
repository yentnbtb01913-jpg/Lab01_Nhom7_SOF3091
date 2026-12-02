# TIÊU CHÍ Y1 – ASSIGNMENT (ASM02)

**Tên:** Thiết lập môi trường & test đầu tiên  
**Trọng số:** 5%  
**Nguồn:** `ASM02_TB01913/DeBai.pdf` — Y1 (Bài 1).

## Nguyên văn đề

```text
Y1: Thiết lập môi trường & test đầu tiên (Bài 1)
  ● Tạo dự án NUnit trên .NET, cài Selenium WebDriver; đảm bảo dotnet build và dotnet test chạy được.
  ● Viết 1 test mở được saucedemo và kiểm tra tiêu đề trang — có ít nhất một test XANH.
  ● Nâng cao: khởi tạo Git ngay từ đầu, commit theo Conventional Commits (VD feat: khoi tao du an).
```

## Bài làm và trạng thái

- [x] **Y1.1:** Dự án SauceDemoTests (NUnit 4.3.2, Selenium 4.46) – dotnet build: Build succeeded (02/12/2026).
- [x] **Y1.2:** Test MoSauceDemo_TieuDeLaSwagLabs: Passed – Output "Tiêu đề trang: Swag Labs" (dotnet test và Test Explorer).
- [x] **Y1.3:** Commit 04a1368 "feat: khoi tao du an ASM02 va test kiem tra tieu de SauceDemo", PR #19 đã merge vào master.

## Tệp liên quan / minh chứng

- `SauceDemoTests/Tests/Y1_TieuDeTests.cs`
- `SauceDemoTests/SauceDemoTests.csproj`

**Chú ý:** `[x]` = đã có trong mã và đã chạy/làm thật; `[ ]` = cần chạy hoặc chụp thật rồi mới đánh dấu. Không đánh dấu PASS khi chưa có bằng chứng.
