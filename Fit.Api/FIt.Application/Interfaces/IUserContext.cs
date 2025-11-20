using FIt.Application.Features.Account;

namespace FIt.Application.Interfaces
{
    public interface IUserContext
    {
        CurrentUser? GetCurrentUser();
    }
}
