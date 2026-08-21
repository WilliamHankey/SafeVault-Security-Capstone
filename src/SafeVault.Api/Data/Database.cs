using Microsoft.Data.Sqlite;
using SafeVault.Api.Models;
namespace SafeVault.Api.Data;
public sealed class Database
{
    private readonly string _cs;
    public Database(IConfiguration c) => _cs = c.GetConnectionString("SafeVault") ?? "Data Source=safevault.db";
    public async Task InitializeAsync(){ await using var cn=new SqliteConnection(_cs); await cn.OpenAsync(); var cmd=cn.CreateCommand(); cmd.CommandText="""
CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT NOT NULL UNIQUE, Email TEXT NOT NULL UNIQUE, PasswordHash TEXT NOT NULL, Role TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS VaultRecords (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT NOT NULL, Content TEXT NOT NULL, OwnerUserId INTEGER NOT NULL, FOREIGN KEY (OwnerUserId) REFERENCES Users(Id));
"""; await cmd.ExecuteNonQueryAsync(); }
    public async Task<User?> FindUserByUsernameAsync(string username){ await using var cn=new SqliteConnection(_cs); await cn.OpenAsync(); var cmd=cn.CreateCommand(); cmd.CommandText="SELECT Id,Username,Email,PasswordHash,Role FROM Users WHERE Username=$username LIMIT 1"; cmd.Parameters.AddWithValue("$username",username); await using var r=await cmd.ExecuteReaderAsync(); if(!await r.ReadAsync()) return null; return new User{Id=r.GetInt32(0),Username=r.GetString(1),Email=r.GetString(2),PasswordHash=r.GetString(3),Role=r.GetString(4)}; }
    public async Task<int> CreateUserAsync(string u,string e,string h,string role){ await using var cn=new SqliteConnection(_cs); await cn.OpenAsync(); var cmd=cn.CreateCommand(); cmd.CommandText="INSERT INTO Users(Username,Email,PasswordHash,Role) VALUES($u,$e,$h,$r); SELECT last_insert_rowid();"; cmd.Parameters.AddWithValue("$u",u);cmd.Parameters.AddWithValue("$e",e);cmd.Parameters.AddWithValue("$h",h);cmd.Parameters.AddWithValue("$r",role); return Convert.ToInt32(await cmd.ExecuteScalarAsync()); }
    public async Task<int> CreateRecordAsync(string title,string content,int owner){ await using var cn=new SqliteConnection(_cs); await cn.OpenAsync(); var cmd=cn.CreateCommand(); cmd.CommandText="INSERT INTO VaultRecords(Title,Content,OwnerUserId) VALUES($t,$c,$o); SELECT last_insert_rowid();"; cmd.Parameters.AddWithValue("$t",title);cmd.Parameters.AddWithValue("$c",content);cmd.Parameters.AddWithValue("$o",owner); return Convert.ToInt32(await cmd.ExecuteScalarAsync()); }
}
