using System.Diagnostics;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemoTests.Utilities;

namespace SauceDemoTests.Core;

/// <summary>
/// Vòng đời của MỌI ca test: [SetUp] tạo Chrome → mở SauceDemo;
/// [TearDown] chụp ảnh → ghi log OK/RỚT → đóng Chrome (kể cả khi Assert rớt).
/// File test chỉ kế thừa, KHÔNG tự tạo driver, KHÔNG có [SetUp]/[TearDown].
/// (Y3: thêm ChoTuongMinh cho mọi thao tác. Y5 sẽ chuyển URL, trình duyệt, kích thước cửa sổ sang Config/appsettings.json.)
/// </summary>
public abstract class BaseTest
{
    protected const string Url = "https://www.saucedemo.com/";

    // Field instance (không static): mỗi ca có driver riêng.
    protected IWebDriver driver = null!;

    /// <summary>Y3: mọi thao tác tìm/bấm/nhập trong test đều đi qua chờ tường minh này.</summary>
    protected ChoTuongMinh cho = null!;
    private Stopwatch dongHo = new();

    [SetUp]
    public void BaseSetUp()
    {
        dongHo = Stopwatch.StartNew();
        driver = null!;   // NUnit dùng lại 1 đối tượng class cho các ca: xóa driver của ca trước
        var ten = TestContext.CurrentContext.Test.Name;
        try
        {
            Log.Info($"BẮT ĐẦU: {ten}");
            var options = new ChromeOptions();
            options.AddArgument("--window-size=1920,1080");
            driver = new ChromeDriver(options);
            cho = new ChoTuongMinh(driver);
            driver.Navigate().GoToUrl(Url);
        }
        catch (Exception ex)
        {
            dongHo.Stop();
            Log.Error($"SETUP LỖI: {ten}: {ex.Message}");
            // SetUp lỗi thì NUnit có thể không gọi TearDown: vẫn ghi kết quả thật vào báo cáo.
            ReportRun.Record(dongHo.Elapsed.TotalSeconds, null, "Failed", "SetUp: " + ex.Message);
            DongTrinhDuyet();
            throw;
        }
    }

    [TearDown]
    public void BaseTearDown()
    {
        string? anh = null;
        try
        {
            // Chụp ảnh nằm trong try: chụp lỗi cũng KHÔNG được chặn việc đóng trình duyệt.
            if (driver is not null) anh = ScreenshotHelper.Capture(driver);
        }
        catch (Exception ex)
        {
            TestContext.Out.WriteLine("Không chụp được ảnh: " + ex.Message);
        }
        finally
        {
            DongTrinhDuyet();
            dongHo.Stop();

            var ketQua = TestContext.CurrentContext.Result;
            var ten = TestContext.CurrentContext.Test.Name;
            if (ketQua.Outcome.Status == TestStatus.Failed)
                Log.Error($"RỚT: {ten}: {ketQua.Message}");
            else
                Log.Info($"OK ({ketQua.Outcome.Status}): {ten} — {dongHo.Elapsed.TotalSeconds:0.0}s");

            ReportRun.Record(dongHo.Elapsed.TotalSeconds, anh);
        }
    }

    private void DongTrinhDuyet()
    {
        if (driver is null) return;
        try { driver.Quit(); }
        catch (Exception ex) { TestContext.Out.WriteLine("Quit: " + ex.Message); }
        try { driver.Dispose(); }
        catch (Exception ex) { TestContext.Out.WriteLine("Dispose: " + ex.Message); }
    }
}
