using System.Text;
using barcodrod.io.Core;

namespace barcodrod.io.Inventory.Tests;

public class VCardPayloadTests
{
    [Theory]
    [InlineData("\r")]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void PastedVCardUsesCrlfForEveryLine(string separator)
    {
        var input = string.Join(separator, "BEGIN:VCARD", "VERSION:3.0", "N:Smith;Jane", "FN:Jane Smith", "END:VCARD");
        Assert.Equal("BEGIN:VCARD\r\nVERSION:3.0\r\nN:Smith;Jane\r\nFN:Jane Smith\r\nEND:VCARD\r\n", VCardPayload.NormalizeQrText(input));
    }

    [Theory]
    [InlineData("first\rsecond")]
    [InlineData("https://example.test/")]
    [InlineData("BEGIN:VCARD\rThis is incomplete")]
    public void OtherQrDataIsPreserved(string text) => Assert.Equal(text, VCardPayload.NormalizeQrText(text));

    [Fact]
    public void BuilderOmitsEmptyFieldsAndEscapesStructuredValues()
    {
        var payload = VCardPayload.Create("Zoë", "A;B", "", "", "zoe@example.test", "1, Main\r\nUnit 2", " ", "", "");
        Assert.Equal(
            "BEGIN:VCARD\r\nVERSION:3.0\r\nN:A\\;B;Zoë;;;\r\nFN:Zoë A\\;B\r\nEMAIL;TYPE=INTERNET:zoe@example.test\r\n" +
            "ADR;TYPE=WORK:;;1\\, Main\\nUnit 2;;;;\r\nEND:VCARD\r\n", payload);
        Assert.Equal(payload, VCardPayload.NormalizeQrText(payload));
    }

    [Fact]
    public void LongUnicodeFieldsFoldWithoutSplittingUtf8Characters()
    {
        var company = string.Concat(Enumerable.Repeat("é🙂", 26));
        var payload = VCardPayload.Create("Jane", "Smith", "", "", "", "", company, "", "");
        Assert.All(payload.Split("\r\n"), line => Assert.InRange(Encoding.UTF8.GetByteCount(line), 0, 75));
        Assert.Contains($"\r\nORG:{company}\r\n", payload.Replace("\r\n ", ""));
    }
}
