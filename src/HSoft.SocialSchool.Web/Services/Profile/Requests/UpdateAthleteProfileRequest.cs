namespace HSoft.SocialSchool.Web.Services.Profile.Requests;

/// <summary>
/// Datos que envía el formulario de edición del perfil de un deportista. El nick, el nombre, los
/// apellidos y la foto no viajan: no se pueden cambiar por esta vía. La fecha se maneja como
/// <see cref="DateTime"/> porque es el tipo que mejor encaja con el input de fecha del formulario.
/// </summary>
public sealed class UpdateAthleteProfileRequest
{
    /// <summary>Código ISO del país de residencia.</summary>
    public string Country { get; set; } = "ES";

    /// <summary>Ciudad de residencia.</summary>
    public string City { get; set; } = string.Empty;

    /// <summary>Fecha de nacimiento; tiene que acreditar la mayoría de edad.</summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>Biografía breve.</summary>
    public string? Biography { get; set; }

    /// <summary>Deportes que practica; sustituyen al conjunto anterior.</summary>
    public List<Guid> PracticedSportIds { get; set; } = [];

    /// <summary>Maniobras que declara dominar; sustituyen a las habilitadas de los deportes que siguen practicando.</summary>
    public List<Guid> DeclaredSkillIds { get; set; } = [];
}
