# Medical Records Management System
## Agile Requirements: Epics, Features & User Stories

**Version:** 1.0  
**Date:** October 28, 2025  
**Project:** Medical Records Management System  
**Framework:** Agile/Scrum

---

## Table of Contents

1. [Overview](#overview)
2. [Epic 1: Patient Data Management](#epic-1-patient-data-management)
3. [Epic 2: Security & Authentication](#epic-2-security--authentication)
4. [Epic 3: Medical Records Integration](#epic-3-medical-records-integration)
5. [Epic 4: Data Security & Privacy](#epic-4-data-security--privacy)
6. [Epic 5: System Administration](#epic-5-system-administration)
7. [Epic 6: User Experience & Interface](#epic-6-user-experience--interface)
8. [Epic 7: Reporting & Analytics](#epic-7-reporting--analytics)
9. [Story Point Estimation Guide](#story-point-estimation-guide)
10. [Prioritization Matrix](#prioritization-matrix)

---

## Overview

This document organizes system requirements using Agile methodology:

- **Epics**: Large bodies of work that can be broken down into features
- **Features**: Specific capabilities that deliver value
- **User Stories**: Individual units of work from user perspective
- **Acceptance Criteria**: Testable conditions that must be met

### User Roles

| Role | Description |
|------|-------------|
| **Healthcare Provider** | Doctors, nurses, and medical staff accessing patient information |
| **Administrator** | System administrators managing users and configuration |
| **Patient** | Individuals whose medical records are stored (indirect user) |
| **System** | Automated processes and integrations |
| **API Consumer** | External systems or frontend applications using the API |

---

## Epic 1: Patient Data Management

**Epic Goal:** Enable healthcare providers to efficiently create, view, update, and manage patient demographic information.

**Business Value:** Core functionality for maintaining accurate patient records, reducing administrative burden, and ensuring data quality.

**Story Count:** 11 stories  
**Estimated Effort:** 34 story points

---

### Feature 1.1: Patient CRUD Operations

Create, Read, Update, and Delete patient records with full validation.

#### Story 1.1.1: Create New Patient Record

**As a** Healthcare Provider  
**I want to** create a new patient record with demographic information  
**So that** I can begin documenting a patient's medical history

**Priority:** High  
**Story Points:** 5  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I am an authenticated healthcare provider  
      **When** I submit a new patient form with all required fields  
      **Then** a new patient record is created with a unique GUID identifier

- [ ] **Given** I submit a patient form  
      **When** all required fields are valid  
      **Then** the system returns 201 Created with the patient data

- [ ] **Given** I submit a patient form  
      **When** required fields are missing  
      **Then** the system returns 400 Bad Request with specific validation errors

- [ ] **Given** I create a new patient  
      **When** the record is saved  
      **Then** sensitive fields (email, phone) are encrypted before storage

- [ ] **Given** I create a new patient  
      **When** the operation succeeds  
      **Then** the system logs the creation event with timestamp and user

- [ ] **Given** I create a new patient  
      **When** the operation succeeds  
      **Then** the response includes a Location header with the new patient's URL

**Validation Rules:**
- Full Name: Required, 1-200 characters
- Date of Birth: Required, valid date, not in future
- Email: Required, valid email format
- Phone: Required, valid phone format
- Address: Required, 1-500 characters

**Technical Notes:**
- Controller: `PatientsController.CreatePatient()`
- Service: `PatientService.CreatePatientAsync()`
- Repository: `PatientRepository.AddAsync()`

---

#### Story 1.1.2: View Individual Patient Details

**As a** Healthcare Provider  
**I want to** view a specific patient's complete information  
**So that** I can access their demographics before providing care

**Priority:** High  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I am an authenticated healthcare provider  
      **When** I request a patient by valid GUID  
      **Then** the system returns 200 OK with complete patient information

- [ ] **Given** I retrieve a patient  
      **When** the data is returned  
      **Then** sensitive fields (email, phone) are decrypted for display

- [ ] **Given** I request a patient by GUID  
      **When** the patient does not exist  
      **Then** the system returns 404 Not Found with a clear error message

- [ ] **Given** I request a patient  
      **When** the operation fails  
      **Then** the system logs the error with patient ID and error details

- [ ] **Given** I retrieve a patient  
      **When** the operation succeeds  
      **Then** the system logs the access event for audit purposes

**Error Messages:**
- "Patient with ID {guid} not found."

**Technical Notes:**
- Endpoint: `GET /api/patients/{id}`
- Controller: `PatientsController.GetPatient()`
- Service: `PatientService.GetPatientByIdAsync()`

---

#### Story 1.1.3: Update Patient Information

**As a** Healthcare Provider  
**I want to** update a patient's demographic information  
**So that** I can keep their records current and accurate

**Priority:** High  
**Story Points:** 5  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I am an authenticated healthcare provider  
      **When** I submit updated patient data with a valid ID  
      **Then** the patient record is updated in the database

- [ ] **Given** I update a patient  
      **When** all validation passes  
      **Then** the system returns 204 No Content

- [ ] **Given** I update a patient  
      **When** the patient ID does not exist  
      **Then** the system returns 404 Not Found

- [ ] **Given** I update a patient  
      **When** validation fails  
      **Then** the system returns 400 Bad Request with specific field errors

- [ ] **Given** I update sensitive fields (email, phone)  
      **When** the record is saved  
      **Then** the new values are re-encrypted before storage

- [ ] **Given** I update a patient  
      **When** the operation succeeds  
      **Then** the system logs the modification with changed fields and timestamp

**Technical Notes:**
- Endpoint: `PUT /api/patients/{id}`
- Controller: `PatientsController.UpdatePatient()`
- Service: `PatientService.UpdatePatientAsync()`

---

#### Story 1.1.4: Delete Patient Record

**As a** Healthcare Provider  
**I want to** remove a patient record from the system  
**So that** I can correct data entry errors or comply with deletion requests

**Priority:** Medium  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I am an authenticated healthcare provider  
      **When** I request deletion of a valid patient ID  
      **Then** the patient record is permanently removed from the database

- [ ] **Given** I delete a patient  
      **When** the deletion succeeds  
      **Then** the system returns 204 No Content

- [ ] **Given** I delete a patient  
      **When** the patient ID does not exist  
      **Then** the system returns 404 Not Found

- [ ] **Given** I delete a patient  
      **When** the operation succeeds  
      **Then** the system logs the deletion event with patient ID and timestamp

- [ ] **Given** a patient is deleted  
      **When** I try to retrieve the same patient  
      **Then** the system returns 404 Not Found

**Technical Notes:**
- Endpoint: `DELETE /api/patients/{id}`
- Current Implementation: Hard delete (permanent removal)
- Future Enhancement: Implement soft delete for compliance

---

### Feature 1.2: Patient Listing & Search

Retrieve and browse patient records efficiently.

#### Story 1.2.1: View All Patients

**As a** Healthcare Provider  
**I want to** see a list of all patients  
**So that** I can browse and select the patient I need to work with

**Priority:** High  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I am an authenticated healthcare provider  
      **When** I request the patient list  
      **Then** the system returns all patients sorted alphabetically by full name

- [ ] **Given** I retrieve the patient list  
      **When** the request succeeds  
      **Then** the system returns 200 OK with an array of patient objects

- [ ] **Given** I retrieve the patient list  
      **When** sensitive data is included  
      **Then** email and phone fields are decrypted for display

- [ ] **Given** the database is empty  
      **When** I request the patient list  
      **Then** the system returns 200 OK with an empty array

- [ ] **Given** I retrieve the patient list  
      **When** the operation succeeds  
      **Then** the system logs the list access event

**Technical Notes:**
- Endpoint: `GET /api/patients`
- Controller: `PatientsController.GetAllPatients()`
- Service: `PatientService.GetAllPatientsAsync()`
- Sorting: Alphabetical by FullName

---

#### Story 1.2.2: Paginated Patient Listing

**As a** Healthcare Provider  
**I want to** view patients in pages  
**So that** I can efficiently navigate through large patient databases

**Priority:** High  
**Story Points:** 5  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** I am an authenticated healthcare provider  
      **When** I request a specific page of patients  
      **Then** the system returns only the requested page of data

- [ ] **Given** I request paginated data  
      **When** I don't specify page or size  
      **Then** the system defaults to page 1 with size 10

- [ ] **Given** I request paginated data  
      **When** the request succeeds  
      **Then** the response includes total count and data array: `{ total: number, data: Patient[] }`

- [ ] **Given** I request page 2 with size 10  
      **When** there are 25 total patients  
      **Then** the system returns patients 11-20

- [ ] **Given** I request a page beyond available data  
      **When** there are no records for that page  
      **Then** the system returns empty data array with correct total count

- [ ] **Given** I request paginated data  
      **When** patients are returned  
      **Then** they are sorted alphabetically by full name

**Technical Notes:**
- Endpoint: `GET /api/patients/paged?page={page}&size={size}`
- Default: page=1, size=10
- Calculation: offset = (page - 1) × size

**API Example:**
```
GET /api/patients/paged?page=3&size=20

Response:
{
  "total": 150,
  "data": [ /* 20 patient objects */ ]
}
```

---

### Feature 1.3: Data Validation & Quality

Ensure data integrity and quality.

#### Story 1.3.1: Email Address Validation

**As a** Healthcare Provider  
**I want to** ensure email addresses are valid  
**So that** I can reliably contact patients electronically

**Priority:** Medium  
**Story Points:** 2  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I submit a patient form  
      **When** the email is in valid format (name@domain.ext)  
      **Then** the system accepts the email

- [ ] **Given** I submit a patient form  
      **When** the email is missing @ symbol  
      **Then** the system returns 400 with "Invalid email format" error

- [ ] **Given** I submit a patient form  
      **When** the email is missing domain  
      **Then** the system returns 400 with validation error

- [ ] **Given** I submit a patient form  
      **When** the email field is empty  
      **Then** the system returns 400 with "Email is required" error

**Validation Examples:**
- ✅ Valid: `john.doe@example.com`, `patient+test@hospital.org`
- ❌ Invalid: `notanemail`, `missing@domain`, `@nodomain.com`

---

#### Story 1.3.2: Date of Birth Validation

**As a** Healthcare Provider  
**I want to** ensure dates of birth are valid  
**So that** patient ages are calculated correctly

**Priority:** Medium  
**Story Points:** 2  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I submit a patient form  
      **When** the date of birth is a valid past date  
      **Then** the system accepts the date

- [ ] **Given** I submit a patient form  
      **When** the date of birth is in the future  
      **Then** the system returns 400 with "Date of birth cannot be in the future" error

- [ ] **Given** I submit a patient form  
      **When** the date of birth is invalid (e.g., February 30)  
      **Then** the system returns 400 with validation error

- [ ] **Given** I submit a patient form  
      **When** the date of birth is missing  
      **Then** the system returns 400 with "Date of birth is required" error

**Date Format:** ISO 8601 (YYYY-MM-DD)

---

#### Story 1.3.3: Required Field Validation

**As a** System  
**I want to** validate all required fields  
**So that** patient records are complete and usable

**Priority:** High  
**Story Points:** 2  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I submit a patient form  
      **When** Full Name is missing  
      **Then** the system returns 400 with "Full Name is required"

- [ ] **Given** I submit a patient form  
      **When** Address is missing  
      **Then** the system returns 400 with "Address is required"

- [ ] **Given** I submit a patient form  
      **When** Phone is missing  
      **Then** the system returns 400 with "Phone is required"

- [ ] **Given** I submit a patient form  
      **When** multiple fields are missing  
      **Then** the system returns all validation errors in a single response

**Required Fields:**
- Full Name
- Date of Birth
- Email
- Phone
- Address

---

---

## Epic 2: Security & Authentication

**Epic Goal:** Secure the application with robust authentication and authorization mechanisms to protect patient data.

**Business Value:** Compliance with healthcare regulations (HIPAA), protection of sensitive patient information, and prevention of unauthorized access.

**Story Count:** 8 stories  
**Estimated Effort:** 34 story points

---

### Feature 2.1: User Authentication

JWT-based token authentication system.

#### Story 2.1.1: Generate Authentication Token

**As a** Healthcare Provider  
**I want to** log in with username and password  
**So that** I can access the patient management system

**Priority:** Critical  
**Story Points:** 5  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I am an unauthenticated user  
      **When** I submit valid credentials (username and password)  
      **Then** the system generates a JWT token

- [ ] **Given** I submit valid credentials  
      **When** authentication succeeds  
      **Then** the system returns 200 OK with token in response body: `{ "token": "jwt_string" }`

- [ ] **Given** I submit invalid credentials  
      **When** authentication fails  
      **Then** the system returns 401 Unauthorized

- [ ] **Given** I submit valid credentials  
      **When** a token is generated  
      **Then** the token is signed with HMAC-SHA256 algorithm

- [ ] **Given** I submit valid credentials  
      **When** a token is generated  
      **Then** the token expires after 1 hour

- [ ] **Given** I submit valid credentials  
      **When** a token is generated  
      **Then** the token includes issuer and audience claims

**Current Implementation:**
- Hardcoded credentials: username=`admin`, password=`password`
- Algorithm: HMAC-SHA256
- Expiration: 1 hour

**Technical Notes:**
- Endpoint: `POST /api/auth/token`
- Controller: `AuthController.GenerateToken()`
- Token includes: issuer, audience, expiration

**Security Note:** Production implementation requires database-backed user management with password hashing.

---

#### Story 2.1.2: Validate Authentication Token

**As a** System  
**I want to** validate JWT tokens on protected endpoints  
**So that** only authenticated users can access patient data

**Priority:** Critical  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I make a request to a protected endpoint  
      **When** I include a valid token in Authorization header  
      **Then** the system allows the request

- [ ] **Given** I make a request to a protected endpoint  
      **When** I don't include an Authorization header  
      **Then** the system returns 401 Unauthorized

- [ ] **Given** I make a request to a protected endpoint  
      **When** I include an invalid token  
      **Then** the system returns 401 Unauthorized

- [ ] **Given** I make a request to a protected endpoint  
      **When** I include an expired token  
      **Then** the system returns 401 Unauthorized

- [ ] **Given** I include a token  
      **When** the token signature is invalid  
      **Then** the system returns 401 Unauthorized

**Authorization Header Format:**
```
Authorization: Bearer {jwt_token}
```

**Protected Endpoints:**
- All `/api/patients/*` endpoints

---

#### Story 2.1.3: Decode and Verify Token Claims

**As a** System  
**I want to** decode JWT tokens and verify claims  
**So that** I can extract user identity and validate token integrity

**Priority:** High  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I receive a valid JWT token  
      **When** I decode it  
      **Then** the system extracts the token claims (issuer, audience, expiration)

- [ ] **Given** I receive a malformed token  
      **When** I attempt to decode it  
      **Then** the system throws SecurityTokenMalformedException

- [ ] **Given** I decode a token  
      **When** the token is valid  
      **Then** the system can read individual claims (subject, expiration, etc.)

- [ ] **Given** I decode a token  
      **When** the issuer doesn't match configuration  
      **Then** the system rejects the token (in production)

**Technical Notes:**
- Method: `AuthController.DecodeToken()`
- Library: System.IdentityModel.Tokens.Jwt
- Exception: Microsoft.IdentityModel.Tokens.SecurityTokenMalformedException

---

### Feature 2.2: Authorization & Access Control

Control access to resources based on authentication.

#### Story 2.2.1: Protect Patient Endpoints

**As a** System Administrator  
**I want to** require authentication for all patient data endpoints  
**So that** unauthorized users cannot access sensitive patient information

**Priority:** Critical  
**Story Points:** 2  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** all patient endpoints  
      **When** configured  
      **Then** they require [Authorize] attribute

- [ ] **Given** an unauthenticated user  
      **When** they attempt to access any patient endpoint  
      **Then** the system returns 401 Unauthorized

- [ ] **Given** an authenticated user  
      **When** they access a patient endpoint  
      **Then** the system allows the request

**Protected Endpoints:**
- `GET /api/patients`
- `GET /api/patients/{id}`
- `GET /api/patients/paged`
- `POST /api/patients`
- `PUT /api/patients/{id}`
- `DELETE /api/patients/{id}`

---

#### Story 2.2.2: Constructor Dependency Validation

**As a** System  
**I want to** validate constructor dependencies  
**So that** services fail fast with clear errors if misconfigured

**Priority:** Medium  
**Story Points:** 3  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** PatientService is instantiated  
      **When** any constructor parameter is null  
      **Then** the system throws ArgumentNullException with parameter name

- [ ] **Given** PatientsController is instantiated  
      **When** any constructor parameter is null  
      **Then** the system throws ArgumentNullException with parameter name

- [ ] **Given** AuthController is instantiated  
      **When** configuration parameter is null  
      **Then** the system throws ArgumentNullException with parameter name

**Validated Dependencies:**
- PatientService: repository, logger, httpClient, httpContextAccessor
- PatientsController: service, logger
- AuthController: configuration

**Technical Implementation:**
```csharp
_repository = repository ?? throw new ArgumentNullException(nameof(repository));
```

---

### Feature 2.3: Audit & Logging

Track authentication and authorization events.

#### Story 2.3.1: Log Authentication Attempts

**As a** Security Administrator  
**I want to** log all authentication attempts  
**So that** I can detect suspicious activity and investigate security incidents

**Priority:** High  
**Story Points:** 3  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** a user attempts to log in  
      **When** authentication succeeds  
      **Then** the system logs: timestamp, username, success status

- [ ] **Given** a user attempts to log in  
      **When** authentication fails  
      **Then** the system logs: timestamp, username, failure reason

- [ ] **Given** authentication events are logged  
      **When** stored  
      **Then** logs include IP address of requester

- [ ] **Given** authentication events are logged  
      **When** stored  
      **Then** logs are written to file with daily rotation

**Log Format:**
```
[Timestamp] [Level] Authentication attempt: user={username}, success={bool}, ip={address}
```

---

#### Story 2.3.2: Log Patient Data Access

**As a** Compliance Officer  
**I want to** log all patient data access  
**So that** I can audit who viewed which patient records

**Priority:** High  
**Story Points:** 5  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** a user retrieves a patient record  
      **When** the operation succeeds  
      **Then** the system logs: timestamp, user, patient ID, operation type

- [ ] **Given** a user creates/updates/deletes a patient  
      **When** the operation succeeds  
      **Then** the system logs: timestamp, user, patient ID, operation type, changed fields

- [ ] **Given** audit logs are created  
      **When** stored  
      **Then** they include user identity from JWT token

- [ ] **Given** audit logs are created  
      **When** stored  
      **Then** they are immutable and cannot be modified

**Log Operations:**
- CREATE: New patient record
- READ: View patient details
- UPDATE: Modify patient data
- DELETE: Remove patient record
- LIST: View patient list

---

#### Story 2.3.3: Log Failed Authorization Attempts

**As a** Security Administrator  
**I want to** log failed authorization attempts  
**So that** I can detect potential security breaches

**Priority:** Medium  
**Story Points:** 3  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** a user accesses a protected endpoint without token  
      **When** the request is rejected  
      **Then** the system logs: timestamp, endpoint, IP address, reason="missing token"

- [ ] **Given** a user accesses a protected endpoint with invalid token  
      **When** the request is rejected  
      **Then** the system logs: timestamp, endpoint, IP address, reason="invalid token"

- [ ] **Given** a user accesses a protected endpoint with expired token  
      **When** the request is rejected  
      **Then** the system logs: timestamp, endpoint, IP address, reason="expired token"

**Alert Thresholds:**
- >10 failed attempts in 1 minute: Potential brute force attack
- >100 failed attempts in 1 hour: DDoS attempt

---

---

## Epic 3: Medical Records Integration

**Epic Goal:** Integrate with external medical records system to provide comprehensive patient information.

**Business Value:** Centralized access to patient medical history, reducing time to locate records and improving care quality.

**Story Count:** 5 stories  
**Estimated Effort:** 21 story points

---

### Feature 3.1: External API Integration

Retrieve medical records from external systems.

#### Story 3.1.1: Retrieve Medical Record by Patient ID

**As a** Healthcare Provider  
**I want to** retrieve a patient's medical records from the external system  
**So that** I can view their complete medical history

**Priority:** High  
**Story Points:** 5  
**Sprint:** 3

**Acceptance Criteria:**

- [ ] **Given** I am an authenticated healthcare provider  
      **When** I request medical records for a valid patient ID  
      **Then** the system calls the external API with the patient ID

- [ ] **Given** I request medical records  
      **When** the external API returns data  
      **Then** the system returns 200 OK with the medical record object

- [ ] **Given** I request medical records  
      **When** the external API returns 404 Not Found  
      **Then** the system returns null (record doesn't exist)

- [ ] **Given** I request medical records  
      **When** I make the request  
      **Then** my JWT token is forwarded to the external API in Authorization header

- [ ] **Given** I request medical records  
      **When** the external API call is made  
      **Then** the system logs: timestamp, patient ID, API endpoint, result

**Technical Notes:**
- Service: `PatientService.GetPatientMedicalRecordAsync()`
- External Endpoint: `GET /medicalrecords/{patientId}`
- Authentication: JWT token forwarding

---

#### Story 3.1.2: Handle External API Failures

**As a** System  
**I want to** gracefully handle external API failures  
**So that** the application remains functional even when the external system is unavailable

**Priority:** High  
**Story Points:** 5  
**Sprint:** 3

**Acceptance Criteria:**

- [ ] **Given** I request medical records  
      **When** the external API is unavailable (network error)  
      **Then** the system returns null and logs the error

- [ ] **Given** I request medical records  
      **When** the external API times out (>30 seconds)  
      **Then** the system returns null and logs timeout

- [ ] **Given** I request medical records  
      **When** the external API returns 500 Internal Server Error  
      **Then** the system returns null and logs the error

- [ ] **Given** I request medical records  
      **When** the external API returns 401 Unauthorized  
      **Then** the system logs "Authentication failed with external API"

- [ ] **Given** external API failures  
      **When** they occur  
      **Then** the patient management functionality remains operational

**Error Handling:**
- Network failures: Log and return null
- Timeouts: 30 second timeout, log and return null
- HTTP errors: Log status code and return null
- No exception thrown to caller

---

#### Story 3.1.3: Configure External API Endpoint

**As a** System Administrator  
**I want to** configure the external medical records API endpoint  
**So that** I can point to different environments (dev, staging, production)

**Priority:** Medium  
**Story Points:** 2  
**Sprint:** 3

**Acceptance Criteria:**

- [ ] **Given** the application configuration  
      **When** loaded  
      **Then** the external API base URL is read from configuration

- [ ] **Given** different environments  
      **When** deployed  
      **Then** each environment can have a different external API URL

- [ ] **Given** the external API URL is misconfigured  
      **When** the application starts  
      **Then** the system logs a warning about missing configuration

**Configuration Example:**
```json
{
  "ExternalApis": {
    "MedicalRecords": {
      "BaseUrl": "https://api.medical-records.example.com",
      "Timeout": 30
    }
  }
}
```

---

### Feature 3.2: Medical Record Display

Present medical record data to users.

#### Story 3.2.1: Display Medical Record Details

**As a** Healthcare Provider  
**I want to** view medical record details in a readable format  
**So that** I can quickly review a patient's medical history

**Priority:** Medium  
**Story Points:** 5  
**Sprint:** 3

**Acceptance Criteria:**

- [ ] **Given** I retrieve a medical record  
      **When** data is returned  
      **Then** I can see: patient ID, diagnosis, notes, last updated date

- [ ] **Given** I view medical record details  
      **When** displayed  
      **Then** the last updated timestamp is in a human-readable format

- [ ] **Given** I view medical record details  
      **When** no record exists  
      **Then** I see a message "No medical records found for this patient"

**Medical Record Fields:**
- Patient ID (GUID)
- Diagnosis (string)
- Notes (string)
- Last Updated (datetime)

---

#### Story 3.2.2: Indicate External Data Source

**As a** Healthcare Provider  
**I want to** know when data comes from an external system  
**So that** I understand the data source and potential latency

**Priority:** Low  
**Story Points:** 2  
**Sprint:** 4

**Acceptance Criteria:**

- [ ] **Given** I view medical records  
      **When** the data is from an external API  
      **Then** the UI indicates "Data retrieved from external system"

- [ ] **Given** I view medical records  
      **When** the external API is slow  
      **Then** I see a loading indicator during retrieval

- [ ] **Given** I view medical records  
      **When** the external API fails  
      **Then** I see an error message "Unable to retrieve medical records at this time"

---

#### Story 3.2.3: Cache Medical Record Data

**As a** System  
**I want to** cache recently retrieved medical records  
**So that** I can reduce external API calls and improve response times

**Priority:** Low  
**Story Points:** 8  
**Sprint:** Future

**Acceptance Criteria:**

- [ ] **Given** I retrieve a medical record  
      **When** fetched from external API  
      **Then** the system caches the result for 5 minutes

- [ ] **Given** I retrieve a medical record  
      **When** a cached version exists and is <5 minutes old  
      **Then** the system returns the cached version

- [ ] **Given** I retrieve a medical record  
      **When** the cached version is >5 minutes old  
      **Then** the system fetches fresh data from the external API

- [ ] **Given** cached medical records  
      **When** memory pressure is high  
      **Then** the system evicts least recently used entries

**Technical Implementation:**
- Caching Strategy: Memory cache with sliding expiration
- TTL: 5 minutes
- Key: Patient ID
- Eviction: LRU (Least Recently Used)

**Note:** Currently not implemented (future enhancement)

---

---

## Epic 4: Data Security & Privacy

**Epic Goal:** Protect sensitive patient information through encryption and secure data handling practices.

**Business Value:** Compliance with HIPAA regulations, protection of patient privacy, prevention of data breaches.

**Story Count:** 6 stories  
**Estimated Effort:** 26 story points

---

### Feature 4.1: Data Encryption

Encrypt personally identifiable information (PII).

#### Story 4.1.1: Encrypt Email Addresses

**As a** System  
**I want to** encrypt patient email addresses before storage  
**So that** unauthorized database access doesn't expose contact information

**Priority:** Critical  
**Story Points:** 5  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I create or update a patient record  
      **When** saving to the database  
      **Then** the email address is encrypted using AES-256

- [ ] **Given** an encrypted email  
      **When** stored  
      **Then** it is encoded as a Base64 string

- [ ] **Given** I encrypt an email  
      **When** I later decrypt it  
      **Then** I get the exact original email address

- [ ] **Given** encryption occurs  
      **When** processing  
      **Then** the encryption key is derived from configuration using SHA-256

**Technical Notes:**
- Algorithm: AES (Advanced Encryption Standard)
- Key Size: 256-bit
- Encoding: Base64
- Service: `EncryptionService.Encrypt()`

---

#### Story 4.1.2: Encrypt Phone Numbers

**As a** System  
**I want to** encrypt patient phone numbers before storage  
**So that** unauthorized database access doesn't expose contact information

**Priority:** Critical  
**Story Points:** 5  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I create or update a patient record  
      **When** saving to the database  
      **Then** the phone number is encrypted using AES-256

- [ ] **Given** an encrypted phone number  
      **When** stored  
      **Then** it is encoded as a Base64 string

- [ ] **Given** I encrypt a phone number  
      **When** I later decrypt it  
      **Then** I get the exact original phone number

- [ ] **Given** encryption occurs  
      **When** processing  
      **Then** the same encryption key is used as for email addresses

**Technical Notes:**
- Same encryption service as email
- Consistent encryption/decryption process

---

#### Story 4.1.3: Decrypt Sensitive Data on Retrieval

**As a** Healthcare Provider  
**I want to** see decrypted email and phone numbers  
**So that** I can contact patients without manual decryption

**Priority:** Critical  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I retrieve a patient record  
      **When** displayed  
      **Then** the email address is automatically decrypted

- [ ] **Given** I retrieve a patient record  
      **When** displayed  
      **Then** the phone number is automatically decrypted

- [ ] **Given** decryption fails  
      **When** processing  
      **Then** the system logs the error and throws an exception

- [ ] **Given** I retrieve multiple patients  
      **When** displayed  
      **Then** all email and phone fields are decrypted

**Technical Notes:**
- Decryption is transparent to API consumers
- Service: `EncryptionService.Decrypt()`
- Handles: Base64 decoding → AES decryption → UTF-8 string

---

### Feature 4.2: Encryption Key Management

Secure management of encryption keys.

#### Story 4.2.1: Configure Encryption Key

**As a** System Administrator  
**I want to** configure the encryption key via application settings  
**So that** I can use different keys per environment

**Priority:** High  
**Story Points:** 2  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** application configuration  
      **When** loaded  
      **Then** the encryption key is read from `EncryptionKey` setting

- [ ] **Given** the encryption key is missing  
      **When** the application starts  
      **Then** the system throws a configuration exception

- [ ] **Given** different environments (dev, staging, prod)  
      **When** deployed  
      **Then** each environment uses a different encryption key

**Configuration:**
```json
{
  "EncryptionKey": "your-secret-key-here-min-32-chars"
}
```

**Security Requirements:**
- Minimum key length: 32 characters
- Never commit keys to source control
- Use environment variables or key vault in production

---

#### Story 4.2.2: Derive Encryption Key from Configuration

**As a** System  
**I want to** derive a cryptographic key from the configuration string  
**So that** I have a consistent, properly sized key for AES encryption

**Priority:** High  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** a configuration encryption key  
      **When** initializing the encryption service  
      **Then** the system derives a 256-bit key using SHA-256 hash

- [ ] **Given** the same configuration key  
      **When** used across multiple encryption operations  
      **Then** the derived key is consistent

- [ ] **Given** a configuration key is provided  
      **When** hashed  
      **Then** the result is exactly 32 bytes (256 bits)

**Technical Implementation:**
```csharp
using (var sha256 = SHA256.Create())
{
    _key = sha256.ComputeHash(Encoding.UTF8.GetBytes(encryptionKey));
}
```

---

### Feature 4.3: Encryption Security Improvements

Enhance encryption security (future enhancements).

#### Story 4.3.1: Implement Random Initialization Vector (IV)

**As a** Security Engineer  
**I want to** use a random IV for each encryption operation  
**So that** identical plaintext values produce different ciphertext (preventing pattern analysis)

**Priority:** High  
**Story Points:** 8  
**Sprint:** Future

**Acceptance Criteria:**

- [ ] **Given** I encrypt a value  
      **When** encryption occurs  
      **Then** a random 16-byte IV is generated

- [ ] **Given** I encrypt the same plaintext twice  
      **When** using random IVs  
      **Then** the ciphertext is different each time

- [ ] **Given** I encrypt a value with random IV  
      **When** storing  
      **Then** the IV is prepended to the ciphertext

- [ ] **Given** I decrypt a value  
      **When** processing  
      **Then** the system extracts the IV from the ciphertext and uses it for decryption

- [ ] **Given** random IV implementation  
      **When** complete  
      **Then** old encrypted data can still be decrypted (backward compatibility)

**Current Issue:**
- System uses zero IV (all bytes are 0)
- Security vulnerability: identical inputs produce identical outputs
- Pattern analysis possible

**Technical Implementation:**
```csharp
// Generate random IV
byte[] iv = new byte[16];
using (var rng = RandomNumberGenerator.Create())
{
    rng.GetBytes(iv);
}

// Prepend IV to ciphertext when storing
// Extract IV from ciphertext when decrypting
```

---

---

## Epic 5: System Administration

**Epic Goal:** Provide system configuration, monitoring, and maintenance capabilities.

**Business Value:** Operational efficiency, system reliability, troubleshooting capability, compliance with audit requirements.

**Story Count:** 7 stories  
**Estimated Effort:** 28 story points

---

### Feature 5.1: Logging & Monitoring

Comprehensive system logging using Serilog.

#### Story 5.1.1: Configure Structured Logging

**As a** System Administrator  
**I want to** configure structured logging with Serilog  
**So that** I can efficiently search and analyze system events

**Priority:** High  
**Story Points:** 5  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** the application runs  
      **When** events occur  
      **Then** logs are written in structured JSON format

- [ ] **Given** logging is configured  
      **When** active  
      **Then** logs are written to both console and file

- [ ] **Given** file logging  
      **When** configured  
      **Then** log files are created in `/logs/` directory with daily rotation: `log{Date}.txt`

- [ ] **Given** log files exist  
      **When** accumulated  
      **Then** files older than 30 days are automatically deleted

- [ ] **Given** logging configuration  
      **When** set  
      **Then** minimum log level can be configured per environment

**Log Levels:**
- Development: Debug
- Staging: Information
- Production: Warning

**Log Sinks:**
- Console (development)
- File (all environments)

---

#### Story 5.1.2: Log Application Errors

**As a** System Administrator  
**I want to** capture all application errors in logs  
**So that** I can troubleshoot issues and monitor system health

**Priority:** High  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** an exception occurs  
      **When** caught  
      **Then** the system logs: timestamp, log level (Error), exception message, stack trace

- [ ] **Given** an exception occurs in a controller  
      **When** caught by exception middleware  
      **Then** the system logs the full exception details

- [ ] **Given** an exception occurs in a service  
      **When** caught  
      **Then** the system logs the exception with context (e.g., patient ID being processed)

- [ ] **Given** errors are logged  
      **When** in production  
      **Then** sensitive data (passwords, tokens) is never logged

**Log Format:**
```json
{
  "Timestamp": "2025-10-28T10:30:45.123Z",
  "Level": "Error",
  "Message": "Failed to retrieve patient",
  "Exception": "System.Exception: Patient not found",
  "Properties": {
    "PatientId": "123e4567-e89b-12d3-a456-426614174000"
  }
}
```

---

#### Story 5.1.3: Log Information Events

**As a** System Administrator  
**I want to** log important application events  
**So that** I can track system usage and operational status

**Priority:** Medium  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** a patient is created  
      **When** the operation succeeds  
      **Then** the system logs: "Patient created with ID {PatientId}"

- [ ] **Given** a patient is updated  
      **When** the operation succeeds  
      **Then** the system logs: "Patient {PatientId} updated"

- [ ] **Given** a patient is deleted  
      **When** the operation succeeds  
      **Then** the system logs: "Patient {PatientId} deleted"

- [ ] **Given** the application starts  
      **When** initialization completes  
      **Then** the system logs: "Application started successfully"

**Information Log Examples:**
- Patient operations (create, update, delete)
- Authentication events
- External API calls
- Database initialization
- Configuration loaded

---

### Feature 5.2: Database Management

Initialize and maintain the SQLite database.

#### Story 5.2.1: Initialize Database on Startup

**As a** System  
**I want to** automatically create the database schema on first run  
**So that** the application works without manual database setup

**Priority:** High  
**Story Points:** 5  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** the application starts  
      **When** the database file doesn't exist  
      **Then** the system creates a new SQLite database file

- [ ] **Given** the database is created  
      **When** initialized  
      **Then** the Patients table is created with correct schema

- [ ] **Given** the database is initialized  
      **When** complete  
      **Then** appropriate indexes are created (e.g., on FullName)

- [ ] **Given** the database already exists  
      **When** the application starts  
      **Then** the system skips initialization

- [ ] **Given** database initialization  
      **When** occurring  
      **Then** the system logs "Database initialized successfully"

**Schema:**
```sql
CREATE TABLE IF NOT EXISTS Patients (
    Id TEXT PRIMARY KEY,
    FullName TEXT NOT NULL,
    DateOfBirth TEXT NOT NULL,
    EncryptedEmail TEXT NOT NULL,
    EncryptedPhone TEXT NOT NULL,
    Address TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_patients_fullname 
ON Patients(FullName);
```

**Technical Notes:**
- File: `patiens.db`
- Initializer: `DatabaseInitializer.Initialize()`
- Called: From `PatientRepository` constructor

---

#### Story 5.2.2: Handle GUID Type Mapping for SQLite

**As a** System  
**I want to** properly handle GUID to SQLite TEXT conversion  
**So that** patient IDs are stored and retrieved correctly

**Priority:** High  
**Story Points:** 5  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** I save a patient with a GUID ID  
      **When** storing in SQLite  
      **Then** the GUID is converted to TEXT format

- [ ] **Given** I retrieve a patient  
      **When** reading from SQLite  
      **Then** the TEXT value is converted back to GUID

- [ ] **Given** GUID conversion  
      **When** configured  
      **Then** Dapper uses custom SqliteGuidTypeHandler

- [ ] **Given** I perform round-trip (save and retrieve)  
      **When** complete  
      **Then** the GUID value is identical to the original

**Technical Implementation:**
- Custom Type Handler: `SqliteGuidTypeHandler`
- Registered with Dapper: `SqlMapper.AddTypeHandler()`
- Converts: GUID ↔ TEXT (string)

---

### Feature 5.3: Exception Handling

Global exception handling middleware.

#### Story 5.3.1: Handle NotFoundException

**As a** System  
**I want to** handle NotFoundException globally  
**So that** users receive consistent 404 responses

**Priority:** Medium  
**Story Points:** 3  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** a service throws NotFoundException  
      **When** caught by middleware  
      **Then** the system returns 404 Not Found to the client

- [ ] **Given** a NotFoundException is thrown  
      **When** handled  
      **Then** the response includes the exception message

- [ ] **Given** a NotFoundException is thrown  
      **When** handled  
      **Then** the exception is logged with Error level

**Exception Message Examples:**
- "Patient with ID {id} not found."

**Technical Notes:**
- Middleware: `ExceptionHandlingMiddleware`
- Exception Type: `NotFoundException` (custom)

---

#### Story 5.3.2: Handle Unhandled Exceptions

**As a** System  
**I want to** catch all unhandled exceptions  
**So that** the application doesn't crash and users receive error responses

**Priority:** High  
**Story Points:** 3  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** an unhandled exception occurs  
      **When** caught by middleware  
      **Then** the system returns 500 Internal Server Error

- [ ] **Given** an unhandled exception occurs  
      **When** in production  
      **Then** the response message is generic: "An error occurred processing your request"

- [ ] **Given** an unhandled exception occurs  
      **When** in development  
      **Then** the response includes stack trace for debugging

- [ ] **Given** an unhandled exception occurs  
      **When** caught  
      **Then** the full exception is logged with Error level

**Response Format:**
```json
{
  "error": "An error occurred processing your request",
  "details": "stack trace (development only)"
}
```

---

#### Story 5.3.3: Log All Exceptions

**As a** System Administrator  
**I want to** ensure all exceptions are logged  
**So that** no errors go unnoticed

**Priority:** High  
**Story Points:** 2  
**Sprint:** 1

**Acceptance Criteria:**

- [ ] **Given** any exception occurs  
      **When** handled by middleware  
      **Then** the exception is logged with full details

- [ ] **Given** an exception is logged  
      **When** written  
      **Then** it includes: timestamp, exception type, message, stack trace, HTTP context

- [ ] **Given** an exception is logged  
      **When** written  
      **Then** it includes request path and method

**Log Properties:**
- Exception Type
- Exception Message
- Stack Trace
- Request Path
- HTTP Method
- User Identity (if authenticated)

---

---

## Epic 6: User Experience & Interface

**Epic Goal:** Provide an intuitive, responsive web interface for healthcare providers.

**Business Value:** Improved user productivity, reduced training time, better user satisfaction.

**Story Count:** 6 stories  
**Estimated Effort:** 26 story points

---

### Feature 6.1: Angular Frontend

Single-page application for patient management.

#### Story 6.1.1: Login Interface

**As a** Healthcare Provider  
**I want to** log in through a web form  
**So that** I can access the patient management system

**Priority:** High  
**Story Points:** 5  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** I am on the login page  
      **When** I enter valid credentials  
      **Then** the system authenticates me and redirects to the patient list

- [ ] **Given** I am on the login page  
      **When** I enter invalid credentials  
      **Then** I see an error message "Invalid username or password"

- [ ] **Given** I successfully log in  
      **When** authenticated  
      **Then** the JWT token is stored in memory (not localStorage)

- [ ] **Given** I log in  
      **When** successful  
      **Then** all subsequent API calls include the token in Authorization header

**UI Elements:**
- Username text input
- Password text input (masked)
- Login button
- Error message display
- Loading indicator during authentication

---

#### Story 6.1.2: Patient List View

**As a** Healthcare Provider  
**I want to** see a list of all patients  
**So that** I can select the patient I need to work with

**Priority:** High  
**Story Points:** 5  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** I am logged in  
      **When** I navigate to the patient list  
      **Then** I see all patients in alphabetical order

- [ ] **Given** I view the patient list  
      **When** displayed  
      **Then** each patient shows: name, date of birth, email, phone

- [ ] **Given** I view the patient list  
      **When** displayed  
      **Then** I can click on a patient to view full details

- [ ] **Given** I view the patient list  
      **When** displayed  
      **Then** I see action buttons: Add New Patient, Edit, Delete

**UI Elements:**
- Patient data table/list
- Search/filter bar
- Add New Patient button
- Edit icon per patient
- Delete icon per patient
- Pagination controls

---

#### Story 6.1.3: Patient Detail View

**As a** Healthcare Provider  
**I want to** view a patient's complete information  
**So that** I can review their demographics and medical records

**Priority:** High  
**Story Points:** 5  
**Sprint:** 2

**Acceptance Criteria:**

- [ ] **Given** I click on a patient  
      **When** the detail view loads  
      **Then** I see all patient demographic information

- [ ] **Given** I view patient details  
      **When** displayed  
      **Then** I see: Full Name, Date of Birth, Email, Phone, Address

- [ ] **Given** I view patient details  
      **When** medical records are available  
      **Then** I see the medical record section with diagnosis and notes

- [ ] **Given** I view patient details  
      **When** displayed  
      **Then** I see action buttons: Edit, Delete, Back to List

**UI Sections:**
- Patient Demographics
- Medical Records (if available)
- Action Buttons
- Audit Information (created date, last modified)

---

#### Story 6.1.4: Create/Edit Patient Form

**As a** Healthcare Provider  
**I want to** create or edit patient information through a form  
**So that** I can manage patient data efficiently

**Priority:** High  
**Story Points:** 8  
**Sprint:** 3

**Acceptance Criteria:**

- [ ] **Given** I click "Add New Patient"  
      **When** the form loads  
      **Then** I see empty form fields ready for input

- [ ] **Given** I click "Edit" on a patient  
      **When** the form loads  
      **Then** I see the form pre-populated with current patient data

- [ ] **Given** I submit the form  
      **When** validation fails  
      **Then** I see specific error messages for each invalid field

- [ ] **Given** I submit the form  
      **When** all fields are valid  
      **Then** the patient is saved and I'm redirected to the patient list

- [ ] **Given** I'm editing a form  
      **When** displayed  
      **Then** I see a "Cancel" button that discards changes

**Form Fields:**
- Full Name (text input, required)
- Date of Birth (date picker, required)
- Email (email input, required, validated)
- Phone (tel input, required)
- Address (textarea, required)

**Validation:**
- Client-side validation before submission
- Server-side validation error display
- Required field indicators (*)

---

#### Story 6.1.5: Pagination Controls

**As a** Healthcare Provider  
**I want to** navigate through pages of patients  
**So that** I can efficiently browse large patient lists

**Priority:** Medium  
**Story Points:** 5  
**Sprint:** 3

**Acceptance Criteria:**

- [ ] **Given** there are more than 10 patients  
      **When** I view the patient list  
      **Then** I see pagination controls at the bottom

- [ ] **Given** pagination is displayed  
      **When** shown  
      **Then** I see: First, Previous, Page Numbers, Next, Last buttons

- [ ] **Given** I click "Next"  
      **When** on page 1  
      **Then** the system loads page 2

- [ ] **Given** I'm on the last page  
      **When** displayed  
      **Then** the "Next" and "Last" buttons are disabled

- [ ] **Given** pagination controls  
      **When** displayed  
      **Then** I can see total count: "Showing 11-20 of 150 patients"

**UI Elements:**
- Page number buttons
- Previous/Next buttons
- First/Last buttons
- Page size selector (10, 25, 50, 100)
- Total count display

---

### Feature 6.2: Responsive Design

Mobile and tablet support.

#### Story 6.2.1: Mobile Responsive Layout

**As a** Healthcare Provider  
**I want to** access the system from my mobile device  
**So that** I can review patient information on the go

**Priority:** Medium  
**Story Points:** 8  
**Sprint:** 4

**Acceptance Criteria:**

- [ ] **Given** I access the system from a mobile device  
      **When** viewing any page  
      **Then** the layout adapts to the smaller screen size

- [ ] **Given** I'm on mobile  
      **When** viewing the patient list  
      **Then** patient information is displayed in a card layout (not table)

- [ ] **Given** I'm on mobile  
      **When** interacting with buttons  
      **Then** all touch targets are at least 44x44 pixels

- [ ] **Given** I'm on mobile  
      **When** viewing forms  
      **Then** form fields stack vertically for easy input

**Breakpoints:**
- Mobile: < 768px
- Tablet: 768px - 1024px
- Desktop: > 1024px

---

---

## Epic 7: Reporting & Analytics

**Epic Goal:** Provide insights into patient data and system usage.

**Business Value:** Data-driven decision making, compliance reporting, operational insights.

**Story Count:** 4 stories  
**Estimated Effort:** 21 story points

---

### Feature 7.1: Patient Statistics

Basic patient demographics reporting.

#### Story 7.1.1: Total Patient Count

**As a** Healthcare Administrator  
**I want to** see the total number of patients in the system  
**So that** I can track practice growth

**Priority:** Low  
**Story Points:** 2  
**Sprint:** Future

**Acceptance Criteria:**

- [ ] **Given** I access the dashboard  
      **When** displayed  
      **Then** I see a card showing "Total Patients: {count}"

- [ ] **Given** the total patient count  
      **When** displayed  
      **Then** it reflects the current count in real-time

**Technical Notes:**
- Endpoint: `GET /api/patients/statistics/count`
- Currently available via paginated endpoint total field

---

#### Story 7.1.2: Patient Age Distribution

**As a** Healthcare Administrator  
**I want to** see patient age distribution  
**So that** I can understand the demographics of our patient population

**Priority:** Low  
**Story Points:** 5  
**Sprint:** Future

**Acceptance Criteria:**

- [ ] **Given** I access the statistics page  
      **When** displayed  
      **Then** I see a chart showing patient distribution by age groups

- [ ] **Given** age distribution  
      **When** calculated  
      **Then** patients are grouped: 0-18, 19-30, 31-45, 46-65, 66+

- [ ] **Given** the age distribution chart  
      **When** displayed  
      **Then** each age group shows count and percentage

**Age Groups:**
- Children: 0-18
- Young Adults: 19-30
- Adults: 31-45
- Middle Age: 46-65
- Seniors: 66+

---

### Feature 7.2: Audit Reports

System usage and compliance reporting.

#### Story 7.2.1: Patient Access Audit Report

**As a** Compliance Officer  
**I want to** generate a report of who accessed which patient records  
**So that** I can ensure compliance with privacy regulations

**Priority:** Medium  
**Story Points:** 8  
**Sprint:** Future

**Acceptance Criteria:**

- [ ] **Given** I request an audit report  
      **When** generated  
      **Then** I see: timestamp, user, patient ID, action type (create/read/update/delete)

- [ ] **Given** I filter the audit report  
      **When** filtering  
      **Then** I can filter by: date range, user, patient, action type

- [ ] **Given** I generate an audit report  
      **When** complete  
      **Then** I can export it as PDF or CSV

**Report Columns:**
- Timestamp
- User (username)
- Patient ID
- Patient Name
- Action Type
- IP Address
- Result (success/failure)

---

#### Story 7.2.2: System Usage Statistics

**As a** System Administrator  
**I want to** view system usage statistics  
**So that** I can monitor system load and plan capacity

**Priority:** Low  
**Story Points:** 5  
**Sprint:** Future

**Acceptance Criteria:**

- [ ] **Given** I access the system dashboard  
      **When** displayed  
      **Then** I see: total API calls today, average response time, error rate

- [ ] **Given** system statistics  
      **When** displayed  
      **Then** I see a graph of API calls over the past 7 days

- [ ] **Given** system statistics  
      **When** displayed  
      **Then** I see most frequently accessed endpoints

**Metrics:**
- Total API Calls (today, this week, this month)
- Average Response Time
- Error Rate (percentage)
- Most Active Users
- Peak Usage Times

---

---

## Story Point Estimation Guide

### Fibonacci Sequence
- **1 Point**: Trivial change, < 1 hour
- **2 Points**: Simple change, 1-2 hours
- **3 Points**: Moderate change, 2-4 hours
- **5 Points**: Complex change, 4-8 hours (1 day)
- **8 Points**: Very complex, 1-2 days
- **13 Points**: Extremely complex, 2-3 days
- **21 Points**: Epic-level, needs breakdown

### Factors Considered
- **Complexity**: Technical difficulty
- **Uncertainty**: Unknown factors
- **Effort**: Time required
- **Dependencies**: External requirements
- **Testing**: Test coverage needed

### Examples
- **1 Point**: Add configuration setting
- **2 Points**: Add simple validation rule
- **3 Points**: Create simple API endpoint
- **5 Points**: Implement encryption feature
- **8 Points**: Build complete CRUD UI with validation
- **13 Points**: Implement complex integration with external system

---

## Prioritization Matrix

### Priority Levels

#### Critical (P0)
Must be implemented for MVP. System cannot function without these.
- Authentication and authorization
- Patient CRUD operations
- Data encryption
- Basic error handling

#### High (P1)
Core features required for launch.
- Patient listing and pagination
- Audit logging
- Configuration management
- Database initialization

#### Medium (P2)
Important features for production readiness.
- Advanced validation
- Medical records integration
- Exception handling middleware
- Responsive design

#### Low (P3)
Nice-to-have features for future releases.
- Reporting and analytics
- Advanced search
- Data caching
- Usage statistics

### Sprint Planning Recommendations

#### Sprint 1 (MVP Core - 2 weeks)
**Goal**: Basic patient management with security

**Stories**: 11 stories, 34 points
- Authentication (token generation, validation)
- Patient CRUD operations
- Data encryption (email, phone)
- Basic logging
- Database initialization

**Deliverable**: Healthcare providers can log in and manage patient records securely.

---

#### Sprint 2 (Enhanced Security & UX - 2 weeks)
**Goal**: Improved security and initial frontend

**Stories**: 9 stories, 29 points
- Constructor validation
- Audit logging (authentication, patient access)
- Exception handling middleware
- Login interface
- Patient list view
- Patient detail view

**Deliverable**: Complete authentication audit trail and basic web interface.

---

#### Sprint 3 (External Integration & Forms - 2 weeks)
**Goal**: Medical records integration and data entry

**Stories**: 6 stories, 26 points
- Medical records API integration
- Error handling for external API
- Create/Edit patient forms
- Pagination controls
- Medical record display

**Deliverable**: Healthcare providers can view medical records and manage patients via web UI.

---

#### Sprint 4 (Polish & Optimization - 2 weeks)
**Goal**: Production readiness

**Stories**: 5 stories, 18 points
- Mobile responsive design
- Advanced validation
- Performance optimization
- Security hardening
- Documentation

**Deliverable**: Production-ready system with responsive design.

---

#### Future Sprints (Backlog)
**Stories**: 8 stories, 44 points
- Reporting and analytics
- Data caching
- Advanced search
- Role-based access control
- Soft delete
- Random IV encryption
- Medical record caching
- Usage statistics

---

## Acceptance Criteria Patterns

### Standard Patterns Used

#### Given-When-Then (Gherkin)
```
Given [precondition/context]
When [action/event]
Then [expected outcome]
```

**Example:**
```
Given I am an authenticated healthcare provider
When I submit a new patient form with all required fields
Then a new patient record is created with a unique GUID identifier
```

#### Bullet Point Checklist
Simple testable conditions that must be met.

**Example:**
- [ ] System returns 200 OK
- [ ] Response includes patient data
- [ ] Sensitive fields are decrypted

### Testing Levels

Each user story acceptance criteria should be testable at one or more levels:

1. **Unit Tests**: Individual components in isolation
2. **Integration Tests**: Multiple components working together
3. **API Tests**: HTTP endpoints with request/response validation
4. **UI Tests**: User interface interactions
5. **End-to-End Tests**: Complete user workflows

---

## Definition of Done (DoD)

A user story is considered "Done" when:

- [ ] **Code Complete**: All code written and reviewed
- [ ] **Unit Tests**: Written and passing (>80% coverage)
- [ ] **Integration Tests**: Written and passing for API endpoints
- [ ] **Code Review**: Approved by at least one peer
- [ ] **Documentation**: Updated (API docs, README, comments)
- [ ] **Acceptance Criteria**: All criteria met and verified
- [ ] **No Linter Errors**: Code passes static analysis
- [ ] **Security Review**: No vulnerabilities introduced
- [ ] **Performance**: Meets response time requirements
- [ ] **Deployed**: Successfully deployed to staging environment
- [ ] **Tested**: Manually tested in staging by QA or Product Owner
- [ ] **Accepted**: Product Owner approval

---

## Appendix: User Story Templates

### Standard User Story Template
```markdown
**As a** [role]
**I want to** [action/capability]
**So that** [benefit/value]

**Priority:** [Critical/High/Medium/Low]
**Story Points:** [1,2,3,5,8,13,21]
**Sprint:** [Sprint number or "Future"]

**Acceptance Criteria:**
- [ ] Given [context] When [action] Then [outcome]
- [ ] Given [context] When [action] Then [outcome]

**Technical Notes:**
- Endpoint: [API endpoint]
- Components: [Affected components]
- Dependencies: [Prerequisites]
```

### Technical Story Template
```markdown
**Title:** [Technical task description]

**Description:** 
[Detailed technical explanation]

**Priority:** [Critical/High/Medium/Low]
**Story Points:** [1,2,3,5,8,13,21]
**Sprint:** [Sprint number or "Future"]

**Acceptance Criteria:**
- [ ] [Technical criterion 1]
- [ ] [Technical criterion 2]

**Technical Implementation:**
[Code snippets, architecture decisions, etc.]
```

---

## Document Metadata

**Created:** October 28, 2025  
**Version:** 1.0  
**Total Epics:** 7  
**Total Features:** 18  
**Total User Stories:** 47  
**Total Story Points:** 190  
**Estimated Duration:** 8-10 sprints (16-20 weeks)

**Contributors:**
- Product Owner: [TBD]
- Scrum Master: [TBD]
- Development Team: [TBD]

**Review Schedule:**
- Sprint Planning: Every 2 weeks
- Backlog Refinement: Weekly
- Document Review: Monthly

---

*This Agile requirements document was generated from comprehensive codebase analysis and represents the current implementation plus planned enhancements.*

