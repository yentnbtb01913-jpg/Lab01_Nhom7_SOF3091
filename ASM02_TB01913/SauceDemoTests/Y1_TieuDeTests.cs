using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemoTests;

/// <summary>
/// Y1 – Test đầu tiên: mở SauceDemo và kiểm tra tiêu đề trang.
/// Mỗi test mở một Chrome mới và đóng lại ở TearDown, kể cả khi Assert rớt.
/// </summary>
[TestFixture]
public class Y1_TieuDeTests
{
    private const string Url = "https://www.saucedemo.com/";
    private const string TieuDeMongDoi = "Swag Labs";

    private IWebDriver driver = null!;

    [SetUp]
    public void MoTrinhDuyet()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1920,1080");
        driver = new ChromeDriver(options);
    }

    [Test]
    public void MoSauceDemo_TieuDeLaSwagLabs()
    {
        driver.Navigate().GoToUrl(Url);

        string tieuDe = driver.Title;
        TestContext.Out.WriteLine("Tiêu đề trang: " + tieuDe);

        Assert.That(tieuDe, Is.EqualTo(TieuDeMongDoi),
            $"Tiêu đề phải là '{TieuDeMongDoi}' nhưng thực tế là '{tieuDe}'.");
    }

    [TearDown]
    public void DongTrinhDuyet()
    {
        driver?.Quit();
        driver?.Dispose();
    }
}
