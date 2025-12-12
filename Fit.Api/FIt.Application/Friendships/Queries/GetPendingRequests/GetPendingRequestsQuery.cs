using Fit.Application.Friendships.DTOs;
using MediatR;

namespace Fit.Application.Friendships.Queries.GetPendingRequests
{
    public class GetPendingRequestsQuery : IRequest<IEnumerable<PendingRequestDto>>
    {
        public Guid UserId { get; set; }
    }
}
