using Microsoft.Extensions.Configuration;

namespace SauceDemoTests.Config;

/// <summary>Y5 – Lớp đọc cấu hình: Config/appsettings.json, có thể ghi đè bằng biến môi trường TEST_*.</summary>
public static class ConfigReader
{
    // Lazy: đọc file 1 lần cho cả lượt chạy, an toàn khi nhiều luồng gọi cùng lúc (chạy song song ở Y6).
    private static readonly Lazy<TestConfig> Cache = new(DocVaKiemTra, isThreadSafe: true);

    public static TestConfig Load() => Cache.Value;

    private static TestConfig DocVaKiemTra()
    {
        // AppContext.BaseDirectory = bin/Debug/net10.0/ — đúng cho Test Explorer, dotnet test và GitHub Actions.
        var cfg = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(Path.Combine("Config", "appsettings.json"), optional: false)
            // Ghi đè không cần sửa file, ví dụ trên CI:  TEST_Headless=true dotnet test
            .AddEnvironmentVariables("TEST_")
            .Build()
            .Get<TestConfig>()
            ?? throw new InvalidDataException(
                "Không đọc được Config/appsettings.json — kiểm tra CopyToOutputDirectory.");

        Validate(cfg);
        return cfg;
    }

    /// <summary>Kiểm tra cấu hình trước khi tạo trình duyệt, báo lỗi rõ ràng.</summary>
    public static void Validate(TestConfig cfg)
    {
        if (!Uri.TryCreate(cfg.BaseUrl, UriKind.Absolute, out _))
            throw new InvalidDataException($"BaseUrl không hợp lệ: '{cfg.BaseUrl}'.");
        if (string.IsNullOrWhiteSpace(cfg.Browser))
            throw new InvalidDataException("Browser trong appsettings.json không được rỗng.");
        if (cfg.TimeoutSeconds is < 1 or > 120)
            throw new InvalidDataException("TimeoutSeconds phải trong khoảng 1–120.");
        if (cfg.WindowWidth < 640 || cfg.WindowHeight < 480)
            throw new InvalidDataException("WindowWidth/WindowHeight quá nhỏ.");
    }
}
