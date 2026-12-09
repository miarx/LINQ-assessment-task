using Clinic;

using var context = new ClinicContext();

var doctors = context.doctors.ToList();
var appointments = context.appointments.ToList();
var patients = context.patients.ToList();

string specialty = "терапевт";
var query1 = doctors
    .Where(d => d.specialty == specialty)
    .GroupJoin(
        appointments,
        d => d.id,
        a => a.doctor_id,
        (d, apps) => new // apps — колекція всіх прийомів, які належать цьому конкретному лікарю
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


int birthYear = 1996;
var query2 = patients
    .Where(p => p.birth_year >= birthYear)
    .GroupJoin(
        appointments,
        p => p.id,
        a => a.patient_id,
        (p, apps) => new
        {
            Name = p.name,
            Visits = apps.Count()
        }
    )
    .ToDictionary(
        p => p.Name,
        p => p.Visits
    );

Console.WriteLine("\nЗапит 2:");

foreach (var p in query2)
{
    Console.WriteLine($"{p.Key}: {p.Value}");
}


var query3 = doctors
    .GroupJoin(
        appointments,
        d => d.id,
        a => a.doctor_id,
        (d, apps) => new
        {
            Name = d.name,
            Total = apps.Sum(a => a.cost) ?? 0m,
            Avg = apps.Average(a => a.cost) ?? 0m,
            Min = apps.Min(a => a.cost) ?? 0m,
            Max = apps.Max(a => a.cost) ?? 0m // m - означає, що число належить до типу decimal
        }
    );

Console.WriteLine("\nЗапит 3:");

foreach (var d in query3)
{
    Console.WriteLine(
        $"{d.Name}: " +
        $"Сума: {d.Total:F2}, " +
        $"Середня: {d.Avg:F2}, " +
        $"Мінімальна: {d.Min:F2}, " +
        $"Максимальна: {d.Max:F2}"
    );
}


var query4 = doctors
    .Select(d => d.name)
    .Concat(patients.Select(p => p.name))
    .Select(name => new
    {
        FullName = name,
        Parts = name.Split(
            new[] { ' ', '.' },
            StringSplitOptions.RemoveEmptyEntries
        )
    })
    .OrderBy(x => x.Parts[0])
    .ThenBy(x => x.Parts.Length > 1 ? x.Parts[1] : "")
    .ThenBy(x => x.Parts.Length > 2 ? x.Parts[2] : "")
    .Select(x => x.FullName);

Console.WriteLine("\nЗапит 4:");

foreach (var name in query4)
{
    Console.WriteLine(name);
}



var query5 = patients
    .GroupJoin(
        appointments,
        p => p.id,
        a => a.patient_id,
        (p, apps) => new
        {
            Id = p.id,
            Name = p.name,
            FirstVisit = apps.Min(a => (DateTime?)a.appointment_date),
            LastVisit = apps.Max(a => (DateTime?)a.appointment_date)
        }
    );
Console.WriteLine("\nЗапит 5:");

foreach (var p in query5)
{
    if (p.FirstVisit == null)
    {
        Console.WriteLine(
            $"{p.Id}. {p.Name}: Пацієнт не мав візитів"
        );
    }
    else if (p.FirstVisit == p.LastVisit)
    {
        Console.WriteLine(
            $"{p.Id}. {p.Name}: Дата візиту: {p.FirstVisit:dd.MM.yyyy}"
        );
    }
    else
    {
        Console.WriteLine(
            $"{p.Id}. {p.Name}: " +
            $"Перший візит: {p.FirstVisit:dd.MM.yyyy}, " +
            $"Останній візит: {p.LastVisit:dd.MM.yyyy}"
        );
    }
}


var query6 = appointments
    .GroupBy(a => new
    {
        Month = a.appointment_date.Month
    })
    .Select(g => new
    {
        Month = g.Key.Month,
        Count = g.Count(),
        Total = g.Sum(a => a.cost) ?? 0m
    })
    .OrderByDescending(g => g.Total);

Console.WriteLine("\nЗапит 6:");

foreach (var g in query6)
{
    Console.WriteLine(
        $"{g.Month:D2}: " +
        $"Кількість прийомів: {g.Count}, " +
        $"Сумарна вартість: {g.Total:F2} грн"
    );
}



var visits = appointments.Join(
    doctors,
    a => a.doctor_id,
    d => d.id,
    (a, d) => new
    {
        PatientId = a.patient_id,
        Specialty = d.specialty
    }
);

var therapists = visits
    .Where(v => v.Specialty == "терапевт")
    .Select(v => v.PatientId);

var surgeons = visits
    .Where(v => v.Specialty == "хірург")
    .Select(v => v.PatientId);

var ophthalmologists = visits
    .Where(v => v.Specialty == "офтальмолог")
    .Select(v => v.PatientId);

var selectedIds = therapists
    .Intersect(surgeons)
    .Except(ophthalmologists);

var query7 = patients
    .Where(p => selectedIds.Contains(p.id));

Console.WriteLine("\nЗапит 7:");
foreach (var q in query7)
{
    Console.WriteLine($"{q.id}. {q.name}");
}

// використання параметризованих запитів 
static string GetExpensiveAppointments(
    IEnumerable<appointment> appointments,
    decimal P)
{
    var selected = appointments
        .Where(a => a.cost > P)
        .ToList();

    var total = selected.Sum(a => a.cost) ?? 0m;

    var result = selected
        .Select(a => $"Візит №{a.id}, вартість: {a.cost:F2} грн")
        .Append($"Загальна сума: {total:F2} грн");

    return string.Join("; ", result);
}


Console.WriteLine("\nЗапит 8:");
Console.WriteLine(GetExpensiveAppointments(appointments, 500));