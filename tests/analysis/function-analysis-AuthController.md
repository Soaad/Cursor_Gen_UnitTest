# Function Analysis: AuthController.cs

**File:** `MedicalRecords/API/Controllers/AuthController.cs`  
**Date:** October 28, 2025  
**Total Functions Found:** 2 (1 constructor, 1 action method)

## Summary

The `AuthController` class is an ASP.NET Core API controller responsible for JWT token generation and authentication. It provides a simple token endpoint that validates user credentials and returns a JWT bearer token. Currently uses hardcoded credentials (admin/password) which is suitable for development but should be replaced with proper user validation in production. The controller is not protected by authorization, allowing public access to the token endpoint.

## Function Inventory

### Constructor
- Total: 1
- Complexity: Simple

### API Action Methods
- Total: 1
- Complexity: Moderate

## Detailed Function Analysis

### 1. AuthController (Constructor)

**Type:** Constructor  
**Location:** Lines 16-19  
**Export:** Public  
**Complexity:** Simple

#### Signature
```csharp
public AuthController(IConfiguration config)
```

#### Parameters
- `config: IConfiguration` - Configuration object for JWT settings

#### Returns
- **Type:** N/A (Constructor)
- **Description:** Initializes controller with configuration

#### Dependencies
- **External:** `IConfiguration`
- **Internal:** None
- **Side Effects:** None (dependency injection only)

#### Testing Scenarios
1. **Happy Path:** 
   - Configuration injected correctly
2. **Error Cases:**
   - Null configuration

#### Mock Requirements
- Mock `IConfiguration` with JWT settings

---

### 2. GenerateToken

**Type:** HTTP POST Action Method  
**Location:** Lines 21-44  
**Export:** Public (API endpoint: POST /api/auth/token)  
**Complexity:** Moderate

#### Signature
```csharp
[HttpPost("token")]
public IActionResult GenerateToken([FromBody] UserLogin request)
```

#### Parameters
- `request: UserLogin` - Login credentials containing Username and Password

#### Returns
- **Type:** `IActionResult`
- **Description:** 200 OK with JWT token, or 401 Unauthorized

#### Dependencies
- **External:** 
  - `JwtSecurityToken` (System.IdentityModel.Tokens.Jwt)
  - `JwtSecurityTokenHandler`
  - `SymmetricSecurityKey`
  - `SigningCredentials`
  - `Claim`, `ClaimTypes`
  - `SecurityAlgorithms`
- **Internal:** `_config`
- **Side Effects:** 
  - Generates JWT token with 1 hour expiration
  - Returns HTTP response

#### Testing Scenarios
1. **Happy Path:** 
   - Valid credentials (admin/password)
   - Returns 200 OK with token
   - Token structure: { token: "jwt-string" }
   - Token contains username claim
   - Token expires in 1 hour
   - Token signed with HMAC-SHA256
2. **Edge Cases:** 
   - Username with different casing (currently case-sensitive)
   - Empty username or password
   - Whitespace in credentials
   - Very long username/password
3. **Error Cases:**
   - Invalid username
   - Invalid password
   - Null request object
   - Missing Username property
   - Missing Password property
   - Missing JWT configuration values
     - Jwt:Key
     - Jwt:Issuer
     - Jwt:Audience

#### Mock Requirements
- Mock `IConfiguration` to provide JWT settings:
  - `_config["Jwt:Key"]` - Signing key (min 256 bits for HMAC-SHA256)
  - `_config["Jwt:Issuer"]` - Token issuer
  - `_config["Jwt:Audience"]` - Token audience
- Verify token generation and structure
- Validate token claims
- Test token expiration

#### HTTP Response Validation
- Status Code: 200 (success), 401 (unauthorized)
- 200 Response: { token: "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." }
- 401 Response: Empty (UnauthorizedResult)

#### Token Validation Testing
After generation, verify token contains:
1. **Header:**
   - Algorithm: HS256 (HMAC-SHA256)
   - Type: JWT
2. **Claims:**
   - Name claim with username value
3. **Signature:**
   - Valid signature using provided key
4. **Properties:**
   - Issuer matches configuration
   - Audience matches configuration
   - Expiration is ~1 hour from creation
   - NotBefore is not set (defaults to now)

#### Security Considerations
1. **Hardcoded Credentials:**
   - Line 25: Credentials hardcoded for development
   - Should be replaced with database validation
   - Consider password hashing comparison
2. **Key Length:**
   - Ensure Jwt:Key is at least 256 bits (32 characters) for HS256
3. **Token Expiration:**
   - Currently 1 hour (line 39)
   - Should be configurable
4. **Claims:**
   - Only includes username claim
   - Consider adding role claims, user ID, etc.
5. **HTTPS:**
   - Should enforce HTTPS in production
   - Token transmitted in plain text over HTTP is vulnerable

#### Configuration Dependencies
Test with various configuration scenarios:
- Valid configuration
- Missing Jwt:Key
- Missing Jwt:Issuer
- Missing Jwt:Audience
- Invalid key (too short)
- Null configuration values

#### Error Handling Gaps
Current implementation lacks error handling for:
- Configuration value missing/null
- Key too short for algorithm
- Token generation failure
- DateTime overflow in expiration

---

## Testing Strategy Recommendations

### High Priority Functions
1. **GenerateToken** - Core authentication functionality
   - Credential validation logic
   - Token generation and signing
   - Configuration reading
   - Security implications

### Mock Strategy
- **IConfiguration:** Mock to provide test JWT settings
  - Use a test signing key (min 32 characters)
  - Provide test issuer and audience
- **No external dependencies** to mock (uses framework classes)
- Focus on validating generated token structure and claims

### Test File Organization
```
MedicalRecords.Tests/
├── API/
│   └── Controllers/
│       └── AuthControllerTests.cs
│           ├── Constructor tests
│           ├── GenerateToken_ValidCredentials tests
│           ├── GenerateToken_InvalidCredentials tests
│           ├── GenerateToken_TokenStructure tests
│           ├── GenerateToken_Configuration tests
│           └── GenerateToken_Security tests
└── TestHelpers/
    └── JwtTokenValidator.cs (Helper to decode and validate tokens)
```

### Credential Validation Tests
```csharp
[Test]
public void GenerateToken_ValidCredentials_ReturnsOkWithToken()
[Test]
public void GenerateToken_InvalidUsername_ReturnsUnauthorized()
[Test]
public void GenerateToken_InvalidPassword_ReturnsUnauthorized()
[Test]
public void GenerateToken_NullRequest_ReturnsUnauthorized() // Should add null check
[Test]
public void GenerateToken_EmptyUsername_ReturnsUnauthorized()
[Test]
public void GenerateToken_EmptyPassword_ReturnsUnauthorized()
[Test]
public void GenerateToken_CaseSensitiveUsername_ReturnsUnauthorized()
```

### Token Structure Tests
```csharp
[Test]
public void GenerateToken_ValidCredentials_TokenHasCorrectStructure()
[Test]
public void GenerateToken_ValidCredentials_TokenContainsUsernameClaim()
[Test]
public void GenerateToken_ValidCredentials_TokenExpiresInOneHour()
[Test]
public void GenerateToken_ValidCredentials_TokenHasValidSignature()
[Test]
public void GenerateToken_ValidCredentials_TokenHasCorrectIssuer()
[Test]
public void GenerateToken_ValidCredentials_TokenHasCorrectAudience()
[Test]
public void GenerateToken_ValidCredentials_TokenUsesHS256Algorithm()
```

### Configuration Tests
```csharp
[Test]
public void GenerateToken_MissingJwtKey_ThrowsException() // Should handle gracefully
[Test]
public void GenerateToken_MissingIssuer_ThrowsException()
[Test]
public void GenerateToken_MissingAudience_ThrowsException()
[Test]
public void GenerateToken_InvalidKeyLength_ThrowsException()
```

### JWT Token Validation Helper
Create a helper class to decode and validate tokens:
```csharp
public class JwtTokenValidator
{
    public static JwtSecurityToken DecodeToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        return handler.ReadJwtToken(token);
    }
    
    public static bool ValidateToken(string token, string key, string issuer, string audience)
    {
        // Validation logic
    }
    
    public static string GetClaimValue(JwtSecurityToken token, string claimType)
    {
        // Extract claim value
    }
}
```

### Security Testing
1. **Token Expiration:**
   - Verify token expires in exactly 1 hour
   - Verify expired token is rejected (integration test)
2. **Signature Validation:**
   - Verify token signature is valid with correct key
   - Verify token signature fails with wrong key
3. **Claims Validation:**
   - Verify username claim exists
   - Verify claim value matches input username
4. **Algorithm Validation:**
   - Verify HS256 algorithm used
   - Verify token header contains correct algorithm

### Code Quality Improvements
1. **Input Validation:**
   - Add null check for request object
   - Add null/empty checks for username and password
   - Add model validation attributes to UserLogin
2. **Error Handling:**
   - Add try-catch for configuration access
   - Add try-catch for token generation
   - Return appropriate error messages
3. **Security:**
   - Replace hardcoded credentials with database validation
   - Add password hashing
   - Add rate limiting to prevent brute force
   - Add logging for failed login attempts
   - Consider adding refresh token support

### Test Data
```csharp
public class AuthControllerTestData
{
    public static UserLogin ValidLogin => new UserLogin 
    { 
        Username = "admin", 
        Password = "password" 
    };
    
    public static UserLogin InvalidUsername => new UserLogin 
    { 
        Username = "invalid", 
        Password = "password" 
    };
    
    public static UserLogin InvalidPassword => new UserLogin 
    { 
        Username = "admin", 
        Password = "wrong" 
    };
    
    public static IConfiguration GetTestConfiguration()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                {"Jwt:Key", "ThisIsATestSigningKeyWith256BitsMinimum123456"},
                {"Jwt:Issuer", "TestIssuer"},
                {"Jwt:Audience", "TestAudience"}
            })
            .Build();
        return config;
    }
}
```

### Integration Testing
- Test token generation with real configuration
- Test token validation with ASP.NET Core authentication middleware
- Test full authentication flow: generate token → use token → access protected endpoint

### Code Coverage Goals
- **Target:** 100% line coverage
- **Branch Coverage:** All credential validation paths
- **Configuration Scenarios:** All missing/invalid config scenarios

### Performance Testing
- Test token generation speed
- Test with many concurrent requests
- Verify no memory leaks

### Future Enhancements to Test
When implementing these features, add corresponding tests:
1. Database-backed user validation
2. Password hashing (bcrypt, PBKDF2)
3. Refresh tokens
4. Role-based claims
5. Token revocation
6. Multi-factor authentication
7. Account lockout after failed attempts
8. Password complexity requirements

### Response Format Testing
Verify response body structure:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWRtaW4iLCJleHAiOjE2OTg1MTI0MDB9.signature"
}
```

### Logging Recommendations
Add logging for:
- Successful token generation
- Failed authentication attempts
- Configuration errors
- Token generation errors

Currently, there is no logging in this controller, which should be added for security monitoring.

### Recommended Additional Tests
1. **Thread Safety:** Verify concurrent token generation
2. **Time-based Tests:** Mock DateTime.Now for consistent expiration testing
3. **Boundary Tests:** Test with maximum username/password lengths
4. **Character Set Tests:** Test with special characters, Unicode in credentials
5. **Null/Empty Tests:** All combinations of null/empty username and password

