using System.Reflection;
using FluentValidation;
using IPIC.Application.Common;
using IPIC.Application.AttendanceRecords.Shared;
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

        return services;
    }
}
