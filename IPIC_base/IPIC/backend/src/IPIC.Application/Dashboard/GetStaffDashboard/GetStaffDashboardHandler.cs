using IPIC.Application.Abstractions;
using IPIC.Application.AttendanceRecords.Shared;
using IPIC.Application.Common;
using IPIC.Application.Incidents.Detection;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Dashboard.GetStaffDashboard;

/// <summary>Historias 03 y 05: indicadores del personal.</summary>
public sealed class GetStaffDashboardHandler(
    IStudentRepository students,
    IAttendanceRepository attendance,
    IIncidentDetector incidents,
    IReaderStatusService reader,
    ISchoolClock clock) : IRequestHandler<GetStaffDashboardQuery, DashboardDto>
{
    private const int PendingIncidentDays = 14;
    private const int RecentMovementsCount = 8;

    public async Task<DashboardDto> Handle(GetStaffDashboardQuery query, CancellationToken cancellationToken)
    {
        var today = clock.LocalToday;
        var startDay = today.AddDays(-(query.TrendDays - 1));

        var allStudents = await students.GetAllAsync(cancellationToken);
        var active = allStudents.Where(s => s.Status == StudentStatus.Activo).ToList();
        var studentById = allStudents.ToDictionary(s => s.StudentId);

        var (fromUtc, _) = clock.DayRangeUtc(startDay);
        var (_, toUtc) = clock.DayRangeUtc(today);
        var records = await attendance.GetRangeAsync(fromUtc, toUtc, cancellationToken);

        var byDay = DailyMovements.Group(records, clock);
        var todayMap = byDay.GetValueOrDefault(today) ?? [];

        var activeIds = active.Select(s => s.StudentId).ToHashSet();
        var presentIds = todayMap.Keys.Where(activeIds.Contains).ToList();
        var inside = presentIds.Count(id => todayMap[id][^1].Type == AttendanceType.Entry);
        var pastCutoff = clock.IsPastAbsenceCutoff();
        var pending = await incidents.DetectAsync(today.AddDays(-(PendingIncidentDays - 1)), today, cancellationToken);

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
            PendingIncidents = pending.Count(i => i.Status == IncidentStatuses.Pending),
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
                .ToList(),
            Trend = DashboardTrend.Build(startDay, today, active, byDay, clock),
            RecentMovements = todayMap.Values
                .SelectMany(x => x)
                .OrderByDescending(r => r.ScanDateTime)
                .Take(RecentMovementsCount)
                .Select(r => r.ToDto(studentById.GetValueOrDefault(r.StudentId), clock))
                .ToList()
        };
    }
}
