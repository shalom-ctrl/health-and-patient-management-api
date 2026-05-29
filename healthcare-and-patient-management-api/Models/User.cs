namespace healthcare_and_patient_management_api.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string FullName { get; set; }

        public int Age { get; set; }

        public string Email { get; set; }

    }
}
