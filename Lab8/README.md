# LAB 08 – Framework kiểm thử tự động SauceDemo (Capstone)

[![Lab8 - Chay test tu dong](https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091/actions/workflows/tests.yml/badge.svg)](https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091/actions/workflows/tests.yml)

**Một câu:** Bộ 20 ca kiểm thử tự động end-to-end cho [saucedemo.com](https://www.saucedemo.com/), viết bằng C# + NUnit + Selenium theo Page Object Model. Bộ test chạy song song và tự ghi log, xuất báo cáo, chụp ảnh. GitHub Actions chạy lại toàn bộ mỗi lần push hoặc mở Pull Request.

| | |
|---|---|
| **Họ và tên** | Trần Nguyễn Bình Yên |
| **Mã sinh viên** | TB01913 |
| **Nhóm** | 07 |
| **Môn học** | SOF3091 – Kiểm thử nâng cao cùng AI (.NET) |
| **Website kiểm thử** | https://www.saucedemo.com/ (trang demo công khai, được phép kiểm thử) |
| **Kết quả 3 lần chạy liên tiếp** | 20/20 Passed × 3 lượt (27/11 20:55 · 01/12 08:42 · 01/12 21:02); CI GitHub Actions: 20/20 Passed |

## Mục lục
1. [Công nghệ](#cong-nghe)
2. [Cấu trúc thư mục](#cau-truc)
3. [Cách chạy](#cach-chay)
4. [Bộ 20 ca kiểm thử](#bo-ca)
5. [Logging, báo cáo và ảnh](#bao-cao)
6. [CI với GitHub Actions](#ci)
7. [Phần dùng AI](#ai)
8. [Ảnh minh họa](#anh)
9. [Bảng tiêu chí của đề](#tieu-chi)

<a id="cong-nghe"></a>

## 1. Công nghệ

| Thành phần | Dùng để |
|---|---|
| **.NET 10 · C#** | Ngôn ngữ và nền tảng |
| **NUnit 4** | Test framework: `[TestCaseSource]` (data-driven), `[Category]`, chạy song song |
| **Selenium WebDriver 4** | Điều khiển trình duyệt (Selenium Manager tự tải driver) |
| **Page Object Model** | `BasePage` → `LoginPage`, `TrangDaDangNhap` → `InventoryPage`, `CartPage`; `CheckoutPage` |
| **Microsoft.Extensions.Configuration** | Đọc `Config/appsettings.json`, cho phép ghi đè bằng biến môi trường `TEST_*` |
| **QuestPDF · ClosedXML** | Xuất `TestReport.pdf` và `TestReport.xlsx` sau mỗi lượt chạy |
| **GitHub Actions** | CI: build và chạy toàn bộ test trên máy ảo Ubuntu (Chrome headless) |

<a id="cau-truc"></a>

## 2. Cấu trúc thư mục

```text
Lab01_Nhom7_SOF3091/                (gốc repo)
├── .github/workflows/tests.yml     CI: chạy test Lab 8 khi push / pull request vào master
└── Lab8/
    ├── Lab8.slnx                   Solution (mở bằng Visual Studio)
    ├── ci.runsettings              Cấu hình riêng cho CI: 2 luồng song song
    ├── DeBai.pdf · README.md · HuongDan_Git_CI.md
    ├── FirstTests/                 Mã nguồn — namespace khớp thư mục
    │   ├── Config/                 appsettings.json, TestConfig, ConfigReader, EvidenceNames.json
    │   ├── Core/                   BaseTest (SetUp/TearDown), DriverFactory (chrome|firefox|edge)
    │   ├── Pages/                  BasePage, LoginPage, TrangDaDangNhap, InventoryPage, CartPage, CheckoutPage
    │   ├── Data/                   users.json, sort_cases.json, checkout_cases.json, test_data.json + lớp ánh xạ
    │   ├── Utilities/              Log, ScreenshotHelper, ReportRun, ReportExporter, ProjectPaths
    │   ├── Tests/                  LoginTests, InventoryTests, CartTests, CheckoutTests
    │   ├── AssemblyInfo.cs         Bật chạy song song theo class (4 luồng)
    │   └── VongDoiLuotChay.cs      Mở nhật ký đầu lượt, xuất TestReport cuối lượt
    ├── screenshots/                Ảnh do Selenium tự chụp sau mỗi ca; minhchung/ = ảnh chụp tay (GitHub…)
    ├── TestReport/                 TestReport*.html/.xlsx/.pdf và NhatKy_*.log của từng lượt
    ├── TaiLieuAI/                  Prompt + bảng GIỮ/BỎ (Bài 7), trang thẩm định AI
    └── TieuChiTest/PhanA … PhanE   Yêu cầu đề và minh chứng từng phần
```

**Nguyên tắc của framework:**
- File test **không có** `By`, `driver.FindElement`, `[SetUp]`, `[TearDown]`, `new ChromeDriver()`; tất cả nằm trong Page Object và `BaseTest`.
- **Không có `Thread.Sleep`** ở bất cứ đâu. Mọi chờ đợi dùng `WebDriverWait` trong `BasePage`: `Tim()`, `TimCoTheClick()`, `ClickChoDenKhi()` (click rồi kiểm tra hiệu ứng), `NhapChu()` (gõ rồi kiểm tra giá trị).
- URL, trình duyệt, timeout, headless, kích thước cửa sổ nằm trong `Config/appsettings.json`. Tài khoản, sản phẩm, dữ liệu nhập và thông báo mong đợi nằm trong `Data/*.json`. Thêm ca test chỉ cần thêm một dòng JSON.

<a id="cach-chay"></a>

## 3. Cách chạy

**Yêu cầu:** .NET SDK 10, Google Chrome, Git, kết nối Internet.

```powershell
# 1. Lấy mã nguồn (thư mục trống bất kỳ)
git clone https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091.git
cd Lab01_Nhom7_SOF3091/Lab8

# 2. Khôi phục gói và build
dotnet restore Lab8.slnx
dotnet build Lab8.slnx

# 3. Chạy toàn bộ 20 ca
dotnet test Lab8.slnx
```

Chạy chọn lọc và chạy kèm báo cáo `.trx` như trên CI:

```powershell
dotnet test Lab8.slnx --filter "Category=Smoke"                    # chỉ nhóm Smoke
dotnet test Lab8.slnx --filter "FullyQualifiedName~CheckoutTests"  # chỉ 1 class
dotnet test Lab8.slnx --logger "trx" --results-directory ./ketqua
```

**Visual Studio:** mở `Lab8/Lab8.slnx` → Test > Test Explorer → Run All.

**Đổi cấu hình** trong `FirstTests/Config/appsettings.json`:

```json
{
  "BaseUrl": "https://www.saucedemo.com/",
  "Browser": "chrome",
  "TimeoutSeconds": 15,
  "EffectTimeoutSeconds": 5,
  "Headless": true,
  "WindowWidth": 1920,
  "WindowHeight": 1080
}
```

- `Browser`: `chrome` | `firefox` | `edge`. Chrome đã chạy thật; Firefox/Edge có trong `DriverFactory` nhưng ở Lab 8 chưa chạy kiểm chứng.
- `Headless: false` để nhìn thấy trình duyệt khi chạy trên máy. Trên CI luôn headless vì GitHub Actions đặt biến `CI=true`.
- Ghi đè không cần sửa file: `$env:TEST_Headless="false"; dotnet test Lab8.slnx` (PowerShell).

<a id="bo-ca"></a>

## 4. Bộ 20 ca kiểm thử

| # | Class | Ca (tên trong Test Explorer) | Kiểm tra gì | Dữ liệu |
|---:|---|---|---|---|
| 1 | LoginTests | `DangNhap_01_standard_user` | Tài khoản chuẩn vào trang Products | users.json |
| 2 | LoginTests | `DangNhap_02_locked_out_user` | Đúng chuỗi lỗi "Sorry, this user has been locked out." | users.json |
| 3 | LoginTests | `DangNhap_03_TrongUsername` | Đúng chuỗi "Username is required" | users.json |
| 4 | LoginTests | `DangNhap_04_standard_user_TrongPassword` | Đúng chuỗi "Password is required" | users.json |
| 5 | LoginTests | `DangNhap_05_khong_ton_tai` | Đúng chuỗi "Username and password do not match…" | users.json |
| 6 | LoginTests | `DangXuat_QuayVeTrangDangNhap` | Logout quay về trang đăng nhập | test_data.json |
| 7 | InventoryTests | `SanPham_HienThiDuVaHopLe` | Đủ 6 SP, tên không rỗng, giá > 0, có Backpack | test_data.json |
| 8 | InventoryTests | `SapXep_01_GiaThapDenCao` | Giá **thật sự** tăng dần (`Is.Ordered`) | sort_cases.json |
| 9 | InventoryTests | `SapXep_02_GiaCaoDenThap` | Giá giảm dần | sort_cases.json |
| 10 | InventoryTests | `SapXep_03_TenZDenA` | Tên giảm dần | sort_cases.json |
| 11 | CartTests | `GioHang_Them1SanPham_SoTrenGioBang1` | Số trên giỏ = 1 | test_data.json |
| 12 | CartTests | `GioHang_Them2SanPham_GioCoDung2SanPham` | Số = 2, giỏ có đúng 2 tên | test_data.json |
| 13 | CartTests | `GioHang_XoaSanPham_GioTrongVaMatSoLuong` | Remove → giỏ trống, mất số | test_data.json |
| 14 | CheckoutTests | `ThanhToan_01_CaThuong_HopLe` | "Thank you for your order!" | checkout_cases.json |
| 15 | CheckoutTests | `ThanhToan_02_CaLoi_DeTrongTen` | "Error: First Name is required" | checkout_cases.json |
| 16 | CheckoutTests | `ThanhToan_03_CaLoi_DeTrongHo` | "Error: Last Name is required" | checkout_cases.json |
| 17 | CheckoutTests | `ThanhToan_04_CaLoi_DeTrongMaBuuChinh` | "Error: Postal Code is required" | checkout_cases.json |
| 18 | CheckoutTests | `ThanhToan_05_CaBien_TiengVietVaKyTuDacBiet` | Tên có dấu + ký tự đặc biệt vẫn hoàn tất | checkout_cases.json |
| 19 | CheckoutTests | `ThanhToan_TongKet_TongTienBangTamTinhCongThue` | Item total = tổng giá; Total = Item total + Tax | test_data.json |
| 20 | CheckoutTests | `ThanhToan_HuyOBuocThongTin_QuayVeGioHangGiuSanPham` | Cancel → về giỏ, sản phẩm còn nguyên | test_data.json |

Nhóm `[Category]`: `Login`, `Inventory`, `Cart`, `Checkout`, cộng thêm `Smoke` cho 3 ca nhanh (Logout, hiển thị sản phẩm, thêm 1 sản phẩm).

<a id="bao-cao"></a>

## 5. Logging, báo cáo và ảnh (tự động khi Run)

- **Log:** `BaseTest` ghi `BẮT ĐẦU` ở `[SetUp]` và `OK`/`RỚT` ở `[TearDown]`. File test không tự ghi log. Mỗi dòng có thời gian và mức độ `[INFO]`/`[ERROR]`, in ra `TestContext.Progress` và ghi vào `TestReport/NhatKy_<thời_gian>.log`.
- **Báo cáo:** cuối mỗi lượt chạy, `VongDoiLuotChay` xuất `TestReport.html`, `.xlsx`, `.pdf`. Lượt sau là `TestReport1.*`, `TestReport2.*`…, không ghi đè. Trạng thái và lỗi lấy từ NUnit, không điền tay.
- **Ảnh:** `ScreenshotHelper` chụp trang thật của từng ca trước khi đóng trình duyệt. Tên ảnh có mã phần, tên ca và `Passed`/`Failed`, lưu trong `screenshots/`.
- **CI:** file `.trx`, `TestReport/` và ảnh được tải lên thành artifact `ket-qua-test-lab8` (tab Actions → lượt chạy → Artifacts). Artifact có cả khi test rớt.

<a id="ci"></a>

## 6. CI với GitHub Actions

File `.github/workflows/tests.yml` (ở **gốc repo**, vì GitHub chỉ đọc workflow ở đó):
- Chạy khi **push** và khi có **pull request** vào `master` (repo dùng `master`; đề ghi `main`, nên khai báo cả hai), và chạy tay được bằng nút *Run workflow*.
- Các bước: checkout → cài .NET 10 → `dotnet restore` → `dotnet build` → `dotnet test --settings ci.runsettings --logger trx` → upload artifact (`if: always()`).
- Minh chứng CI hoạt động: nhánh `test/demo-ci-do` cố ý sửa sai 1 ca → workflow **ĐỎ** → sửa lại → **XANH** (xem `HuongDan_Git_CI.md`, ảnh D02–D04).

<a id="ai"></a>

## 7. Phần dùng AI

- `TaiLieuAI/AI_Bai7_PromptVaBangGiuBo.md`: prompt sinh ca test (Bài 7) và bảng GIỮ/SỬA/BỎ, có thêm cột cho biết mỗi ca đã thành ca nào ở Lab 8.
- `TaiLieuAI/ThamDinhAI_Lab8.md`: một trang ghi đã nhờ AI việc gì và bắt được AI sai ở đâu (README nháp, workflow mẫu, code AI viết).

<a id="anh"></a>

## 8. Ảnh minh họa

| Báo cáo test | CI xanh |
|---|---|
| ![Báo cáo test](screenshots/minhchung/B01_BaoCao_Lan1.png) | ![Workflow xanh](screenshots/minhchung/D04_Workflow_Xanh.png) |

| CI đỏ (cố ý) | Pull Request |
|---|---|
| ![Workflow đỏ](screenshots/minhchung/D07_Workflow_Do.png) | ![Pull Request](screenshots/minhchung/C05_PR_FilesChanged.png) |

Danh sách đầy đủ ảnh cần có: `HuongDan_Git_CI.md`, mục cuối.

<a id="tieu-chi"></a>

## 9. Bảng tiêu chí của đề

| Phần | Yêu cầu | Trọng số | Ở đâu trong repo | Trạng thái |
|---|---|---:|---|---|
| A | POM, BaseTest/BasePage, config & data tách file, song song, 0 Thread.Sleep | 25% | `FirstTests/`, `AssemblyInfo.cs` | ✅ Build và chạy được |
| B | 15–20 ca, 3 lần xanh, log + báo cáo, phần AI Bài 7 | 20% | `Tests/`, `TestReport/`, `TaiLieuAI/` | ✅ 20 ca, 3 lượt 20/20 Passed |
| C | ≥ 1 nhánh tính năng + 1 PR đã merge, Conventional Commits | 20% | lịch sử repo, PR [#11](https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091/pull/11) | ✅ Nhánh `feat/lab8-framework`, PR #11 đã merge |
| D | Workflow push/PR, đang XANH, minh chứng ĐỎ→XANH, badge | 20% | `.github/workflows/tests.yml`, PR [#12](https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091/pull/12), [#13](https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091/pull/13) | ✅ CI xanh; PR #13 đỏ → sửa → xanh; badge passing |
| E | README đủ mục, chạy được từ thư mục trống, profile, không lộ token | 15% | README này | Đang hoàn thiện: chạy thử thư mục trống, profile, rà token |

> Tài khoản `standard_user / secret_sauce` là tài khoản demo **công khai** do SauceDemo in sẵn trên trang đăng nhập, không phải mật khẩu thật. Repo không chứa token hay khóa API.
