# SafeVault Security Capstone

Secure ASP.NET Core application for the peer-graded Security and Authentication project.

## Rubric coverage
- Secure input validation and SQL injection prevention
- BCrypt authentication
- JWT authentication and role-based authorization (RBAC)
- SQL injection and XSS fixes
- Security tests
- Vulnerability/Copilot reflection

## Run
```powershell
$env:Jwt__Key="replace-with-a-long-random-secret-at-least-32-bytes"
dotnet restore
dotnet run --project src/SafeVault.Api
```

## Test
```powershell
dotnet test
```

See `SECURITY_SUMMARY.md` and `SUBMISSION_CHECKLIST.md`.
