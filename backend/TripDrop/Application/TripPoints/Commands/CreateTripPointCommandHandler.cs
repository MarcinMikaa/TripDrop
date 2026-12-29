using MediatR;
using TripDrop.Application.Common;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Application.TripPoints.DTOs;
using TripDrop.Application.Trips;
using TripDrop.Domain.Entities;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.TripPoints.Commands
{
    public class CreateTripPointCommandHandler : IRequestHandler<CreateTripPointCommand, TripPointDto>
    {
        private readonly ITripPointRepository _tripPointRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public CreateTripPointCommandHandler(
            ITripPointRepository tripPointRepository,
            ITripRepository tripRepository,
            IRealtimeNotifier realtimeNotifier)
        {
            _tripPointRepository = tripPointRepository;
            _tripRepository = tripRepository;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task<TripPointDto> Handle(CreateTripPointCommand request, CancellationToken cancellationToken)
        {
            var name = TripRules.NormalizeName(request.Name);

            var validationError = TripRules.ValidatePoint(name, request.DayIndex)
                ?? TripRules.ValidateCoordinates(request.Latitude, request.Longitude);
            if (validationError is not null)
                throw new RequestValidationException(validationError);

            var trip = TripAccessGuard.EnsureFound(
                await _tripRepository.GetByIdAsync(request.TripId, cancellationToken));

            TripAccessGuard.EnsureMember(trip, request.CurrentUserId);
            TripPlanGuard.EnsurePointsEditable(trip);

            var existingPoints = await _tripPointRepository.GetByTripIdAsync(request.TripId, cancellationToken);

            var nextPosition = existingPoints
                .Where(p => p.DayIndex == request.DayIndex)
                .Select(p => p.Position)
                .DefaultIfEmpty(-1)
                .Max() + 1;

            var point = new TripPoint(
                request.TripId,
                request.CurrentUserId,
                name,
                request.Latitude,
                request.Longitude,
                request.DayIndex,
                nextPosition
            );

            await _tripPointRepository.AddAsync(point, cancellationToken);
            await _tripPointRepository.SaveChangesAsync(cancellationToken);

            await _realtimeNotifier.NotifyTripPointsChangedAsync(request.TripId, cancellationToken);

            var withUser = await _tripPointRepository.GetByIdAsync(point.Id, cancellationToken)
                ?? throw new NotFoundException(TripPointGuard.PointNotFoundMessage);

            return new TripPointDto(
                withUser.Id,
                withUser.TripId,
                withUser.UserId,
                withUser.User?.Username,
                withUser.Name,
                withUser.Latitude,
                withUser.Longitude,
                withUser.DayIndex,
                withUser.Position,
                withUser.CreatedAt,
                withUser.UpdatedAt
            );
        }
    }
}
