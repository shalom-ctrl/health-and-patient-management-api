using healthcare_and_patient_management_api.DTOs;
using healthcare_and_patient_management_api.Models;
using System;
using System.Collections.Generic;

namespace healthcare_and_patient_management_api.Interface
{
    public interface IAppointmentService
    {
        Appointment CreateAppointment(CreateAppointmentDto dto);
        List<Appointment> FilterAppointments(Guid? doctorId, Guid? patientId, int? branchId);
    }
}
