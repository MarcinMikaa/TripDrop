using MediatR;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Trips.Commands
{
    public class DeleteTripCommandHandler : IRequestHandler<DeleteTripCommand, Unit>
    {
        private readonly ITripRepository _repository;
        private readonly IPublishedTripRepository _publications;

        public DeleteTripCommandHandler(ITripRepository repository, IPublishedTripRepository publications)
        {
            _repository = repository;
            _publications = publications;
        }

        public async Task<Unit> Handle(DeleteTripCommand request, CancellationToken cancellationToken)
        {
            var trip = TripAccessGuard.EnsureFound(
                await _repository.GetByIdAsync(request.TripId, cancellationToken));

            TripAccessGuard.EnsureOwner(trip, request.CurrentUserId, "Tylko właściciel może usunąć wycieczkę.");

            var publication = await _publications.GetBySourceTripIdAsync(trip.Id, cancellationToken);
            publication?.DetachFromDeletedSource();

            await _repository.DeleteAsync(request.TripId, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
