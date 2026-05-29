using healthcare_and_patient_management_api.Models;

namespace healthcare_and_patient_management_api.DTOs
{
    public class CreatePatientDto
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }
}
