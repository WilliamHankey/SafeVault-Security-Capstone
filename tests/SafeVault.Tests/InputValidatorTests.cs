using SafeVault.Api.Security; using Xunit;
namespace SafeVault.Tests;
public class InputValidatorTests{
[Theory][InlineData("admin' OR 1=1 --")][InlineData("<script>alert(1)</script>")][InlineData("a b")] public void UsernameValidation_RejectsBadInput(string v)=>Assert.False(InputValidator.IsValidUsername(v));
[Fact] public void SanitizePlainText_EncodesXss(){ var r=InputValidator.SanitizePlainText("<script>alert('x')</script>"); Assert.DoesNotContain("<script>",r,StringComparison.OrdinalIgnoreCase); Assert.Contains("&lt;script&gt;",r,StringComparison.OrdinalIgnoreCase); }
[Theory][InlineData("Str0ng!Password")][InlineData("Another#Secure1")] public void StrongPassword_Accepts(string p)=>Assert.True(InputValidator.IsStrongPassword(p));
}
