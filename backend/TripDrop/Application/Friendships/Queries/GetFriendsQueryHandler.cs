using MediatR;
using TripDrop.Application.Friendships.DTOs;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Friendships.Queries
{
    public class GetFriendsQueryHandler : IRequestHandler<GetFriendsQuery, IEnumerable<UserSummaryDto>>
    {
        private readonly IFriendshipRepository _friendshipRepository;

        public GetFriendsQueryHandler(IFriendshipRepository friendshipRepository)
        {
            _friendshipRepository = friendshipRepository;
        }

        public async Task<IEnumerable<UserSummaryDto>> Handle(GetFriendsQuery request, CancellationToken cancellationToken)
        {
            var friendships = await _friendshipRepository.GetAcceptedForUserAsync(request.CurrentUserId, cancellationToken);

            return friendships
                .Select(f => f.RequesterId == request.CurrentUserId ? f.Addressee : f.Requester)
                .Where(friend => friend is not null)
                .Select(friend => new UserSummaryDto(friend.Id, friend.Username))
                .OrderBy(friend => friend.Username)
                .ToList();
        }
    }
}
