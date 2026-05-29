using healthcare_and_patient_management_api.DTOs;
using healthcare_and_patient_management_api.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace healthcare_and_patient_management_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost]
        public IActionResult Create(CreateAppointmentDto dto)
        {
            var result = _appointmentService.CreateAppointment(dto);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult Filter(Guid? doctorId, Guid? patientId, int? branchId)
        {
            var result = _appointmentService.FilterAppointments(doctorId, patientId, branchId);
            return Ok(result);
        }
    }
}
