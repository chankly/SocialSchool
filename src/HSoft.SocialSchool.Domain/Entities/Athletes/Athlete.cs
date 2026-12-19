using HSoft.SocialSchool.Domain.Entities.Sports;
using HSoft.SocialSchool.Domain.Primitives;

namespace HSoft.SocialSchool.Domain.Entities.Athletes
{
    /// <summary>
    /// Perfil de un usuario de tipo deportista. Comparte identificador con su cuenta.
    /// </summary>
    public sealed class Athlete : Entity, IAggregateRoot
    {
        private const int MinimumAge = 18;

        private readonly List<AthleteSport> _practicedSportRelations = [];

        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public DateOnly DateOfBirth { get; private set; }
        public string Country { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;
        public string? ProfilePictureUrl { get; private set; }
        public string? Biography { get; private set; }

        /// <summary>Deportes que practica en la actualidad; los que ha dejado no se listan.</summary>
        public IReadOnlyCollection<Sport> PracticedSports =>
            _practicedSportRelations
                .Where(relation => relation.IsActive)
                .Select(relation => relation.Sport)
                .ToList()
                .AsReadOnly();

        /// <summary>
        /// Relaciones con los deportes, incluidas las de los que ha dejado de practicar. Son las que conservan
        /// sus maniobras declaradas y las puntuaciones recibidas.
        /// </summary>
        public IReadOnlyCollection<AthleteSport> PracticedSportRelations =>
            _practicedSportRelations.AsReadOnly();

        public IReadOnlyCollection<AthleteSkill> DeclaredSkills =>
            _practicedSportRelations
                .SelectMany(relation => relation.DeclaredSkills)
                .ToList()
                .AsReadOnly();

        private Athlete() { }

        private Athlete(Guid id) : base(id) { }

        /// <summary>
        /// Crea el perfil del deportista. La fecha de nacimiento debe acreditar la mayoría de edad.
        /// </summary>
        public static Athlete Create(
            Guid id,
            string firstName,
            string lastName,
            DateOnly dateOfBirth,
            string country,
            string city)
        {
            ValidateName(firstName, nameof(firstName));
            ValidateName(lastName, nameof(lastName));
            ValidateMinimumAge(dateOfBirth);

            return new Athlete(id)
            {
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = dateOfBirth,
                Country = country,
                City = city
            };
        }

        public void UpdateProfile(
            string firstName,
            string lastName,
            string country,
            string city,
            string? biography,
            string? profilePictureUrl)
        {
            ValidateName(firstName, nameof(firstName));
            ValidateName(lastName, nameof(lastName));

            FirstName = firstName;
            LastName = lastName;
            Country = country;
            City = city;
            Biography = biography;
            ProfilePictureUrl = profilePictureUrl;
        }

        /// <summary>Cambia la fecha de nacimiento; la nueva también debe acreditar la mayoría de edad.</summary>
        public void ChangeDateOfBirth(DateOnly dateOfBirth)
        {
            ValidateMinimumAge(dateOfBirth);
            DateOfBirth = dateOfBirth;
        }

        /// <summary>
        /// Empieza a practicar un deporte, o vuelve a practicarlo si lo había dejado: en ese caso se reactiva
        /// la relación que conserva sus maniobras.
        /// </summary>
        public void StartPracticingSport(Sport sport)
        {
            if (sport is null)
                throw new ArgumentNullException(nameof(sport));

            var relation = _practicedSportRelations.FirstOrDefault(x => x.SportId == sport.Id);

            if (relation is null)
            {
                _practicedSportRelations.Add(AthleteSport.Create(this, sport));
                return;
            }

            relation.Activate();
        }

        /// <summary>
        /// Deja de practicar un deporte. La relación no se borra: sus maniobras y las puntuaciones recibidas
        /// se conservan y vuelven a estar disponibles si lo retoma.
        /// </summary>
        public void StopPracticingSport(Sport sport)
        {
            if (sport is null)
                throw new ArgumentNullException(nameof(sport));

            var relation = _practicedSportRelations.FirstOrDefault(x => x.SportId == sport.Id && x.IsActive);

            if (relation is null)
                throw new InvalidOperationException("The athlete does not practise this sport.");

            relation.Deactivate();
        }

        /// <summary>
        /// Deja declaradas y habilitadas exactamente las maniobras indicadas en los deportes que practica en la
        /// actualidad: declara las que faltan, habilita las deshabilitadas y deshabilita las que sobran. Las
        /// maniobras de los deportes que no practica no se modifican.
        /// </summary>
        public void ApplyDeclaredSkills(IEnumerable<Skill> desiredSkills)
        {
            if (desiredSkills is null)
                throw new ArgumentNullException(nameof(desiredSkills));

            var desired = desiredSkills.ToList();
            var activeRelations = _practicedSportRelations.Where(x => x.IsActive).ToList();

            if (desired.Any(skill => activeRelations.All(relation => relation.SportId != skill.SportId)))
                throw new InvalidOperationException("The athlete can only declare skills of the sports they practise.");

            foreach (var relation in activeRelations)
                relation.ApplyDeclaredSkills(desired.Where(skill => skill.SportId == relation.SportId));
        }

        private static void ValidateMinimumAge(DateOnly dateOfBirth)
        {
            var oldestAllowedDateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-MinimumAge);

            if (dateOfBirth > oldestAllowedDateOfBirth)
                throw new ArgumentException($"The athlete must be at least {MinimumAge} years old.", nameof(dateOfBirth));
        }

        private static void ValidateName(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty.", parameterName);
        }
    }
}
