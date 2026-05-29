using healthcare_and_patient_management_api.Enums;
using healthcare_and_patient_management_api.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace healthcare_and_patient_management_api.Models
{
    public class Patient : User
    {
        public InsuranceProvider InsuranceProvider { get; set; }

        [NotMapped]
        public HashSet<string> MedicalTags { get; set; } = new();

        [NotMapped]
        public Dictionary<Guid, string> MedicalRecords { get; set; } = new();
        public List<Prescription> Prescriptions { get; set; } = new();

        public List<Appointment> Appointments { get; set; } = new();
    }
}
