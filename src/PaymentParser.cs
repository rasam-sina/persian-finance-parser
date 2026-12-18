using System.Globalization;
using System.Text.RegularExpressions;

namespace PersianFinance;

public record Message(string Text);
public record Entity(string Kind, string Value, int Start, int Length);
public record Extraction(Entity[] Entities, bool Ambiguous);

public static class PaymentParser
{
    // One UTF-16 code unit in, one out. Browser selections stay aligned.
    private static char Normalize(char c) => c switch
    {
        >= '۰' and <= '۹' => (char)('0' + c - '۰'),
        >= '٠' and <= '٩' => (char)('0' + c - '٠'),
        'ي' or 'ى' => 'ی',
        'ك' => 'ک',
        '٬' => ',',
        '\u200C' => ' ',
        _ => c
    };

    private static readonly Regex Amount = Pattern(
        @"(?<![\d.,٫،+\-])(?<n>[0-9]{1,3}(?:,[0-9]{3})+|[0-9]+)\s*(?<unit>تومان|ریال)(?!\p{L})");
    private static readonly Regex Reference = Pattern(
        @"(?:کد\s*پیگیری|شناسه\s*پرداخت|شماره\s*مرجع)\s*[:：]?\s*(?<id>[0-9]{3,18})(?!\d)");
    private static readonly Regex Bank = Pattern(
        @"(?<!\p{L})بانک\s+(?<name>نمونه|آزمایشی|ملت|ملی|سامان|تجارت|صادرات|پاسارگاد)(?!\p{L})");

    private static Regex Pattern(string expression) =>
        new(expression, RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));

    public static Extraction Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length > 500)
            throw new ArgumentException("Enter a message between 1 and 500 characters.");
        var normalized = new string(text.Select(Normalize).ToArray());
        var entities = new List<Entity>();
        foreach (Match match in Amount.Matches(normalized))
        {
            var n = match.Groups["n"].Value.Replace(",", "");
            if (n.Length > 18) continue;
            var value = decimal.Parse(n, CultureInfo.InvariantCulture);
            if (match.Groups["unit"].Value == "تومان") value *= 10;
            entities.Add(new("Amount · IRR", value.ToString("N0", CultureInfo.InvariantCulture),
                match.Index, match.Length));
        }
        foreach (Match match in Reference.Matches(normalized))
        {
            var id = match.Groups["id"];
            entities.Add(new("Reference", id.Value, id.Index, id.Length));
        }
        foreach (Match match in Bank.Matches(normalized))
            entities.Add(new("Bank", match.Groups["name"].Value, match.Index, match.Length));

        return new(entities.OrderBy(x => x.Start).ToArray(),
            entities.GroupBy(x => x.Kind).Any(group => group.Count() > 1));
    }
}
