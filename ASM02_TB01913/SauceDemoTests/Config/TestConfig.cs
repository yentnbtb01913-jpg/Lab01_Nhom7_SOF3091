namespace SauceDemoTests.Config;

/// <summary>Ánh xạ với Config/appsettings.json. Tên thuộc tính PHẢI khớp tên khóa JSON.</summary>
public sealed class TestConfig
{
    public string BaseUrl        { get; set; } = "";
    public string Browser        { get; set; } = "chrome";
    public int    TimeoutSeconds { get; set; } = 10;
    public bool   Headless       { get; set; }
    public int    WindowWidth    { get; set; } = 1920;
    public int    WindowHeight   { get; set; } = 1080;
}
