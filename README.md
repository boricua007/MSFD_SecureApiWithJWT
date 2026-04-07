# MSFD Secure API with JWT

.NET 9.0 ASP.NET Core Web API Application demonstrating modern authentication and authorization using JSON Web Tokens (JWT) for the Microsoft Full Stack Developer certification.

## ⚠️ Security Disclaimer

> **This project is for educational and lab purposes only.**  
> The credentials, JWT secret key, and tokens shown throughout this project are **hardcoded demo values** and should **never** be used in a production environment.  
>
> For production applications:
> - Store secrets using [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) or environment variables
> - Replace hardcoded credentials with a real user store (e.g., ASP.NET Core Identity)
> - Rotate JWT signing keys regularly and never commit them to source control

## Quick Start

```bash
dotnet run
```

## Features

✅ JWT Authentication - Token-based authentication using JSON Web Tokens  
✅ Role-Based Authorization - Granular access control with user roles (Admin, User)  
✅ Secure API Endpoints - Protected routes requiring valid JWT tokens  
✅ Token Generation Service - Centralized token creation and management  
✅ Configuration Management - JWT settings (key, issuer, audience, duration)  
✅ Custom Controllers - Authentication and secure endpoints  

Tech Stack: .NET 9.0 • C# • ASP.NET Core • JWT (JSON Web Tokens) • Microsoft.IdentityModel.Tokens

## API Integration Patterns

| Pattern | Implementation | Technology | Benefit |
|---------|----------------|----------|---------|
| JWT Authentication | Token validation on every request | JwtBearer middleware | Stateless, scalable authentication |
| Role-Based Access Control | [Authorize(Roles = "Admin")] | Authorization attributes | Fine-grained permission management |
| Secure Key Management | appsettings.json configuration | IConfiguration | Centralized token settings |
| Service Dependency Injection | TokenService singleton | ASP.NET Core DI | Reusable, testable token generation |

## Usage Examples

### Login and Get JWT Token

```csharp
// POST /api/auth/login
{
  "username": "admin",
  "password": "admin123"
}

// Response
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." // JWT token (truncated for display)
}
```

### Access Protected Endpoint with Token

```csharp
// GET /values/admin
// Header: Authorization: Bearer {token}

// Response (200 OK if user has Admin role)
"This is Admin data"

// Response (403 Forbidden if user lacks Admin role)
// Unauthorized exception if token is invalid or missing
```

### Generate JWT Token Service

```csharp
public class TokenService
{
    public string GenerateToken(string username, string role)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"])),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

## Sample Output

```
Login Response:
HTTP/1.1 200 OK
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}

Protected Endpoint (Admin):
HTTP/1.1 200 OK
"This is Admin data"

Protected Endpoint (User attempting Admin):
HTTP/1.1 403 Forbidden
```

## Data Model

```csharp
public class LoginRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}

public class JwtSettings
{
    public string Key { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public int DurationInMinutes { get; set; }
}
```

## Code Structure Demonstrated

```csharp
// JWT configuration in Program.cs
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"]
    };
});

// Middleware pipeline
app.UseAuthentication();
app.UseAuthorization();

// Protected endpoint with role requirement
[Authorize(Roles = "Admin")]
[HttpGet("admin")]
public IActionResult GetAdminData()
{
    return Ok("This is Admin data");
}
```

## Learning Objectives

• JWT Authentication: Understanding token-based authentication mechanisms  
• Role-Based Authorization: Implementing fine-grained access control  
• Authentication Pipeline: Configuring JWT middleware in ASP.NET Core  
• Secure Endpoints: Protecting API routes with authorization attributes  
• Token Management: Creating and validating JWT tokens  
• MSFD Certification: Demonstrates back-end development competencies for Microsoft Full Stack Developer track  

## Project Structure

```
MSFD_SecureApiWithJwt/
├── Program.cs                      # Application entry point with JWT configuration
├── appsettings.json                # JWT settings (key, issuer, audience, duration)
├── Services/
│   └── TokenService.cs             # JWT token generation service
├── Controllers/
│   ├── AuthController.cs           # Login endpoint and token generation
│   ├── SecureController.cs         # Protected endpoint example
│   └── ValuesController.cs         # Role-based access control examples
├── Properties/
│   └── launchSettings.json         # Application launch configuration
├── MSFD_SecureApiWithJwt.csproj    # Project configuration
├── MSFD_SecureApiWithJwt.sln       # Solution file
├── requests.http                   # HTTP test requests (REST Client)
└── README.md                       # This file
```

## Development Workflow

1. Start the Application: `dotnet run`
2. Test Endpoints:
   - POST /api/auth/login with credentials to get JWT token
   - GET /values/admin with Admin token (should return 200)
   - GET /values/admin with User token (should return 403)
   - GET /values/user with User token (should return 200)
3. Study Implementation:
   - Examine JWT configuration in Program.cs
   - Review token generation in TokenService.cs
   - Understand authorization attributes in Controllers

## Getting Started

1. Clone or download the project
2. Navigate to project directory: `cd MSFD_SecureApiWithJwt`
3. Restore dependencies: `dotnet restore`
4. Build the application: `dotnet build`
5. Add JWT settings to appsettings.json:
   ```json
   {
     "JwtSettings": {
       "Key": "SuperSecretKeyForJwtTokenAuthorization123456789",
       "Issuer": "SecureApi",
       "Audience": "SecureApiUsers",
       "DurationInMinutes": 60
     }
   }
   ```
6. Run the application: `dotnet run`
7. Open browser: `http://localhost:5049`
8. Test endpoints using:
   - REST Client VSCode extension (requests.http file)
   - Postman
   - curl commands

## Key Concepts Demonstrated

• Authentication vs Authorization: Distinguishing between identity verification and permission granting  
• Token-Based Security: Using JWT for stateless authentication across distributed systems  
• Role-Based Access Control (RBAC): Enforcing permissions based on user roles  
• Cryptographic Signing: Securing tokens with HMAC-SHA256 signatures  
• Middleware Pipeline: Integrating authentication and authorization middleware  
• Dependency Injection: Configuring services for token generation and validation  

## API Endpoints Used

| Method | Endpoint | Purpose | Requires Auth | Role |
|--------|----------|---------|---------------|------|
| POST | /api/auth/login | Get JWT token | No | N/A |
| GET | /api/secure | Access secure endpoint | Yes | Any |
| GET | /values/admin | Admin-only data | Yes | Admin |
| GET | /values/user | User-level data | Yes | User |

## Testing Credentials

| Username | Password | Role |
|----------|----------|------|
| admin | admin123 | Admin |
| user | user123 | User |

## Dependencies

• Microsoft.AspNetCore.Authentication.JwtBearer (9.0.0) - JWT authentication middleware  
• Microsoft.IdentityModel.Tokens (8.0.0) - Token validation and security key handling  
• System.IdentityModel.Tokens.Jwt (8.0.0) - JWT token creation and parsing  

## About

.NET 9.0 ASP.NET Core Web API Application built for the Microsoft Front-End Development course as part of the Full-Stack Certification track. This application demonstrates modern authentication and authorization patterns, JWT token generation, and role-based access control - essential skills for full-stack developers building secure APIs for the Microsoft Full-Stack Developer Certification track.

## Author

Daisy Viruet-Allen (boricua007)  
GitHub: [https://github.com/boricua007](https://github.com/boricua007)

This project is part of the Microsoft Full Stack Developer certification coursework.
