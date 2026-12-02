using SauceDemoTests.Utilities;

namespace SauceDemoTests;

/// <summary>
/// SetUpFixture ở namespace gốc SauceDemoTests: áp dụng cho mọi test trong dự án.
/// Mở file nhật ký khi bắt đầu lượt chạy, xuất TestReport (HTML/Excel/PDF) khi lượt chạy kết thúc.
/// NUnit gọi OneTimeTearDown cả khi Run All lẫn Run Selected trong Test Explorer.
/// </summary>
[SetUpFixture]
public sealed class VongDoiLuotChay
{
    [OneTimeSetUp]
    public void BatDauLuotChay()
    {
        ReportRun.Start();
        Log.Begin(ReportRun.StartedAt);
    }

    [OneTimeTearDown]
    public void KetThucLuotChay()
    {
        var ketQua = ReportRun.Completed();
        if (ketQua.Count == 0)
        {
            TestContext.Progress.WriteLine("Không có ca nào hoàn thành: không tạo báo cáo giả.");
            return;
        }

        // Lỗi xuất báo cáo KHÔNG được làm đổi kết quả các ca test đã chạy.
        try
        {
            ReportExporter.Write(ketQua, ReportRun.StartedAt);
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine("LỖI XUẤT TESTREPORT: " + ex.Message);
        }
    }
}
