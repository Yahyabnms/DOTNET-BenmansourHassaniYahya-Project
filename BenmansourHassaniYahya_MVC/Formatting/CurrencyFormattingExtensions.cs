using System.Globalization;

namespace BenmansourHassaniYahya_MVC.Formatting;

public static class CurrencyFormattingExtensions
{
    private static readonly CultureInfo MoroccanCulture = CultureInfo.GetCultureInfo("fr-MA");

    public static string ToMad(this decimal amount) =>
        amount.ToString("N2", MoroccanCulture) + " MAD";
}
