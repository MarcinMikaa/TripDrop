using MediatR;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Trips.Commands
{
    public class UpdateTripCommandHandler : IRequestHandler<UpdateTripCommand, Unit>
    {
        private readonly ITripRepository _repository;

        public UpdateTripCommandHandler(ITripRepository repository) => _repository = repository;

        public async Task<Unit> Handle(UpdateTripCommand request, CancellationToken cancellationToken)
        {
            var name = TripRules.NormalizeName(request.Name);
            var description = TripRules.NormalizeDescription(request.Description);

            var validationError = TripRules.ValidateDetails(name, description, request.StartDate, request.EndDate);
            if (validationError is not null)
                throw new RequestValidationException(validationError);

            var trip = TripAccessGuard.EnsureFound(
                await _repository.GetByIdAsync(request.TripId, cancellationToken));

            TripAccessGuard.EnsureOwner(trip, request.CurrentUserId, "Tylko właściciel może edytować wycieczkę.");

            if (trip.IsPlanLocked && trip.ChangesDates(request.StartDate, request.EndDate))
                throw new ConflictException(TripPlanGuard.DatesLockedMessage);

            trip.UpdateDetails(name, description, request.StartDate, request.EndDate);
            await _repository.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
