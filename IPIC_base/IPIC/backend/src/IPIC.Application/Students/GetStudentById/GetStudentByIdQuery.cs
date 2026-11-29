using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Students.GetStudentById;

public sealed record GetStudentByIdQuery(Guid StudentId) : IRequest<StudentDto>;
