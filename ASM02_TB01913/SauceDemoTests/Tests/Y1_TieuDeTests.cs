using SauceDemoTests.Core;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y1 – Test đầu tiên: mở SauceDemo và kiểm tra tiêu đề trang.
/// Mở/đóng Chrome, chụp ảnh, ghi log do BaseTest lo; đọc tiêu đề qua Page Object.
/// </summary>
[TestFixture]
public class Y1_TieuDeTests : BaseTest
{
    private const string TieuDeMongDoi = "Swag Labs";

    [Test]
    public void MoSauceDemo_TieuDeLaSwagLabs()
    {
        string tieuDe = new LoginPage(driver).TieuDeTab;
        TestContext.Out.WriteLine("Tiêu đề trang: " + tieuDe);

        Assert.That(tieuDe, Is.EqualTo(TieuDeMongDoi),
            $"Tiêu đề phải là '{TieuDeMongDoi}' nhưng thực tế là '{tieuDe}'.");
    }
}
