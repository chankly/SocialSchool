using HSoft.SocialSchool.Domain.Entities.Athletes;
using HSoft.SocialSchool.Domain.Entities.Schools;
using HSoft.SocialSchool.Domain.Entities.Users;

namespace HSoft.SocialSchool.Application.Models.Profiles
{
    /// <summary>
    /// Construye la respuesta del perfil a partir de la cuenta y su perfil especializado. La consulta, el alta
    /// y la edición devuelven exactamente la misma forma, así que se construye en un único sitio.
    /// </summary>
    internal static class ProfileResponseFactory
    {
        internal static MyProfileResponse ForAthlete(User user, Athlete athlete) =>
            new(
                user.Id,
                user.Nickname ?? string.Empty,
                user.Email,
                user.AccountType,
                user.AccountStatus,
                new AthleteProfileResponse(
                    athlete.FirstName,
                    athlete.LastName,
                    athlete.DateOfBirth,
                    athlete.Country,
                    athlete.City,
                    athlete.ProfilePictureUrl,
                    athlete.Biography,
                    athlete.PracticedSports
                        .Select(sport => new SportResponse(sport.Id, sport.Name))
                        .ToList(),
                    athlete.DeclaredSkills
                        .Where(declaredSkill => declaredSkill.IsEnabled)
                        .OrderBy(declaredSkill => declaredSkill.Skill.SportId)
                        .ThenBy(declaredSkill => declaredSkill.Skill.Name)
                        .Select(declaredSkill => new SkillResponse(
                            declaredSkill.SkillId,
                            declaredSkill.Skill.Name,
                            declaredSkill.Skill.SportId))
                        .ToList()),
                null);

        internal static MyProfileResponse ForSchool(User user, School school) =>
            new(
                user.Id,
                user.Nickname ?? string.Empty,
                user.Email,
                user.AccountType,
                user.AccountStatus,
                null,
                new SchoolProfileResponse(
                    school.Name,
                    school.LogoUrl,
                    school.SportId,
                    school.Description,
                    school.Country,
                    school.City,
                    school.ContactEmail,
                    school.Phone,
                    school.Website));
    }
}
