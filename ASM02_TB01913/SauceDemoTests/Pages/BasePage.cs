using OpenQA.Selenium;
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

    protected BasePage(IWebDriver driver, int soGiayCho = 10)
    {
        this.driver = driver;
        cho = new ChoTuongMinh(driver, soGiayCho);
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
