using MediatR;
using TripDrop.Application.Common;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Friendships.Commands
{
    public class RejectFriendRequestCommandHandler : IRequestHandler<RejectFriendRequestCommand, Unit>
    {
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public RejectFriendRequestCommandHandler(
            IFriendshipRepository friendshipRepository,
            IRealtimeNotifier realtimeNotifier)
        {
            _friendshipRepository = friendshipRepository;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task<Unit> Handle(RejectFriendRequestCommand request, CancellationToken cancellationToken)
        {
            var friendship = FriendshipGuard.EnsurePendingForAddressee(
                await _friendshipRepository.GetByIdAsync(request.FriendshipId, cancellationToken),
                request.CurrentUserId);

            friendship.Reject();
            await _friendshipRepository.SaveChangesAsync(cancellationToken);

            await _realtimeNotifier.NotifyFriendRequestsChangedAsync(friendship.AddresseeId, cancellationToken);

            return Unit.Value;
        }
    }
}
