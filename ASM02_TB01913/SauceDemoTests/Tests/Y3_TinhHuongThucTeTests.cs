using System.Diagnostics;
using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y3 – Các tình huống thực tế, đều xử lý bằng chờ tường minh (không ngủ cố định):
///  1) Trang tải chậm: tài khoản performance_glitch_user của SauceDemo.
///  2) Thông báo lỗi xuất hiện sau khi bấm (sai mật khẩu).
///  3) Trang chuyển bước: Checkout bước 1 → bước 2 → hoàn tất.
///  4) Phần tử tải động trên cùng một trang: Dynamic Loading (the-internet.herokuapp.com).
/// Ca [Explicit] cuối cùng cố tình KHÔNG chờ ở tình huống 4 để thấy lỗi thật (chỉ chạy tay để chụp minh chứng).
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

    [Test]
    public void PhanTuTaiDong_ChoDenKhiHienKetQua()
    {
        var trang = new DynamicLoadingPage(driver).MoTrang(D.TrangTaiDong.Url).BamStart();

        var dongHo = Stopwatch.StartNew();
        string ketQua = trang.LayKetQua(soGiay: 15);
        dongHo.Stop();

        TestContext.Out.WriteLine($"Dynamic Loading: phần tử #finish xuất hiện sau {dongHo.Elapsed.TotalSeconds:0.00} giây – nội dung '{ketQua}'.");
        Assert.That(ketQua, Is.EqualTo(D.TrangTaiDong.KetQua));
    }

    /// <summary>
    /// Minh chứng "trước khi sửa": bấm Start rồi đọc kết quả NGAY, không chờ.
    /// Kết quả mong đợi: RỚT với NoSuchElementException vì JavaScript chưa tạo phần tử.
    /// [Explicit] → Run All không chạy ca này; chỉ chạy tay để chụp ảnh "test rớt".
    /// </summary>
    [Test, Explicit("Chạy tay để chụp minh chứng lỗi khi KHÔNG chờ tường minh")]
    public void MinhChung_KhongCho_PhanTuTaiDong_Rot()
    {
        string ketQua = new DynamicLoadingPage(driver)
            .MoTrang(D.TrangTaiDong.Url)
            .BamStart()
            .LayKetQuaKhongCho();
        Assert.That(ketQua, Is.EqualTo(D.TrangTaiDong.KetQua));
    }
}
