using HSoft.SocialSchool.Domain.Entities.Sports;
using HSoft.SocialSchool.Domain.Primitives;

namespace HSoft.SocialSchool.Domain.Entities.Athletes
{
    /// <summary>
    /// Deporte que practica un deportista. Dejar de practicarlo lo marca como inactivo en lugar de borrar la
    /// relación, de modo que sus maniobras declaradas y las puntuaciones recibidas se conserven y vuelvan a
    /// estar disponibles si lo retoma.
    /// </summary>
    public sealed class AthleteSport : Entity
    {
        private readonly List<AthleteSkill> _declaredSkills = [];

        public Guid AthleteId { get; private set; }
        public Guid SportId { get; private set; }
        public Sport Sport { get; private set; } = null!;
        public bool IsActive { get; private set; }

        /// <summary>
        /// Maniobras declaradas de este deporte. Se muestran solo mientras el deporte se practique y cada
        /// maniobra siga habilitada.
        /// </summary>
        public IReadOnlyCollection<AthleteSkill> DeclaredSkills => _declaredSkills.AsReadOnly();

        private AthleteSport() { }

        private AthleteSport(Guid id) : base(id) { }

        internal static AthleteSport Create(Athlete athlete, Sport sport) =>
            new(Guid.NewGuid())
            {
                AthleteId = athlete.Id,
                SportId = sport.Id,
                Sport = sport,
                IsActive = true
            };

        internal void Activate() => IsActive = true;

        internal void Deactivate() => IsActive = false;

        /// <summary>
        /// Declara una maniobra del catálogo. La maniobra tiene que pertenecer a este deporte y no puede
        /// declararse dos veces.
        /// </summary>
        internal void DeclareSkill(Skill skill)
        {
            if (skill is null)
                throw new ArgumentNullException(nameof(skill));

            if (skill.SportId != SportId)
                throw new InvalidOperationException("The skill does not belong to this sport.");

            if (_declaredSkills.Any(x => x.SkillId == skill.Id))
                throw new InvalidOperationException("The athlete has already declared this skill.");

            _declaredSkills.Add(AthleteSkill.Create(this, skill.Id));
        }

        /// <summary>Vuelve a habilitar una maniobra declarada conservando el histórico de puntuaciones.</summary>
        internal void EnableSkill(Guid skillId) => FindDeclaredSkill(skillId).Enable();

        /// <summary>Deshabilita una maniobra declarada sin borrar sus puntuaciones.</summary>
        internal void DisableSkill(Guid skillId) => FindDeclaredSkill(skillId).Disable();

        private AthleteSkill FindDeclaredSkill(Guid skillId)
        {
            var declaredSkill = _declaredSkills.SingleOrDefault(x => x.SkillId == skillId);

            if (declaredSkill is null)
                throw new InvalidOperationException("The athlete has not declared this skill.");

            return declaredSkill;
        }
    }
}
