using System.Net;
using System.Text.RegularExpressions;
namespace SafeVault.Api.Security;
public static class InputValidator
{
    private static readonly Regex UsernameRegex = new(@"^[A-Za-z0-9_.-]{3,32}$", RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    public static bool IsValidUsername(string? value) => !string.IsNullOrWhiteSpace(value) && UsernameRegex.IsMatch(value);
    public static bool IsValidEmail(string? value) => !string.IsNullOrWhiteSpace(value) && value.Length <= 254 && EmailRegex.IsMatch(value);
    public static bool IsStrongPassword(string? value) => !string.IsNullOrWhiteSpace(value) && value.Length >= 12 && value.Any(char.IsUpper) && value.Any(char.IsLower) && value.Any(char.IsDigit) && value.Any(ch => !char.IsLetterOrDigit(ch));
    public static string SanitizePlainText(string? value) => string.IsNullOrEmpty(value) ? string.Empty : WebUtility.HtmlEncode(value.Trim());
}
