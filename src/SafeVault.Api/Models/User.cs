namespace SafeVault.Api.Models;
public sealed class User { public int Id { get; init; } public string Username { get; init; } = string.Empty; public string Email { get; init; } = string.Empty; public string PasswordHash { get; init; } = string.Empty; public string Role { get; init; } = "user"; }
