using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y2 nâng cao – Luồng thứ hai: đăng nhập, thêm sản phẩm vào giỏ, mở giỏ hàng.
/// Y4: chuỗi Page Object. Y5: tài khoản, mã và tên sản phẩm lấy từ Data/test_data.json.
/// </summary>
[TestFixture]
public class Y2_GioHangTests : BaseTest
{
    [Test]
    public void ThemBalo_MoGioHang_CoDungSanPham()
    {
        var d = DuLieuTest.Chung;
        var trangSanPham = new LoginPage(driver)
            .DangNhap(d.TaiKhoanChuan.Username, d.TaiKhoanChuan.Password)
            .ChoHienThi()
            .ThemVaoGio(d.SanPham.Ma);

        string soLuong = trangSanPham.LaySoTrenGio();
        string tenSanPham = trangSanPham.MoGioHang().LayTenSanPhamDauTien();
        TestContext.Out.WriteLine($"Số trên giỏ: {soLuong} | Sản phẩm trong giỏ: {tenSanPham}");

        Assert.Multiple(() =>
        {
            Assert.That(soLuong, Is.EqualTo("1"), "Biểu tượng giỏ phải hiện số 1.");
            Assert.That(tenSanPham, Is.EqualTo(d.SanPham.Ten), "Giỏ hàng phải có đúng sản phẩm vừa thêm.");
        });
    }
}
