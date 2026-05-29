using healthcare_and_patient_management_api.DTOs;
using healthcare_and_patient_management_api.Models;

namespace healthcare_and_patient_management_api.Interface
{
    public interface IPatientService
    {
            Patient GetById(Guid id);
            List<Patient> GetAll();
            Patient Create(CreatePatientDto dto);
            void Update(Guid id, UpdatePatientDto dto);
    }
}
