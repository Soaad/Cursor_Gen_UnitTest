/**
 * Integration tests for PatientRepository.cs
 * Generated from function analysis on October 28, 2025
 * Framework: NUnit 3
 * 
 * Note: Due to Dapper's use of extension methods and DatabaseInitializer being called in the constructor,
 * unit tests with mocks are not practical. These integration tests use in-memory SQLite database instead.
 */

using System.Data;
using FluentAssertions;
using MedicalRecords.Application;
using MedicalRecords.Domain.Models;
using MedicalRecords.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace MedicalRecords.Tests.Infrastructure.Repositories;

/// <summary>
/// Integration tests for PatientRepository using in-memory SQLite database
/// These tests verify actual database operations and Dapper queries
/// </summary>
[TestFixture]
public class PatientRepositoryTests
{
    private IDbConnection _dbConnection;
    private ILogger<PatientRepository> _logger;
    private Mock<IEncryptionService> _mockEncryption;
    private PatientRepository _repository;

    [SetUp]
    public void Setup()
    {
        // Register Dapper type handler for GUID with SQLite
        Dapper.SqlMapper.AddTypeHandler(new MedicalRecords.Infrastructure.SqliteGuidTypeHandler());
        Dapper.SqlMapper.RemoveTypeMap(typeof(Guid));
        Dapper.SqlMapper.RemoveTypeMap(typeof(Guid?));
        
        // Create in-memory SQLite database
        _dbConnection = new SqliteConnection("DataSource=:memory:");
        _dbConnection.Open();

        // Setup logger
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<PatientRepository>();

        // Setup encryption mock
        _mockEncryption = new Mock<IEncryptionService>();
        _mockEncryption.Setup(e => e.Encrypt(It.IsAny<string>()))
            .Returns<string>(s => $"ENC_{s}");
        _mockEncryption.Setup(e => e.Decrypt(It.IsAny<string>()))
            .Returns<string>(s => s.StartsWith("ENC_") ? s.Substring(4) : s);

        // Create repository (this will initialize the database)
        _repository = new PatientRepository(_dbConnection, _logger, _mockEncryption.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _dbConnection?.Close();
        _dbConnection?.Dispose();
    }

    #region GetAllAsync Integration Tests

    [Test]
    public async Task GetAllAsync_WithEmptyDatabase_ShouldReturnEmptyList()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Test]
    public async Task GetAllAsync_WithPatients_ShouldReturnAllPatients()
    {
        // Arrange
        var patient1 = new Patient
        {
            Id = Guid.NewGuid(),
            FullName = "Alice Smith",
            DateOfBirth = new DateTime(1985, 5, 15),
            EncryptedEmail = "alice@example.com",
            EncryptedPhone = "555-0001",
            Address = "123 First St"
        };
        var patient2 = new Patient
        {
            Id = Guid.NewGuid(),
            FullName = "Bob Jones",
            DateOfBirth = new DateTime(1990, 10, 20),
            EncryptedEmail = "bob@example.com",
            EncryptedPhone = "555-0002",
            Address = "456 Second St"
        };

        await _repository.AddAsync(patient1);
        await _repository.AddAsync(patient2);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(p => p.FullName == "Alice Smith");
        result.Should().Contain(p => p.FullName == "Bob Jones");
    }

    [Test]
    public async Task GetAllAsync_ShouldReturnPatientsOrderedByFullName()
    {
        // Arrange
        await _repository.AddAsync(new Patient { Id = Guid.NewGuid(), FullName = "Zara", DateOfBirth = DateTime.Now, EncryptedEmail = "z@test.com", EncryptedPhone = "111", Address = "Z St" });
        await _repository.AddAsync(new Patient { Id = Guid.NewGuid(), FullName = "Alice", DateOfBirth = DateTime.Now, EncryptedEmail = "a@test.com", EncryptedPhone = "222", Address = "A St" });
        await _repository.AddAsync(new Patient { Id = Guid.NewGuid(), FullName = "Mike", DateOfBirth = DateTime.Now, EncryptedEmail = "m@test.com", EncryptedPhone = "333", Address = "M St" });

        // Act
        var result = (await _repository.GetAllAsync()).ToList();

        // Assert
        result.Should().HaveCount(3);
        result[0].FullName.Should().Be("Alice");
        result[1].FullName.Should().Be("Mike");
        result[2].FullName.Should().Be("Zara");
    }

    [Test]
    public async Task GetAllAsync_ShouldDecryptEmailAndPhone()
    {
        // Arrange
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            FullName = "Test User",
            DateOfBirth = DateTime.Now,
            EncryptedEmail = "test@example.com",
            EncryptedPhone = "555-1234",
            Address = "Test Address"
        };
        await _repository.AddAsync(patient);

        // Act
        var result = (await _repository.GetAllAsync()).First();

        // Assert
        result.EncryptedEmail.Should().Be("test@example.com"); // Should be decrypted
        result.EncryptedPhone.Should().Be("555-1234"); // Should be decrypted
        _mockEncryption.Verify(e => e.Decrypt(It.IsAny<string>()), Times.AtLeast(2));
    }

    #endregion

    #region GetByIdAsync Integration Tests

    [Test]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnPatient()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var patient = new Patient
        {
            Id = patientId,
            FullName = "John Doe",
            DateOfBirth = new DateTime(1990, 1, 1),
            EncryptedEmail = "john@example.com",
            EncryptedPhone = "555-1234",
            Address = "123 Main St"
        };
        await _repository.AddAsync(patient);

        // Act
        var result = await _repository.GetByIdAsync(patientId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(patientId);
        result.FullName.Should().Be("John Doe");
        result.EncryptedEmail.Should().Be("john@example.com");
    }

    [Test]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(nonExistingId);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region GetPagedAsync Integration Tests

    [Test]
    public async Task GetPagedAsync_WithPageOne_ShouldReturnFirstPage()
    {
        // Arrange - Add 15 patients
        for (int i = 1; i <= 15; i++)
        {
            await _repository.AddAsync(new Patient
            {
                Id = Guid.NewGuid(),
                FullName = $"Patient {i:D2}",
                DateOfBirth = DateTime.Now.AddYears(-30),
                EncryptedEmail = $"patient{i}@test.com",
                EncryptedPhone = $"555-{i:D4}",
                Address = $"{i} Test St"
            });
        }

        // Act
        var (data, totalCount) = await _repository.GetPagedAsync(1, 10);

        // Assert
        data.Should().HaveCount(10);
        totalCount.Should().Be(15);
    }

    [Test]
    public async Task GetPagedAsync_WithPageTwo_ShouldReturnSecondPage()
    {
        // Arrange - Add 15 patients
        for (int i = 1; i <= 15; i++)
        {
            await _repository.AddAsync(new Patient
            {
                Id = Guid.NewGuid(),
                FullName = $"Patient {i:D2}",
                DateOfBirth = DateTime.Now.AddYears(-30),
                EncryptedEmail = $"patient{i}@test.com",
                EncryptedPhone = $"555-{i:D4}",
                Address = $"{i} Test St"
            });
        }

        // Act
        var (data, totalCount) = await _repository.GetPagedAsync(2, 10);

        // Assert
        data.Should().HaveCount(5);
        totalCount.Should().Be(15);
    }

    #endregion

    #region AddAsync Integration Tests

    [Test]
    public async Task AddAsync_WithValidPatient_ShouldAddToDatabase()
    {
        // Arrange
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            FullName = "New Patient",
            DateOfBirth = new DateTime(1995, 6, 15),
            EncryptedEmail = "new@example.com",
            EncryptedPhone = "555-9999",
            Address = "999 New St"
        };

        // Act
        await _repository.AddAsync(patient);

        // Assert
        var retrieved = await _repository.GetByIdAsync(patient.Id);
        retrieved.Should().NotBeNull();
        retrieved!.FullName.Should().Be("New Patient");
    }

    [Test]
    public async Task AddAsync_ShouldEncryptSensitiveData()
    {
        // Arrange
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            FullName = "Secure Patient",
            DateOfBirth = DateTime.Now,
            EncryptedEmail = "secure@example.com",
            EncryptedPhone = "555-SECURE",
            Address = "Secure Address"
        };

        // Act
        await _repository.AddAsync(patient);

        // Assert
        _mockEncryption.Verify(e => e.Encrypt("secure@example.com"), Times.Once);
        _mockEncryption.Verify(e => e.Encrypt("555-SECURE"), Times.Once);
    }

    #endregion

    #region UpdateAsync Integration Tests

    [Test]
    public async Task UpdateAsync_WithExistingPatient_ShouldUpdateDatabase()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var original = new Patient
        {
            Id = patientId,
            FullName = "Original Name",
            DateOfBirth = new DateTime(1990, 1, 1),
            EncryptedEmail = "original@example.com",
            EncryptedPhone = "555-0000",
            Address = "Original Address"
        };
        await _repository.AddAsync(original);

        var updated = new Patient
        {
            Id = patientId,
            FullName = "Updated Name",
            DateOfBirth = new DateTime(1990, 1, 1),
            EncryptedEmail = "updated@example.com",
            EncryptedPhone = "555-1111",
            Address = "Updated Address"
        };

        // Act
        await _repository.UpdateAsync(updated);

        // Assert
        var retrieved = await _repository.GetByIdAsync(patientId);
        retrieved.Should().NotBeNull();
        retrieved!.FullName.Should().Be("Updated Name");
        retrieved.EncryptedEmail.Should().Be("updated@example.com");
        retrieved.Address.Should().Be("Updated Address");
    }

    #endregion

    #region DeleteAsync Integration Tests

    [Test]
    public async Task DeleteAsync_WithExistingId_ShouldRemoveFromDatabase()
    {
        // Arrange
        var patientId = Guid.NewGuid();
        var patient = new Patient
        {
            Id = patientId,
            FullName = "To Delete",
            DateOfBirth = DateTime.Now,
            EncryptedEmail = "delete@example.com",
            EncryptedPhone = "555-DELETE",
            Address = "Delete Address"
        };
        await _repository.AddAsync(patient);

        // Act
        await _repository.DeleteAsync(patientId);

        // Assert
        var retrieved = await _repository.GetByIdAsync(patientId);
        retrieved.Should().BeNull();
    }

    [Test]
    public async Task DeleteAsync_WithNonExistingId_ShouldNotThrow()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        Func<Task> act = async () => await _repository.DeleteAsync(nonExistingId);

        // Assert
        await act.Should().NotThrowAsync();
    }

    #endregion
}

