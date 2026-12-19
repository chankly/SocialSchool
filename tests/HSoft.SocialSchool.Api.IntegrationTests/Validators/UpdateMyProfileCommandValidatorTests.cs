using HSoft.SocialSchool.Application.Commands.Profiles;
using HSoft.SocialSchool.Application.Validators.Commands;
using Xunit;

namespace HSoft.SocialSchool.Api.IntegrationTests.Validators
{
    /// <summary>
    /// El validador del formulario de edición: campos obligatorios, mayoría de edad, longitud de la biografía y
    /// la lista de maniobras presente. Lo que depende de la cuenta o del catálogo no se comprueba aquí.
    /// </summary>
    public class UpdateMyProfileCommandValidatorTests
    {
        private static readonly DateOnly AdultBirthDate = new(1990, 1, 1);
        private static readonly DateOnly MinorBirthDate = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-17);

        private readonly UpdateMyProfileCommandValidator _validator = new();

        [Fact]
        public void Un_comando_valido_pasa_aunque_no_traiga_maniobras()
        {
            var result = _validator.Validate(Command(AdultBirthDate, []));

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Un_comando_sin_lista_de_maniobras_no_pasa()
        {
            var result = _validator.Validate(Command(AdultBirthDate, null));

            Assert.False(result.IsValid);
            Assert.Contains(
                result.Errors,
                error => error.PropertyName == nameof(UpdateMyProfileCommand.DeclaredSkillIds));
        }

        [Fact]
        public void Un_deportista_menor_de_edad_no_pasa()
        {
            var result = _validator.Validate(Command(MinorBirthDate, []));

            Assert.False(result.IsValid);
            Assert.Contains(
                result.Errors,
                error => error.PropertyName == nameof(UpdateMyProfileCommand.DateOfBirth));
        }

        private static UpdateMyProfileCommand Command(DateOnly dateOfBirth, IReadOnlyList<Guid>? skillIds) =>
            new("ES", "Madrid", dateOfBirth, "Biografía", [Guid.NewGuid()], skillIds);
    }
}
