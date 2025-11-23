using DurdansLite.Models;
using DurdansLite.Models.ViewModels;
using DurdansLite.Services.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace DurdansLite.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // GET: Doctors (Main page with table)
        public async Task<IActionResult> Index()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();
            return View(doctors);
        }

        // GET: Get single doctor data for editing (AJAX)
        [HttpGet]
        public async Task<IActionResult> GetDoctor(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null)
                return NotFound();

            return Json(new
            {
                doctorId = doctor.DoctorId,
                name = doctor.Name,
                specialization = doctor.Specialization,
                consultationFee = doctor.ConsultationFee,
                contactNumber = doctor.ContactNumber,
                email = doctor.Email,
                isActive = doctor.IsActive
            });
        }

        // POST: Create new doctor (AJAX)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DoctorDto doctorDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return Json(new { 
                        success = false, 
                        message = "Validation failed: " + string.Join(", ", errors) 
                    });
                }

                var doctor = new Doctor
                {
                    Name = doctorDto.Name,
                    Specialization = doctorDto.Specialization,
                    ConsultationFee = doctorDto.ConsultationFee,
                    ContactNumber = doctorDto.ContactNumber,
                    Email = doctorDto.Email,
                    IsActive = doctorDto.IsActive
                };

                await _doctorService.CreateDoctorAsync(doctor);
                return Json(new { success = true, message = "Doctor created successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Update doctor (AJAX)
        [HttpPost]
        public async Task<IActionResult> Edit([FromBody] DoctorDto doctorDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return Json(new { 
                        success = false, 
                        message = "Validation failed: " + string.Join(", ", errors) 
                    });
                }

                var doctor = await _doctorService.GetDoctorByIdAsync(doctorDto.DoctorId);
                if (doctor == null)
                {
                    return Json(new { success = false, message = "Doctor not found" });
                }

                doctor.Name = doctorDto.Name;
                doctor.Specialization = doctorDto.Specialization;
                doctor.ConsultationFee = doctorDto.ConsultationFee;
                doctor.ContactNumber = doctorDto.ContactNumber;
                doctor.Email = doctorDto.Email;
                doctor.IsActive = doctorDto.IsActive;

                await _doctorService.UpdateDoctorAsync(doctor);
                return Json(new { success = true, message = "Doctor updated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Delete doctor (AJAX)
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _doctorService.DeleteDoctorAsync(id);
                if (result)
                {
                    return Json(new { success = true, message = "Doctor deleted successfully!" });
                }
                return Json(new { success = false, message = "Doctor not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
