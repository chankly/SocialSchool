namespace HSoft.SocialSchool.Web.Services.Sports.Responses;

/// <summary>Maniobra activa del catálogo de un deporte, tal y como la expone la API.</summary>
/// <param name="Id">Identificador de la maniobra.</param>
/// <param name="Name">Nombre visible.</param>
public sealed record SkillOption(Guid Id, string Name);
