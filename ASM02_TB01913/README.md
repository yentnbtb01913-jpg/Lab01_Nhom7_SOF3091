# ASM02 – Framework kiểm thử tự động SauceDemo (C# · NUnit · Selenium)

[![CI - Lab8 va ASM02](https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091/actions/workflows/tests.yml/badge.svg)](https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091/actions/workflows/tests.yml)

Assignment môn **SOF3091 – Kiểm thử nâng cao cùng AI (.NET)**: một framework kiểm thử tự động hoàn chỉnh cho trang [SauceDemo](https://www.saucedemo.com/), xây dần qua 10 yêu cầu (Y1 → Y10): Page Object Model, chờ tường minh, cấu hình và dữ liệu tách khỏi code, chạy song song, báo cáo tự động, thẩm định code do AI viết và CI GitHub Actions.

| | |
|---|---|
| **Sinh viên** | Trần Nguyễn Bình Yên – TB01913 – Nhóm 07 (nhóm trưởng) |
| **Website kiểm thử** | https://www.saucedemo.com/ (và trang Dynamic Loading của https://the-internet.herokuapp.com cho tình huống tải động) |
| **Kết quả** | **27 test Passed** (+ 4 ca `[Explicit]` minh chứng), CI xanh trên máy ảo Ubuntu với Chrome headless |
| **Báo cáo Word** | `../ASM02_NHOM7/ASM2_TB01913_NHOM7.docx` |

## Công nghệ

| Thành phần | Phiên bản / ghi chú |
|---|---|
| .NET | 10 (`net10.0`) |
| NUnit + NUnit3TestAdapter | 4.3.2 / 5.0.0 |
| Selenium WebDriver + Support | 4.46.0 (Selenium Manager tự tải ChromeDriver) |
| Microsoft.Extensions.Configuration | 10.0.10 – đọc `appsettings.json`, ghi đè bằng biến môi trường `TEST_*` |
| ClosedXML, QuestPDF | Xuất báo cáo Excel / PDF |
| GitHub Actions | `.github/workflows/tests.yml` (job `ASM02_TB01913`) |

## Cấu trúc thư mục

```
ASM02_TB01913/
├── ASM02.slnx                    Solution (mở bằng Visual Studio)
├── README.md
├── DeBai.pdf                     Đề Assignment
├── tuantu.runsettings            Chạy tuần tự (so sánh thời gian – Y6)
├── songsong.runsettings          Chạy song song 4 luồng
├── ci.runsettings                Dùng trên GitHub Actions (2 luồng)
├── SauceDemoTests/
│   ├── AssemblyInfo.cs           Parallelizable(ParallelScope.Fixtures), LevelOfParallelism(4)
│   ├── VongDoiLuotChay.cs        Mở nhật ký đầu lượt, xuất TestReport cuối lượt
│   ├── Config/                   appsettings.json, ConfigReader, TestConfig, EvidenceNames.json
│   ├── Core/                     BaseTest, DriverFactory, ChoTuongMinh (chờ tường minh)
│   ├── Pages/                    BasePage, LoginPage, InventoryPage, CartPage, CheckoutPage, DynamicLoadingPage
│   │   └── AI_Goc/               Bản gốc code ChatGPT viết – chỉ để đối chứng (Y7)
│   ├── Data/                     test_data.json, dang_nhap_cases.json, checkout_cases.json, sort_cases.json, DuLieuTest.cs
│   ├── Tests/                    Y1 … Y7 – test chỉ gọi Page Object, không chạm locator
│   └── Utilities/                Log, ScreenshotHelper, ReportRun, ReportExporter, EvidenceNames, ProjectPaths
├── screenshots/                  Ảnh Selenium tự chụp mỗi ca (tên có Passed/Failed)
│   └── minhchung/                Ảnh minh chứng từng yêu cầu (dùng trong báo cáo Word)
├── TestReport/                   TestReport*.html / .xlsx / .pdf + NhatKy_*.log mỗi lượt; trx/ (.trx)
├── TaiLieuAI/                    Prompt, câu trả lời AI, bảng GIỮ/BỎ/SỬA, checklist, lần bắt AI sai (Y7)
└── TieuChiTest/Y1 … Y10/         Đối chiếu từng yêu cầu của đề với bài làm và minh chứng
```

## Cách chạy

**Yêu cầu:** .NET SDK 10, Google Chrome, Git.

```powershell
# 1. Lấy mã nguồn (repo nhóm chứa nhiều thư mục, bài Assignment nằm trong ASM02_TB01913)
git clone https://github.com/yentnbtb01913-jpg/Lab01_Nhom7_SOF3091.git
cd Lab01_Nhom7_SOF3091\ASM02_TB01913

# 2. Build và chạy toàn bộ test
dotnet build ASM02.slnx
dotnet test ASM02.slnx
```

Kết quả mong đợi: `Test summary: total: 31, failed: 0, succeeded: 27` (4 ca `[Explicit]` được đếm vào total nhưng chỉ chạy khi gọi riêng).

Hoặc mở `ASM02.slnx` bằng Visual Studio → **Test → Test Explorer → Run All**.

### Các cách chạy khác

| Mục đích | Lệnh (tại thư mục `ASM02_TB01913`) |
|---|---|
| Chạy không mở cửa sổ Chrome | `$env:TEST_Headless="true"; dotnet test ASM02.slnx` |
| Chạy tuần tự / song song (so sánh thời gian) | `dotnet test ASM02.slnx --settings tuantu.runsettings` · `--settings songsong.runsettings` |
| Xuất file .trx | `dotnet test ASM02.slnx --logger "trx;LogFileName=ketqua.trx" --results-directory ./TestReport/trx` |
| Chạy 1 nhóm test | `dotnet test ASM02.slnx --filter "FullyQualifiedName~Y5_"` |
| Ca minh chứng không chờ → rớt (Y3/Y6) | `dotnet test ASM02.slnx --filter "Name=MinhChung_KhongCho_PhanTuTaiDong_Rot"` |
| Ca chứng minh Assert của AI sai (Y7) | `dotnet test ASM02.slnx --filter "FullyQualifiedName~Y7_DoiChungCodeAITests"` |

Sau mỗi lần chạy: ảnh nằm trong `screenshots/`, báo cáo HTML/Excel/PDF và nhật ký nằm trong `TestReport/`.

### Cấu hình (`SauceDemoTests/Config/appsettings.json`)

| Khóa | Mặc định | Ý nghĩa |
|---|---|---|
| `BaseUrl` | `https://www.saucedemo.com/` | Trang được mở trước mỗi test |
| `Browser` | `chrome` | `chrome` / `edge` / `firefox` |
| `TimeoutSeconds` | `15` | Thời gian tối đa của mỗi lần chờ tường minh |
| `Headless` | `false` | Trên CI tự bật headless (`CI=true` hoặc `TEST_Headless=true`) |
| `WindowWidth` / `WindowHeight` | `1920` / `1080` | Kích thước cửa sổ, kể cả khi headless |

## Bộ test (27 ca chạy thật)

| Nhóm | Số ca | Nội dung |
|---|---|---|
| `Y1_TieuDeTests` | 1 | Mở SauceDemo, tiêu đề là "Swag Labs" |
| `Y2_DangNhapTests`, `Y2_GioHangTests` | 3 | Đăng nhập đúng / tài khoản bị khóa; thêm sản phẩm và mở giỏ |
| `Y3_TinhHuongThucTeTests` | 4 (+1 Explicit) | Tài khoản tải chậm, lỗi xuất hiện sau khi bấm, Checkout qua từng bước, phần tử tải động |
| `Y5_DangNhapDataDrivenTests` | 7 | Data-Driven từ `dang_nhap_cases.json` – ca thường, biên, lỗi |
| `Y5_ThanhToanDataDrivenTests` | 5 | Data-Driven từ `checkout_cases.json` |
| `Y7_SapXepTests` | 7 | Sắp xếp sản phẩm – viết từ đề xuất của AI sau khi thẩm định |
| `Y7_DoiChungCodeAITests` | (3 Explicit) | Chứng minh Assert do AI viết vẫn xanh khi lẽ ra phải rớt |

## Ảnh minh họa

| Test Explorer – Data-Driven | Báo cáo HTML tự xuất |
|---|---|
| ![Test Explorer](screenshots/minhchung/Y5_03_Ca01.png) | ![Báo cáo HTML](screenshots/minhchung/Y6_04_BaoCaoHtml.png) |

| CI xanh trên GitHub Actions | CI đỏ khi cố ý làm sai 1 test (Y9) |
|---|---|
| ![CI xanh](screenshots/minhchung/Y9_05_CIXanhASM02.png) | ![CI đỏ](screenshots/minhchung/Y9_10_LogDoChiTiet.png) |

| Giải quyết conflict (Y8) | Bắt AI sai (Y7) |
|---|---|
| ![Conflict](screenshots/minhchung/Y8_06_DauConflictVSCode.png) | ![AI sai](screenshots/minhchung/Y7_04_BangChungAISai.png) |

## 10 yêu cầu của đề – xem ở đâu

| YC | Nội dung | Nơi xem |
|---|---|---|
| Y1 | Môi trường & test đầu tiên | `Tests/Y1_TieuDeTests.cs`, PR #19 |
| Y2 | Luồng đăng nhập + giỏ hàng, locator id / data-test | `Tests/Y2_*.cs`, PR #20, #21 |
| Y3 | Chờ tường minh, 0 Thread.Sleep, tình huống thực tế, 3 lần xanh | `Core/ChoTuongMinh.cs`, `Tests/Y3_*.cs`, `TieuChiTest/Y3` |
| Y4 | POM, đổi locator chỉ sửa 1 dòng | `Pages/`, PR #23 (commit `1d441c6`) |
| Y5 | appsettings.json + Data-Driven JSON / TestCaseSource (12 ca thường-biên-lỗi) | `Config/`, `Data/`, `Tests/Y5_*.cs` |
| Y6 | Song song, log, HTML/Excel/PDF + .trx, ảnh khi rớt, tuần tự 62,4 s vs song song 25,1 s | `AssemblyInfo.cs`, `TestReport/`, `TieuChiTest/Y6` |
| Y7 | Prompt + bảng GIỮ/BỎ/SỬA, checklist 6 điểm, bắt AI sai | `TaiLieuAI/` |
| Y8 | Mỗi yêu cầu một nhánh + PR, Conventional Commits, giải quyết conflict | PR #18 → #27, `TieuChiTest/Y8` |
| Y9 | CI GitHub Actions xanh; cố ý đỏ rồi sửa xanh | `.github/workflows/tests.yml`, PR #28, #29 |
| Y10 | README này, badge CI, profile, rà soát token | `TieuChiTest/Y10` |

## Bảo mật

Repo không chứa mật khẩu hay token thật. Tài khoản trong `Data/*.json` (`standard_user` / `secret_sauce`…) là **tài khoản demo công khai** do chính SauceDemo in trên trang đăng nhập. Workflow CI chỉ dùng quyền `contents: read`, không cần secret.
