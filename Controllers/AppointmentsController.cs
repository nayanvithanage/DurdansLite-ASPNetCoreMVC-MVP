using DurdansLite.Data;
using DurdansLite.Models;
using DurdansLite.Models.ViewModels;
using DurdansLite.Services.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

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
