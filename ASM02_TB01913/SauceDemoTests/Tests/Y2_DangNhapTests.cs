using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y2 – Luồng đăng nhập: nhập tài khoản, mật khẩu, bấm Login, xác nhận vào trang sản phẩm.
/// Y4: chỉ gọi hành vi của Page. Y5: tài khoản và thông báo mong đợi lấy từ Data/test_data.json.
/// </summary>
[TestFixture]
public class Y2_DangNhapTests : BaseTest
{
    private static DuLieuChung D => DuLieuTest.Chung;

    [Test]
    public void DangNhap_TaiKhoanHopLe_VaoTrangSanPham()
    {
        var trangSanPham = new LoginPage(driver)
            .DangNhap(D.TaiKhoanChuan.Username, D.TaiKhoanChuan.Password)
            .ChoHienThi();

        string tieuDe = trangSanPham.LayTieuDe();
        TestContext.Out.WriteLine($"URL: {trangSanPham.DuongDan} | Tiêu đề trang: {tieuDe}");

        Assert.Multiple(() =>
        {
            Assert.That(trangSanPham.DuongDan, Does.Contain("inventory.html"), "Phải chuyển sang trang sản phẩm.");
            Assert.That(tieuDe, Is.EqualTo(D.TieuDeTrangSanPham), "Trang sản phẩm phải có tiêu đề Products.");
        });
    }

    [Test]
    public void DangNhap_TaiKhoanBiKhoa_HienThongBaoLoi()
    {
        var trangDangNhap = new LoginPage(driver)
            .DangNhapThatBai(D.TaiKhoanBiKhoa.Username, D.TaiKhoanBiKhoa.Password);

        string loi = trangDangNhap.LayThongBaoLoi();
        TestContext.Out.WriteLine("Thông báo lỗi: " + loi);

        Assert.Multiple(() =>
        {
            Assert.That(loi, Is.EqualTo(D.ThongBao.BiKhoa));
            Assert.That(trangDangNhap.DuongDan, Does.Not.Contain("inventory.html"), "Tài khoản bị khóa không được vào trang sản phẩm.");
        });
    }
}
