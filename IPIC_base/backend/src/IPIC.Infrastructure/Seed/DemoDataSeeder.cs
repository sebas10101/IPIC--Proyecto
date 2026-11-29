using IPIC.Application.Abstractions;
using IPIC.Domain.Entities;
using IPIC.Domain.Rules;
using IPIC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IPIC.Infrastructure.Seed;

/// <summary>Carga alumnos, usuarios y algo de asistencia de ejemplo solo en tablas vacías.</summary>
public sealed class DemoDataSeeder(IpicDbContext db, IPasswordHasher hasher, ISchoolClock clock)
{
    public static readonly Guid JuanId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid AnaId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private const string Comp = StudentRules.SpecialtyComputacion;
    private const string Bil = StudentRules.SpecialtyBilingue;

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (!await db.Students.AnyAsync(ct))
        {
            db.Students.AddRange(BuildStudents());
            await db.SaveChangesAsync(ct);
        }

        // Rellena teléfono de tutor y correo institucional a los alumnos que aún no los tienen
        // (por ejemplo, los que ya estaban en una base de datos anterior).
        var incomplete = await db.Students
            .Where(s => s.TutorPhone == null || s.InstitutionalEmail == null)
            .ToListAsync(ct);

        if (incomplete.Count > 0)
        {
            foreach (var s in incomplete)
            {
                s.TutorPhone ??= PhoneFor(s.Matricula);
                s.InstitutionalEmail ??= EmailFor(s.FullName);
            }
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Users.AnyAsync(ct))
        {
            db.Users.AddRange(BuildUsers());
            await db.SaveChangesAsync(ct);
        }

        // Sin lector de QR en esta versión, la asistencia de ejemplo es lo que muestran los paneles (historia 03).
        if (!await db.Attendances.AnyAsync(ct))
        {
            db.Attendances.AddRange(BuildAttendance());
            await db.SaveChangesAsync(ct);
        }
    }

    // Teléfono de ejemplo de 10 dígitos, determinista según la matrícula.
    private static string PhoneFor(string matricula)
    {
        var n = matricula.Length >= 3 && int.TryParse(matricula[^3..], out var v) ? v : 0;
        return "442" + (5550000 + n * 137).ToString("D7");
    }

    // nombre.apellido@ipic.edu.mx (sin acentos)
    private static string EmailFor(string fullName)
    {
        var parts = TextNormalizer.Normalize(fullName).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var local = parts.Length > 1 ? $"{parts[0]}.{parts[1]}" : (parts.Length == 1 ? parts[0] : "alumno");
        return $"{local}@ipic.edu.mx";
    }

    private static List<Student> BuildStudents()
    {
        // (n, nombre, especialidad, semestre, estado)
        var seed = new (int N, string Name, string Specialty, int Semester, StudentStatus Status)[]
        {
            (1,  "Luis Hernández García",   Comp, 1, StudentStatus.Activo),
            (2,  "Sofía Ramírez Torres",    Comp, 1, StudentStatus.Activo),
            (3,  "Diego Morales Cruz",      Comp, 2, StudentStatus.Activo),
            (4,  "Valeria Castillo Reyes",  Comp, 2, StudentStatus.Activo),
            (5,  "Andrés Flores Mendoza",   Comp, 3, StudentStatus.Activo),
            (6,  "Camila Ortega Silva",     Comp, 4, StudentStatus.Activo),
            (7,  "Emiliano Vargas Ríos",    Comp, 4, StudentStatus.Activo),
            (8,  "Regina Navarro Luna",     Comp, 5, StudentStatus.Activo),
            (9,  "Santiago Jiménez Paz",    Comp, 6, StudentStatus.Inactivo),
            (10, "Fernanda Aguilar Soto",   Comp, 6, StudentStatus.Activo),
            (11, "Mateo Gutiérrez Lara",    Comp, 3, StudentStatus.Activo),
            (12, "Ximena Delgado Ibarra",   Comp, 5, StudentStatus.Activo),
            (13, "Isabella Romero Campos",  Bil,  1, StudentStatus.Activo),
            (14, "Sebastián Peña Salazar",  Bil,  1, StudentStatus.Inactivo),
            (15, "Renata Cortés Vega",      Bil,  2, StudentStatus.Activo),
            (16, "Nicolás Ruiz Espinoza",   Bil,  3, StudentStatus.Activo),
            (17, "Daniela Medina Rojas",    Bil,  4, StudentStatus.Activo),
            (18, "Joaquín Herrera Núñez",   Bil,  4, StudentStatus.Activo),
            (19, "Mariana Santos Bravo",    Bil,  5, StudentStatus.Activo),
            (20, "Alejandro Cabrera Duarte",Bil,  5, StudentStatus.Activo),
            (21, "Paula Guerrero Fuentes",  Bil,  6, StudentStatus.Activo),
            (22, "Rodrigo Domínguez Acosta",Bil,  6, StudentStatus.Baja),
            (23, "Jimena Vázquez Ochoa",    Bil,  2, StudentStatus.Activo),
            (24, "Tomás Escobar Montes",    Bil,  3, StudentStatus.Activo),
            (25, "Juan Pérez",              Comp, 5, StudentStatus.Activo),   // usuario juan_alumno
            (26, "Ana Martínez",            Bil,  3, StudentStatus.Activo)    // usuario ana_alumna
        };

        return seed.Select(x => new Student
        {
            StudentId = x.N == 25 ? JuanId
                      : x.N == 26 ? AnaId
                      : Guid.Parse($"00000000-0000-0000-0000-{x.N:D12}"),
            Matricula = $"{2026 - (x.Semester - 1) / 2}{x.N:D3}",
            FullName = x.Name,
            Specialty = x.Specialty,
            Semester = x.Semester,
            Group = $"{x.Semester}{(x.N % 2 == 0 ? "B" : "A")}",
            Status = x.Status,
            TutorPhone = PhoneFor($"{2026 - (x.Semester - 1) / 2}{x.N:D3}"),
            InstitutionalEmail = EmailFor(x.Name)
        }).ToList();
    }

    private List<User> BuildUsers()
    {
        // Contraseña de demostración para todos los usuarios sembrados: "123" (solo se guarda su hash).
        var demoHash = hasher.Hash("123");

        return new List<User>
        {
            new() { Id = 1, StudentId = JuanId, FullName = "Juan Pérez",
                    Username = "juan_alumno", PasswordHash = demoHash, Role = RoleNames.Alumno },
            new() { Id = 2, FullName = "María López",
                    Username = "maria_admin", PasswordHash = demoHash, Role = RoleNames.Administrativo },
            new() { Id = 3, FullName = "Carlos Ramírez",
                    Username = "carlos_directivo", PasswordHash = demoHash, Role = RoleNames.Directivo },
            new() { Id = 4, FullName = "Lector Puerta 1",
                    Username = "lector_puerta1", PasswordHash = demoHash, Role = RoleNames.ScannerDevice },
            new() { Id = 5, StudentId = AnaId, FullName = "Ana Martínez",
                    Username = "ana_alumna", PasswordHash = demoHash, Role = RoleNames.Alumno }
        };
    }

    private List<Attendance> BuildAttendance()
    {
        var records = new List<Attendance>();
        var today = clock.LocalToday;

        // Últimos 5 días hábiles de Juan y Ana (un día Juan llega tarde).
        var day = today.AddDays(-1);
        var written = 0;
        while (written < 5)
        {
            if (!IsWeekend(day))
            {
                AddDay(records, JuanId, day, written == 2 ? new TimeOnly(7, 40) : new TimeOnly(6, 55), new TimeOnly(14, 5));
                AddDay(records, AnaId, day, new TimeOnly(6, 50), new TimeOnly(14, 0));
                written++;
            }
            day = day.AddDays(-1);
        }

        // Hoy (solo si es día hábil y ya pasó la hora): Juan y los primeros alumnos activos ya entraron.
        var now = TimeOnly.FromDateTime(clock.LocalNow);
        if (!IsWeekend(today) && now >= new TimeOnly(7, 0))
        {
            records.Add(Movement(JuanId, AttendanceType.Entry, today, new TimeOnly(6, 58)));

            for (var n = 1; n <= 8; n++)
            {
                var studentId = Guid.Parse($"00000000-0000-0000-0000-{n:D12}");
                records.Add(Movement(studentId, AttendanceType.Entry, today, new TimeOnly(6, 45).AddMinutes(n * 2)));
            }
        }

        return records;
    }

    private static bool IsWeekend(DateOnly day) => day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    private void AddDay(List<Attendance> records, Guid studentId, DateOnly day, TimeOnly entry, TimeOnly exit)
    {
        records.Add(Movement(studentId, AttendanceType.Entry, day, entry));
        records.Add(Movement(studentId, AttendanceType.Exit, day, exit));
    }

    private Attendance Movement(Guid studentId, AttendanceType type, DateOnly day, TimeOnly time) =>
        new(studentId, type, clock.ToUtc(day.ToDateTime(time)), AttendanceSource.Qr);
}
