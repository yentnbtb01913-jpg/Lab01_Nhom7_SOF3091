using OpenQA.Selenium;

namespace SauceDemoTests.Pages;

/// <summary>Các bước thanh toán: thông tin (step-one) → xác nhận (step-two) → hoàn tất (complete).</summary>
public class CheckoutPage : BasePage
{
    private readonly By oTen        = By.Id("first-name");
    private readonly By oHo         = By.Id("last-name");
    private readonly By oMaBuuChinh = By.Id("postal-code");
    private readonly By nutTiepTuc  = By.Id("continue");
    private readonly By nutHoanTat  = By.Id("finish");
    private readonly By loiCamOn    = By.CssSelector("[data-test='complete-header']");

    public CheckoutPage(IWebDriver driver) : base(driver) { }

    public CheckoutPage ChoBuocThongTin()
    {
        ChoUrl("checkout-step-one.html");
        return this;
    }

    /// <summary>Nhập Tên, Họ, Mã bưu chính rồi bấm Continue → chờ sang bước xác nhận.</summary>
    public CheckoutPage NhapThongTinVaTiepTuc(string ten, string ho, string maBuuChinh)
    {
        Nhap(oTen, ten);
        Nhap(oHo, ho);
        Nhap(oMaBuuChinh, maBuuChinh);
        Bam(nutTiepTuc);
        ChoUrl("checkout-step-two.html");
        return this;
    }

    /// <summary>Bấm Finish → chờ trang hoàn tất.</summary>
    public CheckoutPage HoanTat()
    {
        Bam(nutHoanTat);
        ChoUrl("checkout-complete.html");
        return this;
    }

    public string LayLoiCamOn() => LayChu(loiCamOn);
}
