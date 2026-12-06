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
        public bool IsEnabled { get; private set; }
        public DateTime DeclaredAt { get; private set; }

        private AthleteSkill() { }

        private AthleteSkill(Guid id) : base(id) { }

        internal static AthleteSkill Create(AthleteSport athleteSport, Guid skillId) =>
            new(Guid.NewGuid())
            {
                AthleteSportId = athleteSport.Id,
                SkillId = skillId,
                IsEnabled = true,
                DeclaredAt = DateTime.UtcNow
            };

        internal void Enable() => IsEnabled = true;

        internal void Disable() => IsEnabled = false;
    }
}
