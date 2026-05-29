namespace healthcare_and_patient_management_api.DTOs
{
    public class CreateAppointmentDto
    {
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public int BranchId { get; set; }
        public DateTime AppointmentDate { get; set; }
    }
}
