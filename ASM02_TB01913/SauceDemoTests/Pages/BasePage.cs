using OpenQA.Selenium;
using SauceDemoTests.Config;
using SauceDemoTests.Core;

namespace SauceDemoTests.Pages;

/// <summary>
/// Y4 – Lớp cha của mọi Page Object.
/// Giữ driver và bộ chờ tường minh; các hàm tìm / bấm / nhập / đọc chữ đều KÈM CHỜ.
/// Chỉ Page con dùng được (protected) – file test không bao giờ thấy By hay IWebElement.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver driver;
    protected readonly ChoTuongMinh cho;

    /// <summary>Thời gian chờ mặc định lấy từ Config/appsettings.json (TimeoutSeconds) – Y5.</summary>
    protected static int SoGiayChoMacDinh => ConfigReader.Load().TimeoutSeconds;

    protected BasePage(IWebDriver driver)
    {
        this.driver = driver;
        cho = new ChoTuongMinh(driver, SoGiayChoMacDinh);
    }

    protected IWebElement Tim(By locator)            => cho.HienThi(locator);
    protected void Bam(By locator)                   => cho.Click(locator);
    protected void Nhap(By locator, string noiDung)  => cho.Nhap(locator, noiDung);
    protected string LayChu(By locator)              => cho.Chu(locator);
    protected void ChoUrl(string doan)               => cho.UrlChua(doan);

    /// <summary>URL hiện tại của trình duyệt (để test kiểm tra đã sang đúng trang).</summary>
    public string DuongDan => driver.Url;

    /// <summary>Tiêu đề tab trình duyệt (thẻ &lt;title&gt;).</summary>
    public string TieuDeTab => driver.Title;
}
