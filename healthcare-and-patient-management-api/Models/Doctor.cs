using healthcare_and_patient_management_api.Enums;
using healthcare_and_patient_management_api.Models;

namespace healthcare_and_patient_management_api.Models
{
    public class Doctor : User
    {
        public const decimal BaseConsultationFee = 5000;

        public const int MaxDailyAppointments = 20;

        public Speciality Speciality { get; set; }

        public int BranchId { get; set; }
        public List<Appointment> Appointments { get; set; } = new();

    }
}
