using healthcare_and_patient_management_api.Models;
namespace healthcare_and_patient_management_api.Models
{
    public class InsurancePayment
    {
        public decimal Pay(decimal amount)
        {
            return amount;
        }

        public decimal Pay(decimal amount, decimal insuranceCoverage)
        {
            return amount - insuranceCoverage;
        }
    }
}
