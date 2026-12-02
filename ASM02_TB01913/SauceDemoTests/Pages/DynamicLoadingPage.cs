using OpenQA.Selenium;
using SauceDemoTests.Core;

namespace SauceDemoTests.Pages;

/// <summary>
/// Y3 – Trang "Dynamic Loading" (the-internet.herokuapp.com, trang công khai cho phép kiểm thử).
/// Bấm Start → trang chạy thanh tải ~5 giây rồi JavaScript MỚI tạo phần tử #finish.
/// Khác với SauceDemo (chuyển trang thì Selenium tự đợi tải xong), ở đây phần tử xuất hiện
/// trễ NGAY TRÊN CÙNG MỘT TRANG nên bắt buộc phải chờ tường minh.
/// </summary>
public class DynamicLoadingPage : BasePage
{
    private readonly By nutStart = By.CssSelector("#start button");
    private readonly By ketQua   = By.CssSelector("#finish h4");

    public DynamicLoadingPage(IWebDriver driver) : base(driver) { }

    public DynamicLoadingPage MoTrang(string url)
    {
        driver.Navigate().GoToUrl(url);
        return this;
    }

    public DynamicLoadingPage BamStart()
    {
        Bam(nutStart);
        return this;
    }

    /// <summary>Chờ tường minh tới khi chữ kết quả hiện ra (tối đa số giây truyền vào).</summary>
    public string LayKetQua(int soGiay)
    {
        var choRieng = new ChoTuongMinh(driver, soGiay);
        return choRieng.Chu(ketQua);
    }

    /// <summary>CHỈ dùng cho minh chứng: đọc kết quả NGAY, không chờ → NoSuchElementException.</summary>
    public string LayKetQuaKhongCho() => driver.FindElement(ketQua).Text;
}
