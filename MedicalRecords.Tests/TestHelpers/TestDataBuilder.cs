/**
 * Test Data Builder Helper
 * Provides factory methods for creating test data
 */

using MedicalRecords.Domain.Models;

namespace MedicalRecords.Tests.TestHelpers;

public static class TestDataBuilder
{
    public static Patient CreatePatient(
        Guid? id = null,
        string? fullName = null,
        DateTime? dateOfBirth = null,
        string? email = null,
        string? phone = null,
        string? address = null)
    {
        return new Patient
        {
            Id = id ?? Guid.NewGuid(),
            FullName = fullName ?? "Test Patient",
            DateOfBirth = dateOfBirth ?? new DateTime(1990, 1, 1),
            EncryptedEmail = email ?? "test@example.com",
            EncryptedPhone = phone ?? "555-1234",
            Address = address ?? "123 Test St"
        };
    }

    public static List<Patient> CreatePatientList(int count)
    {
        var patients = new List<Patient>();
        for (int i = 0; i < count; i++)
        {
            patients.Add(new Patient
            {
                Id = Guid.NewGuid(),
                FullName = $"Patient {i + 1}",
                DateOfBirth = DateTime.Now.AddYears(-30).AddDays(i),
                EncryptedEmail = $"patient{i + 1}@test.com",
                EncryptedPhone = $"555-{i + 1:D4}",
                Address = $"{i + 1} Test Street"
            });
        }
        return patients;
    }

    public static MedicalRecord CreateMedicalRecord(
        Guid? patientId = null,
        string? diagnosis = null,
        string? notes = null,
        DateTime? lastUpdated = null)
    {
        return new MedicalRecord
        {
            PatientId = patientId ?? Guid.NewGuid(),
            Diagnosis = diagnosis ?? "Test Diagnosis",
            Notes = notes ?? "Test Notes",
            LastUpdated = lastUpdated ?? DateTime.Now
        };
    }

    public static UserLogin CreateValidUserLogin()
    {
        return new UserLogin
        {
            Username = "admin",
            Password = "password"
        };
    }

    public static UserLogin CreateInvalidUserLogin()
    {
        return new UserLogin
        {
            Username = "invaliduser",
            Password = "wrongpassword"
        };
    }
}

