using MediatR;
using TripDrop.Application.Trips.DTOs;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Trips.Queries
{
    public class GetTripByIdQueryHandler : IRequestHandler<GetTripByIdQuery, TripDto>
    {
        private readonly ITripRepository _repository;

        public GetTripByIdQueryHandler(ITripRepository repository)
        {
            _repository = repository;
        }

        public async Task<TripDto> Handle(GetTripByIdQuery request, CancellationToken cancellationToken)
        {
            var trip = TripAccessGuard.EnsureFound(
                await _repository.GetByIdAsync(request.TripId, cancellationToken));

            TripAccessGuard.EnsureMember(trip, request.CurrentUserId);

            return TripMapper.ToDto(trip, request.CurrentUserId);
        }
    }
}
