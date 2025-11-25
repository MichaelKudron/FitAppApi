using Fit.Application.Features.Account;

namespace Fit.Application.Interfaces
{
    public interface IUserContext
    {
        CurrentUser? GetCurrentUser();
    }
}
