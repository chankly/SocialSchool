using HSoft.SocialSchool.Domain.Entities.Sports;
using HSoft.SocialSchool.Domain.Primitives;

namespace HSoft.SocialSchool.Domain.Entities.Athletes
{
    /// <summary>
    /// Maniobra declarada por un deportista dentro de uno de los deportes que practica. Deshabilitarla no
    /// borra las puntuaciones recibidas, y la maniobra solo se muestra mientras su deporte se practique.
    /// </summary>
    public sealed class AthleteSkill : Entity
    {
        public Guid AthleteSportId { get; private set; }
        public Guid SkillId { get; private set; }
        public Skill Skill { get; private set; } = null!;
        public bool IsEnabled { get; private set; }
        public DateTime DeclaredAt { get; private set; }

        private AthleteSkill() { }

        private AthleteSkill(Guid id) : base(id) { }

        internal static AthleteSkill Create(AthleteSport athleteSport, Skill skill) =>
            new(Guid.NewGuid())
            {
                AthleteSportId = athleteSport.Id,
                SkillId = skill.Id,
                Skill = skill,
                IsEnabled = true,
                DeclaredAt = DateTime.UtcNow
            };

        internal void Enable() => IsEnabled = true;

        internal void Disable() => IsEnabled = false;
    }
}
