using healthcare_and_patient_management_api.Data;
using healthcare_and_patient_management_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace healthcare_and_patient_management_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BillingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("calculate/{appointmentId}")]
        public IActionResult Calculate(Guid appointmentId)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => a.Id == appointmentId);

            if (appointment == null)
                return NotFound("Appointment not found");

            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == appointment.DoctorId);
            var patient = _context.Patients.FirstOrDefault(p => p.Id == appointment.PatientId);

            if (doctor == null || patient == null)
                return BadRequest("Invalid data");

            decimal baseFee = Doctor.BaseConsultationFee;

            var payment = new InsurancePayment();

            decimal finalAmount;

            if (patient.InsuranceProvider != 0) // not None
            {
                finalAmount = payment.Pay(baseFee, 1000); // example coverage
            }
            else
            {
                finalAmount = payment.Pay(baseFee);
            }

            return Ok(new
            {
                BaseFee = baseFee,
                FinalAmount = finalAmount
            });
        }
    }
}
