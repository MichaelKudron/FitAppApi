using MediatR;
using System;

namespace Fit.Application.Users.Commands.UpdateUserAvatar
{
    public class UpdateUserAvatarCommand : IRequest<bool>
    {
        public Guid UserId { get; set; }
        public string AvatarUrl { get; set; }
    }
}
