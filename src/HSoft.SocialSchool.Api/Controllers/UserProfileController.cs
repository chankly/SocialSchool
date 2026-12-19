using HSoft.SocialSchool.Application.Commands.Profiles;
using HSoft.SocialSchool.Application.Models.Profiles;
using HSoft.SocialSchool.Application.Queries.Profiles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace HSoft.SocialSchool.Api.Controllers
{
    /// <summary>
    /// Perfil del usuario autenticado.
    /// </summary>
    [Route("api/user/profile")]
    [ApiController]
    public class UserProfileController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Devuelve el perfil del usuario autenticado, sea deportista o escuela, según el tipo de su cuenta.
        /// </summary>
        /// <remarks>
        /// La web usa esta respuesta para decidir si muestra el perfil o el formulario de alta: un
        /// <c>204</c> significa que todavía no hay perfil que mostrar, tanto si la cuenta de negocio aún no
        /// existe como si existe sin rellenar.
        /// </remarks>
        /// <param name="cancellationToken">Token de cancelación de la petición.</param>
        /// <returns>El perfil, o <c>204</c> si todavía no existe.</returns>
        [HttpGet("me")]
        [ProducesResponseType<MyProfileResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetMyProfileQuery(), cancellationToken);

            if (result.IsFailure) return Problem(detail: result.Error);

            if (result.Value is null) return NoContent();

            return Ok(result.Value);
        }

        /// <summary>
        /// Completa el perfil del usuario autenticado con el nick y los datos de su tipo de cuenta.
        /// </summary>
        /// <remarks>
        /// El cuerpo trae el <c>nickname</c> y <b>exactamente uno</b> de los bloques <c>athlete</c> o
        /// <c>school</c>. El tipo de la cuenta manda: si el bloque no le corresponde, no se crea nada. El
        /// perfil se crea con el identificador de la cuenta y la respuesta es el mismo objeto que devuelve la
        /// consulta, para que el cliente no tenga que volver a preguntar.
        /// </remarks>
        /// <param name="command">Nick y bloque del perfil que corresponde al tipo de la cuenta.</param>
        /// <param name="cancellationToken">Token de cancelación de la petición.</param>
        /// <returns>El perfil creado; <c>400</c> si el formulario no es válido o el tipo no corresponde.</returns>
        [HttpPost("me")]
        [ProducesResponseType<MyProfileResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CompleteMyProfile(
            [FromBody] CompleteMyProfileCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
                return Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest);

            return Ok(result.Value);
        }

        /// <summary>
        /// Actualiza los datos editables del perfil del deportista autenticado.
        /// </summary>
        /// <remarks>
        /// Se editan la biografía, el país, la ciudad, la fecha de nacimiento, los deportes que practica y las
        /// maniobras que domina. El conjunto de deportes reemplaza al anterior: los que no lleguen se dejan de
        /// practicar, conservando sus maniobras y las puntuaciones recibidas. El conjunto de maniobras reemplaza
        /// al habilitado de los deportes que siguen practicándose: declarar una nueva la declara, retirar una la
        /// deshabilita sin borrar sus puntuaciones y las de un deporte que sale no se tocan. El nick, el nombre,
        /// los apellidos y la foto no se pueden cambiar por esta vía. La respuesta es el mismo objeto que
        /// devuelve la consulta.
        /// </remarks>
        /// <param name="command">Datos editables del perfil, incluidos los deportes y las maniobras.</param>
        /// <param name="cancellationToken">Token de cancelación de la petición.</param>
        /// <returns>El perfil actualizado; <c>400</c> si la cuenta no puede editarse o los datos no son válidos.</returns>
        [HttpPut("me")]
        [ProducesResponseType<MyProfileResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateMyProfile(
            [FromBody] UpdateMyProfileCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
                return Problem(detail: result.Error, statusCode: StatusCodes.Status400BadRequest);

            return Ok(result.Value);
        }
    }
}
