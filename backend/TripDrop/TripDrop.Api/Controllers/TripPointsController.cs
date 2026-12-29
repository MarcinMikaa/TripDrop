using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TripDrop.Api.Infrastructure;
using TripDrop.Application.TripPoints.Commands;
using TripDrop.Application.TripPoints.Queries;

namespace TripDrop.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/trips/{tripId:guid}/points")]
    public class TripPointsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TripPointsController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetByTrip(Guid tripId, CancellationToken cancellationToken)
        {
            var points = await _mediator.Send(new GetTripPointsByTripQuery(tripId, User.GetUserId()), cancellationToken);
            return Ok(points);
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearby(
            Guid tripId,
            [FromQuery, BindRequired] double lat,
            [FromQuery, BindRequired] double lng,
            [FromQuery] Guid? excludeId,
            [FromQuery] double? radius,
            CancellationToken cancellationToken,
            [FromQuery] int limit = 3)
        {
            var nearby = await _mediator.Send(
                new GetNearbyTripPointsQuery(tripId, User.GetUserId(), lat, lng, excludeId, radius, limit),
                cancellationToken);
            return Ok(nearby);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Guid tripId, [FromBody] CreateTripPointDto dto, CancellationToken cancellationToken)
        {
            var command = new CreateTripPointCommand(
                tripId,
                User.GetUserId(),
                dto.Name,
                dto.Latitude,
                dto.Longitude,
                dto.DayIndex
            );

            var created = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetByTrip), new { tripId }, created);
        }

        [HttpPut("{pointId:guid}")]
        public async Task<IActionResult> Update(
            Guid tripId,
            Guid pointId,
            [FromBody] UpdateTripPointDto dto,
            CancellationToken cancellationToken)
        {
            await _mediator.Send(new UpdateTripPointCommand(
                tripId,
                pointId,
                User.GetUserId(),
                dto.Name,
                dto.DayIndex,
                dto.Position
            ), cancellationToken);
            return NoContent();
        }

        [HttpDelete("{pointId:guid}")]
        public async Task<IActionResult> Delete(Guid tripId, Guid pointId, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteTripPointCommand(tripId, pointId, User.GetUserId()), cancellationToken);
            return NoContent();
        }
    }

    public record CreateTripPointDto(
        string Name,
        double Latitude,
        double Longitude,
        int? DayIndex
    );

    public record UpdateTripPointDto(
        string Name,
        int? DayIndex,
        int Position
    );
}
