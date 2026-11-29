using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.Dashboard.GetStaffDashboard;

/// <summary>Historia 03: indicadores generales del día para administrativo y directivo.</summary>
public sealed class GetStaffDashboardHandler(
    IStudentRepository students,
    IAttendanceRepository attendance,
    IReaderStatusService reader,
    ISchoolClock clock) : IRequestHandler<GetStaffDashboardQuery, DashboardDto>
{
    public async Task<DashboardDto> Handle(GetStaffDashboardQuery query, CancellationToken cancellationToken)
    {
        var today = clock.LocalToday;

        var allStudents = await students.GetAllAsync(cancellationToken);
        var active = allStudents.Where(s => s.Status == StudentStatus.Activo).ToList();

        var (fromUtc, toUtc) = clock.DayRangeUtc(today);
        var records = await attendance.GetRangeAsync(fromUtc, toUtc, cancellationToken);

        var byDay = DailyMovements.Group(records, clock);
        var todayMap = byDay.GetValueOrDefault(today) ?? [];

        var activeIds = active.Select(s => s.StudentId).ToHashSet();
        var presentIds = todayMap.Keys.Where(activeIds.Contains).ToList();
        var inside = presentIds.Count(id => todayMap[id][^1].Type == AttendanceType.Entry);
        var pastCutoff = clock.IsPastAbsenceCutoff();

        return new DashboardDto
        {
            Role = query.Role,
            Date = today.ToString("yyyy-MM-dd"),
            TotalActiveStudents = active.Count,
            PresentToday = presentIds.Count,
            InsideNow = inside,
            ExitedToday = presentIds.Count - inside,
            LateToday = presentIds.Count(id => DailyMovements.IsLateDay(todayMap[id], clock)),
            AbsentToday = pastCutoff && todayMap.Count > 0 ? active.Count - presentIds.Count : 0,
            AbsencesFinal = pastCutoff,
            HasData = records.Count > 0,
            Message = records.Count > 0 ? null : "No hay datos disponibles para el periodo consultado.",
            Reader = reader.GetStatus(),
            BySpecialty = active
                .GroupBy(s => s.Specialty)
                .OrderBy(g => g.Key)
                .Select(g => new SpecialtyStatDto
                {
                    Specialty = g.Key,
                    Total = g.Count(),
                    Present = g.Count(s => todayMap.ContainsKey(s.StudentId))
                })
                .ToList()
        };
    }
}
