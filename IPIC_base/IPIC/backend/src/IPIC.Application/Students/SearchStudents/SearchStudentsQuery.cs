using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Students.SearchStudents;

public sealed record SearchStudentsQuery(StudentSearchQuery Filters) : IRequest<PagedResult<StudentDto>>;
