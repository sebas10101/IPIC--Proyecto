using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Auth.Logout;

public sealed record LogoutCommand(string? TokenId, string? ExpiresClaim) : IRequest<MessageDto>;
