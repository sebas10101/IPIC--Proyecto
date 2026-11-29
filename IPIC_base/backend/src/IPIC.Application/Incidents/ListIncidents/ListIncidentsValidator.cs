using IPIC.Application.Abstractions;
using IPIC.Application.Incidents.Shared;
using IPIC.Domain.Rules;
using FluentValidation;

namespace IPIC.Application.Incidents.ListIncidents;

public sealed class ListIncidentsValidator : AbstractValidator<ListIncidentsQuery>
{
    private const int MaxDays = 120;

    public ListIncidentsValidator(ISchoolClock clock)
    {
        RuleFor(x => x).Custom((query, context) =>
        {
            var (from, to) = IncidentPeriod.Resolve(query.From, query.To, clock.LocalToday);

            if (from > to)
                context.AddFailure("La fecha inicial no puede ser posterior a la fecha final.");
            else if (to.DayNumber - from.DayNumber > MaxDays)
                context.AddFailure($"El periodo máximo de consulta es de {MaxDays} días.");
        });

        RuleFor(x => x.Type)
            .Must(v => IncidentTypes.All.Contains(v!.Trim(), StringComparer.OrdinalIgnoreCase))
            .When(x => !string.IsNullOrWhiteSpace(x.Type))
            .WithMessage("Tipo de incidencia no válido (RetardosFrecuentes, Ausencia, RegistroInusual).");

        RuleFor(x => x.Status)
            .Must(v => IncidentStatuses.All.Contains(v!.Trim(), StringComparer.OrdinalIgnoreCase))
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithMessage("Estado no válido (Pendiente o Atendida).");
    }
}
