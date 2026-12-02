using OpenQA.Selenium;
using SauceDemoTests.Core;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y2 nâng cao – Luồng thứ hai: đăng nhập, thêm Sauce Labs Backpack vào giỏ, mở giỏ hàng,
/// kiểm tra số trên biểu tượng giỏ và tên sản phẩm trong giỏ.
/// Y3: mọi thao tác đi qua ChoTuongMinh (chờ tường minh).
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
        cho.Nhap(OTaiKhoan, "standard_user");
        cho.Nhap(OMatKhau, "secret_sauce");
        cho.Click(NutDangNhap);
        cho.UrlChua("inventory.html");

        cho.Click(NutThemBalo);
        string soLuong = cho.Chu(SoTrenGio);

        cho.Click(LienKetGio);
        cho.UrlChua("cart.html");
        string tenSanPham = cho.Chu(TenTrongGio);
        TestContext.Out.WriteLine($"Số trên giỏ: {soLuong} | Sản phẩm trong giỏ: {tenSanPham}");

        Assert.Multiple(() =>
        {
            Assert.That(soLuong, Is.EqualTo("1"), "Biểu tượng giỏ phải hiện số 1.");
            Assert.That(tenSanPham, Is.EqualTo("Sauce Labs Backpack"), "Giỏ hàng phải có đúng Sauce Labs Backpack.");
        });
    }
}
