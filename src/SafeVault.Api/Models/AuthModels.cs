namespace SafeVault.Api.Models;
public sealed record RegisterRequest(string Username, string Email, string Password);
public sealed record LoginRequest(string Username, string Password);
public sealed record VaultRecordRequest(string Title, string Content);
