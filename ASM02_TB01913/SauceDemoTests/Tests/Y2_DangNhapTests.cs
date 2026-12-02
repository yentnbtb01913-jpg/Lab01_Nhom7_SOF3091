using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemoTests.Core;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y2 – Luồng đăng nhập: nhập tài khoản, mật khẩu, bấm Login, xác nhận vào trang sản phẩm.
/// Locator ổn định: id (user-name, password, login-button) và data-test (title, error).
/// </summary>
[TestFixture]
public class Y2_DangNhapTests : BaseTest
{
    private static readonly By OTaiKhoan    = By.Id("user-name");
    private static readonly By OMatKhau     = By.Id("password");
    private static readonly By NutDangNhap  = By.Id("login-button");
    private static readonly By TieuDeTrang  = By.CssSelector("[data-test='title']");
    private static readonly By ThongBaoLoi  = By.CssSelector("[data-test='error']");

    private void DangNhap(string taiKhoan, string matKhau)
    {
        driver.FindElement(OTaiKhoan).SendKeys(taiKhoan);
        driver.FindElement(OMatKhau).SendKeys(matKhau);
        driver.FindElement(NutDangNhap).Click();
    }

    [Test]
    public void DangNhap_TaiKhoanHopLe_VaoTrangSanPham()
    {
        DangNhap("standard_user", "secret_sauce");

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.Url.Contains("inventory.html"));
        string tieuDe = wait.Until(d => d.FindElement(TieuDeTrang)).Text;
        TestContext.Out.WriteLine($"URL: {driver.Url} | Tiêu đề trang: {tieuDe}");

        Assert.Multiple(() =>
        {
            Assert.That(driver.Url, Does.Contain("inventory.html"), "Phải chuyển sang trang sản phẩm.");
            Assert.That(tieuDe, Is.EqualTo("Products"), "Trang sản phẩm phải có tiêu đề Products.");
        });
    }

    [Test]
    public void DangNhap_TaiKhoanBiKhoa_HienThongBaoLoi()
    {
        DangNhap("locked_out_user", "secret_sauce");

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        IWebElement loi = wait.Until(d => d.FindElement(ThongBaoLoi));
        TestContext.Out.WriteLine("Thông báo lỗi: " + loi.Text);

        Assert.Multiple(() =>
        {
            Assert.That(loi.Text, Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
            Assert.That(driver.Url, Does.Not.Contain("inventory.html"), "Tài khoản bị khóa không được vào trang sản phẩm.");
        });
    }
}
