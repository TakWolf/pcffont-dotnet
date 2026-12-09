using PcfSpec.Tests.TestUtils;

namespace PcfSpec.Tests;

public class ConformanceTests
{
    [Theory]
    [MemberData(nameof(CommonData.TestFontFiles), MemberType = typeof(CommonData))]
    public void TestLoadSave(string fontDir, string fontFileName)
    {
        var loadPath = Path.Combine("assets", fontDir, fontFileName);
        var savePath = Path.Combine(PathUtil.CreateTempDir(), fontFileName);
        var font = PcfFont.Load(loadPath);
        font.Save(savePath);
        Assert.Equal(File.ReadAllBytes(loadPath), File.ReadAllBytes(savePath));
    }

    [Theory]
    [MemberData(nameof(CommonData.TestFontFiles), MemberType = typeof(CommonData))]
    public void TestParseDump(string fontDir, string fontFileName)
    {
        var data = File.ReadAllBytes(Path.Combine("assets", fontDir, fontFileName));
        var font = PcfFont.Parse(data);
        Assert.Equal(data, font.DumpToBytes());
    }
}
