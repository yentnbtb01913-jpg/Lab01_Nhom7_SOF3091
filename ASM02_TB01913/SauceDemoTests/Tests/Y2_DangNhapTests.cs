using OpenQA.Selenium;
using SauceDemoTests.Core;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y2 – Luồng đăng nhập: nhập tài khoản, mật khẩu, bấm Login, xác nhận vào trang sản phẩm.
/// Locator ổn định: id (user-name, password, login-button) và data-test (title, error).
/// Y3: mọi thao tác đi qua ChoTuongMinh (chờ tường minh), không gọi FindElement trực tiếp.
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
        cho.Nhap(OTaiKhoan, taiKhoan);
        cho.Nhap(OMatKhau, matKhau);
        cho.Click(NutDangNhap);
    }

    [Test]
    public void DangNhap_TaiKhoanHopLe_VaoTrangSanPham()
    {
        DangNhap("standard_user", "secret_sauce");

        cho.UrlChua("inventory.html");
        string tieuDe = cho.Chu(TieuDeTrang);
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

        string loi = cho.Chu(ThongBaoLoi);
        TestContext.Out.WriteLine("Thông báo lỗi: " + loi);

        Assert.Multiple(() =>
        {
            Assert.That(loi, Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
            Assert.That(driver.Url, Does.Not.Contain("inventory.html"), "Tài khoản bị khóa không được vào trang sản phẩm.");
        });
    }
}
