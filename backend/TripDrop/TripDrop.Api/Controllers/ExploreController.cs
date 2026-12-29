using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TripDrop.Api.Infrastructure;
using TripDrop.Application.Explore.Commands;
using TripDrop.Application.Explore.Queries;

namespace TripDrop.Api.Controllers
{
    [ApiController]
    [Route("api/explore/trips")]
    public class ExploreController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExploreController(IMediator mediator) => _mediator = mediator;

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetList(
            [FromQuery] string? search,
            [FromQuery] string? tags,
            [FromQuery] int? minDays,
            [FromQuery] int? maxDays,
            [FromQuery] string? sort,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 24,
            CancellationToken cancellationToken = default)
        {
            var tagList = string.IsNullOrWhiteSpace(tags)
                ? Array.Empty<string>()
                : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var page = await _mediator.Send(
                new GetPublishedTripsQuery(search, tagList, minDays, maxDays, sort, skip, take, User.GetUserIdOrNull()),
                cancellationToken);

            return Ok(page);
        }

        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var details = await _mediator.Send(
                new GetPublishedTripQuery(id, User.GetUserIdOrNull()),
                cancellationToken);

            return Ok(details);
        }

        [Authorize]
        [HttpPost("{id:guid}/copy")]
        public async Task<IActionResult> Copy(
            Guid id,
            [FromBody] CopyPublishedTripDto dto,
            CancellationToken cancellationToken)
        {
            var tripId = await _mediator.Send(
                new CopyPublishedTripCommand(id, User.GetUserId(), dto.Name, dto.StartDate),
                cancellationToken);

            return Created($"/api/trips/{tripId}", new { TripId = tripId });
        }

        [Authorize]
        [HttpPut("{id:guid}/vote")]
        public Task<IActionResult> Vote(Guid id, CancellationToken cancellationToken) =>
            SetVote(id, true, cancellationToken);

        [Authorize]
        [HttpDelete("{id:guid}/vote")]
        public Task<IActionResult> Unvote(Guid id, CancellationToken cancellationToken) =>
            SetVote(id, false, cancellationToken);

        private async Task<IActionResult> SetVote(Guid id, bool voted, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SetPublicationVoteCommand(id, User.GetUserId(), voted),
                cancellationToken);

            return Ok(result);
        }
    }

    public record CopyPublishedTripDto(string? Name, DateTime? StartDate);
}
