using healthcare_and_patient_management_api.Models;

namespace healthcare_and_patient_management_api.Models
{
    public class Prescription
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string MedicationName { get; set; }

        public string Dosage { get; set; }

        public int DurationDays { get; set; }

        public Guid PatientId { get; set; }

        public Patient Patient { get; set; }
    }
}