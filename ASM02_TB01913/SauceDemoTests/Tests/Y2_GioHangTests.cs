using SauceDemoTests.Core;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y2 nâng cao – Luồng thứ hai: đăng nhập, thêm Sauce Labs Backpack vào giỏ, mở giỏ hàng.
/// Y4: viết theo chuỗi Page Object (LoginPage → InventoryPage → CartPage).
/// </summary>
[TestFixture]
public class Y2_GioHangTests : BaseTest
{
    [Test]
    public void ThemBalo_MoGioHang_CoDungSanPham()
    {
        var trangSanPham = new LoginPage(driver)
            .DangNhap("standard_user", "secret_sauce")
            .ChoHienThi()
            .ThemVaoGio("sauce-labs-backpack");

        string soLuong = trangSanPham.LaySoTrenGio();
        string tenSanPham = trangSanPham.MoGioHang().LayTenSanPhamDauTien();
        TestContext.Out.WriteLine($"Số trên giỏ: {soLuong} | Sản phẩm trong giỏ: {tenSanPham}");

        Assert.Multiple(() =>
        {
            Assert.That(soLuong, Is.EqualTo("1"), "Biểu tượng giỏ phải hiện số 1.");
            Assert.That(tenSanPham, Is.EqualTo("Sauce Labs Backpack"), "Giỏ hàng phải có đúng Sauce Labs Backpack.");
        });
    }
}
