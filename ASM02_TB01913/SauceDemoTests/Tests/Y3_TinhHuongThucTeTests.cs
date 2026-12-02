using System.Diagnostics;
using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y3 – Ba tình huống thực tế trên SauceDemo, đều xử lý bằng chờ tường minh (không ngủ cố định):
///  1) Phần tử tải chậm: tài khoản performance_glitch_user đăng nhập chậm vài giây.
///  2) Thông báo lỗi xuất hiện sau khi bấm (sai mật khẩu).
///  3) Trang chuyển bước: Checkout bước 1 → bước 2 → hoàn tất.
/// Ca [Explicit] cuối cùng cố tình KHÔNG chờ để thấy lỗi thật khi thiếu đồng bộ (chỉ chạy tay để chụp minh chứng).
/// Y4: viết theo Page Object. Y5: dữ liệu lấy từ Data/test_data.json.
/// </summary>
[TestFixture]
public class Y3_TinhHuongThucTeTests : BaseTest
{
    private static DuLieuChung D => DuLieuTest.Chung;

    [Test]
    public void TaiKhoanTaiCham_ChoDenKhiVaoTrangSanPham()
    {
        var dongHo = Stopwatch.StartNew();

        // Tài khoản này cố tình làm chậm: chờ tối đa 20 giây, có trang là đi tiếp ngay.
        string tieuDe = new LoginPage(driver)
            .DangNhap(D.TaiKhoanCham.Username, D.TaiKhoanCham.Password)
            .ChoHienThi(soGiay: 20)
            .LayTieuDe();
        dongHo.Stop();

        TestContext.Out.WriteLine($"performance_glitch_user: đã chờ {dongHo.Elapsed.TotalSeconds:0.00} giây tới khi thấy '{tieuDe}'.");
        Assert.That(tieuDe, Is.EqualTo(D.TieuDeTrangSanPham));
    }

    [Test]
    public void SaiMatKhau_ThongBaoLoiXuatHienSauKhiBam()
    {
        string loi = new LoginPage(driver)
            .DangNhapThatBai(D.TaiKhoanChuan.Username, D.MatKhauSai)
            .LayThongBaoLoi();
        TestContext.Out.WriteLine("Thông báo lỗi: " + loi);

        Assert.That(loi, Is.EqualTo(D.ThongBao.SaiMatKhau));
    }

    [Test]
    public void ThanhToan_ChuyenQuaTungBuoc_DenTrangHoanTat()
    {
        string camOn = new LoginPage(driver)
            .DangNhap(D.TaiKhoanChuan.Username, D.TaiKhoanChuan.Password)
            .ChoHienThi()
            .ThemVaoGio(D.SanPham.Ma)
            .MoGioHang()
            .BamCheckout()
            .NhapThongTinVaTiepTuc(D.KhachHang.Ten, D.KhachHang.Ho, D.KhachHang.MaBuuChinh)
            .HoanTat()
            .LayLoiCamOn();
        TestContext.Out.WriteLine("Trang hoàn tất: " + camOn);

        Assert.That(camOn, Is.EqualTo(D.ThongBao.HoanTat));
    }

    /// <summary>
    /// Minh chứng "trước khi sửa": đọc tiêu đề NGAY sau khi bấm Login với tài khoản chậm, không chờ.
    /// Kết quả mong đợi: RỚT với NoSuchElementException. [Explicit] → Run All không chạy ca này.
    /// </summary>
    [Test, Explicit("Chạy tay để chụp minh chứng lỗi khi KHÔNG chờ tường minh")]
    public void MinhChung_KhongCho_TaiKhoanTaiCham_Rot()
    {
        string tieuDe = new LoginPage(driver)
            .DangNhap(D.TaiKhoanCham.Username, D.TaiKhoanCham.Password)
            .LayTieuDeKhongCho();
        Assert.That(tieuDe, Is.EqualTo(D.TieuDeTrangSanPham));
    }
}
