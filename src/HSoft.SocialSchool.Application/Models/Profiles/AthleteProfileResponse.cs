namespace HSoft.SocialSchool.Application.Models.Profiles
{
    /// <summary>Datos del perfil de un deportista, con sus deportes practicados y sus maniobras declaradas.</summary>
    /// <param name="FirstName">Nombre.</param>
    /// <param name="LastName">Apellidos.</param>
    /// <param name="DateOfBirth">Fecha de nacimiento; la edad se muestra calculada a partir de ella.</param>
    /// <param name="Country">País.</param>
    /// <param name="City">Ciudad.</param>
    /// <param name="ProfilePictureUrl">Foto de perfil, si la tiene.</param>
    /// <param name="Biography">Biografía breve, si la tiene.</param>
    /// <param name="PracticedSports">Deportes que practica, del catálogo.</param>
    /// <param name="Skills">
    /// Maniobras declaradas habilitadas, incluidas las de los deportes que ha dejado de practicar, para que el
    /// formulario no las olvide si los retoma. Cada una indica su deporte.
    /// </param>
    public sealed record AthleteProfileResponse(
        string FirstName,
        string LastName,
        DateOnly DateOfBirth,
        string Country,
        string City,
        string? ProfilePictureUrl,
        string? Biography,
        IReadOnlyList<SportResponse> PracticedSports,
        IReadOnlyList<SkillResponse> Skills);
}
