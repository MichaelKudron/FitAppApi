using Fit.Application.Activity.DTOs;
using MediatR;

namespace Fit.Application.Activity.Queries.GetActivityFeed
{
    public class GetActivityFeedQuery : IRequest<IEnumerable<ActivityFeedItemDto>>
    {
        public Guid UserId { get; set; }
    }
}
