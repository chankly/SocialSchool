using CSharpFunctionalExtensions;
using HSoft.SocialSchool.Application.Models.Sports;
using HSoft.SocialSchool.Application.Repositories;
using Mediator;

namespace HSoft.SocialSchool.Application.Queries.Sports
{
    /// <summary>
    /// Devuelve los deportes activos del catálogo con sus maniobras activas. La entidad de dominio no sale de
    /// la capa de aplicación.
    /// </summary>
    public sealed class GetSportsQueryHandler
        : IRequestHandler<GetSportsQuery, Result<IReadOnlyList<SportCatalogResponse>>>
    {
        private readonly ISportRepository _sportRepository;
        private readonly ISkillRepository _skillRepository;

        public GetSportsQueryHandler(ISportRepository sportRepository, ISkillRepository skillRepository)
        {
            _sportRepository = sportRepository;
            _skillRepository = skillRepository;
        }

        public async ValueTask<Result<IReadOnlyList<SportCatalogResponse>>> Handle(
            GetSportsQuery request,
            CancellationToken cancellationToken)
        {
            var sports = await _sportRepository.GetActiveReadOnlyAsync(cancellationToken);
            var skills = await _skillRepository.GetActiveReadOnlyAsync(cancellationToken);

            var skillsBySport = skills
                .GroupBy(skill => skill.SportId)
                .ToDictionary(
                    group => group.Key,
                    group => (IReadOnlyList<SkillOptionResponse>)group
                        .Select(skill => new SkillOptionResponse(skill.Id, skill.Name))
                        .ToList());

            var response = sports
                .Select(sport => new SportCatalogResponse(
                    sport.Id,
                    sport.Name,
                    skillsBySport.TryGetValue(sport.Id, out var sportSkills) ? sportSkills : []))
                .ToList();

            return Result.Success<IReadOnlyList<SportCatalogResponse>>(response);
        }
    }
}
