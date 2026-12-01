using FirstTests.Config;
using FirstTests.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTests.Pages;

/// <summary>
/// Lớp cha của mọi Page Object: giữ driver, WebDriverWait và các hàm tìm/click/nhập KÈM CHỜ.
/// Page con không tự khai báo lại driver/wait. Mọi chờ đợi đều là Explicit Wait.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver    driver;
    protected readonly WebDriverWait wait;
    private readonly TimeSpan        thoiGianChoHieuUng;

    protected BasePage(IWebDriver driver)
    {
        this.driver = driver;
        var cfg = ConfigReader.Load();
        // Thời gian chờ lấy từ config, không viết cứng trong code.
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(cfg.TimeoutSeconds));
        thoiGianChoHieuUng = TimeSpan.FromSeconds(cfg.EffectTimeoutSeconds);

        // saucedemo là ứng dụng React: DOM bị vẽ lại liên tục.
        // - NoSuchElement: phần tử chưa kịp render -> chờ tiếp thay vì ném ngay.
        // - StaleElement: node vừa tìm được đã bị thay bằng node mới -> tìm lại.
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException),
                                  typeof(StaleElementReferenceException));
    }

    /// <summary>Tìm phần tử KÈM chờ. Mọi Page class dùng chung.</summary>
    protected IWebElement Tim(By by) => wait.Until(d => d.FindElement(by));

    /// <summary>Tìm phần tử ĐANG HIỂN THỊ và ĐANG BẬT — tức là click được thật.</summary>
    protected IWebElement TimCoTheClick(By by) =>
        wait.Until(d =>
        {
            var e = d.FindElement(by);
            return e.Displayed && e.Enabled ? e : null;   // null = chưa thoả -> chờ tiếp
        })!;

    /// <summary>Đọc chữ của phần tử (có chờ).</summary>
    protected string DocChu(By by) => Tim(by).Text.Trim();

    /// <summary>
    /// Đọc chữ của MỘT DANH SÁCH phần tử. Đọc trong wait.Until để nếu React vẽ lại giữa chừng
    /// (StaleElement) thì đọc lại cả danh sách, không trả về danh sách lẫn cũ/mới.
    /// </summary>
    protected List<string> DocDanhSachChu(By by, bool choPhepRong = false)
    {
        if (choPhepRong && driver.FindElements(by).Count == 0) return new List<string>();
        return wait.Until(d =>
        {
            var ds = d.FindElements(by).Select(e => e.Text.Trim()).ToList();
            return ds.Count > 0 ? ds : null;
        })!;
    }

    /// <summary>
    /// Click RỒI KIỂM TRA hiệu ứng; nếu cú click bị "rơi" (không có hiệu ứng) thì click lại.
    /// Lý do: saucedemo là SPA — giữa lúc tìm và lúc click, React có thể thay node; trên máy CI
    /// ít CPU chạy nhiều Chrome song song thì hiện tượng này xảy ra thường xuyên.
    /// Lần thử cuối mới hạ xuống click bằng JavaScript (phao cứu sinh).
    /// </summary>
    protected void ClickChoDenKhi(By by, Func<IWebDriver, bool> hieuUng, int soLanThu = 3)
    {
        for (var lan = 1; lan <= soLanThu; lan++)
        {
            try
            {
                var e = TimCoTheClick(by);
                if (lan == soLanThu)
                {
                    Log.Info($"[CANH BAO] Click thật vào {by} không ăn -> chuyển sang click bằng JS.");
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", e);
                }
                else
                {
                    e.Click();
                }
            }
            catch (StaleElementReferenceException) { continue; }       // node bị thay -> thử lại
            catch (ElementNotInteractableException) { continue; }      // bị che / đang chạy hiệu ứng -> thử lại

            if (ChoHieuUng(hieuUng)) return;
        }

        throw new WebDriverTimeoutException(
            $"Đã click {soLanThu} lần vào {by} mà không thấy hiệu ứng mong đợi.");
    }

    /// <summary>Chờ ngắn (EffectTimeoutSeconds) xem cú click vừa rồi có tạo ra hiệu ứng hay không.</summary>
    protected bool ChoHieuUng(Func<IWebDriver, bool> hieuUng)
    {
        var w = new WebDriverWait(driver, thoiGianChoHieuUng);
        w.IgnoreExceptionTypes(typeof(NoSuchElementException),
                               typeof(StaleElementReferenceException));
        try   { return w.Until(hieuUng); }
        catch (WebDriverTimeoutException) { return false; }
    }

    /// <summary>
    /// Nhập chữ RỒI KIỂM TRA ô đã nhận đúng giá trị. React vẽ lại ô input có thể làm mất chữ,
    /// dẫn tới lỗi giả kiểu "First Name is required" dù test đã gõ tên.
    /// Chuỗi rỗng = để trống ô (dùng cho ca bỏ trống).
    /// </summary>
    protected void NhapChu(By by, string chu, int soLanThu = 3)
    {
        for (var lan = 1; lan <= soLanThu; lan++)
        {
            try
            {
                var o = TimCoTheClick(by);
                if (lan == soLanThu)
                {
                    Log.Info($"[CANH BAO] Gõ thật vào {by} không ăn -> chuyển sang gán bằng JS.");
                    ((IJavaScriptExecutor)driver).ExecuteScript(JsGanGiaTriKieuReact, o, chu);
                }
                else
                {
                    o.Clear();
                    if (chu.Length > 0) o.SendKeys(chu);
                }

                if ((o.GetDomProperty("value") ?? "") == chu) return;
            }
            catch (StaleElementReferenceException)
            {
                // node bị thay giữa lúc gõ -> thử lại
            }
        }

        throw new WebDriverException($"Không nhập được '{chu}' vào {by} sau {soLanThu} lần thử.");
    }

    /// <summary>
    /// Gán giá trị cho ô input của React: phải gọi setter gốc rồi bắn sự kiện input/change,
    /// gán thẳng element.value thì React ghi đè lại.
    /// </summary>
    private const string JsGanGiaTriKieuReact = """
        var o = arguments[0], v = arguments[1];
        var setter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
        setter.call(o, v);
        o.dispatchEvent(new Event('input',  { bubbles: true }));
        o.dispatchEvent(new Event('change', { bubbles: true }));
        """;
}
