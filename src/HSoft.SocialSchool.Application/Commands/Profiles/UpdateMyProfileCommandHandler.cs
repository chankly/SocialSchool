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
    /// de tocar el agregado, y un deporte desconocido se rechaza en lugar de ignorarse.
    /// </summary>
    public sealed class UpdateMyProfileCommandHandler
        : IRequestHandler<UpdateMyProfileCommand, Result<MyProfileResponse>>
    {
        private readonly ICurrentUser _currentUser;
        private readonly IUserRepository _userRepository;
        private readonly IAthleteRepository _athleteRepository;
        private readonly ISportRepository _sportRepository;

        public UpdateMyProfileCommandHandler(
            ICurrentUser currentUser,
            IUserRepository userRepository,
            IAthleteRepository athleteRepository,
            ISportRepository sportRepository)
        {
            _currentUser = currentUser;
            _userRepository = userRepository;
            _athleteRepository = athleteRepository;
            _sportRepository = sportRepository;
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

            // El agregado se carga rastreado y con sus relaciones de deporte: con la colección vacía los
            // cambios de deporte no se guardarían como se espera.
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

            // El cuerpo describe el conjunto deseado: los que no vienen se dejan de practicar y el resto se
            // practica, tanto si ya lo hacía como si no.
            foreach (var sport in athlete.PracticedSports.Where(sport => !sportIds.Contains(sport.Id)))
                athlete.StopPracticingSport(sport);

            foreach (var sport in sports)
                athlete.StartPracticingSport(sport);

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
