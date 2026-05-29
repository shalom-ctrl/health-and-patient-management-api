using healthcare_and_patient_management_api.Data;
using healthcare_and_patient_management_api.DTOs;
using healthcare_and_patient_management_api.Interface;
using healthcare_and_patient_management_api.Models;

namespace healthcare_and_patient_management_api.Service
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Appointment CreateAppointment(CreateAppointmentDto dto)
        {
            if (dto.PatientId == Guid.Empty || dto.DoctorId == Guid.Empty)
                throw new Exception("Invalid PatientId or DoctorId");

            var patientExists = _context.Patients.Any(p => p.Id == dto.PatientId);
            var doctorExists = _context.Doctors.Any(d => d.Id == dto.DoctorId);

            if (!patientExists || !doctorExists)
                throw new Exception("Patient or Doctor not found");
            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                BranchId = dto.BranchId,
                AppointmentDate = dto.AppointmentDate
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            return appointment;
        }

        public List<Appointment> FilterAppointments(Guid? doctorId, Guid? patientId, int? branchId)
        {
            var query = _context.Appointments.AsQueryable();

            if (doctorId.HasValue)
                query = query.Where(a => a.DoctorId == doctorId);

            if (patientId.HasValue)
                query = query.Where(a => a.PatientId == patientId);

            if (branchId.HasValue)
                query = query.Where(a => a.BranchId == branchId);

            return query.ToList();
        }
    }
}
