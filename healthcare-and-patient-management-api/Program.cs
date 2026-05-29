using healthcare_and_patient_management_api.Data;
using healthcare_and_patient_management_api.Enums;
using healthcare_and_patient_management_api.Interface;
using healthcare_and_patient_management_api.Models;
using healthcare_and_patient_management_api.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("HealthcareDb"));
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Doctors.Any())
    {
        var doctor1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var doctor2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var doctor3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");

        var patient1Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var patient2Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var patient3Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        var patient4Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
        var patient5Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

        // 🔹 Doctors
        var doctors = new List<Doctor>
        {
            new Doctor { Id = doctor1Id, FullName = "Dr A", Email = "dra@hospital.com", Age = 40, Speciality = Speciality.Cardiology, BranchId = 1 },
            new Doctor { Id = doctor2Id, FullName = "Dr B", Email = "drb@hospital.com", Age = 45, Speciality = Speciality.Neurology, BranchId = 2 },
            new Doctor { Id = doctor3Id, FullName = "Dr C", Email = "drc@hospital.com", Age = 38, Speciality = Speciality.Pediatrics, BranchId = 3 }
        };

        context.Doctors.AddRange(doctors);

        // 🔹 Patients
        var patients = new List<Patient>
        {
            new Patient { Id = patient1Id, FullName = "Patient 1", Email = "p1@email.com", Age = 20 },
            new Patient { Id = patient2Id, FullName = "Patient 2", Email = "p2@email.com", Age = 25 },
            new Patient { Id = patient3Id, FullName = "Patient 3", Email = "p3@email.com", Age = 30 },
            new Patient { Id = patient4Id, FullName = "Patient 4", Email = "p4@email.com", Age = 35 },
            new Patient { Id = patient5Id, FullName = "Patient 5", Email = "p5@email.com", Age = 28 }
        };

        context.Patients.AddRange(patients);

        // 🔹 Appointments
        var appointment1Id = Guid.NewGuid();
        var appointment2Id = Guid.NewGuid();

        var appointments = new List<Appointment>
        {
            new Appointment
            {
                Id = appointment1Id,
                PatientId = patient1Id,
                DoctorId = doctor1Id,
                BranchId = 1,
                AppointmentDate = DateTime.Now.AddDays(1)
            },
            new Appointment
            {
                Id = appointment2Id,
                PatientId = patient2Id,
                DoctorId = doctor2Id,
                BranchId = 2,
                AppointmentDate = DateTime.Now.AddDays(2)
            }
        };

        context.Appointments.AddRange(appointments);

        // 🔹 Prescriptions
        var prescriptions = new List<Prescription>
        {
            new Prescription
            {
                Id = Guid.NewGuid(),
                PatientId = patient1Id,
                MedicationName = "Paracetamol",
                Dosage = "500mg",
                DurationDays = 5
            },
            new Prescription
            {
                Id = Guid.NewGuid(),
                PatientId = patient2Id,
                MedicationName = "Ibuprofen",
                Dosage = "200mg",
                DurationDays = 3
            }
        };

        context.Prescriptions.AddRange(prescriptions);

        context.SaveChanges();
    }
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
