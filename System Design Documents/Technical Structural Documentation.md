# Technical Structural Documentation - DurdansLite ASP.NET Core MVC

## Project Overview

**Project Name**: DurdansLite - Hospital Clinic Management System  
**Architecture**: N-Tier Architecture (Layered Architecture)  
**Framework**: ASP.NET Core MVC (.NET 9.0)  
**Database**: SQL Server with Entity Framework Core  
**Pattern**: Repository Pattern + Service Layer Pattern

---

## Project Structure

```
DurdansLite-ASPNetCoreMVC-MVP/
├── Controllers/              # Presentation Layer - HTTP Request Handlers
├── Models/                   # Domain Layer - Business Entities
├── DTOs/                     # Data Transfer Objects - API Communication
├── ViewModels/               # View-specific Data Models
├── Data/                     # Database Context & Configuration
├── Repositories/             # Data Access Layer
│   ├── RepositoryInterfaces/
│   └── RepositoryImplementations/
├── Services/                 # Business Logic Layer
│   ├── ServiceInterfaces/
│   └── ServiceImplementations/
├── Views/                    # Presentation Layer - UI Templates
│   ├── Shared/
│   ├── Doctors/
│   ├── Patients/
│   └── Appointments/
├── Validations/              # Custom Validation Attributes
├── wwwroot/                  # Static Files (CSS, JS, Images)
├── System Design Documents/  # Technical Documentation
├── Program.cs                # Application Entry Point & DI Configuration
└── appsettings.json         # Application Configuration
```

---

## Layer-by-Layer Breakdown

### 1. **Controllers/** - Presentation Layer

**Purpose**: Handle HTTP requests, coordinate between services and views

**Files**:
- `HomeController.cs` - Home page and general navigation
- `PatientsController.cs` - Patient management endpoints
- `DoctorsController.cs` - Doctor management endpoints (AJAX-based)
- `AppointmentsController.cs` - Appointment booking and management

**Responsibilities**:
- Receive HTTP requests
- Validate input (basic)
- Call appropriate service methods
- Return views or JSON responses
- Handle routing

**Example Flow**:
```
User clicks "Add Doctor" 
    ↓
DoctorsController.Create() receives AJAX POST
    ↓
Calls DoctorService.CreateDoctorAsync()
    ↓
Returns JSON response
```

---

### 2. **Models/** - Domain Layer

**Purpose**: Define business entities that represent database tables

**Files**:
- `Patient.cs` - Patient entity
- `Doctor.cs` - Doctor entity
- `Hospital.cs` - Hospital entity
- `DoctorAvailability.cs` - Doctor availability schedule
- `Appointment.cs` - Appointment booking

**Characteristics**:
- Map directly to database tables
- Include navigation properties for relationships
- Contain data annotations for validation
- Represent the core business domain

**Example**:
```csharp
public class Doctor
{
    public int DoctorId { get; set; }
    public string Name { get; set; }
    public decimal ConsultationFee { get; set; }
    
    // Navigation Properties
    public virtual ICollection<Appointment> Appointments { get; set; }
}
```

---

### 3. **DTOs/** - Data Transfer Objects

**Purpose**: Transfer data between layers without exposing domain entities

**Files**:
- `DoctorDto.cs` - Doctor data for API/AJAX operations

**Why DTOs?**:
- ✅ Prevent over-posting attacks
- ✅ Avoid circular references in JSON serialization
- ✅ No navigation properties (clean JSON)
- ✅ Can have different validation rules than entities
- ✅ Decouple API from database structure

**Example**:
```csharp
public class DoctorDto
{
    public int DoctorId { get; set; }
    public string Name { get; set; }
    public decimal ConsultationFee { get; set; }
    // No navigation properties!
}
```

---

### 4. **ViewModels/** - View-Specific Models

**Purpose**: Models specifically designed for Razor views

**Files**:
- `PatientViewModel.cs` - Patient form data
- `AppointmentViewModel.cs` - Appointment booking form
- `ErrorViewModel.cs` - Error page display

**Difference from DTOs**:
- ViewModels: For Razor views (server-side rendering)
- DTOs: For API/AJAX (JSON serialization)

**Example**:
```csharp
public class PatientViewModel
{
    [Required, Display(Name = "Patient Name")]
    public string Name { get; set; }
    
    [Required, Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }
}
```

---

### 5. **Data/** - Database Context

**Purpose**: Configure Entity Framework Core and database access

**Files**:
- `ApplicationDbContext.cs` - Main database context
- `ClinicContext.cs` - (Legacy/alternative context)

**Responsibilities**:
- Define DbSets (tables)
- Configure entity relationships
- Set up indexes and constraints
- Handle database migrations

**Example**:
```csharp
public class ApplicationDbContext : DbContext
{
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure relationships, indexes, constraints
    }
}
```

---

### 6. **Repositories/** - Data Access Layer

**Purpose**: Abstract database operations, provide clean data access API

#### **RepositoryInterfaces/**
- `IRepository.cs` - Generic CRUD interface
- `IPatientRepository.cs` - Patient-specific operations
- `IDoctorRepository.cs` - Doctor-specific operations
- `IHospitalRepository.cs` - Hospital-specific operations
- `IAppointmentRepository.cs` - Appointment-specific operations
- `IDoctorAvailabilityRepository.cs` - Availability operations

#### **RepositoryImplementations/**
- `Repository.cs` - Generic CRUD implementation
- `PatientRepository.cs` - Patient data access
- `DoctorRepository.cs` - Doctor data access
- `HospitalRepository.cs` - Hospital data access
- `AppointmentRepository.cs` - Appointment data access
- `DoctorAvailabilityRepository.cs` - Availability data access

**Pattern**:
```csharp
// Interface
public interface IDoctorRepository : IRepository<Doctor>
{
    Task<IEnumerable<Doctor>> GetBySpecializationAsync(string spec);
}

// Implementation
public class DoctorRepository : Repository<Doctor>, IDoctorRepository
{
    public async Task<IEnumerable<Doctor>> GetBySpecializationAsync(string spec)
    {
        return await _dbSet.Where(d => d.Specialization == spec).ToListAsync();
    }
}
```

---

### 7. **Services/** - Business Logic Layer

**Purpose**: Implement business rules, coordinate between controllers and repositories

#### **ServiceInterfaces/**
- `IPatientService.cs`
- `IDoctorService.cs`
- `IHospitalService.cs`
- `IAppointmentService.cs`

#### **ServiceImplementations/**
- `PatientService.cs`
- `DoctorService.cs`
- `HospitalService.cs`
- `AppointmentService.cs`

**Responsibilities**:
- Business rule validation
- Transaction coordination
- Complex business logic
- Data transformation

**Example**:
```csharp
public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _repository;
    
    public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
    {
        // Business Rule: Fee must be positive
        if (doctor.ConsultationFee <= 0)
            throw new InvalidOperationException("Fee must be positive");
        
        doctor.CreatedDate = DateTime.Now;
        return await _repository.AddAsync(doctor);
    }
}
```

---

### 8. **Views/** - UI Templates

**Purpose**: Render HTML for user interface

**Structure**:
```
Views/
├── Shared/
│   ├── _Layout.cshtml           # Master page template
│   ├── _ValidationScriptsPartial.cshtml
│   └── Error.cshtml
├── Doctors/
│   └── Index.cshtml             # Single-page CRUD with modal
├── Patients/
│   ├── Index.cshtml
│   ├── Create.cshtml
│   └── Edit.cshtml
├── Appointments/
│   ├── Index.cshtml
│   └── Create.cshtml
├── _ViewImports.cshtml          # Global using statements
└── _ViewStart.cshtml            # Default layout setting
```

**Modern Approach** (Doctors):
- Single `Index.cshtml` with Bootstrap modal
- AJAX for Create/Edit/Delete
- No separate Create/Edit views needed

---

### 9. **Validations/** - Custom Validation

**Purpose**: Custom validation attributes for business rules

**Files**:
- `FutureDateAttribute.cs` - Ensure date is in future
- `MinimumAgeAttribute.cs` - Validate minimum age

**Example**:
```csharp
public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext context)
    {
        if (value is DateTime date && date.Date < DateTime.Today)
            return new ValidationResult("Date must be in the future");
        
        return ValidationResult.Success;
    }
}
```

---

### 10. **wwwroot/** - Static Files

**Purpose**: Serve static assets (CSS, JavaScript, Images)

**Structure**:
```
wwwroot/
├── css/
│   └── site.css
├── js/
│   └── site.js
├── lib/                    # Third-party libraries
│   ├── bootstrap/
│   └── jquery/
└── favicon.ico
```

---

## Application Flow

### Complete Request Flow (Example: Creating a Doctor)

```
1. USER ACTION
   User fills form and clicks "Save Doctor"
   ↓

2. CLIENT-SIDE (JavaScript)
   Form data collected and sent via AJAX
   fetch('/Doctors/Create', { method: 'POST', body: JSON.stringify(data) })
   ↓

3. CONTROLLER (DoctorsController.cs)
   [HttpPost]
   public async Task<IActionResult> Create([FromBody] DoctorDto doctorDto)
   {
       // Validate input
       if (!ModelState.IsValid) return Json(error);
       
       // Map DTO to Entity
       var doctor = new Doctor { Name = doctorDto.Name, ... };
       
       // Call Service
       await _doctorService.CreateDoctorAsync(doctor);
       
       return Json(success);
   }
   ↓

4. SERVICE LAYER (DoctorService.cs)
   public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
   {
       // Business Rule Validation
       if (doctor.ConsultationFee <= 0)
           throw new InvalidOperationException("Invalid fee");
       
       // Set audit fields
       doctor.CreatedDate = DateTime.Now;
       
       // Call Repository
       return await _doctorRepository.AddAsync(doctor);
   }
   ↓

5. REPOSITORY LAYER (DoctorRepository.cs)
   public async Task<Doctor> AddAsync(Doctor doctor)
   {
       await _dbSet.AddAsync(doctor);
       await _context.SaveChangesAsync();
       return doctor;
   }
   ↓

6. DATABASE CONTEXT (ApplicationDbContext.cs)
   Entity Framework Core translates to SQL
   INSERT INTO Doctors (Name, Specialization, Fee, ...) VALUES (...)
   ↓

7. DATABASE (SQL Server)
   Record saved to Doctors table
   ↓

8. RESPONSE FLOW (Reverse)
   Database → DbContext → Repository → Service → Controller → JSON Response
   ↓

9. CLIENT-SIDE (JavaScript)
   Receives JSON: { success: true, message: "Doctor created!" }
   Shows success message
   Reloads table data
```

---

## Dependency Injection Configuration

**File**: `Program.cs`

```csharp
// DbContext (Scoped - one per HTTP request)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repositories (Scoped)
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IHospitalRepository, HospitalRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IDoctorAvailabilityRepository, DoctorAvailabilityRepository>();

// Services (Scoped)
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IHospitalService, HospitalService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
```

**Lifetime Explanation**:
- **Scoped**: One instance per HTTP request
- **Transient**: New instance every time
- **Singleton**: One instance for entire application lifetime

**Why Scoped?**
- DbContext must be scoped (EF Core requirement)
- Repositories depend on DbContext → must be scoped
- Services depend on Repositories → must be scoped

---

## Data Flow Diagram

```
┌─────────────────────────────────────────────────────────┐
│                    USER INTERFACE                        │
│              (Browser - HTML/JavaScript)                 │
└────────────────────┬────────────────────────────────────┘
                     │ HTTP Request (AJAX/Form Submit)
                     ↓
┌─────────────────────────────────────────────────────────┐
│              PRESENTATION LAYER                          │
│                                                          │
│  ┌──────────────┐      ┌──────────────┐                │
│  │ Controllers  │ ←──→ │  ViewModels  │                │
│  │              │      │     DTOs     │                │
│  └──────────────┘      └──────────────┘                │
└────────────────────┬───────────────────────────────────┘
                     │ Service Method Call
                     ↓
┌─────────────────────────────────────────────────────────┐
│            BUSINESS LOGIC LAYER                          │
│                                                          │
│  ┌──────────────────────────────────────────┐           │
│  │         Service Implementations          │           │
│  │  - Business Rules Validation             │           │
│  │  - Transaction Coordination              │           │
│  │  - Data Transformation                   │           │
│  └──────────────────────────────────────────┘           │
└────────────────────┬───────────────────────────────────┘
                     │ Repository Method Call
                     ↓
┌─────────────────────────────────────────────────────────┐
│              DATA ACCESS LAYER                           │
│                                                          │
│  ┌──────────────────────────────────────────┐           │
│  │      Repository Implementations          │           │
│  │  - CRUD Operations                       │           │
│  │  - Query Building                        │           │
│  │  - Data Retrieval                        │           │
│  └──────────────────────────────────────────┘           │
└────────────────────┬───────────────────────────────────┘
                     │ EF Core Operations
                     ↓
┌─────────────────────────────────────────────────────────┐
│              DATABASE CONTEXT                            │
│                                                          │
│  ┌──────────────────────────────────────────┐           │
│  │      ApplicationDbContext                │           │
│  │  - DbSets                                │           │
│  │  - Relationships                         │           │
│  │  - Change Tracking                       │           │
│  └──────────────────────────────────────────┘           │
└────────────────────┬───────────────────────────────────┘
                     │ SQL Queries
                     ↓
┌─────────────────────────────────────────────────────────┐
│                  DATABASE                                │
│              (SQL Server)                                │
│                                                          │
│  Tables: Doctors, Patients, Hospitals,                  │
│          Appointments, DoctorAvailabilities              │
└─────────────────────────────────────────────────────────┘
```

---

## Key Design Patterns

### 1. **Repository Pattern**
- Abstracts data access
- Provides clean API for data operations
- Enables unit testing with mocks

### 2. **Service Layer Pattern**
- Encapsulates business logic
- Coordinates between controllers and repositories
- Implements business rules

### 3. **Dependency Injection**
- Loose coupling between components
- Easy to test and maintain
- Configured in `Program.cs`

### 4. **DTO Pattern**
- Separates API contracts from domain models
- Prevents over-posting
- Clean JSON serialization

### 5. **N-Tier Architecture**
- Clear separation of concerns
- Each layer has specific responsibility
- Changes in one layer don't affect others

---

## File Naming Conventions

| Type | Convention | Example |
|------|-----------|---------|
| **Entity** | PascalCase | `Doctor.cs` |
| **DTO** | PascalCase + Dto | `DoctorDto.cs` |
| **ViewModel** | PascalCase + ViewModel | `PatientViewModel.cs` |
| **Controller** | PascalCase + Controller | `DoctorsController.cs` |
| **Service Interface** | I + PascalCase + Service | `IDoctorService.cs` |
| **Service Implementation** | PascalCase + Service | `DoctorService.cs` |
| **Repository Interface** | I + PascalCase + Repository | `IDoctorRepository.cs` |
| **Repository Implementation** | PascalCase + Repository | `DoctorRepository.cs` |
| **View** | PascalCase | `Index.cshtml` |

---

## Benefits of This Architecture

✅ **Separation of Concerns**: Each layer has a specific purpose  
✅ **Testability**: Easy to unit test each layer independently  
✅ **Maintainability**: Changes in one layer don't break others  
✅ **Scalability**: Can scale each layer independently  
✅ **Reusability**: Services can be used by multiple controllers  
✅ **Security**: DTOs prevent over-posting attacks  
✅ **Flexibility**: Easy to swap implementations (e.g., change database)

---

## Summary

This project follows **industry-standard N-Tier architecture** with clear separation between:

1. **Presentation** (Controllers, Views, ViewModels, DTOs)
2. **Business Logic** (Services)
3. **Data Access** (Repositories)
4. **Database** (EF Core, SQL Server)

Each component has a specific role, and they communicate through well-defined interfaces, making the application maintainable, testable, and scalable.
