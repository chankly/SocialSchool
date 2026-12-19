namespace HSoft.SocialSchool.Application.Models.Profiles
{
    /// <summary>Maniobra declarada por el deportista, con el deporte al que pertenece.</summary>
    /// <param name="Id">Identificador de la maniobra en el catálogo.</param>
    /// <param name="Name">Nombre de la maniobra.</param>
    /// <param name="SportId">Deporte al que pertenece.</param>
    public sealed record SkillResponse(Guid Id, string Name, Guid SportId);
}
