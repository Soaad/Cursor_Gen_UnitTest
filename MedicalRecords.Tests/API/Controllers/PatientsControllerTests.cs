/**
 * Unit tests for PatientsController.cs
 * Generated from function analysis on October 28, 2025
 * Framework: NUnit 3
 */

using FluentAssertions;
using MedicalRecords.API.Controllers;
using MedicalRecords.Domain.Contracts;
using MedicalRecords.Domain.Models;
using MedicalRecords.Middlewares.Custom_Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace MedicalRecords.Tests.API.Controllers;

[TestFixture]
public class PatientsControllerTests
{
    private Mock<IPatientService> _mockService;
    private Mock<ILogger<PatientsController>> _mockLogger;
    private PatientsController _controller;

    private static readonly Guid TestPatientId = Guid.Parse("12345678-1234-1234-1234-123456789012");

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<IPatientService>();
        _mockLogger = new Mock<ILogger<PatientsController>>();
        _controller = new PatientsController(_mockService.Object, _mockLogger.Object);
    }

    #region Constructor Tests

    [Test]
    public void Constructor_WithValidDependencies_ShouldCreateInstance()
    {
        // Arrange & Act
        var controller = new PatientsController(_mockService.Object, _mockLogger.Object);

        // Assert
        controller.Should().NotBeNull();
    }

    [Test]
    public void Constructor_WithNullService_ShouldThrowArgumentNullException()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            new PatientsController(null, _mockLogger.Object));
    }

    [Test]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            new PatientsController(_mockService.Object, null));
    }

    #endregion

    #region Test Helpers

    private Patient CreateTestPatient(Guid? id = null)
    {
        return new Patient
        {
            Id = id ?? TestPatientId,
            FullName = "John Doe",
            DateOfBirth = new DateTime(1990, 1, 1),
            EncryptedEmail = "john@example.com",
            EncryptedPhone = "555-1234",
            Address = "123 Main St"
        };
    }

    private List<Patient> CreateTestPatientList(int count)
    {
        var patients = new List<Patient>();
        for (int i = 0; i < count; i++)
        {
            patients.Add(new Patient
            {
                Id = Guid.NewGuid(),
                FullName = $"Patient {i}",
                DateOfBirth = DateTime.Now.AddYears(-30),
                EncryptedEmail = $"patient{i}@test.com",
                EncryptedPhone = $"555-{i:D4}",
                Address = $"{i} Test St"
            });
        }
        return patients;
    }

    #endregion

    #region GetAll Tests

    [Test]
    public async Task GetAll_WhenServiceReturnsPatients_ShouldReturn200Ok()
    {
        // Arrange
        var patients = CreateTestPatientList(3);
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(patients);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        okResult.Value.Should().BeEquivalentTo(patients);
        _mockService.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Test]
    public async Task GetAll_WhenServiceReturnsEmpty_ShouldReturn200OkWithEmptyList()
    {
        // Arrange
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Patient>());

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var patients = okResult.Value as IEnumerable<Patient>;
        patients.Should().BeEmpty();
    }

    [Test]
    public async Task GetAll_WhenServiceThrowsException_ShouldReturn500()
    {
        // Arrange
        var exception = new Exception("Service error");
        _mockService.Setup(s => s.GetAllAsync()).ThrowsAsync(exception);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var statusCodeResult = result as ObjectResult;
        statusCodeResult.Should().NotBeNull();
        statusCodeResult!.StatusCode.Should().Be(500);
        
        var value = statusCodeResult.Value;
        value.Should().NotBeNull();
        value!.GetType().GetProperty("message")!.GetValue(value).Should().Be("An unexpected error occurred.");
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion

    #region GetPaged Tests

    [Test]
    public async Task GetPaged_WithDefaultParameters_ShouldReturn200OkWithPagedData()
    {
        // Arrange
        var patients = CreateTestPatientList(10);
        _mockService.Setup(s => s.GetPagedAsync(1, 10)).ReturnsAsync((patients, 50));

        // Act
        var result = await _controller.GetPaged();

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        
        var value = okResult.Value;
        var totalProperty = value!.GetType().GetProperty("total")!.GetValue(value);
        var dataProperty = value.GetType().GetProperty("data")!.GetValue(value);
        
        totalProperty.Should().Be(50);
        (dataProperty as IEnumerable<Patient>).Should().HaveCount(10);
    }

    [Test]
    public async Task GetPaged_WithCustomParameters_ShouldPassParametersToService()
    {
        // Arrange
        var patients = CreateTestPatientList(20);
        _mockService.Setup(s => s.GetPagedAsync(2, 20)).ReturnsAsync((patients, 100));

        // Act
        var result = await _controller.GetPaged(2, 20);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        _mockService.Verify(s => s.GetPagedAsync(2, 20), Times.Once);
    }

    [Test]
    public async Task GetPaged_WithPageBeyondData_ShouldReturnEmptyData()
    {
        // Arrange
        _mockService.Setup(s => s.GetPagedAsync(10, 10)).ReturnsAsync((new List<Patient>(), 50));

        // Act
        var result = await _controller.GetPaged(10, 10);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        
        var value = okResult!.Value;
        var dataProperty = value!.GetType().GetProperty("data")!.GetValue(value);
        (dataProperty as IEnumerable<Patient>).Should().BeEmpty();
    }

    // Note: GetPaged lacks error handling - this test documents the gap
    [Test]
    public async Task GetPaged_WhenServiceThrowsException_ShouldThrow()
    {
        // Arrange
        var exception = new Exception("Service error");
        _mockService.Setup(s => s.GetPagedAsync(1, 10)).ThrowsAsync(exception);

        // Act & Assert
        Assert.ThrowsAsync<Exception>(async () => await _controller.GetPaged());
    }

    #endregion

    #region GetById Tests

    [Test]
    public async Task GetById_WithExistingPatient_ShouldReturn200Ok()
    {
        // Arrange
        var patient = CreateTestPatient();
        _mockService.Setup(s => s.GetByIdAsync(TestPatientId)).ReturnsAsync(patient);

        // Act
        var result = await _controller.GetById(TestPatientId);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        okResult.Value.Should().BeEquivalentTo(patient);
        _mockService.Verify(s => s.GetByIdAsync(TestPatientId), Times.Once);
    }

    [Test]
    public async Task GetById_WhenServiceReturnsNull_ShouldReturn404NotFound()
    {
        // Arrange
        _mockService.Setup(s => s.GetByIdAsync(TestPatientId)).ReturnsAsync((Patient?)null);

        // Act
        var result = await _controller.GetById(TestPatientId);

        // Assert
        var notFoundResult = result as NotFoundResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
    }

    [Test]
    public async Task GetById_WhenServiceThrowsNotFoundException_ShouldReturn404()
    {
        // Arrange
        var exception = new NotFoundException($"Patient with ID {TestPatientId} not found.");
        _mockService.Setup(s => s.GetByIdAsync(TestPatientId)).ThrowsAsync(exception);

        // Act
        var result = await _controller.GetById(TestPatientId);

        // Assert
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
        
        var value = notFoundResult.Value;
        value!.GetType().GetProperty("message")!.GetValue(value).Should().Be(exception.Message);
    }

    [Test]
    public async Task GetById_WhenServiceThrowsException_ShouldReturn500()
    {
        // Arrange
        var exception = new Exception("Unexpected error");
        _mockService.Setup(s => s.GetByIdAsync(TestPatientId)).ThrowsAsync(exception);

        // Act
        var result = await _controller.GetById(TestPatientId);

        // Assert
        var statusCodeResult = result as ObjectResult;
        statusCodeResult.Should().NotBeNull();
        statusCodeResult!.StatusCode.Should().Be(500);
        
        var value = statusCodeResult.Value;
        value!.GetType().GetProperty("message")!.GetValue(value).Should().Be("An unexpected error occurred.");
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion

    #region Create Tests

    [Test]
    public async Task Create_WithValidPatient_ShouldReturn201Created()
    {
        // Arrange
        var patient = CreateTestPatient();
        patient.Id = Guid.Empty; // Simulate new patient
        var createdPatient = CreateTestPatient(Guid.NewGuid());
        
        _mockService.Setup(s => s.CreateAsync(It.IsAny<Patient>())).ReturnsAsync(createdPatient);

        // Act
        var result = await _controller.Create(patient);

        // Assert
        var createdResult = result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        createdResult!.StatusCode.Should().Be(201);
        createdResult.ActionName.Should().Be(nameof(PatientsController.GetById));
        createdResult.RouteValues!["id"].Should().Be(createdPatient.Id);
        createdResult.Value.Should().BeEquivalentTo(createdPatient);
        _mockService.Verify(s => s.CreateAsync(It.IsAny<Patient>()), Times.Once);
    }

    [Test]
    public async Task Create_WithInvalidModelState_ShouldReturn400BadRequest()
    {
        // Arrange
        var patient = CreateTestPatient();
        _controller.ModelState.AddModelError("FullName", "Required");

        // Act
        var result = await _controller.Create(patient);

        // Assert
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult!.StatusCode.Should().Be(400);
        badRequestResult.Value.Should().BeAssignableTo<SerializableError>();
        _mockService.Verify(s => s.CreateAsync(It.IsAny<Patient>()), Times.Never);
    }

    [Test]
    public async Task Create_WhenServiceThrowsException_ShouldReturn500()
    {
        // Arrange
        var patient = CreateTestPatient();
        var exception = new Exception("Create error");
        _mockService.Setup(s => s.CreateAsync(It.IsAny<Patient>())).ThrowsAsync(exception);

        // Act
        var result = await _controller.Create(patient);

        // Assert
        var statusCodeResult = result as ObjectResult;
        statusCodeResult.Should().NotBeNull();
        statusCodeResult!.StatusCode.Should().Be(500);
        
        var value = statusCodeResult.Value;
        value!.GetType().GetProperty("message")!.GetValue(value).Should().Be("An unexpected error occurred.");
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion

    #region Update Tests

    [Test]
    public async Task Update_WithExistingPatient_ShouldReturn204NoContent()
    {
        // Arrange
        var patient = CreateTestPatient();
        _mockService.Setup(s => s.UpdateAsync(TestPatientId, patient)).ReturnsAsync(true);

        // Act
        var result = await _controller.Update(TestPatientId, patient);

        // Assert
        var noContentResult = result as NoContentResult;
        noContentResult.Should().NotBeNull();
        noContentResult!.StatusCode.Should().Be(204);
        _mockService.Verify(s => s.UpdateAsync(TestPatientId, patient), Times.Once);
    }

    [Test]
    public async Task Update_WithNonExistingPatient_ShouldReturn404NotFound()
    {
        // Arrange
        var patient = CreateTestPatient();
        _mockService.Setup(s => s.UpdateAsync(TestPatientId, patient)).ReturnsAsync(false);

        // Act
        var result = await _controller.Update(TestPatientId, patient);

        // Assert
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
        
        var value = notFoundResult.Value;
        value!.GetType().GetProperty("message")!.GetValue(value)
            .Should().Be($"Patient with ID {TestPatientId} not found.");
    }

    [Test]
    public async Task Update_WithInvalidModelState_ShouldReturn400BadRequest()
    {
        // Arrange
        var patient = CreateTestPatient();
        _controller.ModelState.AddModelError("FullName", "Required");

        // Act
        var result = await _controller.Update(TestPatientId, patient);

        // Assert
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult!.StatusCode.Should().Be(400);
        _mockService.Verify(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<Patient>()), Times.Never);
    }

    [Test]
    public async Task Update_WhenServiceThrowsNotFoundException_ShouldReturn404()
    {
        // Arrange
        var patient = CreateTestPatient();
        var exception = new NotFoundException($"Patient with ID {TestPatientId} not found.");
        _mockService.Setup(s => s.UpdateAsync(TestPatientId, patient)).ThrowsAsync(exception);

        // Act
        var result = await _controller.Update(TestPatientId, patient);

        // Assert
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Test]
    public async Task Update_WhenServiceThrowsException_ShouldReturn500()
    {
        // Arrange
        var patient = CreateTestPatient();
        var exception = new Exception("Update error");
        _mockService.Setup(s => s.UpdateAsync(TestPatientId, patient)).ThrowsAsync(exception);

        // Act
        var result = await _controller.Update(TestPatientId, patient);

        // Assert
        var statusCodeResult = result as ObjectResult;
        statusCodeResult.Should().NotBeNull();
        statusCodeResult!.StatusCode.Should().Be(500);
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion

    #region Delete Tests

    [Test]
    public async Task Delete_WithExistingPatient_ShouldReturn204NoContent()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteAsync(TestPatientId)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(TestPatientId);

        // Assert
        var noContentResult = result as NoContentResult;
        noContentResult.Should().NotBeNull();
        noContentResult!.StatusCode.Should().Be(204);
        _mockService.Verify(s => s.DeleteAsync(TestPatientId), Times.Once);
    }

    [Test]
    public async Task Delete_WithNonExistingPatient_ShouldReturn404NotFound()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteAsync(TestPatientId)).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(TestPatientId);

        // Assert
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
        
        var value = notFoundResult.Value;
        // Note: Bug in original code says "Driver" instead of "Patient"
        value!.GetType().GetProperty("message")!.GetValue(value)
            .Should().Be($"Driver with ID {TestPatientId} not found.");
    }

    [Test]
    public async Task Delete_WhenServiceThrowsNotFoundException_ShouldReturn404()
    {
        // Arrange
        var exception = new NotFoundException($"Patient with ID {TestPatientId} not found.");
        _mockService.Setup(s => s.DeleteAsync(TestPatientId)).ThrowsAsync(exception);

        // Act
        var result = await _controller.Delete(TestPatientId);

        // Assert
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Test]
    public async Task Delete_WhenServiceThrowsException_ShouldReturn500()
    {
        // Arrange
        var exception = new Exception("Delete error");
        _mockService.Setup(s => s.DeleteAsync(TestPatientId)).ThrowsAsync(exception);

        // Act
        var result = await _controller.Delete(TestPatientId);

        // Assert
        var statusCodeResult = result as ObjectResult;
        statusCodeResult.Should().NotBeNull();
        statusCodeResult!.StatusCode.Should().Be(500);
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion
}

