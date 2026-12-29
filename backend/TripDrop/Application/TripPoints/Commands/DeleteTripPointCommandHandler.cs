using MediatR;
using TripDrop.Application.Common;
using TripDrop.Application.Trips;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.TripPoints.Commands
{
    public class DeleteTripPointCommandHandler : IRequestHandler<DeleteTripPointCommand, Unit>
    {
        private readonly ITripPointRepository _tripPointRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public DeleteTripPointCommandHandler(
            ITripPointRepository tripPointRepository,
            ITripRepository tripRepository,
            IRealtimeNotifier realtimeNotifier)
        {
            _tripPointRepository = tripPointRepository;
            _tripRepository = tripRepository;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task<Unit> Handle(DeleteTripPointCommand request, CancellationToken cancellationToken)
        {
            var point = TripPointGuard.EnsureFoundInTrip(
                await _tripPointRepository.GetByIdAsync(request.TripPointId, cancellationToken),
                request.TripId);

            var trip = TripAccessGuard.EnsureFound(
                await _tripRepository.GetByIdAsync(point.TripId, cancellationToken));

            TripAccessGuard.EnsureMember(trip, request.CurrentUserId);
            TripPlanGuard.EnsurePointsEditable(trip);

            await _tripPointRepository.DeleteAsync(point.Id, cancellationToken);
            await _tripPointRepository.SaveChangesAsync(cancellationToken);

            await _realtimeNotifier.NotifyTripPointsChangedAsync(point.TripId, cancellationToken);

            return Unit.Value;
        }
    }
}
