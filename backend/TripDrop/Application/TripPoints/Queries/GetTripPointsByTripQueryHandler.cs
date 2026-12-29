using MediatR;
using TripDrop.Application.Trips;
using TripDrop.Application.TripPoints.DTOs;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.TripPoints.Queries
{
    public class GetTripPointsByTripQueryHandler : IRequestHandler<GetTripPointsByTripQuery, IEnumerable<TripPointDto>>
    {
        private readonly ITripPointRepository _tripPointRepository;
        private readonly ITripRepository _tripRepository;

        public GetTripPointsByTripQueryHandler(
            ITripPointRepository tripPointRepository,
            ITripRepository tripRepository)
        {
            _tripPointRepository = tripPointRepository;
            _tripRepository = tripRepository;
        }

        public async Task<IEnumerable<TripPointDto>> Handle(GetTripPointsByTripQuery request, CancellationToken cancellationToken)
        {
            var trip = TripAccessGuard.EnsureFound(
                await _tripRepository.GetByIdAsync(request.TripId, cancellationToken));

            TripAccessGuard.EnsureMember(trip, request.CurrentUserId);

            var points = await _tripPointRepository.GetByTripIdAsync(request.TripId, cancellationToken);

            return points.Select(p => new TripPointDto(
                p.Id,
                p.TripId,
                p.UserId,
                p.User?.Username,
                p.Name,
                p.Latitude,
                p.Longitude,
                p.DayIndex,
                p.Position,
                p.CreatedAt,
                p.UpdatedAt
            ));
        }
    }
}
