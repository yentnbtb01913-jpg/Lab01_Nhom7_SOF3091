using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y5 – Data-Driven thanh toán: mỗi dòng trong Data/checkout_cases.json là 1 ca
/// (thông tin hợp lệ, ký tự đặc biệt / tiếng Việt, thiếu từng trường bắt buộc).
/// </summary>
[TestFixture]
public class Y5_ThanhToanDataDrivenTests : BaseTest
{
    private static IEnumerable<TestCaseData> CacCaThanhToan() =>
        DuLieuTest.CaThanhToan.Select(ca => new TestCaseData(ca)
            .SetName($"ThanhToan_{ca.TenCa}")
            .SetDescription($"Loại ca: {ca.Loai}"));

    [TestCaseSource(nameof(CacCaThanhToan))]
    public void ThanhToan_TheoDuLieuJson(CaThanhToan ca)
    {
        var d = DuLieuTest.Chung;
        TestContext.Out.WriteLine($"[{ca.Loai}] {ca.TenCa}: Ten='{ca.Ten}', Ho='{ca.Ho}', MaBuuChinh='{ca.MaBuuChinh}'");

        var buocThongTin = new LoginPage(driver)
            .DangNhap(d.TaiKhoanChuan.Username, d.TaiKhoanChuan.Password)
            .ChoHienThi()
            .ThemVaoGio(d.SanPham.Ma)
            .MoGioHang()
            .BamCheckout();

        if (ca.ThanhCong)
        {
            string camOn = buocThongTin
                .NhapThongTinVaTiepTuc(ca.Ten, ca.Ho, ca.MaBuuChinh)
                .HoanTat()
                .LayLoiCamOn();
            Assert.That(camOn, Is.EqualTo(d.ThongBao.HoanTat));
        }
        else
        {
            string loi = buocThongTin.NhapThongTinVaBamTiepTuc(ca.Ten, ca.Ho, ca.MaBuuChinh).LayThongBaoLoi();
            TestContext.Out.WriteLine("Thông báo lỗi: " + loi);
            Assert.Multiple(() =>
            {
                Assert.That(loi, Is.EqualTo(ca.ThongBaoLoi));
                Assert.That(buocThongTin.DuongDan, Does.Contain("checkout-step-one.html"), "Thiếu thông tin thì phải ở lại bước 1.");
            });
        }
    }
}
