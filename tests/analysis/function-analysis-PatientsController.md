# Function Analysis: PatientsController.cs

**File:** `MedicalRecords/API/Controllers/PatientsController.cs`  
**Date:** October 28, 2025  
**Total Functions Found:** 6 (1 constructor, 5 action methods)

## Summary

The `PatientsController` class is an ASP.NET Core API controller that provides RESTful endpoints for patient management. It implements CRUD operations with proper HTTP verbs and status codes. The controller requires JWT authorization for all endpoints and handles error responses with appropriate status codes and error messages. It acts as the presentation layer, delegating business logic to the `IPatientService`.

## Function Inventory

### Constructor
- Total: 1
- Complexity: Simple

### API Action Methods
- Total: 5
- Complexity: Simple to Moderate

## Detailed Function Analysis

### 1. PatientsController (Constructor)

**Type:** Constructor  
**Location:** Lines 19-24  
**Export:** Public  
**Complexity:** Simple

#### Signature
```csharp
public PatientsController(IPatientService service, ILogger<PatientsController> logger)
```

#### Parameters
- `service: IPatientService` - Service layer for patient operations
- `logger: ILogger<PatientsController>` - Logger instance

#### Returns
- **Type:** N/A (Constructor)
- **Description:** Initializes controller with dependencies

#### Dependencies
- **External:** `IPatientService`, `ILogger<PatientsController>`
- **Internal:** None
- **Side Effects:** None (dependency injection only)

#### Testing Scenarios
1. **Happy Path:** 
   - Dependencies injected correctly
2. **Error Cases:**
   - Null service
   - Null logger

#### Mock Requirements
- Mock `IPatientService`
- Mock `ILogger<PatientsController>`

---

### 2. GetAll

**Type:** HTTP GET Action Method  
**Location:** Lines 25-40  
**Export:** Public (API endpoint: GET /api/patients)  
**Complexity:** Simple

#### Signature
```csharp
[HttpGet]
public async Task<IActionResult> GetAll()
```

#### Parameters
- None

#### Returns
- **Type:** `Task<IActionResult>`
- **Description:** 200 OK with patient list, or 500 on error

#### Dependencies
- **External:** None
- **Internal:** `_service.GetAllAsync()`, `_logger`
- **Side Effects:** 
  - Logs errors
  - Returns HTTP response

#### Testing Scenarios
1. **Happy Path:** 
   - Service returns patient list
   - Returns 200 OK with patients
2. **Edge Cases:** 
   - Empty patient list returns 200 OK with empty array
3. **Error Cases:**
   - Service throws exception
   - Returns 500 Internal Server Error
   - Error message: "An unexpected error occurred."
   - Verify error logged

#### Mock Requirements
- Mock `_service.GetAllAsync()` to return test data or throw
- Mock `_logger.LogError()` to verify logging
- Verify response status code and content

#### HTTP Response Validation
- Status Code: 200 (success), 500 (error)
- Content Type: application/json
- Response Body: Array of patients or error object

---

### 3. GetPaged

**Type:** HTTP GET Action Method  
**Location:** Lines 42-48  
**Export:** Public (API endpoint: GET /api/patients/paged)  
**Complexity:** Simple

#### Signature
```csharp
[HttpGet("paged")]
public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int size = 10)
```

#### Parameters
- `page: int` - Page number (default: 1) from query string
- `size: int` - Page size (default: 10) from query string

#### Returns
- **Type:** `Task<IActionResult>`
- **Description:** 200 OK with paged data and total count

#### Dependencies
- **External:** None
- **Internal:** `_service.GetPagedAsync()`
- **Side Effects:** Returns HTTP response

#### Testing Scenarios
1. **Happy Path:** 
   - Default parameters (page=1, size=10)
   - Custom parameters (page=2, size=20)
   - Returns 200 OK with { total, data }
2. **Edge Cases:** 
   - Page = 0 (should validate)
   - Size = 0 (should validate)
   - Negative values (should validate)
   - Very large size (1000+)
   - Page beyond available data
3. **Error Cases:**
   - Service throws exception (no error handling in current code)

#### Mock Requirements
- Mock `_service.GetPagedAsync()` to return test tuple
- Verify query parameter binding
- Verify response structure with total and data properties

#### Code Issues Noted
- **Missing error handling:** No try-catch block like other actions
- **No validation:** Negative or zero values not validated
- **Missing authorization check:** Should verify [Authorize] attribute applies

#### HTTP Response Validation
- Status Code: 200 (always, no error handling)
- Response Body: { total: number, data: Patient[] }

---

### 4. GetById

**Type:** HTTP GET Action Method  
**Location:** Lines 50-69  
**Export:** Public (API endpoint: GET /api/patients/{id})  
**Complexity:** Moderate

#### Signature
```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetById(Guid id)
```

#### Parameters
- `id: Guid` - Patient identifier from route parameter

#### Returns
- **Type:** `Task<IActionResult>`
- **Description:** 200 OK with patient, 404 Not Found, or 500 on error

#### Dependencies
- **External:** `NotFoundException` (custom exception)
- **Internal:** `_service.GetByIdAsync()`, `_logger`
- **Side Effects:** 
  - Logs errors
  - Returns HTTP response

#### Testing Scenarios
1. **Happy Path:** 
   - Existing patient ID returns 200 OK with patient
2. **Edge Cases:** 
   - Invalid GUID format (handled by model binding)
   - Empty GUID
3. **Error Cases:**
   - Patient not found (service returns null)
     - Returns 404 Not Found (line 56)
   - Service throws NotFoundException
     - Returns 404 with error message
   - Service throws other exception
     - Returns 500 with generic message
     - Error logged

#### Mock Requirements
- Mock `_service.GetByIdAsync()` to return patient, null, or throw
- Mock `_logger.LogError()` for exception scenarios
- Verify response status codes and error messages

#### HTTP Response Validation
- Status Code: 200 (found), 404 (not found), 500 (error)
- 404 Response: { message: "Patient with ID {id} not found." } (from NotFoundException)
- 500 Response: { message: "An unexpected error occurred." }

#### Exception Handling
- NotFoundException → 404 NotFound
- Generic Exception → 500 StatusCode

---

### 5. Create

**Type:** HTTP POST Action Method  
**Location:** Lines 72-91  
**Export:** Public (API endpoint: POST /api/patients)  
**Complexity:** Moderate

#### Signature
```csharp
[HttpPost]
public async Task<IActionResult> Create([FromBody] Patient patient)
```

#### Parameters
- `patient: Patient` - Patient data from request body (JSON)

#### Returns
- **Type:** `Task<IActionResult>`
- **Description:** 201 Created with location header, 400 Bad Request, or 500 on error

#### Dependencies
- **External:** Model validation
- **Internal:** `_service.CreateAsync()`, `_logger`
- **Side Effects:** 
  - Creates new patient
  - Logs errors
  - Returns HTTP response with Location header

#### Testing Scenarios
1. **Happy Path:** 
   - Valid patient data
   - Returns 201 Created
   - Location header: /api/patients/{id}
   - Response body contains created patient
2. **Edge Cases:** 
   - Patient with minimal required fields
   - Patient with all optional fields
3. **Error Cases:**
   - Invalid model state
     - Returns 400 BadRequest with ModelState errors
   - Service throws exception
     - Returns 500 with error message
     - Error logged

#### Mock Requirements
- Mock `_service.CreateAsync()` to return patient or throw
- Mock `_logger.LogError()` for exceptions
- Setup ModelState validation scenarios
- Verify CreatedAtAction response with correct route values

#### HTTP Response Validation
- Status Code: 201 (created), 400 (validation error), 500 (error)
- Location Header: Points to GetById action with new patient ID
- 201 Response Body: Created patient object
- 400 Response Body: ModelState validation errors

#### Model Validation
- Verify ModelState.IsValid check
- Test with missing required fields
- Test with invalid data types

#### Code Issues Noted
- Line 88: Extra periods in error message "creating patient. ."

---

### 6. Update

**Type:** HTTP PUT Action Method  
**Location:** Lines 94-120  
**Export:** Public (API endpoint: PUT /api/patients/{id})  
**Complexity:** Moderate

#### Signature
```csharp
[HttpPut("{id}")]
public async Task<IActionResult> Update(Guid id, [FromBody] Patient patient)
```

#### Parameters
- `id: Guid` - Patient identifier from route parameter
- `patient: Patient` - Updated patient data from request body

#### Returns
- **Type:** `Task<IActionResult>`
- **Description:** 204 No Content (success), 404 Not Found, 400 Bad Request, or 500 on error

#### Dependencies
- **External:** `NotFoundException`, Model validation
- **Internal:** `_service.UpdateAsync()`, `_logger`
- **Side Effects:** 
  - Updates existing patient
  - Logs errors and warnings
  - Returns HTTP response

#### Testing Scenarios
1. **Happy Path:** 
   - Valid patient data with existing ID
   - Returns 204 NoContent
   - No response body
2. **Edge Cases:** 
   - Patient.Id in body different from route parameter (service overwrites)
3. **Error Cases:**
   - Invalid model state
     - Returns 400 BadRequest
   - Service returns false (patient not found)
     - Returns 404 with message
   - Service throws NotFoundException
     - Returns 404 with exception message
     - Warning logged
   - Service throws other exception
     - Returns 500 with error message
     - Error logged

#### Mock Requirements
- Mock `_service.UpdateAsync()` to return bool or throw
- Mock `_logger.LogWarning()` for NotFoundException
- Mock `_logger.LogError()` for exceptions
- Setup ModelState validation
- Verify correct parameters passed to service

#### HTTP Response Validation
- Status Code: 204 (success), 404 (not found), 400 (validation), 500 (error)
- 204 Response: No content
- 404 Response: { message: "Patient with ID {id} not found." }
- 500 Response: { message: "An error occurred while updating the patient." }

#### Code Issues Noted
- Line 116: Error message says "driver" should be "patient"

---

### 7. Delete

**Type:** HTTP DELETE Action Method  
**Location:** Lines 122-143  
**Export:** Public (API endpoint: DELETE /api/patients/{id})  
**Complexity:** Moderate

#### Signature
```csharp
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(Guid id)
```

#### Parameters
- `id: Guid` - Patient identifier from route parameter

#### Returns
- **Type:** `Task<IActionResult>`
- **Description:** 204 No Content (success), 404 Not Found, or 500 on error

#### Dependencies
- **External:** `NotFoundException`
- **Internal:** `_service.DeleteAsync()`, `_logger`
- **Side Effects:** 
  - Deletes patient
  - Logs errors and warnings
  - Returns HTTP response

#### Testing Scenarios
1. **Happy Path:** 
   - Existing patient deleted
   - Returns 204 NoContent
2. **Edge Cases:** 
   - Empty GUID
3. **Error Cases:**
   - Service returns false (patient not found)
     - Returns 404 with message
   - Service throws NotFoundException
     - Returns 404 with exception message
     - Warning logged
   - Service throws other exception
     - Returns 500 with error message
     - Error logged

#### Mock Requirements
- Mock `_service.DeleteAsync()` to return bool or throw
- Mock `_logger.LogWarning()` for NotFoundException
- Mock `_logger.LogError()` for exceptions
- Verify correct ID passed to service

#### HTTP Response Validation
- Status Code: 204 (success), 404 (not found), 500 (error)
- 204 Response: No content
- 404 Response: { message: "Driver with ID {id} not found." } (BUG: should say Patient)
- 500 Response: { message: "An error occurred while deleting the patient." }

#### Code Issues Noted
- Line 130: Error message says "Driver" should be "Patient"

---

## Testing Strategy Recommendations

### High Priority Functions
1. **Create/Update** - Complex validation and error handling
2. **GetById** - Multiple response paths
3. **Delete** - Permanent operation requiring careful testing
4. **GetPaged** - Missing error handling needs to be added

### Mock Strategy
- **IPatientService:** Mock all service methods
- **ILogger:** Mock to verify logging calls
- **Controller Context:** Setup HttpContext for proper action result testing
- Use NUnit with FluentAssertions for readable assertions

### Test File Organization
```
MedicalRecords.Tests/
├── API/
│   └── Controllers/
│       └── PatientsControllerTests.cs
│           ├── Constructor tests
│           ├── GetAll tests
│           ├── GetPaged tests
│           ├── GetById tests
│           ├── Create tests
│           ├── Update tests
│           └── Delete tests
└── TestHelpers/
    └── ControllerTestHelper.cs (Setup controller context)
```

### HTTP Status Code Testing
Verify correct status codes returned:
- **200 OK:** GetAll, GetById (found), GetPaged
- **201 Created:** Create (success)
- **204 No Content:** Update (success), Delete (success)
- **400 Bad Request:** Create/Update with invalid ModelState
- **404 Not Found:** GetById/Update/Delete when not found
- **500 Internal Server Error:** All actions on unexpected exceptions

### Model Validation Testing
- Test with invalid Patient objects
- Test with null request body
- Test with missing required fields
- Verify ModelState.IsValid behavior

### Authorization Testing
- Verify [Authorize] attribute on controller
- Test all endpoints require authentication
- Test with missing JWT token (should return 401)
- Test with invalid token

### Error Message Consistency
Current issues to fix:
- Line 88: Remove extra periods
- Line 116: Change "driver" to "patient"
- Line 130: Change "Driver" to "Patient"

### Response Body Testing
- Verify JSON serialization
- Verify anonymous objects structure { message, total, data }
- Verify Location header on 201 Created
- Verify no content on 204 responses

### Integration Testing
- Test with real service layer (integration tests)
- Test full request/response pipeline
- Test authentication and authorization
- Test model binding from JSON

### Code Coverage Goals
- **Target:** 100% line coverage for controller actions
- **Branch Coverage:** All exception paths and null checks
- **Mock Verification:** All service calls verified

### GetPaged Issues to Address
**Critical:** Missing error handling
```csharp
// Current code has no try-catch
// Should add error handling like other actions
```

### Logging Verification
- Verify LogError called with correct parameters
- Verify LogWarning called for NotFoundException
- Ensure exception details logged but not exposed to client

### Action Result Testing
Use proper assertions for IActionResult:
- OkObjectResult → StatusCode 200, Value
- CreatedAtActionResult → StatusCode 201, ActionName, RouteValues, Value
- NoContentResult → StatusCode 204
- NotFoundObjectResult → StatusCode 404, Value
- BadRequestObjectResult → StatusCode 400, Value
- ObjectResult → StatusCode, Value

### Best Practices for Controller Testing
1. Test action results, not implementation
2. Verify status codes and response bodies
3. Test authorization attributes
4. Test model validation
5. Mock service layer completely
6. Verify logging behavior
7. Test error handling paths

