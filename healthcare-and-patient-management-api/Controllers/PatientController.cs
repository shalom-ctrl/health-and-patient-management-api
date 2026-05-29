using healthcare_and_patient_management_api.DTOs;
using healthcare_and_patient_management_api.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace healthcare_and_patient_management_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var patients = _patientService.GetAll();
            return Ok(patients);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var patient = _patientService.GetById(id);
            return Ok(patient);
        }

        [HttpPost]
        public IActionResult Create(CreatePatientDto dto)
        {
            var patient = _patientService.Create(dto);
            return Ok(patient);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, UpdatePatientDto dto)
        {
            _patientService.Update(id, dto);
            return Ok();
        }
    }
}
