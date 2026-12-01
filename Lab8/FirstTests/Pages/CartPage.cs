using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang giỏ hàng (cart.html).</summary>
public class CartPage : TrangDaDangNhap
{
    private readonly By tieuDe       = By.ClassName("title");
    private readonly By tenSanPham   = By.CssSelector(".cart_item .inventory_item_name");
    private readonly By nutThanhToan = By.Id("checkout");

    private static By NutBo(string maSanPham) => By.Id($"remove-{maSanPham}");

    public CartPage(IWebDriver d) : base(d) { }

    /// <summary>Đang ở trang giỏ hàng: đúng URL và tiêu đề "Your Cart".</summary>
    public bool DangHienThi() =>
        driver.Url.Contains("cart.html", StringComparison.OrdinalIgnoreCase)
        && ChoHieuUng(d =>
        {
            var ds = d.FindElements(tieuDe);
            return ds.Count > 0 && ds[0].Text.Trim() == "Your Cart";
        });

    /// <summary>Tên các sản phẩm đang có trong giỏ (giỏ trống -> danh sách rỗng).</summary>
    public List<string> LayDanhSachTen()
    {
        Tim(tieuDe);   // chờ trang giỏ vẽ xong rồi mới đọc
        return DocDanhSachChu(tenSanPham, choPhepRong: true);
    }

    /// <summary>Bấm Remove trên 1 dòng sản phẩm. Hiệu ứng: dòng đó biến mất.</summary>
    public CartPage XoaSanPham(string maSanPham)
    {
        ClickChoDenKhi(NutBo(maSanPham), d => d.FindElements(NutBo(maSanPham)).Count == 0);
        return this;
    }

    /// <summary>Bấm Checkout. Hiệu ứng: sang bước nhập thông tin (checkout-step-one).</summary>
    public CheckoutPage BatDauThanhToan()
    {
        ClickChoDenKhi(nutThanhToan,
            d => d.Url.Contains("checkout-step-one", StringComparison.OrdinalIgnoreCase));
        return new CheckoutPage(driver);
    }
}
