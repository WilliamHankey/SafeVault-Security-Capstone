using Microsoft.Extensions.Configuration; using SafeVault.Api.Data; using Xunit;
namespace SafeVault.Tests;
public class DatabaseSecurityTests{
[Fact] public async Task ParameterizedLookup_BlocksSqlInjection(){ var path=Path.Combine(Path.GetTempPath(),$"safevault-{Guid.NewGuid():N}.db"); var cfg=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{{"ConnectionStrings:SafeVault",$"Data Source={path}"}}).Build(); var db=new Database(cfg); await db.InitializeAsync(); await db.CreateUserAsync("alice","alice@example.com",BCrypt.Net.BCrypt.HashPassword("Valid#Password123"),"user"); var result=await db.FindUserByUsernameAsync("alice' OR 1=1 --"); Assert.Null(result); if(File.Exists(path)) File.Delete(path); }
}
