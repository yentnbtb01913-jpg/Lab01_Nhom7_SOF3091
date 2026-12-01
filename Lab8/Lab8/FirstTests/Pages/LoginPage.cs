using FirstTests.Data;
using OpenQA.Selenium;

namespace FirstTests.Pages;

public class LoginPage : BasePage
{
    // Locator private — file test KHÔNG thấy, KHÔNG cần biết
    private readonly By oTaiKhoan = By.Id("user-name");
    private readonly By oMatKhau  = By.Id("password");
    private readonly By nutLogin  = By.Id("login-button");
    private readonly By loi       = By.CssSelector("h3[data-test='error']");

    public LoginPage(IWebDriver d) : base(d) { }

    /// <summary>
    /// Đăng nhập. Hiệu ứng chứng minh cú click đã ăn: HOẶC sang trang sản phẩm,
    /// HOẶC hiện thông báo lỗi — ca nghịch cũng là kết quả, không phải sự cố.
    /// </summary>
    public InventoryPage DangNhap(string tk, string mk)
    {
        NhapChu(oTaiKhoan, tk);
        NhapChu(oMatKhau, mk);
        ClickChoDenKhi(nutLogin,
            d => d.Url.Contains("inventory.html", StringComparison.OrdinalIgnoreCase)
                 || d.FindElements(loi).Count > 0);
        return new InventoryPage(driver);   // trả về TRANG TIẾP THEO
    }

    /// <summary>Đăng nhập bằng tài khoản lấy từ file dữ liệu.</summary>
    public InventoryPage DangNhap(TaiKhoan tk) => DangNhap(tk.Username, tk.Password);

    public string LayThongBaoLoi() => DocChu(loi);

    /// <summary>Đang đứng ở trang đăng nhập (dùng sau khi đăng xuất).</summary>
    public bool DangHienThi() =>
        driver.FindElements(nutLogin).Count > 0 && driver.FindElements(oTaiKhoan).Count > 0;
}
