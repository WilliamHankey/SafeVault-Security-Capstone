using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SafeVault.Api.Models;
namespace SafeVault.Api.Security;
public sealed class JwtService
{
    private readonly IConfiguration _c; public JwtService(IConfiguration c)=>_c=c;
    public string CreateToken(User user){ var key=_c["Jwt:Key"]??throw new InvalidOperationException("JWT key missing"); var issuer=_c["Jwt:Issuer"]??"SafeVault"; var audience=_c["Jwt:Audience"]??"SafeVaultClient"; var claims=new[]{new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),new Claim(ClaimTypes.Name,user.Username),new Claim(ClaimTypes.Role,user.Role)}; var creds=new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256); var token=new JwtSecurityToken(issuer,audience,claims,expires:DateTime.UtcNow.AddMinutes(30),signingCredentials:creds); return new JwtSecurityTokenHandler().WriteToken(token); }
}
