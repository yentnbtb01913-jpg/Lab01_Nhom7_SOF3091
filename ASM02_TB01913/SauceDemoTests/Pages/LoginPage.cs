using OpenQA.Selenium;

namespace SauceDemoTests.Pages;

/// <summary>Trang đăng nhập SauceDemo. Locator là field private – chỉ sửa ở đây khi giao diện đổi.</summary>
public class LoginPage : BasePage
{
    private readonly By oTaiKhoan   = By.CssSelector("[data-test='username']");
    private readonly By oMatKhau    = By.Id("password");
    private readonly By nutDangNhap = By.Id("login-button");
    private readonly By thongBaoLoi = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    /// <summary>Nhập tài khoản, mật khẩu, bấm Login. Trả về trang sản phẩm (dùng khi đăng nhập hợp lệ).</summary>
    public InventoryPage DangNhap(string taiKhoan, string matKhau)
    {
        NhapVaBam(taiKhoan, matKhau);
        return new InventoryPage(driver);
    }

    /// <summary>Đăng nhập với dữ liệu sai: ở lại trang đăng nhập để đọc thông báo lỗi.</summary>
    public LoginPage DangNhapThatBai(string taiKhoan, string matKhau)
    {
        NhapVaBam(taiKhoan, matKhau);
        return this;
    }

    /// <summary>Chờ thông báo lỗi hiện ra (có độ trễ sau khi bấm) rồi đọc nội dung.</summary>
    public string LayThongBaoLoi() => LayChu(thongBaoLoi);

    private void NhapVaBam(string taiKhoan, string matKhau)
    {
        Nhap(oTaiKhoan, taiKhoan);
        Nhap(oMatKhau, matKhau);
        Bam(nutDangNhap);
    }
}
