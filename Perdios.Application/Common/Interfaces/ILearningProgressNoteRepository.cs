using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface ILearningProgressNoteRepository : IRepository<LearningProgressNote>
{
    /// <summary>Chronological (oldest-first, newest-last) per the QA checklist.</summary>
    Task<IReadOnlyList<LearningProgressNote>> GetByLearningItemIdAsync(long learningItemId, CancellationToken cancellationToken = default);
}
