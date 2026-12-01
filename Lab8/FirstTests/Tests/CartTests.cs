using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;

namespace FirstTests.Tests;

[Category("Cart")]
public class CartTests : BaseTest
{
    [Test]
    [Category("Smoke")]
    public void GioHang_Them1SanPham_SoTrenGioBang1()
    {
        var sp = DuLieuTest.Chung.SanPham[0];

        var trang = new LoginPage(driver)
            .DangNhap(DuLieuTest.Chung.TaiKhoanChuan)
            .ThemVaoGio(sp.Ma);

        Assert.That(trang.SoLuongTrenGio(), Is.EqualTo(1));
    }

    [Test]
    public void GioHang_Them2SanPham_GioCoDung2SanPham()
    {
        var ds = DuLieuTest.Chung.SanPham;

        var trangSanPham = new LoginPage(driver)
            .DangNhap(DuLieuTest.Chung.TaiKhoanChuan)
            .ThemVaoGio(ds[0].Ma)
            .ThemVaoGio(ds[1].Ma);
        var soTrenGio = trangSanPham.SoLuongTrenGio();
        var tenTrongGio = trangSanPham.MoGioHang().LayDanhSachTen();

        Assert.Multiple(() =>
        {
            Assert.That(soTrenGio, Is.EqualTo(2));
            Assert.That(tenTrongGio, Is.EquivalentTo(new[] { ds[0].Ten, ds[1].Ten }));
        });
    }

    [Test]
    public void GioHang_XoaSanPham_GioTrongVaMatSoLuong()
    {
        var sp = DuLieuTest.Chung.SanPham[0];

        var gio = new LoginPage(driver)
            .DangNhap(DuLieuTest.Chung.TaiKhoanChuan)
            .ThemVaoGio(sp.Ma)
            .MoGioHang()
            .XoaSanPham(sp.Ma);

        Assert.Multiple(() =>
        {
            Assert.That(gio.LayDanhSachTen(), Is.Empty);
            Assert.That(gio.SoLuongTrenGio(), Is.EqualTo(0), "Giỏ trống thì không còn số trên biểu tượng giỏ.");
        });
    }
}
