namespace HSoft.SocialSchool.Application.Models.Sports
{
    /// <summary>Maniobra activa del catálogo, reducida a lo que necesita el selector del formulario.</summary>
    /// <param name="Id">Identificador de la maniobra.</param>
    /// <param name="Name">Nombre de la maniobra.</param>
    public sealed record SkillOptionResponse(Guid Id, string Name);
}
