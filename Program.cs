using Clinic;

using var context = new ClinicContext();

var doctors = context.doctors.ToList();
var appointments = context.appointments.ToList();

string specialty = "терапевт";

var query1 = doctors
    .Where(d => d.specialty == specialty)
    .GroupJoin(
        appointments,
        d => d.id,
        a => a.doctor_id,
        (d, apps) => new
        {
            Name = d.name,
            Patients = apps
                .Select(a => a.patient_id)
                .Distinct()
                .Count()
        }
    )
    .OrderByDescending(d => d.Patients)
    .ThenBy(d => d.Name);

Console.WriteLine("Запит 1:");

foreach (var d in query1)
{
    Console.WriteLine($"{d.Name}: {d.Patients}");
}