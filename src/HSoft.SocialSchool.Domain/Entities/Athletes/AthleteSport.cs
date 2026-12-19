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
        /// Deja declaradas y habilitadas exactamente las maniobras indicadas: declara las que faltan, habilita
        /// las que estaban deshabilitadas y deshabilita las que sobran. Deshabilitar no borra las puntuaciones.
        /// </summary>
        internal void ApplyDeclaredSkills(IEnumerable<Skill> desiredSkills)
        {
            var desired = desiredSkills.ToList();

            foreach (var skill in desired)
            {
                if (skill.SportId != SportId)
                    throw new InvalidOperationException("The skill does not belong to this sport.");

                var declaredSkill = _declaredSkills.SingleOrDefault(x => x.SkillId == skill.Id);

                if (declaredSkill is null)
                    _declaredSkills.Add(AthleteSkill.Create(this, skill));
                else
                    declaredSkill.Enable();
            }

            foreach (var declaredSkill in _declaredSkills.Where(x => x.IsEnabled).ToList())
            {
                if (desired.All(skill => skill.Id != declaredSkill.SkillId))
                    declaredSkill.Disable();
            }
        }
    }
}
