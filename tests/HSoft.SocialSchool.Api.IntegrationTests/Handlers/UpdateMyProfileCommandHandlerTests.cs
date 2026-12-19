using HSoft.SocialSchool.Application.Commands.Profiles;
using HSoft.SocialSchool.Application.Models.Profiles;
using HSoft.SocialSchool.Application.Repositories;
using HSoft.SocialSchool.Application.Services;
using HSoft.SocialSchool.Domain.Entities.Athletes;
using HSoft.SocialSchool.Domain.Entities.Sports;
using HSoft.SocialSchool.Domain.Entities.Users;
using HSoft.SocialSchool.Domain.Enumerations;
using HSoft.SocialSchool.Domain.Primitives;
using Xunit;

namespace HSoft.SocialSchool.Api.IntegrationTests.Handlers
{
    /// <summary>
    /// La edición del perfil propio: los datos editables se guardan, el conjunto de deportes reemplaza al
    /// anterior conservando las maniobras de los deportes que se dejan, el conjunto de maniobras reemplaza al
    /// habilitado de los deportes que siguen practicándose y los estados que impiden editar no escriben nada.
    /// </summary>
    public class UpdateMyProfileCommandHandlerTests
    {
        private const string ExternalId = "keycloak-sub";
        private static readonly DateOnly AdultBirthDate = new(1990, 1, 1);

        [Fact]
        public async Task Deportista_actualiza_sus_datos_y_devuelve_el_perfil_guardado()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var surf = Sport.Create(Guid.NewGuid(), "Surf");
            var athlete = CreateAthlete(user, skate);
            var athletes = new FakeAthleteRepository(athlete);
            var command = new UpdateMyProfileCommand(
                "PT",
                "Lisboa",
                new DateOnly(1991, 2, 3),
                "Ahora entreno en la costa.",
                [skate.Id, surf.Id],
                []);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate, surf]))
                .Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal("PT", athlete.Country);
            Assert.Equal("Lisboa", athlete.City);
            Assert.Equal(new DateOnly(1991, 2, 3), athlete.DateOfBirth);
            Assert.Equal("Ahora entreno en la costa.", athlete.Biography);
            Assert.Equal(2, athlete.PracticedSports.Count);
            Assert.Single(athletes.Updated);

            var profile = Assert.IsType<MyProfileResponse>(result.Value);
            var block = Assert.IsType<AthleteProfileResponse>(profile.Athlete);
            Assert.Equal("PT", block.Country);
            Assert.Equal(2, block.PracticedSports.Count);
        }

        [Fact]
        public async Task Dejar_de_practicar_un_deporte_lo_desactiva_sin_borrar_la_relacion()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var surf = Sport.Create(Guid.NewGuid(), "Surf");
            var athlete = CreateAthlete(user, skate, surf);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate, surf]))
                .Handle(Command([skate.Id]), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal("Madrid", athlete.City);

            // La relación no se borra: solo cambia de estado, para conservar maniobras y puntuaciones.
            Assert.Equal(2, athlete.PracticedSportRelations.Count);
            var surfRelation = athlete.PracticedSportRelations.Single(relation => relation.SportId == surf.Id);
            Assert.False(surfRelation.IsActive);

            var practiced = Assert.Single(athlete.PracticedSports);
            Assert.Equal(skate.Id, practiced.Id);
            Assert.Single(athletes.Updated);
        }

        [Fact]
        public async Task Volver_a_practicar_un_deporte_reactiva_su_relacion()
        {
            var user = CreateUser(AccountType.Athlete);
            var surf = Sport.Create(Guid.NewGuid(), "Surf");
            var athlete = CreateAthlete(user, surf);
            athlete.StopPracticingSport(surf);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([surf]))
                .Handle(Command([surf.Id]), CancellationToken.None);

            Assert.True(result.IsSuccess);
            var relation = Assert.Single(athlete.PracticedSportRelations);
            Assert.True(relation.IsActive);
            Assert.Single(athlete.PracticedSports);
        }

        [Fact]
        public async Task Deporte_desconocido_devuelve_fallo_sin_modificar_el_perfil()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var athlete = CreateAthlete(user, skate);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate]))
                .Handle(Command([Guid.NewGuid()]), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Madrid", athlete.City);
            Assert.Single(athlete.PracticedSports);
            Assert.Empty(athletes.Updated);
        }

        [Fact]
        public async Task Deportista_declara_una_maniobra()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var ollie = Skill.Create(Guid.NewGuid(), skate.Id, "Ollie");
            var athlete = CreateAthlete(user, skate);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate]),
                    new FakeSkillRepository([ollie]))
                .Handle(Command([skate.Id], [ollie.Id]), CancellationToken.None);

            Assert.True(result.IsSuccess);
            var declared = Assert.Single(athlete.DeclaredSkills);
            Assert.Equal(ollie.Id, declared.SkillId);
            Assert.True(declared.IsEnabled);
            Assert.Single(athletes.Updated);

            var block = Assert.IsType<AthleteProfileResponse>(result.Value.Athlete);
            var responseSkill = Assert.Single(block.Skills);
            Assert.Equal(ollie.Id, responseSkill.Id);
            Assert.Equal("Ollie", responseSkill.Name);
            Assert.Equal(skate.Id, responseSkill.SportId);
        }

        [Fact]
        public async Task Retirar_una_maniobra_la_deshabilita_sin_borrarla()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var ollie = Skill.Create(Guid.NewGuid(), skate.Id, "Ollie");
            var athlete = CreateAthlete(user, skate);
            athlete.ApplyDeclaredSkills([ollie]);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate]),
                    new FakeSkillRepository([ollie]))
                .Handle(Command([skate.Id]), CancellationToken.None);

            Assert.True(result.IsSuccess);

            // La maniobra no se borra: queda deshabilitada y fuera de la respuesta del perfil.
            var declared = Assert.Single(athlete.DeclaredSkills);
            Assert.False(declared.IsEnabled);

            var block = Assert.IsType<AthleteProfileResponse>(result.Value.Athlete);
            Assert.Empty(block.Skills);
        }

        [Fact]
        public async Task Volver_a_declarar_una_maniobra_retirada_la_habilita()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var ollie = Skill.Create(Guid.NewGuid(), skate.Id, "Ollie");
            var athlete = CreateAthlete(user, skate);
            athlete.ApplyDeclaredSkills([ollie]);
            athlete.ApplyDeclaredSkills([]);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate]),
                    new FakeSkillRepository([ollie]))
                .Handle(Command([skate.Id], [ollie.Id]), CancellationToken.None);

            Assert.True(result.IsSuccess);
            var declared = Assert.Single(athlete.DeclaredSkills);
            Assert.Equal(ollie.Id, declared.SkillId);
            Assert.True(declared.IsEnabled);

            var block = Assert.IsType<AthleteProfileResponse>(result.Value.Athlete);
            Assert.Single(block.Skills);
        }

        [Fact]
        public async Task Dejar_de_practicar_un_deporte_no_toca_sus_maniobras()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var surf = Sport.Create(Guid.NewGuid(), "Surf");
            var takeOff = Skill.Create(Guid.NewGuid(), surf.Id, "Take off");
            var athlete = CreateAthlete(user, skate, surf);
            athlete.ApplyDeclaredSkills([takeOff]);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate, surf]),
                    new FakeSkillRepository([takeOff]))
                .Handle(Command([skate.Id]), CancellationToken.None);

            Assert.True(result.IsSuccess);
            var surfRelation = athlete.PracticedSportRelations.Single(relation => relation.SportId == surf.Id);
            Assert.False(surfRelation.IsActive);
            Assert.True(Assert.Single(surfRelation.DeclaredSkills).IsEnabled);

            // El perfil sigue devolviendo la maniobra habilitada con su deporte para que el formulario no la olvide.
            var block = Assert.IsType<AthleteProfileResponse>(result.Value.Athlete);
            var responseSkill = Assert.Single(block.Skills);
            Assert.Equal(surf.Id, responseSkill.SportId);
        }

        [Fact]
        public async Task Maniobra_desconocida_devuelve_fallo_sin_modificar_el_perfil()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var athlete = CreateAthlete(user, skate);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate]),
                    new FakeSkillRepository([]))
                .Handle(Command([skate.Id], [Guid.NewGuid()]), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Empty(athlete.DeclaredSkills);
            Assert.Empty(athletes.Updated);
        }

        [Fact]
        public async Task Maniobra_de_un_deporte_que_no_practica_devuelve_fallo_sin_modificar_el_perfil()
        {
            var user = CreateUser(AccountType.Athlete);
            var skate = Sport.Create(Guid.NewGuid(), "Skate");
            var surf = Sport.Create(Guid.NewGuid(), "Surf");
            var takeOff = Skill.Create(Guid.NewGuid(), surf.Id, "Take off");
            var athlete = CreateAthlete(user, skate);
            var athletes = new FakeAthleteRepository(athlete);

            var result = await CreateHandler(
                    new FakeUserRepository(user),
                    athletes,
                    new FakeSportRepository([skate, surf]),
                    new FakeSkillRepository([takeOff]))
                .Handle(Command([skate.Id], [takeOff.Id]), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Empty(athlete.DeclaredSkills);
            Assert.Empty(athletes.Updated);
        }

        [Fact]
        public async Task Cuenta_de_escuela_no_puede_editar_el_perfil_del_deportista()
        {
            var user = CreateUser(AccountType.School);
            var athletes = new FakeAthleteRepository(null);

            var result = await CreateHandler(new FakeUserRepository(user), athletes, new FakeSportRepository([]))
                .Handle(Command([]), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Empty(athletes.Updated);
        }

        [Fact]
        public async Task Cuenta_sin_perfil_devuelve_fallo()
        {
            var user = CreateUser(AccountType.Athlete);
            var athletes = new FakeAthleteRepository(null);

            var result = await CreateHandler(new FakeUserRepository(user), athletes, new FakeSportRepository([]))
                .Handle(Command([]), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Empty(athletes.Updated);
        }

        [Fact]
        public async Task Cuenta_de_negocio_inexistente_devuelve_fallo()
        {
            var athletes = new FakeAthleteRepository(null);

            var result = await CreateHandler(new FakeUserRepository(null), athletes, new FakeSportRepository([]))
                .Handle(Command([]), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Empty(athletes.Updated);
        }

        [Fact]
        public async Task Token_sin_identidad_externa_devuelve_fallo()
        {
            var result = await new UpdateMyProfileCommandHandler(
                    new FakeCurrentUser(null),
                    new FakeUserRepository(CreateUser(AccountType.Athlete)),
                    new FakeAthleteRepository(null),
                    new FakeSportRepository([]),
                    new FakeSkillRepository([]))
                .Handle(Command([]), CancellationToken.None);

            Assert.True(result.IsFailure);
        }

        [Fact]
        public async Task Una_fecha_de_nacimiento_de_menor_la_rechaza_el_agregado()
        {
            var user = CreateUser(AccountType.Athlete);
            var athlete = CreateAthlete(user);
            var athletes = new FakeAthleteRepository(athlete);
            var command = new UpdateMyProfileCommand(
                "ES",
                "Madrid",
                DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-10),
                null,
                [],
                []);

            // El validador corta este caso antes de llegar aquí; el agregado lo rechaza igualmente porque la
            // regla no puede depender de que todo llamador se acuerde de comprobarla.
            await Assert.ThrowsAsync<ArgumentException>(async () =>
                await CreateHandler(new FakeUserRepository(user), athletes, new FakeSportRepository([]))
                    .Handle(command, CancellationToken.None));

            Assert.Equal(AdultBirthDate, athlete.DateOfBirth);
            Assert.Empty(athletes.Updated);
        }

        private static UpdateMyProfileCommandHandler CreateHandler(
            FakeUserRepository userRepository,
            FakeAthleteRepository athleteRepository,
            FakeSportRepository sportRepository,
            FakeSkillRepository? skillRepository = null) =>
            new(
                new FakeCurrentUser(ExternalId),
                userRepository,
                athleteRepository,
                sportRepository,
                skillRepository ?? new FakeSkillRepository([]));

        private static UpdateMyProfileCommand Command(Guid[] sportIds, Guid[]? skillIds = null) =>
            new("ES", "Madrid", AdultBirthDate, "Biografía", sportIds, skillIds ?? []);

        private static User CreateUser(AccountType accountType) =>
            User.Create(Guid.NewGuid(), "ada@example.com", accountType, "keycloak", ExternalId, "es");

        private static Athlete CreateAthlete(User user, params Sport[] sports)
        {
            var athlete = Athlete.Create(user.Id, "Ada", "Lovelace", AdultBirthDate, "ES", "Madrid");

            foreach (var sport in sports)
            {
                athlete.StartPracticingSport(sport);
            }

            return athlete;
        }

        private sealed class FakeCurrentUser(string? externalId) : ICurrentUser
        {
            public string? ExternalId => externalId;

            public bool IsAuthenticated => externalId is not null;
        }

        /// <summary>Los métodos que la edición no usa fallan si se llaman, para que el test lo delate.</summary>
        private abstract class FakeRepository<T> : IBaseRepository<T> where T : class, IAggregateRoot
        {
            public Task<T?> GetById(Guid id) => throw new NotSupportedException();

            public virtual Task<T?> GetByIdReadOnly(Guid id, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public virtual Task Add(T entity) => throw new NotSupportedException();

            public Task AddRange(IReadOnlyList<T> entities) => throw new NotSupportedException();

            public Task AddRange<TEntity>(
                IReadOnlyList<TEntity> entities,
                CancellationToken cancellationToken = default) where TEntity : class =>
                throw new NotSupportedException();

            public virtual Task Update(T entity) => throw new NotSupportedException();

            public Task Delete(T entity) => throw new NotSupportedException();

            public Task Save(T entity) => throw new NotSupportedException();

            public Task Save(IReadOnlyList<T> entities) => throw new NotSupportedException();
        }

        private sealed class FakeUserRepository(User? user) : FakeRepository<User>, IUserRepository
        {
            public Task<IReadOnlyList<User>> GetByIdsReadOnlyAsync(
                IReadOnlyList<Guid> userIds,
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task<IReadOnlyList<User>> GetDiscoverableReadOnlyAsync(
                Guid userId,
                IReadOnlyList<Guid> excludedUserIds,
                int limit,
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task<User?> GetByExternalIdReadOnlyAsync(
                string externalIdentityId,
                CancellationToken cancellationToken = default) =>
                Task.FromResult(user?.ExternalIdentityId == externalIdentityId ? user : null);

            public Task<bool> ExistsByNicknameAsync(
                string nickname,
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();
        }

        private sealed class FakeAthleteRepository(Athlete? athlete) : FakeRepository<Athlete>, IAthleteRepository
        {
            public List<Athlete> Updated { get; } = [];

            public Task<Athlete?> GetByIdWithSportsAsync(
                Guid id,
                CancellationToken cancellationToken = default) =>
                Task.FromResult(athlete?.Id == id ? athlete : null);

            public Task<Athlete?> GetByIdWithSportsReadOnlyAsync(
                Guid id,
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task<IReadOnlyList<Athlete>> GetByIdsReadOnlyAsync(
                IReadOnlyList<Guid> athleteIds,
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public override Task Update(Athlete entity)
            {
                Updated.Add(entity);
                return Task.CompletedTask;
            }
        }

        private sealed class FakeSportRepository(IReadOnlyList<Sport> sports)
            : FakeRepository<Sport>, ISportRepository
        {
            public Task<IReadOnlyList<Sport>> GetActiveReadOnlyAsync(
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public Task<IReadOnlyList<Sport>> GetByIdsAsync(
                IReadOnlyList<Guid> sportIds,
                CancellationToken cancellationToken = default) =>
                Task.FromResult<IReadOnlyList<Sport>>(
                    sports.Where(sport => sportIds.Contains(sport.Id)).ToList());
        }

        private sealed class FakeSkillRepository(IReadOnlyList<Skill> skills)
            : FakeRepository<Skill>, ISkillRepository
        {
            public Task<IReadOnlyList<Skill>> GetByIdsReadOnlyAsync(
                IReadOnlyList<Guid> skillIds,
                CancellationToken cancellationToken = default) =>
                Task.FromResult<IReadOnlyList<Skill>>(
                    skills.Where(skill => skillIds.Contains(skill.Id)).ToList());

            public Task<IReadOnlyList<Skill>> GetActiveReadOnlyAsync(
                CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();
        }
    }
}
