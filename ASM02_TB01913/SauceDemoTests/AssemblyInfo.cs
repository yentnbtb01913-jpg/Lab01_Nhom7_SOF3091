using NUnit.Framework;

// Y6: các CLASS test chạy song song với nhau; các ca trong cùng một class chạy lần lượt.
// Mỗi ca có driver riêng (field instance trong BaseTest); Log, ReportRun, ConfigReader, DuLieuTest đều an toàn đa luồng.
[assembly: Parallelizable(ParallelScope.Fixtures)]

// Tối đa 4 luồng. Muốn chạy tuần tự để so sánh: dotnet test --settings tuantu.runsettings
[assembly: LevelOfParallelism(4)]
