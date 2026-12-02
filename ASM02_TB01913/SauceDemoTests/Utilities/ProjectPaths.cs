namespace SauceDemoTests.Utilities;

/// <summary>Xác định thư mục gốc ASM02_TB01913 (nơi có file .slnx và thư mục SauceDemoTests/).</summary>
public static class ProjectPaths
{
    private static readonly Lazy<string> Goc = new(TimGoc, isThreadSafe: true);

    /// <summary>
    /// Đi ngược từ bin/Debug/net10.0 lên tới thư mục có *.slnx + SauceDemoTests/.
    /// Không dựa vào DeBai.pdf, để chạy được cả trên máy ảo GitHub Actions.
    /// </summary>
    public static string LabRoot() => Goc.Value;

    private static string TimGoc()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
        {
            if (Directory.Exists(Path.Combine(d.FullName, "SauceDemoTests")) &&
                d.GetFiles("*.slnx").Length > 0)
                return d.FullName;
        }
        // Không tìm thấy (ví dụ chỉ copy thư mục bin): ghi kết quả cạnh file dll.
        return AppContext.BaseDirectory;
    }

    /// <summary>Tạo (nếu chưa có) thư mục kết quả screenshots/ hoặc TestReport/ trong gốc ASM02_TB01913.</summary>
    public static string EnsureOutputDirectory(string tenThuMuc)
    {
        if (tenThuMuc != "screenshots" && tenThuMuc != "TestReport")
            throw new ArgumentException("Thư mục kết quả không hợp lệ.", nameof(tenThuMuc));

        var path = Path.Combine(LabRoot(), tenThuMuc);
        // Phòng trường hợp có FILE 0 byte trùng tên thư mục: chỉ xóa file RỖNG.
        if (File.Exists(path))
        {
            if (new FileInfo(path).Length == 0) File.Delete(path);
            else throw new IOException($"Đang có một FILE tên '{path}', không thể tạo thư mục.");
        }
        Directory.CreateDirectory(path);
        return path;
    }
}
