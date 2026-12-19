namespace HSoft.SocialSchool.Web.Services.Sports.Responses;

/// <summary>Deporte del catálogo con sus maniobras activas.</summary>
/// <param name="Id">Identificador del deporte.</param>
/// <param name="Name">Nombre visible.</param>
/// <param name="Skills">Maniobras activas del deporte.</param>
public sealed record SportResponse(Guid Id, string Name, IReadOnlyList<SkillOption> Skills);
