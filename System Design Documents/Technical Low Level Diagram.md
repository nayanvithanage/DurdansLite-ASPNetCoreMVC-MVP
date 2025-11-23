# Technical Low Level Diagram - Durdans Hospital Clinic Management System
## ASP.NET Core MVC Implementation Details

> [!NOTE]
> This document provides detailed implementation specifications for the Durdans Hospital Clinic Management System, including class structures, method signatures, database schemas, and code-level details.

---

## Table of Contents
1. [Domain Models - Detailed Specifications](#domain-models)
2. [Database Schema & Migrations](#database-schema)
3. [Repository Layer Implementation](#repository-layer)
4. [Service Layer Implementation](#service-layer)
5. [Controller Layer Implementation](#controller-layer)
6. [View Models & DTOs](#view-models)
7. [Validation Rules](#validation-rules)
8. [Configuration & Startup](#configuration)

---

## 1. Domain Models - Detailed Specifications {#domain-models}

### Patient Entity

```csharp
namespace DurdansLite.Models
{
    public class Patient
    {
        // Primary Key
        public int PatientId { get; set; }
        
        // Required Properties
        [Required, MaxLength(100)]
        public string Name { get; set; }
        
        [Required]
        public DateTime DateOfBirth { get; set; }
        
        [Required, Phone, MaxLength(15)]
        public string ContactNumber { get; set; }
        
        // Optional Properties
        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }
        
        [MaxLength(200)]
        public string? Address { get; set; }
        
        // Audit Fields
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        // Navigation Properties
        public virtual ICollection<Appointment> Appointments { get; set; }
        
        // Computed Properties
        public int Age => DateTime.Now.Year - DateOfBirth.Year;
    }
}
```

### Doctor Entity

```csharp
namespace DurdansLite.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        
        [Required, MaxLength(100)]
        public string Name { get; set; }
        
        [Required, MaxLength(100)]
        public string Specialization { get; set; }
        
        [Required, Range(0.01, 100000)]
        public decimal ConsultationFee { get; set; }
        
        [Phone, MaxLength(15)]
        public string? ContactNumber { get; set; }
        
        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        // Navigation Properties
        public virtual ICollection<DoctorAvailability> Availabilities { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
```

### Hospital Entity

```csharp
namespace DurdansLite.Models
{
    public class Hospital
    {
        public int HospitalId { get; set; }
        
        [Required, MaxLength(150)]
        public string Name { get; set; }
        
        [Required, MaxLength(250)]
        public string Address { get; set; }
        
        [Phone, MaxLength(15)]
        public string? ContactNumber { get; set; }
        
        [EmailAddress, MaxLength(100)]
        public string? Email { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        // Navigation Properties
        public virtual ICollection<DoctorAvailability> DoctorAvailabilities { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
```

### DoctorAvailability Entity

```csharp
namespace DurdansLite.Models
{
    public class DoctorAvailability
    {
        public int AvailabilityId { get; set; }
        
        [Required]
        public int DoctorId { get; set; }
        
        [Required]
        public int HospitalId { get; set; }
        
        [Required, Range(0, 6)] // 0=Sunday, 6=Saturday
        public DayOfWeek DayOfWeek { get; set; }
        
        [Required]
        public TimeSpan StartTime { get; set; }
        
        [Required]
        public TimeSpan EndTime { get; set; }
        
        [Range(15, 120)] // 15 min to 2 hours
        public int SlotDurationMinutes { get; set; } = 30;
        
        public bool IsActive { get; set; } = true;
        
        // Navigation Properties
        public virtual Doctor Doctor { get; set; }
        public virtual Hospital Hospital { get; set; }
    }
}
```

### Appointment Entity

```csharp
namespace DurdansLite.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [Required]
        public int DoctorId { get; set; }
        
        [Required]
        public int HospitalId { get; set; }
        
        [Required]
        public DateTime AppointmentDate { get; set; }
        
        [Required]
        public TimeSpan AppointmentTime { get; set; }
        
        [Required, MaxLength(20)]
        public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        // Navigation Properties
        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
        public virtual Hospital Hospital { get; set; }
        
        // Computed Property
        public DateTime FullAppointmentDateTime => AppointmentDate.Date + AppointmentTime;
    }
}
```

---

## 2. Database Schema & Migrations {#database-schema}

### DbContext Configuration

```csharp
namespace DurdansLite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }
        
        // DbSets
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<DoctorAvailability> DoctorAvailabilities { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Patient Configuration
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(e => e.PatientId);
                entity.HasIndex(e => e.ContactNumber);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });
            
            // Doctor Configuration
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(e => e.DoctorId);
                entity.Property(e => e.ConsultationFee).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.Specialization);
            });
            
            // Hospital Configuration
            modelBuilder.Entity<Hospital>(entity =>
            {
                entity.HasKey(e => e.HospitalId);
                entity.HasIndex(e => e.Name);
            });
            
            // DoctorAvailability Configuration
            modelBuilder.Entity<DoctorAvailability>(entity =>
            {
                entity.HasKey(e => e.AvailabilityId);
                
                entity.HasOne(e => e.Doctor)
                    .WithMany(d => d.Availabilities)
                    .HasForeignKey(e => e.DoctorId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Hospital)
                    .WithMany(h => h.DoctorAvailabilities)
                    .HasForeignKey(e => e.HospitalId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            
            // Appointment Configuration
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(e => e.AppointmentId);
                
                entity.HasOne(e => e.Patient)
                    .WithMany(p => p.Appointments)
                    .HasForeignKey(e => e.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Doctor)
                    .WithMany(d => d.Appointments)
                    .HasForeignKey(e => e.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Hospital)
                    .WithMany(h => h.Appointments)
                    .HasForeignKey(e => e.HospitalId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasIndex(e => new { e.DoctorId, e.AppointmentDate, e.AppointmentTime })
                    .IsUnique();
            });
        }
    }
}
```

### Database Tables Schema

| Table | Columns | Indexes | Constraints |
|-------|---------|---------|-------------|
| **Patients** | PatientId (PK), Name, DateOfBirth, ContactNumber, Email, Address, CreatedDate, ModifiedDate | IX_ContactNumber | PK_Patients |
| **Doctors** | DoctorId (PK), Name, Specialization, ConsultationFee, ContactNumber, Email, IsActive, CreatedDate | IX_Specialization | PK_Doctors |
| **Hospitals** | HospitalId (PK), Name, Address, ContactNumber, Email, IsActive, CreatedDate | IX_Name | PK_Hospitals |
| **DoctorAvailabilities** | AvailabilityId (PK), DoctorId (FK), HospitalId (FK), DayOfWeek, StartTime, EndTime, SlotDurationMinutes, IsActive | - | FK_Doctor, FK_Hospital |
| **Appointments** | AppointmentId (PK), PatientId (FK), DoctorId (FK), HospitalId (FK), AppointmentDate, AppointmentTime, Status, Notes, CreatedDate, ModifiedDate | IX_Unique_Appointment | FK_Patient, FK_Doctor, FK_Hospital |

---

## 3. Repository Layer Implementation {#repository-layer}

### Generic Repository Interface

```csharp
namespace DurdansLite.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
```

### Generic Repository Implementation

```csharp
namespace DurdansLite.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;
        
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        
        public virtual async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        
        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        
        public virtual async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        
        public virtual async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return false;
            
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        
        public virtual async Task<bool> ExistsAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            return entity != null;
        }
    }
}
```

### Specialized Repository Interfaces

```csharp
namespace DurdansLite.Repositories
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<IEnumerable<Patient>> SearchByNameAsync(string name);
        Task<Patient> GetByContactNumberAsync(string contactNumber);
    }
    
    public interface IDoctorRepository : IRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetBySpecializationAsync(string specialization);
        Task<IEnumerable<Doctor>> GetActiveDoctorsAsync();
        Task<Doctor> GetWithAvailabilitiesAsync(int doctorId);
    }
    
    public interface IHospitalRepository : IRepository<Hospital>
    {
        Task<IEnumerable<Hospital>> GetActiveHospitalsAsync();
        Task<IEnumerable<Hospital>> SearchByNameAsync(string name);
    }
    
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetByDoctorAsync(int doctorId, DateTime date);
        Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId);
        Task<bool> IsSlotAvailableAsync(int doctorId, DateTime date, TimeSpan time);
        Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync();
    }
    
    public interface IDoctorAvailabilityRepository : IRepository<DoctorAvailability>
    {
        Task<IEnumerable<DoctorAvailability>> GetByDoctorAsync(int doctorId);
        Task<IEnumerable<DoctorAvailability>> GetByHospitalAsync(int hospitalId);
        Task<DoctorAvailability> GetByDoctorAndDayAsync(int doctorId, int hospitalId, DayOfWeek day);
    }
}
```

### Patient Repository Implementation

```csharp
namespace DurdansLite.Repositories
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(ApplicationDbContext context) : base(context) { }
        
        public async Task<IEnumerable<Patient>> SearchByNameAsync(string name)
        {
            return await _dbSet
                .Where(p => p.Name.Contains(name))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
        
        public async Task<Patient> GetByContactNumberAsync(string contactNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(p => p.ContactNumber == contactNumber);
        }
        
        public override async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _dbSet
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}
```

### Appointment Repository Implementation

```csharp
namespace DurdansLite.Repositories
{
    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ApplicationDbContext context) : base(context) { }
        
        public async Task<IEnumerable<Appointment>> GetByDoctorAsync(int doctorId, DateTime date)
        {
            return await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Hospital)
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();
        }
        
        public async Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId)
        {
            return await _dbSet
                .Include(a => a.Doctor)
                .Include(a => a.Hospital)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }
        
        public async Task<bool> IsSlotAvailableAsync(int doctorId, DateTime date, TimeSpan time)
        {
            var exists = await _dbSet
                .AnyAsync(a => a.DoctorId == doctorId 
                    && a.AppointmentDate.Date == date.Date 
                    && a.AppointmentTime == time
                    && a.Status != "Cancelled");
            
            return !exists;
        }
        
        public async Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync()
        {
            var today = DateTime.Today;
            return await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Hospital)
                .Where(a => a.AppointmentDate >= today && a.Status == "Scheduled")
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToListAsync();
        }
    }
}
```

---

## 4. Service Layer Implementation {#service-layer}

### Service Interfaces

```csharp
namespace DurdansLite.Services
{
    public interface IPatientService
    {
        Task<IEnumerable<Patient>> GetAllPatientsAsync();
        Task<Patient> GetPatientByIdAsync(int id);
        Task<Patient> CreatePatientAsync(Patient patient);
        Task<Patient> UpdatePatientAsync(Patient patient);
        Task<bool> DeletePatientAsync(int id);
        Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm);
    }
    
    public interface IDoctorService
    {
        Task<IEnumerable<Doctor>> GetAllDoctorsAsync();
        Task<Doctor> GetDoctorByIdAsync(int id);
        Task<Doctor> CreateDoctorAsync(Doctor doctor);
        Task<Doctor> UpdateDoctorAsync(Doctor doctor);
        Task<bool> DeleteDoctorAsync(int id);
        Task<IEnumerable<Doctor>> GetDoctorsBySpecializationAsync(string specialization);
        Task<bool> SetAvailabilityAsync(DoctorAvailability availability);
    }
    
    public interface IAppointmentService
    {
        Task<Appointment> BookAppointmentAsync(Appointment appointment);
        Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId, DateTime date);
        Task<IEnumerable<Appointment>> GetAppointmentsByPatientAsync(int patientId);
        Task<bool> CancelAppointmentAsync(int appointmentId);
        Task<Appointment> RescheduleAppointmentAsync(int appointmentId, DateTime newDate, TimeSpan newTime);
        Task<IEnumerable<TimeSpan>> GetAvailableTimeSlotsAsync(int doctorId, int hospitalId, DateTime date);
    }
}
```

### Patient Service Implementation

```csharp
namespace DurdansLite.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        
        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }
        
        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            return await _patientRepository.GetAllAsync();
        }
        
        public async Task<Patient> GetPatientByIdAsync(int id)
        {
            return await _patientRepository.GetByIdAsync(id);
        }
        
        public async Task<Patient> CreatePatientAsync(Patient patient)
        {
            // Business Rule: Check for duplicate contact number
            var existing = await _patientRepository.GetByContactNumberAsync(patient.ContactNumber);
            if (existing != null)
            {
                throw new InvalidOperationException("Patient with this contact number already exists.");
            }
            
            patient.CreatedDate = DateTime.Now;
            return await _patientRepository.AddAsync(patient);
        }
        
        public async Task<Patient> UpdatePatientAsync(Patient patient)
        {
            patient.ModifiedDate = DateTime.Now;
            return await _patientRepository.UpdateAsync(patient);
        }
        
        public async Task<bool> DeletePatientAsync(int id)
        {
            return await _patientRepository.DeleteAsync(id);
        }
        
        public async Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllPatientsAsync();
            
            return await _patientRepository.SearchByNameAsync(searchTerm);
        }
    }
}
```

### Appointment Service Implementation

```csharp
namespace DurdansLite.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorAvailabilityRepository _availabilityRepository;
        
        public AppointmentService(
            IAppointmentRepository appointmentRepository,
            IDoctorAvailabilityRepository availabilityRepository)
        {
            _appointmentRepository = appointmentRepository;
            _availabilityRepository = availabilityRepository;
        }
        
        public async Task<Appointment> BookAppointmentAsync(Appointment appointment)
        {
            // Business Rule: Appointment must be in the future
            if (appointment.AppointmentDate.Date < DateTime.Today)
            {
                throw new InvalidOperationException("Cannot book appointments in the past.");
            }
            
            // Business Rule: Check slot availability
            var isAvailable = await _appointmentRepository.IsSlotAvailableAsync(
                appointment.DoctorId, 
                appointment.AppointmentDate, 
                appointment.AppointmentTime);
            
            if (!isAvailable)
            {
                throw new InvalidOperationException("This time slot is already booked.");
            }
            
            appointment.Status = "Scheduled";
            appointment.CreatedDate = DateTime.Now;
            
            return await _appointmentRepository.AddAsync(appointment);
        }
        
        public async Task<IEnumerable<TimeSpan>> GetAvailableTimeSlotsAsync(
            int doctorId, int hospitalId, DateTime date)
        {
            var dayOfWeek = date.DayOfWeek;
            var availability = await _availabilityRepository
                .GetByDoctorAndDayAsync(doctorId, hospitalId, dayOfWeek);
            
            if (availability == null || !availability.IsActive)
                return new List<TimeSpan>();
            
            var slots = new List<TimeSpan>();
            var currentTime = availability.StartTime;
            
            while (currentTime < availability.EndTime)
            {
                var isAvailable = await _appointmentRepository
                    .IsSlotAvailableAsync(doctorId, date, currentTime);
                
                if (isAvailable)
                    slots.Add(currentTime);
                
                currentTime = currentTime.Add(TimeSpan.FromMinutes(availability.SlotDurationMinutes));
            }
            
            return slots;
        }
        
        public async Task<bool> CancelAppointmentAsync(int appointmentId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null) return false;
            
            appointment.Status = "Cancelled";
            appointment.ModifiedDate = DateTime.Now;
            await _appointmentRepository.UpdateAsync(appointment);
            
            return true;
        }
        
        public async Task<Appointment> RescheduleAppointmentAsync(
            int appointmentId, DateTime newDate, TimeSpan newTime)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null)
                throw new InvalidOperationException("Appointment not found.");
            
            var isAvailable = await _appointmentRepository
                .IsSlotAvailableAsync(appointment.DoctorId, newDate, newTime);
            
            if (!isAvailable)
                throw new InvalidOperationException("New time slot is not available.");
            
            appointment.AppointmentDate = newDate;
            appointment.AppointmentTime = newTime;
            appointment.ModifiedDate = DateTime.Now;
            
            return await _appointmentRepository.UpdateAsync(appointment);
        }
        
        public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId, DateTime date)
        {
            return await _appointmentRepository.GetByDoctorAsync(doctorId, date);
        }
        
        public async Task<IEnumerable<Appointment>> GetAppointmentsByPatientAsync(int patientId)
        {
            return await _appointmentRepository.GetByPatientAsync(patientId);
        }
    }
}
```

---

## 5. Controller Layer Implementation {#controller-layer}

### PatientsController

```csharp
namespace DurdansLite.Controllers
{
    public class PatientsController : Controller
    {
        private readonly IPatientService _patientService;
        
        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }
        
        // GET: Patients
        public async Task<IActionResult> Index(string searchTerm)
        {
            var patients = string.IsNullOrEmpty(searchTerm)
                ? await _patientService.GetAllPatientsAsync()
                : await _patientService.SearchPatientsAsync(searchTerm);
            
            ViewData["SearchTerm"] = searchTerm;
            return View(patients);
        }
        
        // GET: Patients/Create
        public IActionResult Create()
        {
            return View();
        }
        
        // POST: Patients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            
            try
            {
                var patient = new Patient
                {
                    Name = model.Name,
                    DateOfBirth = model.DateOfBirth,
                    ContactNumber = model.ContactNumber,
                    Email = model.Email,
                    Address = model.Address
                };
                
                await _patientService.CreatePatientAsync(patient);
                TempData["Success"] = "Patient registered successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }
        
        // GET: Patients/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
                return NotFound();
            
            var model = new PatientViewModel
            {
                PatientId = patient.PatientId,
                Name = patient.Name,
                DateOfBirth = patient.DateOfBirth,
                ContactNumber = patient.ContactNumber,
                Email = patient.Email,
                Address = patient.Address
            };
            
            return View(model);
        }
        
        // POST: Patients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PatientViewModel model)
        {
            if (id != model.PatientId)
                return NotFound();
            
            if (!ModelState.IsValid)
                return View(model);
            
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
                return NotFound();
            
            patient.Name = model.Name;
            patient.DateOfBirth = model.DateOfBirth;
            patient.ContactNumber = model.ContactNumber;
            patient.Email = model.Email;
            patient.Address = model.Address;
            
            await _patientService.UpdatePatientAsync(patient);
            TempData["Success"] = "Patient updated successfully!";
            return RedirectToAction(nameof(Index));
        }
        
        // POST: Patients/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _patientService.DeletePatientAsync(id);
            TempData["Success"] = "Patient deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
```

### AppointmentsController

```csharp
namespace DurdansLite.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IHospitalService _hospitalService;
        
        public AppointmentsController(
            IAppointmentService appointmentService,
            IPatientService patientService,
            IDoctorService doctorService,
            IHospitalService hospitalService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
            _hospitalService = hospitalService;
        }
        
        // GET: Appointments
        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetUpcomingAppointmentsAsync();
            return View(appointments);
        }
        
        // GET: Appointments/Book
        public async Task<IActionResult> Book()
        {
            await PopulateDropdownsAsync();
            return View();
        }
        
        // POST: Appointments/Book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(AppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(model);
            }
            
            try
            {
                var appointment = new Appointment
                {
                    PatientId = model.PatientId,
                    DoctorId = model.DoctorId,
                    HospitalId = model.HospitalId,
                    AppointmentDate = model.AppointmentDate,
                    AppointmentTime = model.AppointmentTime,
                    Notes = model.Notes
                };
                
                await _appointmentService.BookAppointmentAsync(appointment);
                TempData["Success"] = "Appointment booked successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await PopulateDropdownsAsync();
                return View(model);
            }
        }
        
        // GET: Appointments/GetAvailableSlots
        [HttpGet]
        public async Task<JsonResult> GetAvailableSlots(int doctorId, int hospitalId, DateTime date)
        {
            var slots = await _appointmentService.GetAvailableTimeSlotsAsync(doctorId, hospitalId, date);
            var slotList = slots.Select(s => new { 
                value = s.ToString(@"hh\:mm"), 
                text = s.ToString(@"hh\:mm") 
            });
            return Json(slotList);
        }
        
        private async Task PopulateDropdownsAsync()
        {
            ViewBag.Patients = new SelectList(await _patientService.GetAllPatientsAsync(), "PatientId", "Name");
            ViewBag.Doctors = new SelectList(await _doctorService.GetAllDoctorsAsync(), "DoctorId", "Name");
            ViewBag.Hospitals = new SelectList(await _hospitalService.GetAllHospitalsAsync(), "HospitalId", "Name");
        }
    }
}
```

---

## 6. View Models & DTOs {#view-models}

```csharp
namespace DurdansLite.ViewModels
{
    public class PatientViewModel
    {
        public int PatientId { get; set; }
        
        [Required, Display(Name = "Patient Name")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }
        
        [Required, Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        
        [Required, Display(Name = "Contact Number")]
        [Phone]
        public string ContactNumber { get; set; }
        
        [EmailAddress]
        public string? Email { get; set; }
        
        [StringLength(200)]
        public string? Address { get; set; }
    }
    
    public class AppointmentViewModel
    {
        public int AppointmentId { get; set; }
        
        [Required, Display(Name = "Patient")]
        public int PatientId { get; set; }
        
        [Required, Display(Name = "Doctor")]
        public int DoctorId { get; set; }
        
        [Required, Display(Name = "Hospital")]
        public int HospitalId { get; set; }
        
        [Required, Display(Name = "Appointment Date")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }
        
        [Required, Display(Name = "Time Slot")]
        public TimeSpan AppointmentTime { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
```

---

## 7. Validation Rules {#validation-rules}

### Custom Validation Attributes

```csharp
namespace DurdansLite.Validation
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date.Date < DateTime.Today)
                    return new ValidationResult("Date must be in the future.");
            }
            return ValidationResult.Success;
        }
    }
    
    public class MinimumAgeAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;
        
        public MinimumAgeAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
        }
        
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime dateOfBirth)
            {
                var age = DateTime.Today.Year - dateOfBirth.Year;
                if (age < _minimumAge)
                    return new ValidationResult($"Minimum age is {_minimumAge}.");
            }
            return ValidationResult.Success;
        }
    }
}
```

---

## 8. Configuration & Startup {#configuration}

### Program.cs / Startup Configuration

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Configure DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories (Scoped)
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IHospitalRepository, HospitalRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IDoctorAvailabilityRepository, DoctorAvailabilityRepository>();

// Register Services (Scoped)
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IHospitalService, HospitalService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

var app = builder.Build();

// Configure middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

### Connection String (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DurdansLiteDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## Summary

This low-level technical diagram provides complete implementation specifications for:

✅ **Domain Models** - Full entity classes with properties, attributes, and navigation  
✅ **Database Schema** - DbContext configuration, relationships, and constraints  
✅ **Repository Layer** - Generic and specialized repositories with async methods  
✅ **Service Layer** - Business logic implementation with validation rules  
✅ **Controller Layer** - MVC controllers with action methods  
✅ **View Models** - DTOs for data transfer and validation  
✅ **Validation** - Custom validation attributes  
✅ **Configuration** - Dependency injection and startup setup

All components follow ASP.NET Core best practices with async/await patterns, proper separation of concerns, and comprehensive error handling.
