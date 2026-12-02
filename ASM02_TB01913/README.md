# ASM02 – Framework kiểm thử tự động SauceDemo (TB01913)

Assignment môn SOF3091 – Kiểm thử nâng cao cùng AI (.NET) · Nhóm 07 · Trần Nguyễn Bình Yên (TB01913).

> README này được hoàn thiện dần theo từng yêu cầu Y1 → Y10 (bản đầy đủ ở Y10).

## Cấu trúc thư mục (hiện tại)

```
ASM02_TB01913/
├── ASM02.slnx
├── DeBai.pdf                  Đề Assignment
├── README.md
├── SauceDemoTests/
│   ├── Core/BaseTest.cs       Mở/đóng Chrome, chụp ảnh, ghi log cho mọi ca
│   ├── Tests/                 Y1_TieuDeTests, Y2_DangNhapTests, Y2_GioHangTests
│   ├── Utilities/             Log, ScreenshotHelper, ReportRun, ReportExporter...
│   ├── Config/EvidenceNames.json
│   └── VongDoiLuotChay.cs     Mở nhật ký đầu lượt, xuất TestReport cuối lượt
├── screenshots/               Ảnh Selenium tự chụp mỗi ca (tên có Passed/Failed)
├── TestReport/                TestReport.html/.xlsx/.pdf + NhatKy_*.log mỗi lượt chạy
├── TaiLieuAI/                 Bằng chứng dùng AI (Y7)
└── TieuChiTest/Y1…Y10/        Đối chiếu từng yêu cầu của đề với bài làm
```

## Chạy thử

Yêu cầu: .NET SDK 10, Google Chrome.

```powershell
cd ASM02_TB01913
dotnet build ASM02.slnx
dotnet test ASM02.slnx
```

Sau mỗi lần chạy: ảnh nằm trong `screenshots/`, báo cáo và nhật ký nằm trong `TestReport/`.
