using IPIC.Application.Common;
using IPIC.Application.Dashboard.GetStaffDashboard;
using IPIC.Application.Dashboard.GetStudentDashboard;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Dashboard.GetDashboard;

/// <summary>Historia 03: elige el panel según el catálogo de roles.</summary>
public sealed class GetDashboardHandler(ISender sender) : IRequestHandler<GetDashboardQuery, object>
{
    public async Task<object> Handle(GetDashboardQuery query, CancellationToken cancellationToken)
    {
        var role = RoleCatalog.Find(query.Role);

        return role?.Dashboard switch
        {
            DashboardKind.Staff => await sender.Send(new GetStaffDashboardQuery(role.Name, role.TrendDays), cancellationToken),
            DashboardKind.Student => await sender.Send(new GetStudentDashboardQuery(query.StudentId), cancellationToken),
            _ => throw new BusinessException("Tu perfil no tiene un panel asignado. Solicita asistencia al administrador.", 403)
        };
    }
}
