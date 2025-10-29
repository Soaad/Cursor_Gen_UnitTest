/**
 * Unit tests for EncryptionService.cs
 * Generated from function analysis on October 28, 2025
 * Framework: NUnit 3
 */

using FluentAssertions;
using MedicalRecords.Application;
using MedicalRecords.Infrastructure.CommonServices;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace MedicalRecords.Tests.Infrastructure.CommonServices;

[TestFixture]
public class EncryptionServiceTests
{
    private Mock<IConfiguration> _mockConfig;
    private const string TestEncryptionKey = "TestEncryptionKey123456789012345678901234567890";

    [SetUp]
    public void Setup()
    {
        _mockConfig = new Mock<IConfiguration>();
        _mockConfig.Setup(c => c["EncryptionKey"]).Returns(TestEncryptionKey);
    }

    #region Constructor Tests

    [Test]
    public void Constructor_WithValidConfiguration_ShouldInitializeSuccessfully()
    {
        // Arrange & Act
        var service = new EncryptionService(_mockConfig.Object);

        // Assert
        service.Should().NotBeNull();
        _mockConfig.Verify(c => c["EncryptionKey"], Times.Once);
    }

    [Test]
    public void Constructor_WithNullConfiguration_ShouldThrowException()
    {
        // Arrange, Act & Assert
        Assert.Throws<NullReferenceException>(() => new EncryptionService(null));
    }

    [Test]
    public void Constructor_WithNullEncryptionKey_ShouldThrowException()
    {
        // Arrange
        _mockConfig.Setup(c => c["EncryptionKey"]).Returns((string)null);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new EncryptionService(_mockConfig.Object));
    }

    [Test]
    public void Constructor_WithEmptyEncryptionKey_ShouldHashEmptyString()
    {
        // Arrange
        _mockConfig.Setup(c => c["EncryptionKey"]).Returns(string.Empty);

        // Act - Should not throw, SHA256 can hash empty string
        var service = new EncryptionService(_mockConfig.Object);

        // Assert
        service.Should().NotBeNull();
    }

    #endregion

    #region Encrypt Tests

    [Test]
    public void Encrypt_WithValidEmail_ShouldReturnBase64String()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var email = "test@example.com";

        // Act
        var encrypted = service.Encrypt(email);

        // Assert
        encrypted.Should().NotBeNullOrEmpty();
        encrypted.Should().MatchRegex("^[A-Za-z0-9+/]*={0,2}$"); // Base64 pattern
        encrypted.Should().NotBe(email);
    }

    [Test]
    public void Encrypt_WithValidPhoneNumber_ShouldReturnBase64String()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var phone = "+1-555-123-4567";

        // Act
        var encrypted = service.Encrypt(phone);

        // Assert
        encrypted.Should().NotBeNullOrEmpty();
        encrypted.Should().MatchRegex("^[A-Za-z0-9+/]*={0,2}$");
        encrypted.Should().NotBe(phone);
    }

    [Test]
    public void Encrypt_WithEmptyString_ShouldReturnEncryptedEmptyString()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var emptyString = string.Empty;

        // Act
        var encrypted = service.Encrypt(emptyString);

        // Assert
        encrypted.Should().NotBeNullOrEmpty();
        encrypted.Should().MatchRegex("^[A-Za-z0-9+/]*={0,2}$");
    }

    [Test]
    public void Encrypt_WithSingleCharacter_ShouldReturnBase64String()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var singleChar = "A";

        // Act
        var encrypted = service.Encrypt(singleChar);

        // Assert
        encrypted.Should().NotBeNullOrEmpty();
        encrypted.Should().MatchRegex("^[A-Za-z0-9+/]*={0,2}$");
    }

    [Test]
    public void Encrypt_WithVeryLongString_ShouldReturnEncryptedString()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var longString = new string('A', 5000);

        // Act
        var encrypted = service.Encrypt(longString);

        // Assert
        encrypted.Should().NotBeNullOrEmpty();
        encrypted.Should().MatchRegex("^[A-Za-z0-9+/]*={0,2}$");
    }

    [Test]
    public void Encrypt_WithSpecialCharacters_ShouldReturnBase64String()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var specialChars = "!@#$%^&*()_+-=[]{}|;':\",./<>?";

        // Act
        var encrypted = service.Encrypt(specialChars);

        // Assert
        encrypted.Should().NotBeNullOrEmpty();
        encrypted.Should().MatchRegex("^[A-Za-z0-9+/]*={0,2}$");
    }

    [Test]
    public void Encrypt_WithUnicodeCharacters_ShouldReturnBase64String()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var unicode = "こんにちは世界 🌍";

        // Act
        var encrypted = service.Encrypt(unicode);

        // Assert
        encrypted.Should().NotBeNullOrEmpty();
        encrypted.Should().MatchRegex("^[A-Za-z0-9+/]*={0,2}$");
    }

    [Test]
    public void Encrypt_WithWhitespaceOnlyString_ShouldReturnBase64String()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var whitespace = "   ";

        // Act
        var encrypted = service.Encrypt(whitespace);

        // Assert
        encrypted.Should().NotBeNullOrEmpty();
        encrypted.Should().MatchRegex("^[A-Za-z0-9+/]*={0,2}$");
    }

    [Test]
    public void Encrypt_WithNullString_ShouldThrowException()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => service.Encrypt(null));
    }

    [Test]
    public void Encrypt_SameInputMultipleTimes_ShouldReturnSameOutput()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var input = "test@example.com";

        // Act
        var encrypted1 = service.Encrypt(input);
        var encrypted2 = service.Encrypt(input);
        var encrypted3 = service.Encrypt(input);

        // Assert
        encrypted1.Should().Be(encrypted2);
        encrypted2.Should().Be(encrypted3);
    }

    #endregion

    #region Decrypt Tests

    [Test]
    public void Decrypt_WithValidEncryptedEmail_ShouldReturnOriginalEmail()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var originalEmail = "test@example.com";
        var encrypted = service.Encrypt(originalEmail);

        // Act
        var decrypted = service.Decrypt(encrypted);

        // Assert
        decrypted.Should().Be(originalEmail);
    }

    [Test]
    public void Decrypt_WithValidEncryptedPhone_ShouldReturnOriginalPhone()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var originalPhone = "+1-555-123-4567";
        var encrypted = service.Encrypt(originalPhone);

        // Act
        var decrypted = service.Decrypt(encrypted);

        // Assert
        decrypted.Should().Be(originalPhone);
    }

    [Test]
    public void Decrypt_WithEncryptedEmptyString_ShouldReturnEmptyString()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var encrypted = service.Encrypt(string.Empty);

        // Act
        var decrypted = service.Decrypt(encrypted);

        // Assert
        decrypted.Should().Be(string.Empty);
    }

    [Test]
    public void Decrypt_WithEncryptedLongString_ShouldReturnOriginalString()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var longString = new string('A', 5000);
        var encrypted = service.Encrypt(longString);

        // Act
        var decrypted = service.Decrypt(encrypted);

        // Assert
        decrypted.Should().Be(longString);
    }

    [Test]
    public void Decrypt_WithEncryptedUnicode_ShouldReturnOriginalUnicode()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var unicode = "こんにちは世界 🌍";
        var encrypted = service.Encrypt(unicode);

        // Act
        var decrypted = service.Decrypt(encrypted);

        // Assert
        decrypted.Should().Be(unicode);
    }

    [Test]
    public void Decrypt_WithInvalidBase64String_ShouldThrowException()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var invalidBase64 = "Not-A-Valid-Base64-String!!!";

        // Act & Assert
        Assert.Throws<FormatException>(() => service.Decrypt(invalidBase64));
    }

    [Test]
    public void Decrypt_WithValidBase64ButNotEncrypted_ShouldThrowException()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var validBase64NotEncrypted = Convert.ToBase64String(new byte[] { 1, 2, 3, 4 });

        // Act & Assert
        Assert.Throws<System.Security.Cryptography.CryptographicException>(() => service.Decrypt(validBase64NotEncrypted));
    }

    [Test]
    public void Decrypt_WithCorruptedEncryptedData_ShouldThrowException()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var originalEmail = "test@example.com";
        var encrypted = service.Encrypt(originalEmail);
        // Corrupt the encrypted data by changing a character
        var corrupted = encrypted.Length > 5 ? encrypted.Substring(0, encrypted.Length - 1) + "X" : "AAAA";

        // Act & Assert
        Assert.Throws<System.Security.Cryptography.CryptographicException>(() => service.Decrypt(corrupted));
    }

    [Test]
    public void Decrypt_WithNullString_ShouldThrowException()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => service.Decrypt(null));
    }

    [Test]
    public void Decrypt_WithEmptyEncryptedString_ShouldReturnEmptyString()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);

        // Act
        var result = service.Decrypt(string.Empty);

        // Assert
        // Empty string is valid Base64 that decrypts to empty byte array, which is empty string
        result.Should().Be(string.Empty);
    }

    #endregion

    #region Round-Trip Tests

    [Test]
    public void EncryptDecrypt_RoundTrip_WithEmail_ShouldReturnOriginal()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var originalEmail = "user@domain.com";

        // Act
        var encrypted = service.Encrypt(originalEmail);
        var decrypted = service.Decrypt(encrypted);

        // Assert
        decrypted.Should().Be(originalEmail);
        encrypted.Should().NotBe(originalEmail);
    }

    [Test]
    public void EncryptDecrypt_RoundTrip_WithPhone_ShouldReturnOriginal()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var originalPhone = "555-1234";

        // Act
        var encrypted = service.Encrypt(originalPhone);
        var decrypted = service.Decrypt(encrypted);

        // Assert
        decrypted.Should().Be(originalPhone);
        encrypted.Should().NotBe(originalPhone);
    }

    [Test]
    public void EncryptDecrypt_RoundTrip_MultipleValues_ShouldReturnOriginals()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var testValues = new[]
        {
            "test1@example.com",
            "test2@example.com",
            "+1-555-0001",
            "+1-555-0002",
            "Special chars: !@#$%^&*()",
            "Unicode: こんにちは",
            "   whitespace   "
        };

        // Act & Assert
        foreach (var value in testValues)
        {
            var encrypted = service.Encrypt(value);
            var decrypted = service.Decrypt(encrypted);
            decrypted.Should().Be(value, $"Round-trip failed for: {value}");
        }
    }

    #endregion

    #region Encryption Key Tests

    [Test]
    public void Decrypt_WithDifferentKey_ShouldThrowException()
    {
        // Arrange
        var mockConfig1 = new Mock<IConfiguration>();
        mockConfig1.Setup(c => c["EncryptionKey"]).Returns("Key1-12345678901234567890123456789012");
        var service1 = new EncryptionService(mockConfig1.Object);

        var mockConfig2 = new Mock<IConfiguration>();
        mockConfig2.Setup(c => c["EncryptionKey"]).Returns("Key2-09876543210987654321098765432109");
        var service2 = new EncryptionService(mockConfig2.Object);

        var originalData = "sensitive@data.com";
        var encryptedWithKey1 = service1.Encrypt(originalData);

        // Act & Assert
        Assert.Throws<System.Security.Cryptography.CryptographicException>(() => service2.Decrypt(encryptedWithKey1));
    }

    [Test]
    public void Encrypt_WithSameKey_ShouldProduceSameResult()
    {
        // Arrange
        var service1 = new EncryptionService(_mockConfig.Object);
        var service2 = new EncryptionService(_mockConfig.Object);
        var data = "test@example.com";

        // Act
        var encrypted1 = service1.Encrypt(data);
        var encrypted2 = service2.Encrypt(data);

        // Assert
        encrypted1.Should().Be(encrypted2);
    }

    #endregion

    #region Performance and Concurrency Tests

    [Test]
    public void Encrypt_ConcurrentCalls_ShouldBeThreadSafe()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var testData = "test@example.com";
        var tasks = new List<System.Threading.Tasks.Task<string>>();

        // Act
        for (int i = 0; i < 100; i++)
        {
            tasks.Add(System.Threading.Tasks.Task.Run(() => service.Encrypt(testData)));
        }

        System.Threading.Tasks.Task.WaitAll(tasks.ToArray());

        // Assert
        var results = tasks.Select(t => t.Result).Distinct().ToList();
        results.Should().HaveCount(1, "All concurrent encryptions should produce the same result");
    }

    [Test]
    public void Decrypt_ConcurrentCalls_ShouldBeThreadSafe()
    {
        // Arrange
        var service = new EncryptionService(_mockConfig.Object);
        var testData = "test@example.com";
        var encrypted = service.Encrypt(testData);
        var tasks = new List<System.Threading.Tasks.Task<string>>();

        // Act
        for (int i = 0; i < 100; i++)
        {
            tasks.Add(System.Threading.Tasks.Task.Run(() => service.Decrypt(encrypted)));
        }

        System.Threading.Tasks.Task.WaitAll(tasks.ToArray());

        // Assert
        var results = tasks.Select(t => t.Result).Distinct().ToList();
        results.Should().HaveCount(1);
        results[0].Should().Be(testData);
    }

    #endregion
}

