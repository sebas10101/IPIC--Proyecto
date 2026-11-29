using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Students.GetStudentHistory;

public sealed record GetStudentHistoryQuery(Guid StudentId, DateTime? From, DateTime? To, string? Type)
    : IRequest<StudentHistoryDto>;
