using healthcare_and_patient_management_api.Models;
namespace healthcare_and_patient_management_api.Models
{
    public class DistanceHelper
    {
        public double CalculateDistance(
           float x1,
           float y1,
           float x2,
           float y2)
        {
            return Math.Sqrt(
                Math.Pow(x2 - x1, 2) +
                Math.Pow(y2 - y1, 2)
            );
        }
    }
}
