using EndpointMultiplicacionHexagonal.Application.DTOs;
using EndpointMultiplicacionHexagonal.Application.UseCases.Multiplier;
using Microsoft.AspNetCore.Mvc;

namespace EndpointMultiplicacionHexagonal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MultiplicacionController : ControllerBase
    {
        [HttpGet]
        public ActionResult<MultiplicacionResponse> Get([FromQuery] double a, [FromQuery] double b)
        {
            var useCase = new MultiplierUseCase();
            var resultado = useCase.Multiplicar(a, b);

            return Ok(new MultiplicacionResponse { Resultado = resultado });
        }
    }
}
