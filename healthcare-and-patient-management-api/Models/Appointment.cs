using healthcare_and_patient_management_api.Models;
namespace healthcare_and_patient_management_api.Models
{
    public class Appointment
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PatientId { get; set; }

        public Guid DoctorId { get; set; }

        public int BranchId { get; set; }

        public DateTime AppointmentDate { get; set; }
        public Patient Patient { get; set; }

        public Doctor Doctor { get; set; }
    }
}