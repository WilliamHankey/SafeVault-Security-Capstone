# SafeVault Security Summary and Copilot Reflection

## Vulnerabilities identified
1. SQL injection risk from unsafe query construction.
2. XSS risk from untrusted form content.
3. Plaintext-password risk.
4. Missing authentication and authorization controls.
5. Weak token validation and secret-management risk.

## Fixes applied
- Parameterized SQL queries for every user-controlled database value.
- Allow-list validation for usernames and basic email validation.
- HTML encoding for untrusted plain-text content.
- BCrypt password hashing with a work factor of 12.
- JWT authentication with signature, issuer, audience and lifetime validation.
- RBAC through an `AdminOnly` policy.
- Environment-variable guidance for the JWT signing key.
- Automated tests for SQL injection, XSS and validation behavior.

## How Microsoft Copilot assisted
Copilot was used to propose validation logic, parameterized-query patterns, BCrypt authentication, JWT middleware configuration, RBAC policies, and security-focused tests. Its suggestions were reviewed before inclusion rather than accepted automatically.

## What I learned
AI coding assistants accelerate secure-code scaffolding and test generation, but security-sensitive code still requires manual verification. A small mistake in SQL construction, output encoding, token validation, or secret handling can undermine the rest of the application.
