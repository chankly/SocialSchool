using CSharpFunctionalExtensions;
using HSoft.SocialSchool.Application.Models.Profiles;
using HSoft.SocialSchool.Application.Repositories;
using HSoft.SocialSchool.Application.Services;
using HSoft.SocialSchool.Domain.Enumerations;
using Mediator;

namespace HSoft.SocialSchool.Application.Commands.Profiles
{
    /// <summary>
    /// Actualiza los datos editables del perfil del deportista autenticado y devuelve el mismo perfil que la
    /// consulta. Los estados que impiden editar —sin cuenta, sin perfil y cuenta de escuela— se comprueban antes
    /// de tocar el agregado, y un deporte o una maniobra desconocidos se rechazan en lugar de ignorarse.
    /// </summary>
    public sealed class UpdateMyProfileCommandHandler
        : IRequestHandler<UpdateMyProfileCommand, Result<MyProfileResponse>>
    {
        private readonly ICurrentUser _currentUser;
        private readonly IUserRepository _userRepository;
        private readonly IAthleteRepository _athleteRepository;
        private readonly ISportRepository _sportRepository;
        private readonly ISkillRepository _skillRepository;

        public UpdateMyProfileCommandHandler(
            ICurrentUser currentUser,
            IUserRepository userRepository,
            IAthleteRepository athleteRepository,
            ISportRepository sportRepository,
            ISkillRepository skillRepository)
        {
            _currentUser = currentUser;
            _userRepository = userRepository;
            _athleteRepository = athleteRepository;
            _sportRepository = sportRepository;
            _skillRepository = skillRepository;
        }

        public async ValueTask<Result<MyProfileResponse>> Handle(
            UpdateMyProfileCommand request,
            CancellationToken cancellationToken)
        {
            var externalId = _currentUser.ExternalId;

            if (string.IsNullOrWhiteSpace(externalId))
                return Result.Failure<MyProfileResponse>(
                    "The authenticated user has no external identity.");

            var user = await _userRepository.GetByExternalIdReadOnlyAsync(externalId, cancellationToken);

            if (user is null)
                return Result.Failure<MyProfileResponse>(
                    "The authenticated user has no business account.");

            if (user.AccountType != AccountType.Athlete)
                return Result.Failure<MyProfileResponse>(
                    "Only athlete profiles can be edited.");

            // El agregado se carga rastreado y con sus relaciones de deporte y maniobras: con las colecciones
            // vacías los cambios no se guardarían como se espera.
            var athlete = await _athleteRepository.GetByIdWithSportsAsync(user.Id, cancellationToken);

            if (athlete is null)
                return Result.Failure<MyProfileResponse>(
                    "The account has no profile to edit.");

            var sportIds = (request.PracticedSportIds ?? []).Distinct().ToList();
            var sports = await _sportRepository.GetByIdsAsync(sportIds, cancellationToken);
            var unknownSportIds = sportIds.Where(id => sports.All(sport => sport.Id != id)).ToList();

            // Un identificador desconocido no se ignora en silencio: el perfil quedaría incompleto.
            if (unknownSportIds.Count > 0)
                return Result.Failure<MyProfileResponse>(
                    $"The following sports do not exist: {string.Join(", ", unknownSportIds)}.");

            var skillIds = (request.DeclaredSkillIds ?? []).Distinct().ToList();
            var skills = await _skillRepository.GetByIdsReadOnlyAsync(skillIds, cancellationToken);
            var unknownSkillIds = skillIds.Where(id => skills.All(skill => skill.Id != id)).ToList();

            if (unknownSkillIds.Count > 0)
                return Result.Failure<MyProfileResponse>(
                    $"The following skills do not exist: {string.Join(", ", unknownSkillIds)}.");

            // Una maniobra fuera de los deportes que quedan practicados no se puede declarar; rechazar es
            // preferible a ignorarla y dejar al cliente creyendo que la tiene.
            if (skills.Any(skill => !sportIds.Contains(skill.SportId)))
                return Result.Failure<MyProfileResponse>(
                    "The athlete can only declare skills of the sports they practise.");

            // El cuerpo describe el conjunto deseado: los que no vienen se dejan de practicar y el resto se
            // practica, tanto si ya lo hacía como si no.
            foreach (var sport in athlete.PracticedSports.Where(sport => !sportIds.Contains(sport.Id)))
                athlete.StopPracticingSport(sport);

            foreach (var sport in sports)
                athlete.StartPracticingSport(sport);

            // El conjunto de maniobras se aplica solo a los deportes que quedan activos; las de los deportes
            // que salen conservan su estado para cuando se retomen.
            athlete.ApplyDeclaredSkills(skills);

            athlete.ChangeDateOfBirth(request.DateOfBirth);
            athlete.UpdateProfile(
                athlete.FirstName,
                athlete.LastName,
                request.Country,
                request.City,
                request.Biography,
                athlete.ProfilePictureUrl);

            await _athleteRepository.Update(athlete);

            return Result.Success(ProfileResponseFactory.ForAthlete(user, athlete));
        }
    }
}
