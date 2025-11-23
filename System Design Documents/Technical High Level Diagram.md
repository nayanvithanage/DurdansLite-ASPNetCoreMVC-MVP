# Technical High Level Diagram - Durdans Hospital Clinic Management System
## ASP.NET Core MVC Architecture

> [!NOTE]
> This document provides a comprehensive technical architecture overview for the Durdans Hospital Clinic Management System built using ASP.NET Core MVC with N-Tier architecture pattern.

---

## System Architecture Overview

```mermaid
graph TB
    subgraph "Presentation Layer"
        UI[ASP.NET Core MVC Views]
        Controllers[MVC Controllers]
        ViewModels[View Models / DTOs]
    end
    
    subgraph "Business Logic Layer"
        Services[Service Layer]
        BusinessRules[Business Rules & Validation]
    end
    
    subgraph "Data Access Layer"
        Repositories[Repository Pattern]
        EFCore[Entity Framework Core]
        DbContext[ApplicationDbContext]
    end
    
    subgraph "Domain Layer"
        Models[Domain Models/Entities]
    end
    
    subgraph "Database"
        SQLDB[(SQL Server Database)]
    end
    
    UI --> Controllers
    Controllers --> ViewModels
    Controllers --> Services
    Services --> BusinessRules
    Services --> Repositories
    Repositories --> EFCore
    EFCore --> DbContext
    DbContext --> Models
    DbContext --> SQLDB
```

---

## Detailed Component Architecture

### 1. Presentation Layer Components

```mermaid
graph LR
    subgraph "MVC Controllers"
        PC[PatientsController]
        DC[DoctorsController]
        HC[HospitalsController]
        AC[AppointmentsController]
        HomeC[HomeController]
    end
    
    subgraph "Views"
        PV[Patient Views]
        DV[Doctor Views]
        HV[Hospital Views]
        AV[Appointment Views]
        SharedV[Shared Views & Layouts]
    end
    
    subgraph "View Models"
        PVM[PatientViewModel]
        DVM[DoctorViewModel]
        HVM[HospitalViewModel]
        AVM[AppointmentViewModel]
    end
    
    PC --> PV
    DC --> DV
    HC --> HV
    AC --> AV
    
    PC --> PVM
    DC --> DVM
    HC --> HVM
    AC --> AVM
```

#### Controller Responsibilities

| Controller | Primary Responsibilities |
|------------|-------------------------|
| **PatientsController** | Register patients, view patient list, update patient details, search patients |
| **DoctorsController** | Register doctors, manage specializations, set consultation fees, manage availability |
| **HospitalsController** | Register hospitals, update hospital details, manage hospital locations |
| **AppointmentsController** | Book appointments, view schedules, cancel/reschedule appointments, search availability |
| **HomeController** | Dashboard, navigation, system overview |

---

### 2. Business Logic Layer Components

```mermaid
graph TB
    subgraph "Service Layer"
        PS[PatientService]
        DS[DoctorService]
        HS[HospitalService]
        AS[AppointmentService]
    end
    
    subgraph "Business Rules"
        PV[Patient Validation]
        DV[Doctor Validation]
        AV[Appointment Validation]
        BL[Business Logic Rules]
    end
    
    PS --> PV
    DS --> DV
    AS --> AV
    PS --> BL
    DS --> BL
    AS --> BL
```

#### Service Layer Responsibilities

| Service | Key Operations | Business Rules |
|---------|---------------|----------------|
| **PatientService** | CreatePatient, GetAllPatients, GetPatientById, UpdatePatient, SearchPatients | Valid contact number, unique patient records, required fields validation |
| **DoctorService** | CreateDoctor, GetAllDoctors, UpdateDoctor, DeleteDoctor, SetAvailability | Valid specialization, positive consultation fee, availability time slots |
| **HospitalService** | CreateHospital, GetAllHospitals, UpdateHospital, DeleteHospital | Required name and address, unique hospital records |
| **AppointmentService** | BookAppointment, GetAppointments, CancelAppointment, RescheduleAppointment, SearchAvailability | Future dates only, valid doctor/patient, no double booking, availability check |

---

### 3. Data Access Layer Components

```mermaid
graph TB
    subgraph "Repository Pattern"
        PR[PatientRepository]
        DR[DoctorRepository]
        HR[HospitalRepository]
        AR[AppointmentRepository]
        GR[Generic Repository<T>]
    end
    
    subgraph "Entity Framework Core"
        DbContext[ApplicationDbContext]
        Migrations[EF Migrations]
        DbSets[DbSet Collections]
    end
    
    PR --> GR
    DR --> GR
    HR --> GR
    AR --> GR
    
    GR --> DbContext
    DbContext --> Migrations
    DbContext --> DbSets
```

#### Repository Responsibilities

| Repository | CRUD Operations | Special Queries |
|------------|----------------|-----------------|
| **PatientRepository** | Add, GetById, GetAll, Update, Delete | SearchByName, SearchByPhone |
| **DoctorRepository** | Add, GetById, GetAll, Update, Delete | GetBySpecialization, GetByHospital, GetAvailableDoctors |
| **HospitalRepository** | Add, GetById, GetAll, Update, Delete | SearchByName, SearchByLocation |
| **AppointmentRepository** | Add, GetById, GetAll, Update, Delete | GetByDoctor, GetByPatient, GetByDateRange, CheckAvailability |

---

### 4. Domain Model Structure

```mermaid
classDiagram
    class Patient {
        +int PatientId
        +string Name
        +DateTime DateOfBirth
        +string ContactNumber
        +string Email
        +string Address
        +DateTime CreatedDate
        +List~Appointment~ Appointments
    }
    
    class Doctor {
        +int DoctorId
        +string Name
        +string Specialization
        +decimal ConsultationFee
        +string ContactNumber
        +string Email
        +List~DoctorAvailability~ Availabilities
        +List~Appointment~ Appointments
    }
    
    class Hospital {
        +int HospitalId
        +string Name
        +string Address
        +string ContactNumber
        +string Email
        +List~DoctorAvailability~ DoctorAvailabilities
    }
    
    class DoctorAvailability {
        +int AvailabilityId
        +int DoctorId
        +int HospitalId
        +DayOfWeek DayOfWeek
        +TimeSpan StartTime
        +TimeSpan EndTime
        +int SlotDurationMinutes
        +Doctor Doctor
        +Hospital Hospital
    }
    
    class Appointment {
        +int AppointmentId
        +int PatientId
        +int DoctorId
        +int HospitalId
        +DateTime AppointmentDate
        +TimeSpan AppointmentTime
        +string Status
        +string Notes
        +DateTime CreatedDate
        +Patient Patient
        +Doctor Doctor
        +Hospital Hospital
    }
    
    Patient "1" --> "*" Appointment
    Doctor "1" --> "*" Appointment
    Doctor "1" --> "*" DoctorAvailability
    Hospital "1" --> "*" DoctorAvailability
    Hospital "1" --> "*" Appointment
```

---

## Use Case to Component Mapping

### Patient Management Use Cases

```mermaid
graph LR
    subgraph "Use Cases"
        UC1[Register Patient]
        UC2[Search Patient]
        UC3[Update Patient]
    end
    
    subgraph "Components"
        PC[PatientsController]
        PS[PatientService]
        PR[PatientRepository]
    end
    
    UC1 --> PC
    UC2 --> PC
    UC3 --> PC
    PC --> PS
    PS --> PR
```

**Flow:**
1. User submits patient registration form → `PatientsController.Create()`
2. Controller validates ViewModel → `PatientService.CreatePatient()`
3. Service applies business rules → `PatientRepository.Add()`
4. Repository persists to database via EF Core

---

### Doctor Management Use Cases

```mermaid
graph LR
    subgraph "Use Cases"
        UC1[Register Doctor]
        UC2[Manage Availability]
        UC3[Update Doctor]
    end
    
    subgraph "Components"
        DC[DoctorsController]
        DS[DoctorService]
        DR[DoctorRepository]
        AR[AvailabilityRepository]
    end
    
    UC1 --> DC
    UC2 --> DC
    UC3 --> DC
    DC --> DS
    DS --> DR
    DS --> AR
```

**Flow:**
1. Admin registers doctor → `DoctorsController.Create()`
2. Controller validates input → `DoctorService.CreateDoctor()`
3. Service validates specialization & fee → `DoctorRepository.Add()`
4. Admin sets availability → `DoctorService.SetAvailability()`
5. Service creates time slots → `AvailabilityRepository.Add()`

---

### Hospital Management Use Cases

```mermaid
graph LR
    subgraph "Use Cases"
        UC1[Register Hospital]
        UC2[Update Hospital]
        UC3[View Hospitals]
    end
    
    subgraph "Components"
        HC[HospitalsController]
        HS[HospitalService]
        HR[HospitalRepository]
    end
    
    UC1 --> HC
    UC2 --> HC
    UC3 --> HC
    HC --> HS
    HS --> HR
```

**Flow:**
1. Admin adds hospital → `HospitalsController.Create()`
2. Controller validates ViewModel → `HospitalService.CreateHospital()`
3. Service validates required fields → `HospitalRepository.Add()`
4. Repository saves hospital details

---

### Appointment Management Use Cases

```mermaid
graph LR
    subgraph "Use Cases"
        UC1[Search Availability]
        UC2[Book Appointment]
        UC3[Cancel/Reschedule]
        UC4[View Schedule]
    end
    
    subgraph "Components"
        AC[AppointmentsController]
        AS[AppointmentService]
        AR[AppointmentRepository]
        DR[DoctorRepository]
    end
    
    UC1 --> AC
    UC2 --> AC
    UC3 --> AC
    UC4 --> AC
    AC --> AS
    AS --> AR
    AS --> DR
```

**Flow:**
1. Patient searches availability → `AppointmentsController.SearchAvailability()`
2. Service queries available slots → `DoctorRepository.GetAvailableDoctors()`
3. Patient books appointment → `AppointmentsController.Book()`
4. Service validates availability → `AppointmentService.BookAppointment()`
5. Service checks for conflicts → `AppointmentRepository.CheckAvailability()`
6. Repository creates appointment record

---

## Request Flow Diagram

```mermaid
sequenceDiagram
    participant User
    participant Controller
    participant ViewModel
    participant Service
    participant Repository
    participant DbContext
    participant Database
    
    User->>Controller: HTTP Request (e.g., Book Appointment)
    Controller->>ViewModel: Bind & Validate Input
    ViewModel-->>Controller: Validation Result
    
    alt Validation Failed
        Controller-->>User: Return View with Errors
    else Validation Passed
        Controller->>Service: Call Business Method
        Service->>Service: Apply Business Rules
        Service->>Repository: Data Operation
        Repository->>DbContext: EF Core Query/Command
        DbContext->>Database: SQL Query
        Database-->>DbContext: Result
        DbContext-->>Repository: Entity
        Repository-->>Service: Data
        Service-->>Controller: Result
        Controller-->>User: Success View / Redirect
    end
```

---

## Dependency Injection Configuration

```mermaid
graph TB
    subgraph "Startup/Program.cs"
        DI[Dependency Injection Container]
    end
    
    subgraph "Service Registration"
        DbReg[DbContext - Scoped]
        RepoReg[Repositories - Scoped]
        ServReg[Services - Scoped]
    end
    
    subgraph "Runtime Resolution"
        Controllers[Controllers]
        Services[Services]
        Repositories[Repositories]
    end
    
    DI --> DbReg
    DI --> RepoReg
    DI --> ServReg
    
    Controllers --> Services
    Services --> Repositories
    Repositories --> DbReg
```

### Service Lifetimes

| Component Type | Lifetime | Reason |
|---------------|----------|--------|
| **DbContext** | Scoped | One instance per HTTP request, ensures proper transaction management |
| **Repositories** | Scoped | Tied to DbContext lifetime, maintains consistency |
| **Services** | Scoped | Business logic per request, stateless operations |
| **Controllers** | Transient | Created per request by MVC framework |

---

## Database Schema Overview

```mermaid
erDiagram
    PATIENTS ||--o{ APPOINTMENTS : "has"
    DOCTORS ||--o{ APPOINTMENTS : "conducts"
    HOSPITALS ||--o{ APPOINTMENTS : "hosts"
    DOCTORS ||--o{ DOCTOR_AVAILABILITY : "has"
    HOSPITALS ||--o{ DOCTOR_AVAILABILITY : "provides"
    
    PATIENTS {
        int PatientId PK
        string Name
        date DateOfBirth
        string ContactNumber
        string Email
        string Address
        datetime CreatedDate
    }
    
    DOCTORS {
        int DoctorId PK
        string Name
        string Specialization
        decimal ConsultationFee
        string ContactNumber
        string Email
    }
    
    HOSPITALS {
        int HospitalId PK
        string Name
        string Address
        string ContactNumber
        string Email
    }
    
    DOCTOR_AVAILABILITY {
        int AvailabilityId PK
        int DoctorId FK
        int HospitalId FK
        int DayOfWeek
        time StartTime
        time EndTime
        int SlotDurationMinutes
    }
    
    APPOINTMENTS {
        int AppointmentId PK
        int PatientId FK
        int DoctorId FK
        int HospitalId FK
        datetime AppointmentDate
        time AppointmentTime
        string Status
        string Notes
        datetime CreatedDate
    }
```

---

## Technology Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| **Presentation** | ASP.NET Core MVC 6.0+ | Web UI framework with Razor views |
| **Business Logic** | C# Service Classes | Business rules and validation |
| **Data Access** | Entity Framework Core | ORM for database operations |
| **Database** | SQL Server | Relational database |
| **Dependency Injection** | Built-in ASP.NET Core DI | Service lifetime management |
| **Validation** | Data Annotations + FluentValidation | Input validation |
| **Routing** | Conventional MVC Routing | URL mapping to controllers |

---

## Key Design Patterns

### 1. Repository Pattern
- Abstracts data access logic
- Provides testability through interfaces
- Centralizes data access code

### 2. Service Layer Pattern
- Encapsulates business logic
- Coordinates between controllers and repositories
- Implements business rules and validation

### 3. Dependency Injection
- Loose coupling between components
- Easier testing with mock objects
- Centralized configuration

### 4. Model-View-Controller (MVC)
- Separation of concerns
- Clear responsibility boundaries
- Maintainable codebase

---

## Security Considerations

```mermaid
graph TB
    subgraph "Security Layers"
        Auth[Authentication]
        Authz[Authorization]
        Valid[Input Validation]
        CSRF[CSRF Protection]
        SQL[SQL Injection Prevention]
    end
    
    subgraph "Implementation"
        Identity[ASP.NET Core Identity]
        DataAnnot[Data Annotations]
        EF[EF Core Parameterization]
        AntiForg[Anti-Forgery Tokens]
    end
    
    Auth --> Identity
    Valid --> DataAnnot
    SQL --> EF
    CSRF --> AntiForg
```

> [!IMPORTANT]
> - All user inputs must be validated using Data Annotations and server-side validation
> - Entity Framework Core uses parameterized queries to prevent SQL injection
> - Anti-forgery tokens must be used on all POST forms
> - Future scope: Implement ASP.NET Core Identity for authentication and role-based authorization

---

## Scalability & Performance

### Optimization Strategies

| Strategy | Implementation | Benefit |
|----------|---------------|---------|
| **Async/Await** | All database operations use async methods | Non-blocking I/O operations |
| **Eager Loading** | Use `.Include()` for related entities | Reduce database round trips |
| **Caching** | Output caching for static data (hospitals, doctors) | Reduce database load |
| **Pagination** | Implement paging for large lists | Improve page load times |
| **Connection Pooling** | EF Core default behavior | Reuse database connections |

---

## Future Enhancements (Out of Current Scope)

```mermaid
graph LR
    subgraph "Current MVP"
        PM[Patient Management]
        DM[Doctor Management]
        HM[Hospital Management]
        AM[Appointment Management]
    end
    
    subgraph "Future Scope"
        CM[Clinical Management]
        BM[Billing Module]
        RM[Reporting]
        API[REST API]
        Mobile[Mobile App]
    end
    
    PM -.-> CM
    AM -.-> CM
    CM -.-> BM
    AM -.-> BM
    PM -.-> RM
    AM -.-> RM
    PM -.-> API
    API -.-> Mobile
```

> [!NOTE]
> Future enhancements include:
> - Clinical management (consultations, prescriptions, lab tests)
> - Billing and payment processing
> - Advanced reporting and analytics
> - RESTful API for third-party integrations
> - Mobile application support

---

## Deployment Architecture

```mermaid
graph TB
    subgraph "Production Environment"
        LB[Load Balancer]
        Web1[Web Server 1]
        Web2[Web Server 2]
        DB[(SQL Server)]
        Files[File Storage]
    end
    
    LB --> Web1
    LB --> Web2
    Web1 --> DB
    Web2 --> DB
    Web1 --> Files
    Web2 --> Files
```

### Deployment Considerations
- **Web Server**: IIS or Kestrel with reverse proxy
- **Database**: SQL Server with regular backups
- **Environment**: Development, Staging, Production
- **CI/CD**: Automated deployment pipeline (Azure DevOps / GitHub Actions)

---

## Summary

This technical architecture provides a robust, scalable, and maintainable foundation for the Durdans Hospital Clinic Management System. The N-Tier architecture ensures:

✅ **Separation of Concerns**: Clear boundaries between presentation, business logic, and data access  
✅ **Testability**: Each layer can be tested independently  
✅ **Maintainability**: Changes in one layer have minimal impact on others  
✅ **Scalability**: Horizontal scaling possible at web tier  
✅ **Security**: Multiple layers of validation and protection  
✅ **Performance**: Optimized data access patterns and caching strategies

The architecture directly maps to all use cases and user stories, ensuring complete coverage of the MVP requirements while allowing for future enhancements.
