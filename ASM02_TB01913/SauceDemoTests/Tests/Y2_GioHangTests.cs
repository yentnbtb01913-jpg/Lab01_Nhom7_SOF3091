using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemoTests.Core;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y2 nâng cao – Luồng thứ hai: đăng nhập, thêm Sauce Labs Backpack vào giỏ, mở giỏ hàng,
/// kiểm tra số trên biểu tượng giỏ và tên sản phẩm trong giỏ.
/// </summary>
[TestFixture]
public class Y2_GioHangTests : BaseTest
{
    private static readonly By OTaiKhoan   = By.Id("user-name");
    private static readonly By OMatKhau    = By.Id("password");
    private static readonly By NutDangNhap = By.Id("login-button");
    private static readonly By NutThemBalo = By.Id("add-to-cart-sauce-labs-backpack");
    private static readonly By SoTrenGio   = By.CssSelector("[data-test='shopping-cart-badge']");
    private static readonly By LienKetGio  = By.CssSelector("[data-test='shopping-cart-link']");
    private static readonly By TenTrongGio = By.CssSelector("[data-test='inventory-item-name']");

    [Test]
    public void ThemBalo_MoGioHang_CoDungSanPham()
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        driver.FindElement(OTaiKhoan).SendKeys("standard_user");
        driver.FindElement(OMatKhau).SendKeys("secret_sauce");
        driver.FindElement(NutDangNhap).Click();
        wait.Until(d => d.Url.Contains("inventory.html"));

        wait.Until(d => d.FindElement(NutThemBalo)).Click();
        string soLuong = wait.Until(d => d.FindElement(SoTrenGio)).Text;

        driver.FindElement(LienKetGio).Click();
        wait.Until(d => d.Url.Contains("cart.html"));
        string tenSanPham = wait.Until(d => d.FindElement(TenTrongGio)).Text;
        TestContext.Out.WriteLine($"Số trên giỏ: {soLuong} | Sản phẩm trong giỏ: {tenSanPham}");

        Assert.Multiple(() =>
        {
            Assert.That(soLuong, Is.EqualTo("1"), "Biểu tượng giỏ phải hiện số 1.");
            Assert.That(tenSanPham, Is.EqualTo("Sauce Labs Backpack"), "Giỏ hàng phải có đúng Sauce Labs Backpack.");
        });
    }
}
