# Medical Records Management System
## System Requirements Document

**Version:** 1.0  
**Date:** October 28, 2025  
**Status:** Active Development  
**Technology Stack:** .NET 8, ASP.NET Core, SQLite, Angular

---

## Table of Contents

1. [Executive Summary](#1-executive-summary)
2. [System Overview](#2-system-overview)
3. [Functional Requirements](#3-functional-requirements)
4. [Non-Functional Requirements](#4-non-functional-requirements)
5. [Technical Architecture](#5-technical-architecture)
6. [Data Model](#6-data-model)
7. [API Specifications](#7-api-specifications)
8. [Security Requirements](#8-security-requirements)
9. [Infrastructure Requirements](#9-infrastructure-requirements)
10. [Integration Requirements](#10-integration-requirements)
11. [User Interface Requirements](#11-user-interface-requirements)
12. [Testing Requirements](#12-testing-requirements)
13. [Deployment Requirements](#13-deployment-requirements)
14. [Constraints and Assumptions](#14-constraints-and-assumptions)
15. [Future Enhancements](#15-future-enhancements)

---

## 1. Executive Summary

### 1.1 Purpose
The Medical Records Management System is a web-based application designed to manage patient information securely, providing healthcare facilities with a centralized platform for storing, retrieving, and managing patient records.

### 1.2 Scope
The system provides:
- Secure patient data management with encryption
- RESTful API for patient CRUD operations
- JWT-based authentication and authorization
- Integration with external medical records systems
- Responsive web interface for healthcare professionals
- Data pagination for handling large datasets

### 1.3 Key Stakeholders
- **Healthcare Professionals**: Primary users accessing patient information
- **System Administrators**: Managing system configuration and users
- **Patients**: Indirect stakeholders whose data is managed
- **IT Operations**: Responsible for deployment and maintenance

---

## 2. System Overview

### 2.1 System Context
The Medical Records Management System operates as a three-tier web application:
- **Presentation Layer**: Angular-based single-page application
- **Application Layer**: ASP.NET Core Web API
- **Data Layer**: SQLite database with encrypted sensitive data

### 2.2 Key Features
1. Patient demographic information management
2. Secure storage of sensitive data (email, phone numbers)
3. Medical record retrieval from external systems
4. Role-based access control via JWT tokens
5. Comprehensive error handling and logging
6. RESTful API following HTTP standards

### 2.3 System Boundaries
- **In Scope**:
  - Patient demographic data management
  - Authentication and authorization
  - Data encryption for PII
  - Integration with external medical records API
  - Audit logging
  
- **Out of Scope**:
  - Medical imaging storage
  - Appointment scheduling
  - Billing and insurance processing
  - Clinical decision support
  - Multi-facility management

---

## 3. Functional Requirements

### 3.1 Authentication and Authorization

#### FR-AUTH-001: User Authentication
**Priority:** Critical  
**Description:** System shall authenticate users via JWT token-based authentication.

**Acceptance Criteria:**
- Users provide username and password
- System validates credentials against stored user data
- Upon successful authentication, system generates JWT token valid for 1 hour
- Token includes user identity claims
- Failed authentication returns 401 Unauthorized

**Current Implementation:**
- Hardcoded credentials (admin/password) for development
- HMAC-SHA256 signing algorithm
- Configurable issuer and audience

**Notes:** Production implementation must replace hardcoded credentials with database-backed user management.

#### FR-AUTH-002: Token-Based Authorization
**Priority:** Critical  
**Description:** All patient data endpoints require valid JWT token.

**Acceptance Criteria:**
- Protected endpoints reject requests without valid token
- Expired tokens are rejected
- Token signature is validated
- System returns 401 for invalid/missing tokens

### 3.2 Patient Management

#### FR-PAT-001: Create Patient Record
**Priority:** High  
**Description:** System shall allow authorized users to create new patient records.

**Acceptance Criteria:**
- Required fields: Full Name, Date of Birth, Email, Phone, Address
- System generates unique GUID identifier for each patient
- Email and phone number are encrypted before storage
- Invalid data returns 400 Bad Request with validation errors
- Successful creation returns 201 Created with patient data and Location header
- System logs all creation operations

**Validation Rules:**
- Full Name: Required, max 200 characters
- Date of Birth: Valid date, not in future
- Email: Valid email format
- Phone: Valid phone number format
- Address: Required, max 500 characters

#### FR-PAT-002: Retrieve Patient Record
**Priority:** High  
**Description:** System shall allow retrieval of individual patient records by ID.

**Acceptance Criteria:**
- Accept GUID patient identifier
- Return decrypted patient data for authorized users
- Non-existent ID returns 404 Not Found
- Successful retrieval returns 200 OK with patient data
- System logs all access operations

#### FR-PAT-003: Update Patient Record
**Priority:** High  
**Description:** System shall allow modification of existing patient records.

**Acceptance Criteria:**
- Accept patient ID and updated data
- Validate all updated fields
- Re-encrypt sensitive data before storage
- Non-existent patient returns 404 Not Found
- Successful update returns 204 No Content
- System logs all modifications with timestamp

#### FR-PAT-004: Delete Patient Record
**Priority:** Medium  
**Description:** System shall allow soft or hard deletion of patient records.

**Acceptance Criteria:**
- Accept patient ID
- Verify patient exists before deletion
- Non-existent patient returns 404 Not Found
- Successful deletion returns 204 No Content
- System logs all deletion operations
- **Current Implementation:** Hard delete (permanent removal)

**Note:** Consider implementing soft delete for compliance with data retention regulations.

#### FR-PAT-005: List All Patients
**Priority:** High  
**Description:** System shall retrieve all patient records ordered by name.

**Acceptance Criteria:**
- Returns all patients sorted alphabetically by full name
- Decrypts sensitive data for display
- Empty database returns empty array with 200 OK
- System handles large datasets efficiently

#### FR-PAT-006: Paginated Patient Listing
**Priority:** High  
**Description:** System shall support pagination for patient record retrieval.

**Acceptance Criteria:**
- Accept page number and page size parameters
- Default: page=1, size=10
- Return requested page of data plus total count
- Response includes: `{ total: number, data: Patient[] }`
- Calculate correct offset: (page - 1) × size
- Handle requests beyond available data (return empty data)

### 3.3 Medical Records Integration

#### FR-MED-001: Retrieve External Medical Records
**Priority:** Medium  
**Description:** System shall retrieve medical records from external API.

**Acceptance Criteria:**
- Accept patient ID
- Forward user's JWT token to external API
- Retrieve medical record data via HTTP GET
- Return medical record if found (200 OK)
- Return null if not found or API unavailable
- Handle external API failures gracefully
- Log all external API calls

**External API Contract:**
- Endpoint: `GET /medicalrecords/{patientId}`
- Authentication: Bearer token (forwarded from user)
- Response: MedicalRecord object or 404

### 3.4 Data Encryption

#### FR-SEC-001: Encrypt Sensitive Data
**Priority:** Critical  
**Description:** System shall encrypt email and phone numbers before database storage.

**Acceptance Criteria:**
- Use AES-256 encryption algorithm
- Derive encryption key from configuration using SHA-256
- Encrypt data before INSERT/UPDATE operations
- Encrypted data stored as Base64 strings
- Encryption is transparent to API consumers

#### FR-SEC-002: Decrypt Sensitive Data
**Priority:** Critical  
**Description:** System shall decrypt sensitive data when retrieving patient records.

**Acceptance Criteria:**
- Decrypt email and phone on data retrieval
- Decryption is transparent to API consumers
- Failed decryption logs error and throws exception
- Maintains data integrity during round-trip (encrypt/decrypt)

---

## 4. Non-Functional Requirements

### 4.1 Performance Requirements

#### NFR-PERF-001: Response Time
**Priority:** High  
**Description:** API endpoints shall respond within acceptable time limits.

**Criteria:**
- Individual record retrieval: < 500ms
- Patient list retrieval: < 1 second for up to 1000 records
- Create/Update operations: < 1 second
- Pagination queries: < 1 second per page

#### NFR-PERF-002: Concurrency
**Priority:** Medium  
**Description:** System shall handle multiple concurrent users.

**Criteria:**
- Support minimum 50 concurrent users
- No data corruption under concurrent operations
- Thread-safe encryption/decryption operations
- Database connection pooling implemented

#### NFR-PERF-003: Scalability
**Priority:** Medium  
**Description:** System shall efficiently handle growing data volumes.

**Criteria:**
- Support up to 100,000 patient records
- Pagination implemented for large datasets
- Database indexed on frequently queried fields
- Response times remain consistent as data grows

### 4.2 Security Requirements

#### NFR-SEC-001: Data Encryption at Rest
**Priority:** Critical  
**Description:** Personally Identifiable Information must be encrypted in database.

**Criteria:**
- Email addresses encrypted using AES-256
- Phone numbers encrypted using AES-256
- Encryption keys stored securely in configuration
- Different encryption keys per environment

#### NFR-SEC-002: Authentication Security
**Priority:** Critical  
**Description:** System shall implement secure authentication mechanisms.

**Criteria:**
- JWT tokens use HMAC-SHA256 signing
- Tokens expire after 1 hour
- Signing key minimum 256 bits
- HTTPS enforced in production
- No credentials stored in client-side storage

#### NFR-SEC-003: Authorization
**Priority:** High  
**Description:** All sensitive endpoints require authentication.

**Criteria:**
- Patient endpoints require [Authorize] attribute
- Invalid/missing tokens return 401 Unauthorized
- Token validation on every protected request

#### NFR-SEC-004: Audit Logging
**Priority:** High  
**Description:** System shall log all security-relevant events.

**Criteria:**
- Log all authentication attempts (success/failure)
- Log all patient data access operations
- Log all create/update/delete operations
- Logs include: timestamp, user, action, result
- Logs stored securely with retention policy

### 4.3 Reliability Requirements

#### NFR-REL-001: Error Handling
**Priority:** High  
**Description:** System shall handle errors gracefully.

**Criteria:**
- All exceptions caught and logged
- User-friendly error messages returned
- No sensitive information in error responses
- Stack traces only in development environment
- 500 errors for unexpected exceptions

#### NFR-REL-002: Data Integrity
**Priority:** Critical  
**Description:** System shall maintain data consistency.

**Criteria:**
- Encryption/decryption round-trip maintains original data
- GUID uniqueness enforced
- Database constraints prevent orphaned records
- Validation before data persistence

### 4.4 Usability Requirements

#### NFR-USE-001: API Documentation
**Priority:** High  
**Description:** System shall provide comprehensive API documentation.

**Criteria:**
- Swagger/OpenAPI documentation available
- All endpoints documented with examples
- Request/response schemas defined
- Authentication requirements documented

#### NFR-USE-002: Error Messages
**Priority:** Medium  
**Description:** System shall return clear, actionable error messages.

**Criteria:**
- Validation errors specify field and reason
- HTTP status codes follow REST conventions
- Error response format consistent
- No technical jargon in user-facing messages

### 4.5 Maintainability Requirements

#### NFR-MAIN-001: Code Organization
**Priority:** Medium  
**Description:** System shall follow clean architecture principles.

**Criteria:**
- Separation of concerns (Controllers, Services, Repositories)
- Dependency injection throughout
- Interface-based abstractions
- Unit testable components

#### NFR-MAIN-002: Logging
**Priority:** High  
**Description:** System shall implement comprehensive logging using Serilog.

**Criteria:**
- Structured logging with log levels (Debug, Info, Warning, Error)
- File-based logging with daily rotation
- Console logging in development
- Configurable log levels per environment
- Log file location: `/logs/logYYYYMMDD.txt`

---

## 5. Technical Architecture

### 5.1 Architecture Pattern
**Pattern:** Layered Architecture (N-Tier)

#### Layers:
1. **Presentation Layer**
   - Angular SPA (patient-portal)
   - Communicates via HTTP/REST
   - Handles user interactions

2. **API Layer**
   - ASP.NET Core Web API
   - RESTful controllers
   - JWT authentication middleware
   - Exception handling middleware
   - Request/response validation

3. **Application Layer**
   - Business logic services
   - Service interfaces
   - Orchestration between API and data layers

4. **Domain Layer**
   - Domain models (Patient, MedicalRecord, UserLogin)
   - Business entities
   - Domain interfaces

5. **Infrastructure Layer**
   - Data access (Repositories)
   - External service integrations
   - Common services (Encryption)
   - Database initialization

### 5.2 Technology Stack

#### Backend
- **Framework:** .NET 8.0
- **API:** ASP.NET Core Web API
- **ORM:** Dapper (micro-ORM)
- **Database:** SQLite
- **Authentication:** Microsoft.AspNetCore.Authentication.JwtBearer
- **Logging:** Serilog with multiple sinks
- **Documentation:** Swagger/OpenAPI

#### Frontend
- **Framework:** Angular (latest version)
- **Language:** TypeScript
- **HTTP Client:** Angular HttpClient
- **Routing:** Angular Router
- **State Management:** RxJS

#### Development Tools
- **IDE:** JetBrains Rider / Visual Studio
- **Testing:** NUnit, Moq, FluentAssertions
- **Version Control:** Git
- **Package Management:** NuGet, npm

### 5.3 Design Patterns

#### Dependency Injection
- Constructor injection throughout
- Services registered in Program.cs
- Interface-based dependencies

#### Repository Pattern
- `IPatientRepository` interface
- `PatientRepository` implementation
- Separation of data access logic

#### Service Layer Pattern
- `IPatientService` interface
- `PatientService` implementation
- Business logic isolation

#### Middleware Pattern
- Exception handling middleware
- JWT authentication middleware
- Request/response logging

---

## 6. Data Model

### 6.1 Patient Entity

```csharp
public class Patient
{
    public Guid Id { get; set; }           // Primary Key, auto-generated
    public string FullName { get; set; }   // Required, max 200 chars
    public DateTime DateOfBirth { get; set; } // Required
    public string EncryptedEmail { get; set; } // Encrypted, required
    public string EncryptedPhone { get; set; } // Encrypted, required
    public string Address { get; set; }    // Required, max 500 chars
}
```

**Database Schema:**
```sql
CREATE TABLE Patients (
    Id TEXT PRIMARY KEY,              -- GUID stored as TEXT
    FullName TEXT NOT NULL,
    DateOfBirth TEXT NOT NULL,        -- ISO 8601 date format
    EncryptedEmail TEXT NOT NULL,     -- Base64 encrypted
    EncryptedPhone TEXT NOT NULL,     -- Base64 encrypted
    Address TEXT NOT NULL
)
```

**Indexes:**
```sql
CREATE INDEX idx_patients_fullname ON Patients(FullName);
```

### 6.2 Medical Record Entity

```csharp
public class MedicalRecord
{
    public Guid PatientId { get; set; }    // Foreign key to Patient
    public string Diagnosis { get; set; }  // Medical diagnosis
    public string Notes { get; set; }      // Clinical notes
    public DateTime LastUpdated { get; set; } // Last modification timestamp
}
```

**Note:** Currently retrieved from external API, not stored locally.

### 6.3 User Login Entity

```csharp
public class UserLogin
{
    public string Username { get; set; }   // User identifier
    public string Password { get; set; }   // Plain text (development only)
}
```

**Note:** Production implementation requires secure user storage with hashed passwords.

### 6.4 Data Validation Rules

| Field | Required | Min Length | Max Length | Format | Notes |
|-------|----------|------------|------------|--------|-------|
| FullName | Yes | 1 | 200 | Any | - |
| DateOfBirth | Yes | - | - | Date | Not in future |
| Email | Yes | - | 254 | Email | Valid email format |
| Phone | Yes | - | 20 | Phone | International formats supported |
| Address | Yes | 1 | 500 | Any | - |

---

## 7. API Specifications

### 7.1 Base URL
```
Development: http://localhost:5000/api
Production: https://{domain}/api
```

### 7.2 Authentication Endpoints

#### POST /api/auth/token
**Description:** Generate JWT authentication token

**Request Body:**
```json
{
  "username": "admin",
  "password": "password"
}
```

**Success Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Error Response (401 Unauthorized):**
```json
{
  "message": "Invalid credentials"
}
```

### 7.3 Patient Endpoints

All patient endpoints require `Authorization: Bearer {token}` header.

#### GET /api/patients
**Description:** Retrieve all patients

**Success Response (200 OK):**
```json
[
  {
    "id": "123e4567-e89b-12d3-a456-426614174000",
    "fullName": "John Doe",
    "dateOfBirth": "1990-01-15T00:00:00Z",
    "encryptedEmail": "john.doe@example.com",  // Decrypted for display
    "encryptedPhone": "+1-555-0100",
    "address": "123 Main St, City, State 12345"
  }
]
```

#### GET /api/patients/paged?page={page}&size={size}
**Description:** Retrieve paginated patient list

**Query Parameters:**
- `page` (optional, default: 1): Page number
- `size` (optional, default: 10): Records per page

**Success Response (200 OK):**
```json
{
  "total": 150,
  "data": [
    {
      "id": "123e4567-e89b-12d3-a456-426614174000",
      "fullName": "John Doe",
      "dateOfBirth": "1990-01-15T00:00:00Z",
      "encryptedEmail": "john.doe@example.com",
      "encryptedPhone": "+1-555-0100",
      "address": "123 Main St, City, State 12345"
    }
  ]
}
```

#### GET /api/patients/{id}
**Description:** Retrieve specific patient by ID

**Path Parameters:**
- `id` (required): Patient GUID

**Success Response (200 OK):**
```json
{
  "id": "123e4567-e89b-12d3-a456-426614174000",
  "fullName": "John Doe",
  "dateOfBirth": "1990-01-15T00:00:00Z",
  "encryptedEmail": "john.doe@example.com",
  "encryptedPhone": "+1-555-0100",
  "address": "123 Main St, City, State 12345"
}
```

**Error Response (404 Not Found):**
```json
{
  "message": "Patient with ID 123e4567-e89b-12d3-a456-426614174000 not found."
}
```

#### POST /api/patients
**Description:** Create new patient

**Request Body:**
```json
{
  "fullName": "Jane Smith",
  "dateOfBirth": "1985-03-20T00:00:00Z",
  "encryptedEmail": "jane.smith@example.com",
  "encryptedPhone": "+1-555-0101",
  "address": "456 Oak Ave, City, State 12345"
}
```

**Success Response (201 Created):**
```json
{
  "id": "234e5678-e89b-12d3-a456-426614174001",
  "fullName": "Jane Smith",
  "dateOfBirth": "1985-03-20T00:00:00Z",
  "encryptedEmail": "jane.smith@example.com",
  "encryptedPhone": "+1-555-0101",
  "address": "456 Oak Ave, City, State 12345"
}
```
**Headers:**
```
Location: /api/patients/234e5678-e89b-12d3-a456-426614174001
```

**Error Response (400 Bad Request):**
```json
{
  "errors": {
    "FullName": ["The FullName field is required."],
    "Email": ["The Email field is not a valid e-mail address."]
  }
}
```

#### PUT /api/patients/{id}
**Description:** Update existing patient

**Path Parameters:**
- `id` (required): Patient GUID

**Request Body:**
```json
{
  "fullName": "Jane Smith-Johnson",
  "dateOfBirth": "1985-03-20T00:00:00Z",
  "encryptedEmail": "jane.johnson@example.com",
  "encryptedPhone": "+1-555-0102",
  "address": "789 Elm St, City, State 12345"
}
```

**Success Response (204 No Content)**

**Error Responses:**
- 404 Not Found: Patient doesn't exist
- 400 Bad Request: Validation errors

#### DELETE /api/patients/{id}
**Description:** Delete patient

**Path Parameters:**
- `id` (required): Patient GUID

**Success Response (204 No Content)**

**Error Response (404 Not Found):**
```json
{
  "message": "Patient with ID 123e4567-e89b-12d3-a456-426614174000 not found."
}
```

### 7.4 HTTP Status Codes

| Code | Meaning | Usage |
|------|---------|-------|
| 200 | OK | Successful GET request |
| 201 | Created | Successful POST (creation) |
| 204 | No Content | Successful PUT/DELETE |
| 400 | Bad Request | Validation errors |
| 401 | Unauthorized | Missing/invalid authentication |
| 404 | Not Found | Resource doesn't exist |
| 500 | Internal Server Error | Unexpected errors |

---

## 8. Security Requirements

### 8.1 Authentication Implementation

#### Current State (Development)
- **Method:** Hardcoded credentials
- **Username:** admin
- **Password:** password
- **Token Type:** JWT (JSON Web Token)
- **Algorithm:** HMAC-SHA256
- **Expiration:** 1 hour

#### Production Requirements
- Database-backed user management
- Password hashing (bcrypt or PBKDF2)
- Account lockout after failed attempts
- Password complexity requirements
- Multi-factor authentication (MFA) support
- Password reset functionality
- User session management

### 8.2 Data Encryption

#### Encryption Algorithm
- **Algorithm:** AES (Advanced Encryption Standard)
- **Key Size:** 256-bit
- **Mode:** CBC (Cipher Block Chaining)
- **IV:** Zero IV (⚠️ Security concern - should use random IV)

#### Key Management
- **Derivation:** SHA-256 hash of configuration key
- **Storage:** Application configuration (appsettings.json)
- **Rotation:** Manual process required
- **Environment Separation:** Different keys per environment

#### Encrypted Fields
- Patient Email Address
- Patient Phone Number

#### Security Improvements Needed
1. Use random initialization vector (IV) per encryption
2. Implement key rotation mechanism
3. Use hardware security module (HSM) or key vault in production
4. Consider field-level encryption at database level

### 8.3 HTTPS/TLS Requirements

#### Production Requirements
- **Protocol:** TLS 1.2 or higher
- **Certificate:** Valid SSL/TLS certificate from trusted CA
- **HSTS:** HTTP Strict Transport Security enabled
- **Redirect:** All HTTP requests redirected to HTTPS

### 8.4 CORS Policy

Current configuration must be reviewed for:
- Allowed origins (restrict to known domains)
- Allowed methods (GET, POST, PUT, DELETE)
- Allowed headers
- Credentials support
- Preflight cache duration

### 8.5 Input Validation

#### Server-Side Validation
- All input validated before processing
- Data annotations on models
- Custom validation for business rules
- SQL injection prevention (parameterized queries via Dapper)
- XSS prevention (output encoding)

#### Sanitization
- Input sanitized before storage
- Output encoded for display
- HTML stripped from user inputs

### 8.6 Audit and Compliance

#### Logging Requirements
- User authentication events
- Patient data access (read)
- Patient data modifications (create/update/delete)
- Failed authorization attempts
- System errors and exceptions

#### Compliance Considerations
- **HIPAA**: Health Insurance Portability and Accountability Act
  - Encryption of PHI (Protected Health Information)
  - Audit logs
  - Access controls
  - Data retention policies
  
- **GDPR**: General Data Protection Regulation
  - Data subject rights (access, deletion)
  - Consent management
  - Data breach notification
  - Privacy by design

---

## 9. Infrastructure Requirements

### 9.1 Database Requirements

#### SQLite Configuration
- **File Location:** `patiens.db` (in application root)
- **Connection String:** `Data Source=patiens.db`
- **Journal Mode:** WAL (Write-Ahead Logging) recommended
- **Synchronous Mode:** NORMAL for performance
- **Backup Strategy:** File-based backups

#### Database Initialization
- Automatic table creation on first run
- Version controlled schema migrations needed
- Seed data for development environment

### 9.2 Logging Infrastructure

#### Serilog Configuration
**Sinks:**
- Console (development)
- File (all environments)
  - Path: `logs/log{Date}.txt`
  - Rolling: Daily
  - Retention: 30 days
  - Format: Compact JSON

**Log Levels:**
- Development: Debug
- Staging: Information
- Production: Warning

**Structured Logging:**
```csharp
_logger.LogInformation(
    "Patient {PatientId} accessed by user {UserId}", 
    patientId, 
    userId
);
```

### 9.3 Configuration Management

#### Configuration Sources (Priority Order)
1. Command-line arguments
2. Environment variables
3. User secrets (development)
4. appsettings.{Environment}.json
5. appsettings.json

#### Required Configuration Keys
```json
{
  "EncryptionKey": "string (min 32 chars)",
  "Jwt": {
    "Key": "string (min 32 chars)",
    "Issuer": "string",
    "Audience": "string"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=patiens.db"
  },
  "Serilog": {
    "MinimumLevel": "Information"
  }
}
```

### 9.4 External Service Dependencies

#### Medical Records API
- **Protocol:** HTTP/HTTPS
- **Authentication:** Bearer token (forwarded from user)
- **Endpoint:** Configurable base URL
- **Timeout:** 30 seconds
- **Retry Policy:** 3 attempts with exponential backoff
- **Circuit Breaker:** Implement for resilience

### 9.5 Server Requirements

#### Minimum Requirements
- **OS:** Windows Server 2019+, Linux (Ubuntu 20.04+), macOS
- **Runtime:** .NET 8.0 Runtime
- **CPU:** 2 cores
- **RAM:** 4 GB
- **Disk:** 20 GB (with log rotation)
- **Network:** 1 Gbps

#### Recommended Requirements
- **CPU:** 4 cores
- **RAM:** 8 GB
- **Disk:** 50 GB SSD
- **Redundancy:** Load balanced deployment

---

## 10. Integration Requirements

### 10.1 External Medical Records API

#### Integration Pattern
- **Type:** HTTP REST API
- **Authentication:** JWT token forwarding
- **Data Format:** JSON
- **Timeout Handling:** Graceful degradation

#### Error Handling
- Network failures: Return null, log error
- 404 Not Found: Return null (record doesn't exist)
- 401 Unauthorized: Token forwarding issue
- 500 Server Error: Log and return null
- Timeout: Log and return null after 30s

#### Contract
```
GET /medicalrecords/{patientId}
Authorization: Bearer {token}

Response 200:
{
  "patientId": "guid",
  "diagnosis": "string",
  "notes": "string",
  "lastUpdated": "datetime"
}

Response 404: Not found
```

### 10.2 Frontend Integration

#### API Client Requirements
- Base URL configuration
- JWT token management
- Automatic token refresh
- Request/response interceptors
- Error handling
- Loading states

#### Authentication Flow
1. User submits credentials
2. Frontend calls POST /api/auth/token
3. Store token in memory (not localStorage for security)
4. Include token in Authorization header for all requests
5. Handle 401 responses (redirect to login)
6. Clear token on logout

---

## 11. User Interface Requirements

### 11.1 Patient Portal (Angular SPA)

#### Core Modules
1. **Authentication Module**
   - Login component
   - Token management service
   - Auth guard for route protection

2. **Patients Module**
   - Patient list view (with pagination)
   - Patient detail view
   - Patient create/edit form
   - Patient delete confirmation

3. **Medical Records Module**
   - Medical record display
   - Integration with external API

#### Responsive Design
- Mobile-first approach
- Breakpoints: Mobile (< 768px), Tablet (768-1024px), Desktop (> 1024px)
- Touch-friendly controls
- Accessible keyboard navigation

#### Performance
- Lazy loading for modules
- Virtual scrolling for large lists
- Debounced search inputs
- Optimistic UI updates

### 11.2 User Experience Requirements

#### Navigation
- Clear breadcrumb navigation
- Contextual actions
- Keyboard shortcuts for power users
- Back button support

#### Feedback
- Loading indicators for async operations
- Success/error toast notifications
- Form validation messages
- Confirmation dialogs for destructive actions

#### Accessibility (WCAG 2.1 Level AA)
- Semantic HTML
- ARIA labels and roles
- Keyboard navigation
- Screen reader support
- Color contrast ratios
- Focus indicators

---

## 12. Testing Requirements

### 12.1 Unit Testing

#### Coverage Goals
- **Target:** 80% code coverage minimum
- **Critical Paths:** 100% coverage
- **Controllers:** All action methods
- **Services:** All business logic
- **Repositories:** Integration tests preferred

#### Testing Framework
- **Framework:** NUnit 3
- **Mocking:** Moq, NSubstitute
- **Assertions:** FluentAssertions
- **Test Data:** Builder pattern with TestDataBuilder

#### Test Categories
1. **Constructor Tests**: Dependency injection validation
2. **Happy Path Tests**: Normal operation scenarios
3. **Edge Case Tests**: Boundary conditions
4. **Error Handling Tests**: Exception scenarios
5. **Integration Tests**: Database operations with in-memory SQLite

### 12.2 Integration Testing

#### Scope
- API endpoint tests
- Database operations
- External API integration (with mocked endpoints)
- Authentication flow
- End-to-end scenarios

#### Tools
- Microsoft.AspNetCore.Mvc.Testing
- In-memory SQLite database
- Mock HTTP clients

### 12.3 Security Testing

#### Requirements
- **OWASP Top 10** vulnerability scanning
- SQL injection testing
- XSS testing
- Authentication bypass attempts
- Authorization testing
- Sensitive data exposure checks

### 12.4 Performance Testing

#### Load Testing
- Concurrent user simulation (50-100 users)
- API endpoint stress testing
- Database query performance
- Memory leak detection

#### Tools
- Apache JMeter or k6
- Application Insights
- Performance counters

---

## 13. Deployment Requirements

### 13.1 Deployment Environments

#### Development
- Local developer machines
- SQLite database
- Debug logging
- Hot reload enabled
- Swagger UI enabled

#### Staging
- Cloud-hosted or on-premise server
- Production-like configuration
- Encrypted connections
- Information level logging
- Limited access

#### Production
- High-availability setup
- Load balanced (optional)
- Database backups
- Warning/Error logging only
- HTTPS enforced
- Monitoring and alerting

### 13.2 Deployment Process

#### Backend API
```bash
# Build
dotnet publish -c Release -o ./publish

# Configuration
# Update appsettings.Production.json

# Deploy
# Copy publish folder to server
# Configure IIS/Nginx/Kestrel
# Start application
```

#### Frontend SPA
```bash
# Build
npm run build --prod

# Deploy
# Copy dist/ folder to web server
# Configure routing (fallback to index.html)
```

### 13.3 Continuous Integration/Deployment

#### CI Pipeline
1. Code commit to repository
2. Automated build
3. Run unit tests
4. Run integration tests
5. Code quality checks (linting, analysis)
6. Build artifacts
7. Publish to artifact repository

#### CD Pipeline
1. Retrieve artifacts
2. Deploy to staging
3. Run smoke tests
4. Manual approval gate
5. Deploy to production
6. Health checks
7. Rollback on failure

### 13.4 Monitoring and Alerting

#### Application Monitoring
- Response times
- Error rates
- Request throughput
- Database connection pool
- Memory usage
- CPU utilization

#### Alerts
- API errors (>5% error rate)
- Slow responses (>2s p95)
- Authentication failures (>10/minute)
- Database errors
- Disk space low (<20%)
- Service unavailable

#### Tools
- Application Insights (Azure)
- Prometheus + Grafana
- ELK Stack (Elasticsearch, Logstash, Kibana)
- Serilog sinks to centralized logging

---

## 14. Constraints and Assumptions

### 14.1 Technical Constraints

1. **Single Database Instance**
   - SQLite single-file database
   - No distributed transactions
   - Limited concurrent write operations
   - Not suitable for high-scale deployment (consider PostgreSQL/SQL Server)

2. **Authentication**
   - Currently hardcoded credentials (development only)
   - Single user model (no multi-user support)
   - No role-based access control granularity

3. **Encryption**
   - Zero IV reduces security (should be random)
   - Encryption key in configuration (should use key vault)
   - No key rotation mechanism

4. **External API Dependency**
   - Medical records retrieval depends on external availability
   - No local caching of medical records
   - Single point of failure for medical record access

### 14.2 Business Constraints

1. **Compliance**
   - Must meet HIPAA requirements for PHI
   - Must support data subject rights (GDPR)
   - Audit trail requirements

2. **User Base**
   - Designed for single healthcare facility
   - Not multi-tenant
   - English language only

3. **Data Retention**
   - No automated data archival
   - No soft delete implementation
   - Manual backup procedures

### 14.3 Assumptions

1. **Network**
   - Reliable network connectivity
   - Low latency (<100ms) to external medical records API
   - HTTPS available in production

2. **Users**
   - Users are trained healthcare professionals
   - Desktop/tablet primary access (mobile secondary)
   - Modern browsers (Chrome, Firefox, Safari, Edge)

3. **Data Volume**
   - <100,000 patients initially
   - <1,000 new patients per month
   - <10,000 API calls per day

4. **Availability**
   - 99% uptime acceptable (not mission-critical)
   - Planned maintenance windows allowed
   - Manual disaster recovery acceptable

---

## 15. Future Enhancements

### 15.1 Short-Term (3-6 months)

#### Priority 1: Authentication & Authorization
- Implement database-backed user management
- Add password hashing (bcrypt)
- Implement role-based access control (Doctor, Nurse, Admin)
- Add password reset functionality
- Implement account lockout after failed attempts

#### Priority 2: Security Improvements
- Implement random IV for encryption
- Integrate Azure Key Vault or similar for key management
- Add audit logging to database
- Implement soft delete for patients
- Add data retention policies

#### Priority 3: Testing & Quality
- Achieve 90% code coverage
- Implement automated integration tests
- Add performance benchmarking
- Set up CI/CD pipeline

### 15.2 Medium-Term (6-12 months)

#### Priority 1: Scalability
- Migrate from SQLite to PostgreSQL/SQL Server
- Implement caching layer (Redis)
- Add connection pooling optimization
- Implement background job processing

#### Priority 2: Features
- Advanced search and filtering
- Patient document upload/storage
- Appointment scheduling integration
- Email notifications
- Export functionality (PDF, CSV)
- Batch import of patient records

#### Priority 3: Monitoring & Operations
- Application Performance Monitoring (APM)
- Centralized logging (ELK Stack)
- Health check endpoints
- Automated backups
- Disaster recovery procedures

### 15.3 Long-Term (12+ months)

#### Priority 1: Advanced Features
- Multi-facility support (multi-tenancy)
- HL7/FHIR integration for medical records
- Clinical decision support
- Analytics and reporting dashboard
- Mobile native applications
- Offline mode support

#### Priority 2: AI/ML Capabilities
- Predictive analytics for patient care
- Natural language processing for medical notes
- Anomaly detection in patient data
- Automated data quality checks

#### Priority 3: Compliance & Governance
- SOC 2 Type II certification
- HITRUST certification
- Data loss prevention (DLP)
- Encryption key rotation automation
- Comprehensive audit trail with tamper protection

### 15.4 Technical Debt to Address

1. **Code Quality Issues Identified**
   - Fix typos in error messages (Driver → Patient, etc.)
   - Add null validation throughout
   - Implement proper async/await in repository layer
   - Remove duplicate using statements

2. **Architecture Improvements**
   - Implement CQRS pattern for read/write separation
   - Add domain events
   - Implement unit of work pattern
   - Add specification pattern for queries

3. **Testing Improvements**
   - Add mutation testing
   - Implement contract testing for external APIs
   - Add chaos engineering tests
   - Performance regression testing

---

## Appendices

### Appendix A: Glossary

| Term | Definition |
|------|------------|
| AES | Advanced Encryption Standard - symmetric encryption algorithm |
| API | Application Programming Interface |
| CRUD | Create, Read, Update, Delete operations |
| GDPR | General Data Protection Regulation |
| GUID | Globally Unique Identifier |
| HIPAA | Health Insurance Portability and Accountability Act |
| IV | Initialization Vector - random data used in encryption |
| JWT | JSON Web Token - compact URL-safe token format |
| ORM | Object-Relational Mapping |
| PHI | Protected Health Information |
| REST | Representational State Transfer architectural style |
| SPA | Single Page Application |
| TLS | Transport Layer Security |
| WCAG | Web Content Accessibility Guidelines |

### Appendix B: References

1. ASP.NET Core Documentation: https://docs.microsoft.com/aspnet/core
2. .NET 8 Documentation: https://docs.microsoft.com/dotnet
3. Dapper ORM: https://github.com/DapperLib/Dapper
4. NUnit Testing Framework: https://nunit.org
5. Angular Documentation: https://angular.io
6. OWASP Top 10: https://owasp.org/www-project-top-ten
7. HIPAA Security Rule: https://www.hhs.gov/hipaa/for-professionals/security

### Appendix C: Document Revision History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2025-10-28 | System Analysis | Initial document based on codebase analysis |

---

**Document Status:** Active  
**Next Review Date:** 2026-01-28  
**Owner:** Development Team  
**Approvers:** Product Owner, Technical Lead, Security Team

---

*This document was generated through comprehensive codebase analysis including source code review, test analysis, and architectural assessment.*

