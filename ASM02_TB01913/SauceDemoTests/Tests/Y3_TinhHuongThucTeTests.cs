using System.Diagnostics;
using OpenQA.Selenium;
using SauceDemoTests.Core;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y3 – Ba tình huống thực tế trên SauceDemo, đều xử lý bằng chờ tường minh (không ngủ cố định):
///  1) Phần tử tải chậm: tài khoản performance_glitch_user đăng nhập chậm vài giây.
///  2) Thông báo lỗi xuất hiện sau khi bấm (sai mật khẩu).
///  3) Trang chuyển bước: Checkout bước 1 → bước 2 → hoàn tất.
/// Ca [Explicit] cuối cùng cố tình KHÔNG chờ để thấy lỗi thật khi thiếu đồng bộ (chỉ chạy tay để chụp minh chứng).
/// </summary>
[TestFixture]
public class Y3_TinhHuongThucTeTests : BaseTest
{
    private static readonly By OTaiKhoan   = By.Id("user-name");
    private static readonly By OMatKhau    = By.Id("password");
    private static readonly By NutDangNhap = By.Id("login-button");
    private static readonly By TieuDeTrang = By.CssSelector("[data-test='title']");
    private static readonly By ThongBaoLoi = By.CssSelector("[data-test='error']");
    private static readonly By NutThemBalo = By.Id("add-to-cart-sauce-labs-backpack");
    private static readonly By LienKetGio  = By.CssSelector("[data-test='shopping-cart-link']");
    private static readonly By NutCheckout = By.Id("checkout");
    private static readonly By OTen        = By.Id("first-name");
    private static readonly By OHo         = By.Id("last-name");
    private static readonly By OMaBuuChinh = By.Id("postal-code");
    private static readonly By NutTiepTuc  = By.Id("continue");
    private static readonly By NutHoanTat  = By.Id("finish");
    private static readonly By LoiCamOn    = By.CssSelector("[data-test='complete-header']");

    private void DangNhap(string taiKhoan, string matKhau)
    {
        cho.Nhap(OTaiKhoan, taiKhoan);
        cho.Nhap(OMatKhau, matKhau);
        cho.Click(NutDangNhap);
    }

    [Test]
    public void TaiKhoanTaiCham_ChoDenKhiVaoTrangSanPham()
    {
        var dongHo = Stopwatch.StartNew();
        DangNhap("performance_glitch_user", "secret_sauce");

        // Tài khoản này cố tình làm chậm: chờ tối đa 20 giây, có trang là đi tiếp ngay.
        var choLau = new ChoTuongMinh(driver, 20);
        choLau.UrlChua("inventory.html");
        string tieuDe = choLau.Chu(TieuDeTrang);
        dongHo.Stop();

        TestContext.Out.WriteLine($"performance_glitch_user: đã chờ {dongHo.Elapsed.TotalSeconds:0.00} giây tới khi thấy '{tieuDe}'.");
        Assert.That(tieuDe, Is.EqualTo("Products"));
    }

    [Test]
    public void SaiMatKhau_ThongBaoLoiXuatHienSauKhiBam()
    {
        DangNhap("standard_user", "sai_mat_khau");

        string loi = cho.Chu(ThongBaoLoi);
        TestContext.Out.WriteLine("Thông báo lỗi: " + loi);

        Assert.That(loi, Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
    }

    [Test]
    public void ThanhToan_ChuyenQuaTungBuoc_DenTrangHoanTat()
    {
        DangNhap("standard_user", "secret_sauce");
        cho.UrlChua("inventory.html");
        cho.Click(NutThemBalo);
        cho.Click(LienKetGio);
        cho.UrlChua("cart.html");

        cho.Click(NutCheckout);
        cho.UrlChua("checkout-step-one.html");
        cho.Nhap(OTen, "Binh Yen");
        cho.Nhap(OHo, "Tran");
        cho.Nhap(OMaBuuChinh, "76000");
        cho.Click(NutTiepTuc);

        cho.UrlChua("checkout-step-two.html");
        cho.Click(NutHoanTat);

        cho.UrlChua("checkout-complete.html");
        string camOn = cho.Chu(LoiCamOn);
        TestContext.Out.WriteLine("Trang hoàn tất: " + camOn);

        Assert.That(camOn, Is.EqualTo("Thank you for your order!"));
    }

    /// <summary>
    /// Minh chứng "trước khi sửa": tìm tiêu đề NGAY sau khi bấm Login với tài khoản chậm, không chờ.
    /// Kết quả mong đợi: RỚT với NoSuchElementException. [Explicit] → Run All không chạy ca này.
    /// </summary>
    [Test, Explicit("Chạy tay để chụp minh chứng lỗi khi KHÔNG chờ tường minh")]
    public void MinhChung_KhongCho_TaiKhoanTaiCham_Rot()
    {
        driver.FindElement(OTaiKhoan).SendKeys("performance_glitch_user");
        driver.FindElement(OMatKhau).SendKeys("secret_sauce");
        driver.FindElement(NutDangNhap).Click();

        // Không chờ: trang sản phẩm chưa kịp tải → không tìm thấy tiêu đề.
        string tieuDe = driver.FindElement(TieuDeTrang).Text;
        Assert.That(tieuDe, Is.EqualTo("Products"));
    }
}
