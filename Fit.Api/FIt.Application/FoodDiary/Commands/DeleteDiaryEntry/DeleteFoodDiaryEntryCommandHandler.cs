using Fit.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.FoodDiary.Commands.DeleteDiaryEntry;

public class DeleteFoodDiaryEntryCommandHandler : IRequestHandler<DeleteFoodDiaryEntryCommand>
{
    private readonly IFitDbContext _dbContext;
    private readonly IUserContext _userContext;

    public DeleteFoodDiaryEntryCommandHandler(IFitDbContext dbContext, IUserContext userContext)
    {
        _dbContext = dbContext;
        _userContext = userContext;
    }

    public async Task Handle(DeleteFoodDiaryEntryCommand request, CancellationToken cancellationToken)
    {
        var currentUser = _userContext.GetCurrentUser();
        if (currentUser == null)
            throw new UnauthorizedAccessException("User not authenticated");

        var entry = await _dbContext.FoodDiaryEntries
            .FirstOrDefaultAsync(e => e.Id == request.EntryId, cancellationToken);

        if (entry == null)
            throw new Exception($"Diary entry with ID {request.EntryId} not found");

        if (entry.UserId != currentUser.Id)
            throw new UnauthorizedAccessException("You can only delete your own diary entries");

        _dbContext.FoodDiaryEntries.Remove(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
