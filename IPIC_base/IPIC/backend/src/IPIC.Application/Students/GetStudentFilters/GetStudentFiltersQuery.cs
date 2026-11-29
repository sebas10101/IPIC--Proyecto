using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Students.GetStudentFilters;

public sealed record GetStudentFiltersQuery : IRequest<StudentFiltersDto>;
