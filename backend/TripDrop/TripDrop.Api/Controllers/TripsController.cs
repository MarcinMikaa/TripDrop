using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TripDrop.Api.Infrastructure;
using TripDrop.Application.Trips.Commands;
using TripDrop.Application.Trips.Queries;

namespace TripDrop.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TripsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TripsController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var trips = await _mediator.Send(new GetTripsQuery(User.GetUserId()), cancellationToken);
            return Ok(trips);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var trip = await _mediator.Send(new GetTripByIdQuery(id, User.GetUserId()), cancellationToken);
            return Ok(trip);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTripDto dto, CancellationToken cancellationToken)
        {
            var command = new CreateTripCommand(
                dto.Name,
                dto.Description,
                dto.StartDate,
                dto.EndDate,
                User.GetUserId(),
                dto.ParticipantIds ?? Enumerable.Empty<Guid>()
            );

            var tripId = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = tripId }, new { id = tripId });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTripDto dto, CancellationToken cancellationToken)
        {
            await _mediator.Send(
                new UpdateTripCommand(id, User.GetUserId(), dto.Name, dto.Description, dto.StartDate, dto.EndDate),
                cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteTripCommand(id, User.GetUserId()), cancellationToken);
            return NoContent();
        }

        [HttpPut("{id:guid}/plan-lock")]
        public async Task<IActionResult> LockPlan(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SetTripPlanLockCommand(id, User.GetUserId(), Locked: true), cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{id:guid}/plan-lock")]
        public async Task<IActionResult> UnlockPlan(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new SetTripPlanLockCommand(id, User.GetUserId(), Locked: false), cancellationToken);
            return Ok(result);
        }

        [HttpPost("{id:guid}/participants")]
        public async Task<IActionResult> AddParticipant(Guid id, [FromBody] AddParticipantDto dto, CancellationToken cancellationToken)
        {
            await _mediator.Send(new AddTripParticipantCommand(id, dto.UserId, User.GetUserId()), cancellationToken);
            return Ok();
        }

        [HttpDelete("{id:guid}/participants/{userId:guid}")]
        public async Task<IActionResult> RemoveParticipant(Guid id, Guid userId, CancellationToken cancellationToken)
        {
            await _mediator.Send(new RemoveTripParticipantCommand(id, userId, User.GetUserId()), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id:guid}/leave")]
        public async Task<IActionResult> Leave(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new LeaveTripCommand(id, User.GetUserId()), cancellationToken);
            return NoContent();
        }
    }

    public record CreateTripDto(
        string Name,
        string? Description,
        DateTime? StartDate,
        DateTime? EndDate,
        IEnumerable<Guid>? ParticipantIds
    );

    public record AddParticipantDto(Guid UserId);

    public record UpdateTripDto(
        string Name,
        string? Description,
        DateTime? StartDate,
        DateTime? EndDate
    );
}
