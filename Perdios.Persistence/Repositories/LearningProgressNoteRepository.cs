using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class LearningProgressNoteRepository : BaseRepository<LearningProgressNote>, ILearningProgressNoteRepository
{
    public LearningProgressNoteRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<LearningProgressNote>> GetByLearningItemIdAsync(long learningItemId, CancellationToken cancellationToken = default)
    {
        return await DbContext.LearningProgressNotes
            .AsNoTracking()
            .Where(x => x.LearningItemId == learningItemId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
