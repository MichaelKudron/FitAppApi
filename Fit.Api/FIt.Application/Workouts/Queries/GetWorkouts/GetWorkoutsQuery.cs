using Fit.Application.Workouts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;

namespace Fit.Application.Workouts.Queries.GetWorkouts
{
    public class GetWorkoutsQuery : IRequest<IEnumerable<WorkoutDto>>
    {
        public Guid UserId { get; set; }
    }
}