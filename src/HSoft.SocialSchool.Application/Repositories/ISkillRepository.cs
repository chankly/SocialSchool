using HSoft.SocialSchool.Domain.Entities.Sports;
using HSoft.SocialSchool.Domain.Primitives;

namespace HSoft.SocialSchool.Application.Repositories
{
    /// <summary>Contrato de persistencia del agregado <see cref="Skill"/>.</summary>
    public interface ISkillRepository : IBaseRepository<Skill>
    {
        /// <summary>
        /// Devuelve las maniobras del catálogo cuyo identificador está en la lista, sin rastrear: las
        /// maniobras declaradas solo guardan su identificador y no necesitan seguimiento. Los identificadores
        /// desconocidos simplemente no aparecen en el resultado.
        /// </summary>
        Task<IReadOnlyList<Skill>> GetByIdsReadOnlyAsync(
            IReadOnlyList<Guid> skillIds,
            CancellationToken cancellationToken = default);

        /// <summary>Devuelve todas las maniobras activas del catálogo, sin rastrear.</summary>
        Task<IReadOnlyList<Skill>> GetActiveReadOnlyAsync(CancellationToken cancellationToken = default);
    }
}
