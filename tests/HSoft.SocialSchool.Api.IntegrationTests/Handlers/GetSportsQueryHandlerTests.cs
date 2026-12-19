using HSoft.SocialSchool.Application.Queries.Sports;
using HSoft.SocialSchool.Application.Repositories;
using HSoft.SocialSchool.Domain.Entities.Sports;
using HSoft.SocialSchool.Domain.Primitives;
using Xunit;

namespace HSoft.SocialSchool.Api.IntegrationTests.Handlers
{
    /// <summary>
    /// El catálogo del formulario: publica los deportes con sus maniobras como DTO, sin sacar la entidad de
    /// dominio de la capa de aplicación.
    /// </summary>
    public class GetSportsQueryHandlerTests
    {
        [Fact]
        public async Task Devuelve_los_deportes_con_sus_maniobras()
        {
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var surf = Sport.Create(Guid.NewGuid(), "Surf");
            var ollie = Skill.Create(Guid.NewGuid(), skate.Id, "Ollie");
            var kickflip = Skill.Create(Guid.NewGuid(), skate.Id, "Kickflip");
            var cutback = Skill.Create(Guid.NewGuid(), surf.Id, "Cutback");

            var result = await new GetSportsQueryHandler(
                    new FakeSportRepository([skate, surf]),
                    new FakeSkillRepository([ollie, kickflip, cutback]))
                .Handle(new GetSportsQuery(), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Collection(
                result.Value,
                sport =>
                {
                    Assert.Equal(skate.Id, sport.Id);
                    Assert.Equal("Skate", sport.Name);
                    Assert.Collection(
                        sport.Skills,
                        skill =>
                        {
                            Assert.Equal(ollie.Id, skill.Id);
                            Assert.Equal("Ollie", skill.Name);
                        },
                        skill =>
                        {
                            Assert.Equal(kickflip.Id, skill.Id);
                            Assert.Equal("Kickflip", skill.Name);
                        });
                },
                sport =>
                {
                    Assert.Equal(surf.Id, sport.Id);
                    Assert.Equal("Surf", sport.Name);
                    var skill = Assert.Single(sport.Skills);
                    Assert.Equal(cutback.Id, skill.Id);
                });
        }

        [Fact]
        public async Task Un_deporte_sin_maniobras_llega_con_la_lista_vacia()
        {
            var skate = Sport.Create(Guid.NewGuid(), "Skate");

            var result = await new GetSportsQueryHandler(
                    new FakeSportRepository([skate]),
                    new FakeSkillRepository([]))
                .Handle(new GetSportsQuery(), CancellationToken.None);

            Assert.True(result.IsSuccess);
            var sport = Assert.Single(result.Value);
            Assert.Empty(sport.Skills);
        }

        [Fact]
        public async Task Un_catalogo_vacio_devuelve_una_lista_vacia()
        {
            var result = await new GetSportsQueryHandler(
                    new FakeSportRepository([]),
                    new FakeSkillRepository([]))
                .Handle(new GetSportsQuery(), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Value);
        }

        /// <summary>Los métodos que la consulta no usa fallan si se llaman, para que el test lo delate.</summary>
        private sealed class FakeSportRepository(IReadOnlyList<Sport> sports)
            : IBaseRepository<Sport>, ISportRepository
        {
            public Task<Sport?> GetById(Guid id) => throw new NotSupportedException();

            public Task<Sport?> GetByIdReadOnly(Guid id, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task Add(Sport entity) => throw new NotSupportedException();

            public Task AddRange(IReadOnlyList<Sport> entities) => throw new NotSupportedException();

            public Task AddRange<TEntity>(
                IReadOnlyList<TEntity> entities,
                CancellationToken cancellationToken = default) where TEntity : class =>
                throw new NotSupportedException();

            public Task Update(Sport entity) => throw new NotSupportedException();

            public Task Delete(Sport entity) => throw new NotSupportedException();

            public Task Save(Sport entity) => throw new NotSupportedException();

            public Task Save(IReadOnlyList<Sport> entities) => throw new NotSupportedException();

            public Task<IReadOnlyList<Sport>> GetActiveReadOnlyAsync(
                CancellationToken cancellationToken = default) =>
                Task.FromResult(sports);

            public Task<IReadOnlyList<Sport>> GetByIdsAsync(
                IReadOnlyList<Guid> sportIds,
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();
        }

        private sealed class FakeSkillRepository(IReadOnlyList<Skill> skills)
            : IBaseRepository<Skill>, ISkillRepository
        {
            public Task<Skill?> GetById(Guid id) => throw new NotSupportedException();

            public Task<Skill?> GetByIdReadOnly(Guid id, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task Add(Skill entity) => throw new NotSupportedException();

            public Task AddRange(IReadOnlyList<Skill> entities) => throw new NotSupportedException();

            public Task AddRange<TEntity>(
                IReadOnlyList<TEntity> entities,
                CancellationToken cancellationToken = default) where TEntity : class =>
                throw new NotSupportedException();

            public Task Update(Skill entity) => throw new NotSupportedException();

            public Task Delete(Skill entity) => throw new NotSupportedException();

            public Task Save(Skill entity) => throw new NotSupportedException();

            public Task Save(IReadOnlyList<Skill> entities) => throw new NotSupportedException();

            public Task<IReadOnlyList<Skill>> GetByIdsReadOnlyAsync(
                IReadOnlyList<Guid> skillIds,
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task<IReadOnlyList<Skill>> GetActiveReadOnlyAsync(
                CancellationToken cancellationToken = default) =>
                Task.FromResult(skills);
        }
    }
}
