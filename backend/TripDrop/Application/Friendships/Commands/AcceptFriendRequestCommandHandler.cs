using MediatR;
using TripDrop.Application.Common;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Friendships.Commands
{
    public class AcceptFriendRequestCommandHandler : IRequestHandler<AcceptFriendRequestCommand, Unit>
    {
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public AcceptFriendRequestCommandHandler(
            IFriendshipRepository friendshipRepository,
            IRealtimeNotifier realtimeNotifier)
        {
            _friendshipRepository = friendshipRepository;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task<Unit> Handle(AcceptFriendRequestCommand request, CancellationToken cancellationToken)
        {
            var friendship = FriendshipGuard.EnsurePendingForAddressee(
                await _friendshipRepository.GetByIdAsync(request.FriendshipId, cancellationToken),
                request.CurrentUserId);

            friendship.Accept();
            await _friendshipRepository.SaveChangesAsync(cancellationToken);

            await _realtimeNotifier.NotifyFriendRequestsChangedAsync(friendship.AddresseeId, cancellationToken);
            await _realtimeNotifier.NotifyFriendRequestsChangedAsync(friendship.RequesterId, cancellationToken);

            return Unit.Value;
        }
    }
}
