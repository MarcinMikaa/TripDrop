using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TripDrop.Api.Infrastructure;
using TripDrop.Application.Publications.Commands;
using TripDrop.Application.Publications.Queries;

namespace TripDrop.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/trips/{tripId:guid}/publication")]
    public class TripPublicationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TripPublicationController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Get(Guid tripId, CancellationToken cancellationToken)
        {
            var publication = await _mediator.Send(
                new GetTripPublicationQuery(tripId, User.GetUserId()), cancellationToken);

            return publication is null ? NoContent() : Ok(publication);
        }

        [HttpPut]
        public async Task<IActionResult> Publish(
            Guid tripId,
            [FromBody] PublishTripDto dto,
            CancellationToken cancellationToken)
        {
            var command = new PublishTripCommand(
                tripId,
                User.GetUserId(),
                dto.PointIds,
                dto.Title,
                dto.Description,
                dto.Region,
                dto.Tags,
                dto.Visibility);

            var publication = await _mediator.Send(command, cancellationToken);
            return Ok(publication);
        }

        [HttpDelete]
        public async Task<IActionResult> Withdraw(Guid tripId, CancellationToken cancellationToken)
        {
            var publication = await _mediator.Send(
                new WithdrawPublicationCommand(tripId, User.GetUserId()), cancellationToken);

            return Ok(publication);
        }
    }

    public record PublishTripDto(
        List<Guid>? PointIds,
        string? Title,
        string? Description,
        string? Region,
        List<string>? Tags,
        string? Visibility
    );
}
