using healthcare_and_patient_management_api.Data;
using healthcare_and_patient_management_api.DTOs;
using healthcare_and_patient_management_api.Interface;
using healthcare_and_patient_management_api.Models;

namespace healthcare_and_patient_management_api.Service
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;

        public PatientService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Patient Create(CreatePatientDto dto)
        {
            var patient = new Patient
            {
                FullName = dto.FullName,
                Age = dto.Age,
                Email = dto.Email
            };

            _context.Patients.Add(patient);
            _context.SaveChanges();

            return patient;
        }

        public List<Patient> GetAll()
        {
            return _context.Patients.ToList();
        }

        public Patient GetById(Guid id)
        {
            return _context.Patients.FirstOrDefault(p => p.Id == id);
        }

        public void Update(Guid id, UpdatePatientDto dto)
        {
            var patient = _context.Patients.FirstOrDefault(p => p.Id == id);

            if (patient == null) return;

            patient.FullName = dto.FullName;
            patient.Age = dto.Age;

            _context.SaveChanges();
        }
    }
}
