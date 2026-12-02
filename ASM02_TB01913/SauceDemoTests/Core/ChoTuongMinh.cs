using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemoTests.Core;

/// <summary>
/// Y3 – Chờ tường minh (Explicit Wait) dùng chung cho mọi test.
/// Mỗi hàm lặp lại việc kiểm tra điều kiện (mặc định mỗi 500 ms) cho tới khi đạt
/// hoặc hết thời gian chờ → không dùng kiểu "ngủ" cố định một số giây ở bất cứ đâu.
/// </summary>
public sealed class ChoTuongMinh
{
    private readonly WebDriverWait wait;

    public ChoTuongMinh(IWebDriver driver, int soGiay = 10)
    {
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(soGiay));
        // Phần tử chưa có / vừa bị vẽ lại trong lúc chờ: bỏ qua và thử lại ở lần kiểm tra sau.
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    /// <summary>Chờ phần tử có trong trang VÀ đang hiển thị.</summary>
    public IWebElement HienThi(By locator) =>
        wait.Until<IWebElement?>(d =>
        {
            var e = d.FindElement(locator);
            return e.Displayed ? e : null;
        })!;

    /// <summary>Chờ phần tử hiển thị và bấm được rồi mới Click.</summary>
    public void Click(By locator) =>
        wait.Until<IWebElement?>(d =>
        {
            var e = d.FindElement(locator);
            return e.Displayed && e.Enabled ? e : null;
        })!.Click();

    /// <summary>Chờ ô nhập hiển thị, xóa nội dung cũ rồi gõ chữ.</summary>
    public void Nhap(By locator, string noiDung)
    {
        var o = HienThi(locator);
        o.Clear();
        o.SendKeys(noiDung);
    }

    /// <summary>Chờ phần tử hiển thị rồi lấy chữ của nó.</summary>
    public string Chu(By locator) => HienThi(locator).Text.Trim();

    /// <summary>Chờ trình duyệt chuyển sang trang có URL chứa đoạn chỉ định (trang chuyển bước).</summary>
    public void UrlChua(string doan) => wait.Until(d => d.Url.Contains(doan, StringComparison.OrdinalIgnoreCase));
}
