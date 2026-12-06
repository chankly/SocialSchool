using FluentValidation;
using HSoft.SocialSchool.Web.Services.Profile.Requests;

namespace HSoft.SocialSchool.Web.Validations.Profile;

/// <summary>Validación del formulario de edición del perfil de un deportista.</summary>
public sealed class UpdateAthleteProfileRequestValidator : AbstractValidator<UpdateAthleteProfileRequest>
{
    private const int MinimumAge = 18;

    /// <summary>Configura las reglas del formulario.</summary>
    public UpdateAthleteProfileRequestValidator()
    {
        RuleFor(request => request.DateOfBirth)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("La fecha de nacimiento es obligatoria.")
            .Must(BeAPlausibleBirthDate).WithMessage("La fecha debe ser anterior a hoy y tener menos de 120 años.")
            .Must(AcknowledgeMinimumAge).WithMessage($"Tienes que tener al menos {MinimumAge} años.");

        RuleFor(request => request.Country).ValidCountry();

        RuleFor(request => request.City)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("La ciudad es obligatoria.")
            .MaximumLength(100).WithMessage("La ciudad no puede superar los 100 caracteres.");

        RuleFor(request => request.Biography)
            .MaximumLength(500).WithMessage("La biografía no puede superar los 500 caracteres.");

        RuleFor(request => request.PracticedSportIds)
            .NotEmpty().WithMessage("Selecciona al menos un deporte.");
    }

    private static bool BeAPlausibleBirthDate(DateTime? dateOfBirth) =>
        dateOfBirth is not null
        && dateOfBirth.Value.Date < DateTime.Today
        && dateOfBirth.Value.Date >= DateTime.Today.AddYears(-120);

    private static bool AcknowledgeMinimumAge(DateTime? dateOfBirth) =>
        dateOfBirth is not null
        && dateOfBirth.Value.Date <= DateTime.Today.AddYears(-MinimumAge);
}
