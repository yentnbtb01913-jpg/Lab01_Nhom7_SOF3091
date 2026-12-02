using OpenQA.Selenium;

namespace SauceDemoTests.Pages;

/// <summary>Trang giỏ hàng (cart.html).</summary>
public class CartPage : BasePage
{
    private readonly By tenSanPham  = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By nutCheckout = By.Id("checkout");

    public CartPage(IWebDriver driver) : base(driver) { }

    public CartPage ChoHienThi()
    {
        ChoUrl("cart.html");
        return this;
    }

    public string LayTenSanPhamDauTien() => LayChu(tenSanPham);

    public CheckoutPage BamCheckout()
    {
        Bam(nutCheckout);
        return new CheckoutPage(driver).ChoBuocThongTin();
    }
}
