using Fit.Application.Activity.DTOs;
using Fit.Application.Interfaces;
using Fit.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Activity.Queries.GetActivityFeed
{
    public class GetActivityFeedQueryHandler(IFitDbContext context) 
        : IRequestHandler<GetActivityFeedQuery, IEnumerable<ActivityFeedItemDto>>
    {
        public async Task<IEnumerable<ActivityFeedItemDto>> Handle(GetActivityFeedQuery request, CancellationToken cancellationToken)
        {
            // Get accepted friendships
            var friendIds = await context.Friendships
                .Where(f => f.Status == FriendshipStatus.Accepted &&
                           (f.RequesterId == request.UserId || f.AddresseeId == request.UserId))
                .Select(f => f.RequesterId == request.UserId ? f.AddresseeId : f.RequesterId)
                .ToListAsync(cancellationToken);

            if (!friendIds.Any())
            {
                return Enumerable.Empty<ActivityFeedItemDto>();
            }

            // Get recent workouts from friends
            var activities = await context.Workouts
                .Include(w => w.User)
                .Include(w => w.WorkoutExercises)
                    .ThenInclude(we => we.ExerciseSets)
                .Where(w => friendIds.Contains(w.UserId))
                .OrderByDescending(w => w.WorkoutDate)
                .Take(20)
                .Select(w => new ActivityFeedItemDto
                {
                    UserId = w.UserId,
                    UserName = w.User.Name,
                    WorkoutName = w.Name,
                    WorkoutDate = w.WorkoutDate,
                    ExerciseCount = w.WorkoutExercises.Count,
                    TotalVolume = w.WorkoutExercises
                        .SelectMany(we => we.ExerciseSets)
                        .Sum(s => s.Reps * (s.Weight > 0 ? s.Weight : (s.TargetWeight ?? 0))),
                    AvatarUrl = w.User.AvatarUrl
                })
                .ToListAsync(cancellationToken);

            return activities;
        }
    }
}
