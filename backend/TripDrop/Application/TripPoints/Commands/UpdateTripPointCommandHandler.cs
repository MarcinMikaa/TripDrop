using MediatR;
using TripDrop.Application.Common;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Application.Trips;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.TripPoints.Commands
{
    public class UpdateTripPointCommandHandler : IRequestHandler<UpdateTripPointCommand, Unit>
    {
        private readonly ITripPointRepository _tripPointRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public UpdateTripPointCommandHandler(
            ITripPointRepository tripPointRepository,
            ITripRepository tripRepository,
            IRealtimeNotifier realtimeNotifier)
        {
            _tripPointRepository = tripPointRepository;
            _tripRepository = tripRepository;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task<Unit> Handle(UpdateTripPointCommand request, CancellationToken cancellationToken)
        {
            var name = TripRules.NormalizeName(request.Name);

            var validationError = TripRules.ValidatePoint(name, request.DayIndex);
            if (validationError is null && request.Position < 0)
                validationError = "Nieprawidłowa pozycja punktu.";
            if (validationError is not null)
                throw new RequestValidationException(validationError);

            var point = TripPointGuard.EnsureFoundInTrip(
                await _tripPointRepository.GetByIdAsync(request.TripPointId, cancellationToken),
                request.TripId);

            var trip = TripAccessGuard.EnsureFound(
                await _tripRepository.GetByIdAsync(point.TripId, cancellationToken));

            TripAccessGuard.EnsureMember(trip, request.CurrentUserId);
            TripPlanGuard.EnsurePointsEditable(trip);

            point.Update(name, request.DayIndex, request.Position);
            await _tripPointRepository.SaveChangesAsync(cancellationToken);

            await _realtimeNotifier.NotifyTripPointsChangedAsync(point.TripId, cancellationToken);

            return Unit.Value;
        }
    }
}
