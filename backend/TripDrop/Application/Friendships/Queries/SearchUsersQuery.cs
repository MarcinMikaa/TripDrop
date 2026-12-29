using MediatR;
using TripDrop.Application.Friendships.DTOs;

namespace TripDrop.Application.Friendships.Queries
{
    public record SearchUsersQuery(string? SearchTerm, Guid CurrentUserId) : IRequest<IEnumerable<UserSummaryDto>>;
}
