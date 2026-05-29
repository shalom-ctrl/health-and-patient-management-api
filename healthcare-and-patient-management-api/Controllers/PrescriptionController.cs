using healthcare_and_patient_management_api.Data;
using healthcare_and_patient_management_api.DTOs;
using healthcare_and_patient_management_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace healthcare_and_patient_management_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PrescriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(CreatePrescriptionDto dto)
        {
            var prescription = new Prescription
            {
                PatientId = dto.PatientId,
                MedicationName = dto.MedicationName,
                Dosage = dto.Dosage,
                DurationDays = dto.DurationDays
            };

            _context.Prescriptions.Add(prescription);
            _context.SaveChanges();

            return Ok(prescription);
        }

        [HttpGet("patient/{patientId}")]
        public IActionResult GetByPatient(Guid patientId)
        {
            var prescriptions = _context.Prescriptions
                .Where(p => p.PatientId == patientId)
                .ToList();

            return Ok(prescriptions);
        }
    }
}
