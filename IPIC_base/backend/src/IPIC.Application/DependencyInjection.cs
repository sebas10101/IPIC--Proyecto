using System.Reflection;
using FluentValidation;
using IPIC.Application.Common;
using IPIC.Application.AttendanceRecords.Shared;
using IPIC.Application.Incidents.Detection;
using IPIC.Application.Reports.Shared;
using IPIC.Application.Students.Shared;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace IPIC.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddScoped<IAttendanceRecordReader, AttendanceRecordReader>();
        services.AddScoped<ITodayMovementsReader, TodayMovementsReader>();
        services.AddScoped<IAttendanceReportBuilder, AttendanceReportBuilder>();

        // Detección de incidencias: una regla por criterio. El orden de registro es el orden de evaluación.
        services.AddScoped<IIncidentRule, AbsenceRule>();
        services.AddScoped<IIncidentRule, FrequentLateRule>();
        services.AddScoped<IIncidentRule, UnusualRecordRule>();
        services.AddScoped<IIncidentDetector, IncidentDetector>();

        return services;
    }
}
