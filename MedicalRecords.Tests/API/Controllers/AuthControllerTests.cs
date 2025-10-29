/**
 * Unit tests for AuthController.cs
 * Generated from function analysis on October 28, 2025
 * Framework: NUnit 3
 */

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using MedicalRecords.API.Controllers;
using MedicalRecords.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace MedicalRecords.Tests.API.Controllers;

[TestFixture]
public class AuthControllerTests
{
    private Mock<IConfiguration> _mockConfig;
    private AuthController _controller;

    private const string TestJwtKey = "ThisIsATestSigningKeyWith256BitsMinimum123456";
    private const string TestIssuer = "TestIssuer";
    private const string TestAudience = "TestAudience";

    [SetUp]
    public void Setup()
    {
        _mockConfig = new Mock<IConfiguration>();
        _mockConfig.Setup(c => c["Jwt:Key"]).Returns(TestJwtKey);
        _mockConfig.Setup(c => c["Jwt:Issuer"]).Returns(TestIssuer);
        _mockConfig.Setup(c => c["Jwt:Audience"]).Returns(TestAudience);

        _controller = new AuthController(_mockConfig.Object);
    }

    #region Constructor Tests

    [Test]
    public void Constructor_WithValidConfiguration_ShouldCreateInstance()
    {
        // Arrange & Act
        var controller = new AuthController(_mockConfig.Object);

        // Assert
        controller.Should().NotBeNull();
    }

    [Test]
    public void Constructor_WithNullConfiguration_ShouldThrowArgumentNullException()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentNullException>(() => new AuthController(null));
    }

    #endregion

    #region Test Helpers

    private UserLogin CreateValidLogin()
    {
        return new UserLogin
        {
            Username = "admin",
            Password = "password"
        };
    }

    private UserLogin CreateInvalidUsernameLogin()
    {
        return new UserLogin
        {
            Username = "invalid",
            Password = "password"
        };
    }

    private UserLogin CreateInvalidPasswordLogin()
    {
        return new UserLogin
        {
            Username = "admin",
            Password = "wrong"
        };
    }

    private JwtSecurityToken DecodeToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        return handler.ReadJwtToken(token);
    }

    #endregion

    #region GenerateToken - Valid Credentials Tests

    [Test]
    public void GenerateToken_WithValidCredentials_ShouldReturn200Ok()
    {
        // Arrange
        var request = CreateValidLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Test]
    public void GenerateToken_WithValidCredentials_ShouldReturnTokenObject()
    {
        // Arrange
        var request = CreateValidLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var okResult = result as OkObjectResult;
        var value = okResult!.Value;
        
        value.Should().NotBeNull();
        var tokenProperty = value!.GetType().GetProperty("token");
        tokenProperty.Should().NotBeNull();
        
        var token = tokenProperty!.GetValue(value) as string;
        token.Should().NotBeNullOrEmpty();
    }

    [Test]
    public void GenerateToken_WithValidCredentials_TokenShouldBeValidJwt()
    {
        // Arrange
        var request = CreateValidLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var okResult = result as OkObjectResult;
        var value = okResult!.Value;
        var token = value!.GetType().GetProperty("token")!.GetValue(value) as string;

        // Token should have 3 parts (header.payload.signature)
        token!.Split('.').Should().HaveCount(3);
        
        // Should be decodable
        Action act = () => DecodeToken(token);
        act.Should().NotThrow();
    }

    [Test]
    public void GenerateToken_WithValidCredentials_TokenShouldContainUsernameClaim()
    {
        // Arrange
        var request = CreateValidLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var okResult = result as OkObjectResult;
        var value = okResult!.Value;
        var tokenString = value!.GetType().GetProperty("token")!.GetValue(value) as string;
        var decodedToken = DecodeToken(tokenString!);

        var nameClaim = decodedToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
        nameClaim.Should().NotBeNull();
        nameClaim!.Value.Should().Be("admin");
    }

    [Test]
    public void GenerateToken_WithValidCredentials_TokenShouldHaveCorrectIssuer()
    {
        // Arrange
        var request = CreateValidLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var okResult = result as OkObjectResult;
        var value = okResult!.Value;
        var tokenString = value!.GetType().GetProperty("token")!.GetValue(value) as string;
        var decodedToken = DecodeToken(tokenString!);

        decodedToken.Issuer.Should().Be(TestIssuer);
    }

    [Test]
    public void GenerateToken_WithValidCredentials_TokenShouldHaveCorrectAudience()
    {
        // Arrange
        var request = CreateValidLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var okResult = result as OkObjectResult;
        var value = okResult!.Value;
        var tokenString = value!.GetType().GetProperty("token")!.GetValue(value) as string;
        var decodedToken = DecodeToken(tokenString!);

        decodedToken.Audiences.Should().Contain(TestAudience);
    }

    [Test]
    public void GenerateToken_WithValidCredentials_TokenShouldExpireInOneHour()
    {
        // Arrange
        var request = CreateValidLogin();
        var beforeGeneration = DateTime.UtcNow;

        // Act
        var result = _controller.GenerateToken(request);
        var afterGeneration = DateTime.UtcNow;

        // Assert
        var okResult = result as OkObjectResult;
        var value = okResult!.Value;
        var tokenString = value!.GetType().GetProperty("token")!.GetValue(value) as string;
        var decodedToken = DecodeToken(tokenString!);

        var expirationTime = decodedToken.ValidTo;
        var expectedExpiration = beforeGeneration.AddHours(1);
        
        // Allow 10 seconds tolerance for test execution time
        expirationTime.Should().BeCloseTo(expectedExpiration, TimeSpan.FromSeconds(10));
    }

    [Test]
    public void GenerateToken_WithValidCredentials_TokenShouldUseHS256Algorithm()
    {
        // Arrange
        var request = CreateValidLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var okResult = result as OkObjectResult;
        var value = okResult!.Value;
        var tokenString = value!.GetType().GetProperty("token")!.GetValue(value) as string;
        var decodedToken = DecodeToken(tokenString!);

        decodedToken.SignatureAlgorithm.Should().Be("HS256");
    }

    #endregion

    #region GenerateToken - Invalid Credentials Tests

    [Test]
    public void GenerateToken_WithInvalidUsername_ShouldReturn401Unauthorized()
    {
        // Arrange
        var request = CreateInvalidUsernameLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
        unauthorizedResult!.StatusCode.Should().Be(401);
    }

    [Test]
    public void GenerateToken_WithInvalidPassword_ShouldReturn401Unauthorized()
    {
        // Arrange
        var request = CreateInvalidPasswordLogin();

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
        unauthorizedResult!.StatusCode.Should().Be(401);
    }

    [Test]
    public void GenerateToken_WithEmptyUsername_ShouldReturn401Unauthorized()
    {
        // Arrange
        var request = new UserLogin { Username = "", Password = "password" };

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Test]
    public void GenerateToken_WithEmptyPassword_ShouldReturn401Unauthorized()
    {
        // Arrange
        var request = new UserLogin { Username = "admin", Password = "" };

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Test]
    public void GenerateToken_WithNullUsername_ShouldReturn401Unauthorized()
    {
        // Arrange
        var request = new UserLogin { Username = null, Password = "password" };

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Test]
    public void GenerateToken_WithNullPassword_ShouldReturn401Unauthorized()
    {
        // Arrange
        var request = new UserLogin { Username = "admin", Password = null };

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Test]
    public void GenerateToken_WithCaseSensitiveUsername_ShouldReturn401Unauthorized()
    {
        // Arrange
        var request = new UserLogin { Username = "Admin", Password = "password" }; // Capital A

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Test]
    public void GenerateToken_WithWhitespaceInUsername_ShouldReturn401Unauthorized()
    {
        // Arrange
        var request = new UserLogin { Username = " admin ", Password = "password" };

        // Act
        var result = _controller.GenerateToken(request);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    #endregion

    #region GenerateToken - Edge Cases Tests

    [Test]
    public void GenerateToken_WithNullRequest_ShouldThrowNullReferenceException()
    {
        // Arrange, Act & Assert
        Assert.Throws<NullReferenceException>(() => _controller.GenerateToken(null));
    }

    [Test]
    public void GenerateToken_CalledMultipleTimes_ShouldGenerateDifferentTokens()
    {
        // Arrange
        var request = CreateValidLogin();

        // Act
        var result1 = _controller.GenerateToken(request);
        System.Threading.Thread.Sleep(1000); // Wait 1 second
        var result2 = _controller.GenerateToken(request);

        // Assert
        var token1 = (result1 as OkObjectResult)!.Value!.GetType().GetProperty("token")!.GetValue((result1 as OkObjectResult)!.Value) as string;
        var token2 = (result2 as OkObjectResult)!.Value!.GetType().GetProperty("token")!.GetValue((result2 as OkObjectResult)!.Value) as string;

        // Tokens should be different because of different issue times
        token1.Should().NotBe(token2);
    }

    #endregion

    #region Configuration Tests

    [Test]
    public void GenerateToken_WithMissingJwtKey_ShouldThrowException()
    {
        // Arrange
        _mockConfig.Setup(c => c["Jwt:Key"]).Returns((string)null);
        var controller = new AuthController(_mockConfig.Object);
        var request = CreateValidLogin();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => controller.GenerateToken(request));
    }

    [Test]
    public void GenerateToken_WithMissingIssuer_ShouldGenerateTokenWithNullIssuer()
    {
        // Arrange
        _mockConfig.Setup(c => c["Jwt:Issuer"]).Returns((string)null);
        var controller = new AuthController(_mockConfig.Object);
        var request = CreateValidLogin();

        // Act - JWT library allows null issuer, doesn't throw
        var result = controller.GenerateToken(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public void GenerateToken_WithMissingAudience_ShouldGenerateTokenWithNullAudience()
    {
        // Arrange
        _mockConfig.Setup(c => c["Jwt:Audience"]).Returns((string)null);
        var controller = new AuthController(_mockConfig.Object);
        var request = CreateValidLogin();

        // Act - JWT library allows null audience, doesn't throw
        var result = controller.GenerateToken(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public void GenerateToken_WithEmptyJwtKey_ShouldThrowException()
    {
        // Arrange
        _mockConfig.Setup(c => c["Jwt:Key"]).Returns(string.Empty);
        var controller = new AuthController(_mockConfig.Object);
        var request = CreateValidLogin();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => controller.GenerateToken(request));
    }

    [Test]
    public void GenerateToken_WithShortJwtKey_ShouldThrowException()
    {
        // Arrange - Key too short for HS256 (needs 256 bits = 32 bytes)
        _mockConfig.Setup(c => c["Jwt:Key"]).Returns("ShortKey123");
        var controller = new AuthController(_mockConfig.Object);
        var request = CreateValidLogin();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => controller.GenerateToken(request));
    }

    #endregion

    #region Security Tests

    [Test]
    public void GenerateToken_WithDifferentKeys_ShouldProduceDifferentSignatures()
    {
        // Arrange
        var mockConfig1 = new Mock<IConfiguration>();
        mockConfig1.Setup(c => c["Jwt:Key"]).Returns("Key1-12345678901234567890123456789012");
        mockConfig1.Setup(c => c["Jwt:Issuer"]).Returns(TestIssuer);
        mockConfig1.Setup(c => c["Jwt:Audience"]).Returns(TestAudience);
        var controller1 = new AuthController(mockConfig1.Object);

        var mockConfig2 = new Mock<IConfiguration>();
        mockConfig2.Setup(c => c["Jwt:Key"]).Returns("Key2-98765432109876543210987654321098");
        mockConfig2.Setup(c => c["Jwt:Issuer"]).Returns(TestIssuer);
        mockConfig2.Setup(c => c["Jwt:Audience"]).Returns(TestAudience);
        var controller2 = new AuthController(mockConfig2.Object);

        var request = CreateValidLogin();

        // Act
        var result1 = controller1.GenerateToken(request);
        var result2 = controller2.GenerateToken(request);

        // Assert
        var token1 = (result1 as OkObjectResult)!.Value!.GetType().GetProperty("token")!.GetValue((result1 as OkObjectResult)!.Value) as string;
        var token2 = (result2 as OkObjectResult)!.Value!.GetType().GetProperty("token")!.GetValue((result2 as OkObjectResult)!.Value) as string;

        token1.Should().NotBe(token2);
    }

    #endregion

    #region Concurrency Tests

    [Test]
    public void GenerateToken_ConcurrentRequests_ShouldHandleCorrectly()
    {
        // Arrange
        var request = CreateValidLogin();
        var tasks = new List<System.Threading.Tasks.Task<IActionResult>>();

        // Act - Generate 50 tokens concurrently
        for (int i = 0; i < 50; i++)
        {
            tasks.Add(System.Threading.Tasks.Task.Run(() => _controller.GenerateToken(request)));
        }

        System.Threading.Tasks.Task.WaitAll(tasks.ToArray());

        // Assert - All should succeed
        foreach (var task in tasks)
        {
            var result = task.Result as OkObjectResult;
            result.Should().NotBeNull();
            result!.StatusCode.Should().Be(200);
        }
    }

    #endregion

    #region Token Validation Helper Tests

    [Test]
    public void DecodeToken_WithValidToken_ShouldReturnJwtSecurityToken()
    {
        // Arrange
        var request = CreateValidLogin();
        var result = _controller.GenerateToken(request);
        var token = (result as OkObjectResult)!.Value!.GetType().GetProperty("token")!.GetValue((result as OkObjectResult)!.Value) as string;

        // Act
        var decodedToken = DecodeToken(token!);

        // Assert
        decodedToken.Should().NotBeNull();
        decodedToken.Should().BeOfType<JwtSecurityToken>();
    }

    [Test]
    public void DecodeToken_WithInvalidToken_ShouldThrowException()
    {
        // Arrange
        var invalidToken = "not.a.valid.token";

        // Act & Assert
        // JWT library throws SecurityTokenMalformedException for malformed tokens
        Assert.Throws<Microsoft.IdentityModel.Tokens.SecurityTokenMalformedException>(() => DecodeToken(invalidToken));
    }

    #endregion
}

/// <summary>
/// Helper class for JWT token validation in tests
/// </summary>
public static class JwtTokenValidator
{
    public static JwtSecurityToken DecodeToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        return handler.ReadJwtToken(token);
    }

    public static string? GetClaimValue(JwtSecurityToken token, string claimType)
    {
        return token.Claims.FirstOrDefault(c => c.Type == claimType)?.Value;
    }

    public static bool IsTokenExpired(JwtSecurityToken token)
    {
        return token.ValidTo < DateTime.UtcNow;
    }

    public static TimeSpan GetTimeUntilExpiration(JwtSecurityToken token)
    {
        return token.ValidTo - DateTime.UtcNow;
    }
}

