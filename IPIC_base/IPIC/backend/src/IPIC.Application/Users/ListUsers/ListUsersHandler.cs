using IPIC.Application.Users.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Users.ListUsers;

public sealed class ListUsersHandler(IUserRepository users, IStudentRepository students)
    : IRequestHandler<ListUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(ListUsersQuery query, CancellationToken cancellationToken)
    {
        var matches = (await users.GetAllAsync(cancellationToken)).AsEnumerable();
        var enrollments = (await students.GetAllAsync(cancellationToken)).ToDictionary(s => s.StudentId, s => s.Matricula);

        if (!string.IsNullOrWhiteSpace(query.Role))
            matches = matches.Where(u => string.Equals(u.Role, query.Role.Trim(), StringComparison.OrdinalIgnoreCase));

        if (query.IsActive.HasValue)
            matches = matches.Where(u => u.IsActive == query.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = TextNormalizer.Normalize(query.Search);
            matches = matches.Where(u =>
                TextNormalizer.Normalize(u.FullName).Contains(term) ||
                TextNormalizer.Normalize(u.Username).Contains(term));
        }

        return matches
            .OrderBy(u => u.Id)
            .Select(u => u.ToDto(enrollments.GetValueOrDefault(u.StudentId)))
            .ToList();
    }
}
