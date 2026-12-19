using FluentValidation;
using HSoft.SocialSchool.Application.Commands.Profiles;

namespace HSoft.SocialSchool.Application.Validators.Commands
{
    /// <summary>
    /// Valida la forma del formulario de edición antes de tocar la base de datos. Que la cuenta sea de
    /// deportista, que tenga perfil y que los deportes existan lo resuelve el handler, porque exige consultar
    /// datos que él ya necesita.
    /// </summary>
    public sealed class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
    {
        private const int CountryMaxLength = 100;
        private const int CityMaxLength = 100;
        private const int BiographyMaxLength = 500;
        private const int MinimumAge = 18;

        public UpdateMyProfileCommandValidator()
        {
            RuleFor(command => command.Country)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("The country is required.")
                .MaximumLength(CountryMaxLength)
                    .WithMessage($"The country cannot be longer than {CountryMaxLength} characters.");

            RuleFor(command => command.City)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("The city is required.")
                .MaximumLength(CityMaxLength)
                    .WithMessage($"The city cannot be longer than {CityMaxLength} characters.");

            RuleFor(command => command.Biography)
                .MaximumLength(BiographyMaxLength)
                    .WithMessage($"The biography cannot be longer than {BiographyMaxLength} characters.");

            RuleFor(command => command.DateOfBirth)
                .Must(dateOfBirth => dateOfBirth != default)
                    .WithMessage("The date of birth is required.")
                .Must(AcknowledgeMinimumAge)
                    .WithMessage($"The athlete must be at least {MinimumAge} years old.");

            // Ausente o null se rechaza: tratarlo como vacío deshabilitaría todas las maniobras sin avisar.
            RuleFor(command => command.DeclaredSkillIds)
                .NotNull()
                    .WithMessage("The declared skills list is required, even if empty.");
        }

        private static bool AcknowledgeMinimumAge(DateOnly dateOfBirth) =>
            dateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-MinimumAge);
    }
}
