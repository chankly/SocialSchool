using HSoft.SocialSchool.Application.Repositories;
using HSoft.SocialSchool.Domain.Entities.Sports;
using Microsoft.EntityFrameworkCore;

namespace HSoft.SocialSchool.Persistence.Repositories
{
    public sealed class SkillRepository(MyCompanyDbContext dbContext) : BaseRepository<Skill>(dbContext), ISkillRepository
    {
        public async Task<IReadOnlyList<Skill>> GetByIdsReadOnlyAsync(
            IReadOnlyList<Guid> skillIds,
            CancellationToken cancellationToken = default) =>
            await _dbContext.Set<Skill>()
                .AsNoTracking()
                .Where(skill => skillIds.Contains(skill.Id))
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Skill>> GetActiveReadOnlyAsync(
            CancellationToken cancellationToken = default) =>
            await _dbContext.Set<Skill>()
                .AsNoTracking()
                .Where(skill => skill.IsActive)
                .OrderBy(skill => skill.Name)
                .ToListAsync(cancellationToken);
    }
}
