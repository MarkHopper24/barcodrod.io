using System.Text;

namespace barcodrod.io.Core;

public static class VCardPayload
{
    public static string NormalizeQrText(string text)
    {
        var candidate = text.Trim().TrimStart('\uFEFF');
        var lines = candidate.ReplaceLineEndings("\r\n").Split("\r\n");
        if (lines.Length < 2 ||
            !lines[0].Equals("BEGIN:VCARD", StringComparison.OrdinalIgnoreCase) ||
            !lines[^1].Equals("END:VCARD", StringComparison.OrdinalIgnoreCase))
        {
            return text;
        }

        return string.Join("\r\n", lines) + "\r\n";
    }

    public static string Create(string firstName, string lastName, string phone, string cell,
        string email, string address, string company, string title, string website)
    {
        var name = string.Join(" ", new[] { firstName.Trim(), lastName.Trim() }.Where(part => part.Length > 0));
        var lines = new List<string>
        {
            "BEGIN:VCARD",
            "VERSION:3.0",
            $"N:{Escape(lastName)};{Escape(firstName)};;;",
            $"FN:{Escape(name)}"
        };
        Add("TEL;TYPE=WORK,VOICE", phone);
        Add("TEL;TYPE=CELL", cell);
        Add("EMAIL;TYPE=INTERNET", email);
        if (!string.IsNullOrWhiteSpace(address)) lines.Add($"ADR;TYPE=WORK:;;{Escape(address)};;;;");
        Add("ORG", company);
        Add("TITLE", title);
        Add("URL", website);
        lines.Add("END:VCARD");
        return string.Join("\r\n", lines.Select(Fold)) + "\r\n";

        void Add(string key, string value)
        {
            if (!string.IsNullOrWhiteSpace(value)) lines.Add($"{key}:{Escape(value)}");
        }
    }

    private static string Escape(string text) => text.Trim()
        .Replace("\\", "\\\\")
        .Replace(";", "\\;")
        .Replace(",", "\\,")
        .ReplaceLineEndings("\\n");

    private static string Fold(string line)
    {
        if (Encoding.UTF8.GetByteCount(line) <= 75) return line;
        var output = new StringBuilder();
        var bytes = 0;
        foreach (var rune in line.EnumerateRunes())
        {
            if (bytes + rune.Utf8SequenceLength > 75)
            {
                output.Append("\r\n ");
                bytes = 1;
            }
            output.Append(rune.ToString());
            bytes += rune.Utf8SequenceLength;
        }
        return output.ToString();
    }
}
