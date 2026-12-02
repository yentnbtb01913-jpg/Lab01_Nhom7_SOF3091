using SauceDemoTests.Core;
using SauceDemoTests.Data;
using SauceDemoTests.Pages;

namespace SauceDemoTests.Tests;

/// <summary>
/// Y1 – Test đầu tiên: mở SauceDemo và kiểm tra tiêu đề trang.
/// Y5: tiêu đề mong đợi lấy từ Data/test_data.json.
/// </summary>
[TestFixture]
public class Y1_TieuDeTests : BaseTest
{
    [Test]
    public void MoSauceDemo_TieuDeLaSwagLabs()
    {
        string mongDoi = DuLieuTest.Chung.TieuDeTab;
        string tieuDe = new LoginPage(driver).TieuDeTab;
        TestContext.Out.WriteLine("Tiêu đề trang: " + tieuDe);

        Assert.That(tieuDe, Is.EqualTo(mongDoi),
            $"Tiêu đề phải là '{mongDoi}' nhưng thực tế là '{tieuDe}'.");
    }
}
