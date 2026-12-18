using PersianFinance;

public class ParserTests
{
    [Theory]
    [InlineData("۱۲٬۳۴۵ تومان", "123,450")]
    [InlineData("١٢٣٤٥ ريال", "12,345")]
    [InlineData("12,345ریال", "12,345")]
    [InlineData("۰ تومان", "0")]
    public void NormalizesUnits(string text, string expected) =>
        Assert.Equal(expected, Assert.Single(PaymentParser.Parse(text).Entities).Value);

    [Fact]
    public void PreservesOriginalOffsetsAndLeadingZeros()
    {
        const string text = "📎 بانك ملي، کد پیگیری ۰۰۴۲";
        var fields = PaymentParser.Parse(text).Entities;
        Assert.Equal("ملی", fields[0].Value);
        Assert.Equal("0042", fields[1].Value);
        Assert.Equal("۰۰۴۲", text.Substring(fields[1].Start, fields[1].Length));
    }

    [Theory]
    [InlineData("عدد ۱۲۳۴")]
    [InlineData("۱۲,۳۴ تومان")]
    [InlineData("۱٫۵ تومان")]
    [InlineData("بانکداری")]
    public void IgnoresUnsupportedPatterns(string text) =>
        Assert.Empty(PaymentParser.Parse(text).Entities);

    [Fact]
    public void FlagsMultipleAmounts() =>
        Assert.True(PaymentParser.Parse("۱۰ تومان و ۲۰ ریال").Ambiguous);

    [Fact]
    public void CapsMessageLength() =>
        Assert.Throws<ArgumentException>(() => PaymentParser.Parse(new string('آ', 501)));
}
