using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PatientRegistration.Models;
using PatientRegistration.Services;

namespace PatientRegistration.Controllers
{
    public class PatientModalController : Controller
    {
        private readonly IPatientService _patientService;

        // Dependency Injection
        public PatientModalController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // List all patients
        public IActionResult Index()
        {
            var patients = _patientService.GetAllPatients(); // returns List<Patient>

            // Populate memberships for dropdowns
            ViewBag.Memberships = _patientService.GetAllMemberships(); // must not be null
            return View(patients);
        }


        // GET: Edit Patient
        public IActionResult Edit(int id)
        {
            // Get patient by id
            var patient = _patientService.GetPatientById(id);
            if (patient == null)
                return NotFound();

            // Populate membership dropdown
            ViewBag.Memberships = _patientService.GetAllMemberships();

            return View(patient);
        }

        // POST: Edit Patient
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Patient patient)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _patientService.EditPatient(patient);
                    return RedirectToAction("Index");
                }

                // reload membership dropdown in case of validation errors
                ViewBag.Memberships = _patientService.GetAllMemberships();
                return View(patient);
            }
            catch
            {
                return View(patient);
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] Patient patient)
        {
            if (patient == null)
                return BadRequest();

            try
            {
                _patientService.AddPatient(patient);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}