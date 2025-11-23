using DurdansLite.Models;
using DurdansLite.Models.ViewModels;
using DurdansLite.Services.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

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
