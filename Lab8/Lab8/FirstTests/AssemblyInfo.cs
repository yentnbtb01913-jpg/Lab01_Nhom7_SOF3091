using NUnit.Framework;

// Bài 6: các CLASS test chạy song song với nhau; các ca trong cùng một class chạy lần lượt.
// Mỗi ca có driver riêng (field instance trong BaseTest), không dùng chung trạng thái static.
[assembly: Parallelizable(ParallelScope.Fixtures)]

// Tối đa 4 luồng ở máy cá nhân. Trên CI dùng ci.runsettings để hạ xuống 2 luồng.
[assembly: LevelOfParallelism(4)]
