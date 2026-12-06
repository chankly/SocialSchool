using CSharpFunctionalExtensions;
using HSoft.SocialSchool.Application.Models.Profiles;
using Mediator;

namespace HSoft.SocialSchool.Application.Commands.Profiles
{
    /// <summary>
    /// Actualiza los datos editables del perfil del deportista autenticado. El nick, el nombre, los apellidos y
    /// la foto no viajan en el cuerpo, porque no se pueden cambiar por esta vía.
    /// </summary>
    /// <param name="Country">País.</param>
    /// <param name="City">Ciudad.</param>
    /// <param name="DateOfBirth">Fecha de nacimiento; tiene que acreditar la mayoría de edad.</param>
    /// <param name="Biography">Biografía breve, si la tiene.</param>
    /// <param name="PracticedSportIds">
    /// Deportes que practica, por identificador del catálogo. Sustituyen al conjunto anterior: los que no
    /// lleguen se dejan de practicar.
    /// </param>
    public sealed record UpdateMyProfileCommand(
        string Country,
        string City,
        DateOnly DateOfBirth,
        string? Biography,
        IReadOnlyList<Guid>? PracticedSportIds) : IRequest<Result<MyProfileResponse>>;
}
