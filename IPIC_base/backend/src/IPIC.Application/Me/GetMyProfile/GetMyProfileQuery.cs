using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Me.GetMyProfile;

public sealed record GetMyProfileQuery(Guid StudentId, string Username) : IRequest<StudentProfileDto>;
