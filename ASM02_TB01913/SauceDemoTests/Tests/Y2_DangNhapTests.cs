using SauceDemoTests.Core;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y2 – Luồng đăng nhập: nhập tài khoản, mật khẩu, bấm Login, xác nhận vào trang sản phẩm.
/// Y4: test chỉ gọi hành vi của LoginPage / InventoryPage; locator nằm trong Pages/.
/// </summary>
[TestFixture]
public class Y2_DangNhapTests : BaseTest
{
    [Test]
    public void DangNhap_TaiKhoanHopLe_VaoTrangSanPham()
    {
        var trangSanPham = new LoginPage(driver)
            .DangNhap("standard_user", "secret_sauce")
            .ChoHienThi();

        string tieuDe = trangSanPham.LayTieuDe();
        TestContext.Out.WriteLine($"URL: {trangSanPham.DuongDan} | Tiêu đề trang: {tieuDe}");

        Assert.Multiple(() =>
        {
            Assert.That(trangSanPham.DuongDan, Does.Contain("inventory.html"), "Phải chuyển sang trang sản phẩm.");
            Assert.That(tieuDe, Is.EqualTo("Products"), "Trang sản phẩm phải có tiêu đề Products.");
        });
    }

    [Test]
    public void DangNhap_TaiKhoanBiKhoa_HienThongBaoLoi()
    {
        var trangDangNhap = new LoginPage(driver).DangNhapThatBai("locked_out_user", "secret_sauce");

        string loi = trangDangNhap.LayThongBaoLoi();
        TestContext.Out.WriteLine("Thông báo lỗi: " + loi);

        Assert.Multiple(() =>
        {
            Assert.That(loi, Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
            Assert.That(trangDangNhap.DuongDan, Does.Not.Contain("inventory.html"), "Tài khoản bị khóa không được vào trang sản phẩm.");
        });
    }
}
