namespace HSoft.SocialSchool.Web.Services.Profile.Responses;

/// <summary>Maniobra declarada incluida en el perfil de un deportista.</summary>
/// <param name="Id">Identificador de la maniobra en el catálogo.</param>
/// <param name="Name">Nombre de la maniobra.</param>
/// <param name="SportId">Deporte al que pertenece.</param>
public sealed record SkillSummary(Guid Id, string Name, Guid SportId);
