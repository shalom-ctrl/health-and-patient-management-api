using healthcare_and_patient_management_api.Models;
namespace healthcare_and_patient_management_api.Models
{
    public struct ClinicBranch
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public GeoLocation Location { get; set; }

        public struct GeoLocation
        {
            public float Latitude { get; set; }
            public float Longitude { get; set; }
        }
    }
}
