namespace healthcare_and_patient_management_api.DTOs
{
    public class CreatePrescriptionDto
    {
        public Guid PatientId { get; set; }
        public string MedicationName { get; set; }
        public string Dosage { get; set; }
        public int DurationDays { get; set; }
    }
}
