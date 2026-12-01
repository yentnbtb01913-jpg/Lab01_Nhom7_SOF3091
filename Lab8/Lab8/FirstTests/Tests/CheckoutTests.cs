using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;

namespace FirstTests.Tests;

[Category("Checkout")]
public class CheckoutTests : BaseTest
{
    private static IEnumerable<TestCaseData> TuFileCheckout()
    {
        var i = 0;
        foreach (var c in DuLieuTest.Doc<List<CheckoutCase>>("checkout_cases.json"))
        {
            i++;
            yield return new TestCaseData(c).SetName($"ThanhToan_{i:00}_{c.TenCa}");
        }
    }

    /// <summary>Bước chung: đăng nhập → thêm các sản phẩm → mở giỏ → bấm Checkout.</summary>
    private CheckoutPage VaoTrangThanhToan(params SanPham[] dsSanPham)
    {
        var trang = new LoginPage(driver).DangNhap(DuLieuTest.Chung.TaiKhoanChuan);
        foreach (var sp in dsSanPham) trang.ThemVaoGio(sp.Ma);
        return trang.MoGioHang().BatDauThanhToan();
    }

    [TestCaseSource(nameof(TuFileCheckout))]
    public void ThanhToan_TuFileJson(CheckoutCase c)
    {
        var thanhToan = VaoTrangThanhToan(DuLieuTest.Chung.SanPham[0])
            .NhapThongTin(c.Ten, c.Ho, c.MaBuuChinh);

        if (c.MongDoiThanhCong)
            // Chỉ chấp nhận ĐÚNG thông báo trang hoàn tất (h2.complete-header), không OR 2 chuỗi.
            Assert.That(thanhToan.HoanTatVaLayThongBao(), Is.EqualTo(DuLieuTest.Chung.ThongBaoHoanTat));
        else
            Assert.That(thanhToan.LayThongBaoLoi(), Is.EqualTo(c.ThongBaoLoi));
    }

    [Test]
    public void ThanhToan_TongKet_TongTienBangTamTinhCongThue()
    {
        var ds = DuLieuTest.Chung.SanPham;
        var kh = DuLieuTest.Chung.KhachHang;

        var tk = VaoTrangThanhToan(ds[0], ds[1])
            .NhapThongTin(kh.Ten, kh.Ho, kh.MaBuuChinh)
            .LayTongKet();

        // Đọc số thật trên trang, không viết cứng thuế suất.
        Assert.Multiple(() =>
        {
            Assert.That(tk.GiaTungMon, Has.Count.EqualTo(ds.Count));
            Assert.That(tk.TamTinh, Is.EqualTo(tk.GiaTungMon.Sum()), "Item total = tổng giá từng món.");
            Assert.That(tk.Thue, Is.GreaterThan(0m));
            Assert.That(tk.Tong, Is.EqualTo(tk.TamTinh + tk.Thue), "Total = Item total + Tax.");
        });
    }

    [Test]
    public void ThanhToan_HuyOBuocThongTin_QuayVeGioHangGiuSanPham()
    {
        var sp = DuLieuTest.Chung.SanPham[0];

        var gio = VaoTrangThanhToan(sp).HuyVeGioHang();

        Assert.Multiple(() =>
        {
            Assert.That(gio.DangHienThi(), Is.True, "Cancel phải quay về trang giỏ hàng.");
            Assert.That(gio.LayDanhSachTen(), Is.EqualTo(new[] { sp.Ten }), "Hủy không được làm mất sản phẩm.");
            Assert.That(gio.SoLuongTrenGio(), Is.EqualTo(1));
        });
    }
}
