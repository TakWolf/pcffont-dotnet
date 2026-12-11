namespace PcfSpec.Tests;

public class PcfPropertyValueTests
{
    [Fact]
    public void TestIntegerValueAccess()
    {
        var value = new PcfPropertyValue(42);
        Assert.True(value.IsInt);
        Assert.False(value.IsString);
        Assert.Equal(42, value.AsInt());
        Assert.Throws<InvalidOperationException>(value.AsString);
    }

    [Fact]
    public void TestStringValueAccess()
    {
        var value = new PcfPropertyValue("hello");
        Assert.True(value.IsString);
        Assert.False(value.IsInt);
        Assert.Equal("hello", value.AsString());
        Assert.Throws<InvalidOperationException>(() => value.AsInt());
    }

    [Fact]
    public void TestRejectNullStringValue()
    {
        Assert.Throws<ArgumentNullException>(() => new PcfPropertyValue(null!));
    }

    [Fact]
    public void TestDefaultValueIsIntegerZero()
    {
        PcfPropertyValue value = default;
        Assert.True(value.IsInt);
        Assert.Equal(0, value.AsInt());
    }

    [Fact]
    public void TestDeconstructIntegerValue()
    {
        var value = new PcfPropertyValue(42);
        var (intValue, stringValue) = value;
        Assert.Equal(42, intValue);
        Assert.Null(stringValue);
    }

    [Fact]
    public void TestDeconstructStringValue()
    {
        var value = new PcfPropertyValue("hello");
        var (intValue, stringValue) = value;
        Assert.Equal("hello", stringValue);
        Assert.Null(intValue);
    }

    [Fact]
    public void TestImplicitConversionFromInteger()
    {
        PcfPropertyValue value = 42;
        Assert.True(value.IsInt);
        Assert.Equal(42, value.AsInt());
    }

    [Fact]
    public void TestImplicitConversionFromString()
    {
        PcfPropertyValue value = "hello";
        Assert.True(value.IsString);
        Assert.Equal("hello", value.AsString());
    }

    [Fact]
    public void TestExplicitConversionToInteger()
    {
        var value = (int)new PcfPropertyValue(42);
        Assert.Equal(42, value);
    }

    [Fact]
    public void TestExplicitConversionToString()
    {
        var value = (string)new PcfPropertyValue("hello");
        Assert.Equal("hello", value);
    }

    [Fact]
    public void TestExplicitConversionRejectsWrongValueType()
    {
        Assert.Throws<InvalidOperationException>(() => (string)new PcfPropertyValue(42));
        Assert.Throws<InvalidOperationException>(() => (int)new PcfPropertyValue("hello"));
    }

    [Fact]
    public void TestEqualIntegersCompareEqual()
    {
        var a = new PcfPropertyValue(42);
        var b = new PcfPropertyValue(42);
        Assert.True(a.Equals(b));
        Assert.True(a.Equals((object)b));
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void TestDifferentIntegersCompareUnequal()
    {
        var a = new PcfPropertyValue(1);
        var b = new PcfPropertyValue(42);
        Assert.False(a.Equals(b));
        Assert.False(a.Equals((object)b));
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void TestEqualStringsCompareEqual()
    {
        var a = new PcfPropertyValue("hello");
        var b = new PcfPropertyValue("hello");
        Assert.True(a.Equals(b));
        Assert.True(a.Equals((object)b));
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void TestDifferentStringsCompareUnequal()
    {
        var a = new PcfPropertyValue("hello");
        var b = new PcfPropertyValue("world");
        Assert.False(a.Equals(b));
        Assert.False(a.Equals((object)b));
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void TestIntegerComparesUnequalToString()
    {
        var a = new PcfPropertyValue(42);
        var b = new PcfPropertyValue("hello");
        Assert.False(a.Equals(b));
        Assert.False(a.Equals((object)b));
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void TestStringComparesUnequalToInteger()
    {
        var a = new PcfPropertyValue("hello");
        var b = new PcfPropertyValue(42);
        Assert.False(a.Equals(b));
        Assert.False(a.Equals((object)b));
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void TestEqualIntegersHaveEqualHashCodes()
    {
        var a = new PcfPropertyValue(42);
        var b = new PcfPropertyValue(42);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void TestEqualStringsHaveEqualHashCodes()
    {
        var a = new PcfPropertyValue("hello");
        var b = new PcfPropertyValue("hello");
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void TestIntegerAndStringHashCodesDiffer()
    {
        var a = new PcfPropertyValue(42);
        var b = new PcfPropertyValue("hello");
        Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void TestIntegerStringRepresentation()
    {
        var value = new PcfPropertyValue(42);
        Assert.Equal("42", value.ToString());
    }

    [Fact]
    public void TestStringValueRepresentation()
    {
        var value = new PcfPropertyValue("hello");
        Assert.Equal("hello", value.ToString());
    }
}
