namespace HSoft.SocialSchool.Application.Models.Sports
{
    /// <summary>Deporte activo del catálogo con sus maniobras activas, para el selector del formulario.</summary>
    /// <param name="Id">Identificador del deporte.</param>
    /// <param name="Name">Nombre del deporte.</param>
    /// <param name="Skills">Maniobras activas del deporte.</param>
    public sealed record SportCatalogResponse(Guid Id, string Name, IReadOnlyList<SkillOptionResponse> Skills);
}
