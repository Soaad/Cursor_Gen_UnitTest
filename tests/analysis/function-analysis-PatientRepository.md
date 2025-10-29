# Function Analysis: PatientRepository.cs

**File:** `MedicalRecords/Infrastructure/Repositories/PatientRepository.cs`  
**Date:** October 28, 2025  
**Total Functions Found:** 7 (1 constructor, 6 public methods)

## Summary

The `PatientRepository` class implements data access operations for the Patient entity using Dapper ORM with SQLite database. It handles CRUD operations and implements encryption/decryption for sensitive patient data (email and phone). The repository uses synchronous Dapper operations wrapped in async methods and includes comprehensive error handling for database exceptions.

## Function Inventory

### Constructor
- Total: 1
- Complexity: Simple

### CRUD Operations
- Total: 6
- Complexity: Moderate to Complex

## Detailed Function Analysis

### 1. PatientRepository (Constructor)

**Type:** Constructor  
**Location:** Lines 17-23  
**Export:** Public  
**Complexity:** Simple

#### Signature
```csharp
public PatientRepository(IDbConnection dbConnection, ILogger<PatientRepository> logger, IEncryptionService encryption)
```

#### Parameters
- `dbConnection: IDbConnection` - Database connection instance
- `logger: ILogger<PatientRepository>` - Logger for repository operations
- `encryption: IEncryptionService` - Service for encrypting/decrypting sensitive data

#### Returns
- **Type:** N/A (Constructor)
- **Description:** Initializes repository with dependencies and database

#### Dependencies
- **External:** `IDbConnection`, `ILogger<PatientRepository>`, `IEncryptionService`
- **Internal:** `DatabaseInitializer.Initialize()`
- **Side Effects:** 
  - Initializes database schema via DatabaseInitializer
  - May create tables if they don't exist

#### Testing Scenarios
1. **Happy Path:** 
   - All dependencies provided correctly
   - Database initializes successfully
2. **Edge Cases:** 
   - Database already initialized
   - Multiple instances created
3. **Error Cases:**
   - Null dbConnection
   - Null logger
   - Null encryption service
   - Database initialization failure

#### Mock Requirements
- Mock `IDbConnection`
- Mock `ILogger<PatientRepository>`
- Mock `IEncryptionService`
- Mock or stub `DatabaseInitializer.Initialize()` (static method - may need refactoring)

---

### 2. GetAllAsync

**Type:** Public Async Method  
**Location:** Lines 25-50  
**Export:** Public (implements IPatientRepository)  
**Complexity:** Moderate

#### Signature
```csharp
public async Task<IEnumerable<Patient>> GetAllAsync()
```

#### Parameters
- None

#### Returns
- **Type:** `Task<IEnumerable<Patient>>`
- **Description:** Collection of all patients with decrypted email and phone

#### Dependencies
- **External:** Dapper Query, `SqliteException`
- **Internal:** `_dbConnection`, `_logger`, `_encryption.Decrypt()`
- **Side Effects:** 
  - Database read operation
  - Logs errors on failure
  - Decrypts sensitive data in memory

#### Testing Scenarios
1. **Happy Path:** 
   - Returns multiple patients successfully
   - Email and phone are decrypted correctly
   - Results ordered by FullName
2. **Edge Cases:** 
   - Empty patient table returns empty collection
   - Single patient in database
   - Large dataset (1000+ patients)
   - Patients with null/empty encrypted fields
3. **Error Cases:**
   - Database connection failure (SqliteException)
   - Decryption failure
   - Query syntax error
   - Connection disposed/closed

#### Mock Requirements
- Mock `IDbConnection.Query<Patient>()` to return test data
- Mock `IEncryptionService.Decrypt()` for each patient field
- Mock `ILogger` to verify error logging
- Verify exception handling and re-throwing

---

### 3. GetByIdAsync

**Type:** Public Async Method  
**Location:** Lines 52-77  
**Export:** Public (implements IPatientRepository)  
**Complexity:** Moderate

#### Signature
```csharp
public async Task<Patient?> GetByIdAsync(Guid id)
```

#### Parameters
- `id: Guid` - Patient identifier

#### Returns
- **Type:** `Task<Patient?>`
- **Description:** Patient entity with decrypted data, or null if not found

#### Dependencies
- **External:** Dapper QueryFirstOrDefault, `SqliteException`
- **Internal:** `_dbConnection`, `_logger`, `_encryption.Decrypt()`
- **Side Effects:** 
  - Database read operation with parameterized query
  - Logs errors on failure
  - Decrypts sensitive data if patient found

#### Testing Scenarios
1. **Happy Path:** 
   - Existing patient ID returns patient with decrypted data
   - Query uses parameterized @Id correctly
2. **Edge Cases:** 
   - Non-existent GUID returns null
   - Empty GUID (Guid.Empty)
   - Newly created GUID
3. **Error Cases:**
   - Database connection failure
   - Decryption failure for found patient
   - SQL injection attempts (should be prevented by parameters)

#### Mock Requirements
- Mock `IDbConnection.QueryFirstOrDefault<Patient>()` with various scenarios
- Mock `IEncryptionService.Decrypt()` calls
- Verify parameterized query usage
- Mock logger for error scenarios

---

### 4. GetPagedAsync

**Type:** Public Async Method  
**Location:** Lines 79-111  
**Export:** Public (implements IPatientRepository)  
**Complexity:** Complex

#### Signature
```csharp
public async Task<(IEnumerable<Patient> Data, int TotalCount)> GetPagedAsync(int page, int size)
```

#### Parameters
- `page: int` - Page number (1-based)
- `size: int` - Page size (number of records per page)

#### Returns
- **Type:** `Task<(IEnumerable<Patient> Data, int TotalCount)>`
- **Description:** Tuple containing paged data and total count of all patients

#### Dependencies
- **External:** Dapper Query, Dapper ExecuteScalar, `SqliteException`
- **Internal:** `_dbConnection`, `_logger`, `_encryption.Decrypt()`
- **Side Effects:** 
  - Two database queries (data + count)
  - Logs errors on failure
  - Decrypts sensitive data for each patient in page

#### Testing Scenarios
1. **Happy Path:** 
   - Page 1, size 10 returns first 10 patients
   - Page 2, size 10 returns next 10 patients
   - Total count matches database record count
   - Offset calculation: (page - 1) * size
2. **Edge Cases:** 
   - Page 1, size larger than total records
   - Last page with partial results
   - Page beyond available data (returns empty)
   - Size = 1 (single record per page)
   - Size = 0 or negative
   - Page = 0 or negative
   - Very large page size (1000+)
3. **Error Cases:**
   - Database failure between count and data query
   - Decryption failure during iteration
   - Invalid SQL parameters

#### Mock Requirements
- Mock `IDbConnection.Query<Patient>()` for paged data
- Mock `IDbConnection.ExecuteScalar<int>()` for count
- Mock `IEncryptionService.Decrypt()` for each patient
- Verify correct offset calculation
- Test multiple database operations in sequence

---

### 5. AddAsync

**Type:** Public Async Method  
**Location:** Lines 113-143  
**Export:** Public (implements IPatientRepository)  
**Complexity:** Moderate

#### Signature
```csharp
public async Task AddAsync(Patient patient)
```

#### Parameters
- `patient: Patient` - Patient entity to add (with Id already set)

#### Returns
- **Type:** `Task`
- **Description:** Void (adds patient to database)

#### Dependencies
- **External:** Dapper Execute, `SqliteException`
- **Internal:** `_dbConnection`, `_logger`, `_encryption.Encrypt()`
- **Side Effects:** 
  - Inserts record into Patients table
  - Encrypts email and phone before storage
  - Logs errors on failure

#### Testing Scenarios
1. **Happy Path:** 
   - New patient with all fields populated
   - Email and phone encrypted before insert
   - All fields inserted correctly
2. **Edge Cases:** 
   - Patient with minimal required fields
   - Patient with null optional fields
   - Special characters in name/address
   - Unicode characters
   - Very long field values
3. **Error Cases:**
   - Duplicate patient ID (constraint violation)
   - Null patient object
   - Missing required fields
   - Encryption failure
   - Database insert failure
   - Connection closed during operation

#### Mock Requirements
- Mock `IDbConnection.Execute()` to verify INSERT statement
- Mock `IEncryptionService.Encrypt()` twice (email and phone)
- Verify encrypted values used in query, not plain text
- Mock logger for error scenarios
- Verify exception transformation (SqliteException → Exception)

---

### 6. UpdateAsync

**Type:** Public Async Method  
**Location:** Lines 145-176  
**Export:** Public (implements IPatientRepository)  
**Complexity:** Moderate

#### Signature
```csharp
public async Task UpdateAsync(Patient patient)
```

#### Parameters
- `patient: Patient` - Patient entity with updated data (Id must be set)

#### Returns
- **Type:** `Task`
- **Description:** Void (updates patient in database)

#### Dependencies
- **External:** Dapper Execute, `SqliteException`
- **Internal:** `_dbConnection`, `_logger`, `_encryption.Encrypt()`
- **Side Effects:** 
  - Updates existing record in Patients table
  - Encrypts email and phone before update
  - Logs errors on failure

#### Testing Scenarios
1. **Happy Path:** 
   - Existing patient updated successfully
   - All fields updated including encrypted ones
   - Email and phone re-encrypted with current values
2. **Edge Cases:** 
   - Update with same values (no-op but executes)
   - Update only some fields
   - Non-existent patient ID (silently succeeds in current implementation)
   - Update with empty/null optional fields
3. **Error Cases:**
   - Null patient object
   - Patient.Id is empty GUID
   - Encryption failure
   - Database update failure
   - Concurrent update conflict

#### Mock Requirements
- Mock `IDbConnection.Execute()` to verify UPDATE statement
- Mock `IEncryptionService.Encrypt()` twice (email and phone)
- Verify WHERE clause uses patient.Id correctly
- Mock logger for error scenarios
- Note: Current implementation doesn't verify if record exists before update

---

### 7. DeleteAsync

**Type:** Public Async Method  
**Location:** Lines 178-194  
**Export:** Public (implements IPatientRepository)  
**Complexity:** Simple

#### Signature
```csharp
public async Task DeleteAsync(Guid id)
```

#### Parameters
- `id: Guid` - Patient identifier to delete

#### Returns
- **Type:** `Task`
- **Description:** Void (deletes patient from database)

#### Dependencies
- **External:** Dapper Execute, `SqliteException`
- **Internal:** `_dbConnection`, `_logger`
- **Side Effects:** 
  - Deletes record from Patients table
  - Logs errors on failure
  - Permanent data removal

#### Testing Scenarios
1. **Happy Path:** 
   - Existing patient deleted successfully
   - Query uses parameterized @Id
2. **Edge Cases:** 
   - Non-existent patient ID (silently succeeds)
   - Empty GUID
   - Deleting already deleted patient
3. **Error Cases:**
   - Database connection failure
   - Foreign key constraints (if medical records exist)
   - Transaction rollback scenarios

#### Mock Requirements
- Mock `IDbConnection.Execute()` for DELETE statement
- Verify parameterized query with Id
- Mock logger for error scenarios
- Note: No verification if record existed before deletion

---

## Testing Strategy Recommendations

### High Priority Functions
1. **GetPagedAsync** - Complex logic with offset calculation and dual queries
2. **AddAsync/UpdateAsync** - Critical for data integrity, encryption must work correctly
3. **GetAllAsync/GetByIdAsync** - Most frequently used read operations
4. **DeleteAsync** - Permanent data removal requires careful testing

### Mock Strategy
- **IDbConnection:** Use Moq or NSubstitute to mock Dapper extension methods
  - Note: Dapper uses extension methods which can be tricky to mock
  - Consider using in-memory SQLite database for integration tests
- **IEncryptionService:** Mock to verify Encrypt/Decrypt calls and control output
- **ILogger:** Mock to verify error logging
- Consider creating a `TestDbConnection` wrapper for easier testing

### Test File Organization
```
MedicalRecords.Tests/
├── Infrastructure/
│   └── Repositories/
│       ├── PatientRepositoryTests.cs (Unit tests with mocks)
│       └── PatientRepositoryIntegrationTests.cs (With real SQLite in-memory)
└── TestHelpers/
    ├── MockDbConnectionFactory.cs
    └── TestDataBuilder.cs (For creating test Patient objects)
```

### Integration vs Unit Testing
- **Unit Tests:** Mock all dependencies (IDbConnection, IEncryptionService, ILogger)
- **Integration Tests:** Use in-memory SQLite database with real Dapper queries
- Recommend both approaches due to Dapper's extension method nature

### Data Encryption Testing
- Verify Encrypt called before INSERT/UPDATE
- Verify Decrypt called after SELECT
- Ensure plain text never sent to database
- Validate encryption round-trip in integration tests

### Error Handling Verification
- All SqliteException caught and logged
- Generic exceptions re-thrown after logging
- No sensitive data in error messages
- Appropriate exception types propagated

### Code Coverage Goals
- **Target:** 95%+ line coverage
- **Branch Coverage:** Test both success and failure paths
- **Exception Paths:** Verify all catch blocks execute correctly

### Concurrency Testing
- Test concurrent reads (should be safe)
- Test concurrent writes (potential conflicts)
- Verify thread-safety of shared resources

### Performance Considerations
- Test pagination with large datasets
- Verify encryption doesn't cause memory issues
- Test query performance with indexes
- Validate connection pooling behavior

