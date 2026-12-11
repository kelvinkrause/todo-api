using Microsoft.AspNetCore.Mvc;
using Todo.Application.UseCase.Tasks.Register;
using Todo.Communication.Requests;
using Todo.Communication.Responses;

namespace Todo.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredTaskJson), StatusCodes.Status201Created)]
        public async Task<IActionResult> Register(
            [FromBody] RequestRegisterTaskJson request,
            [FromServices] IRegisterTaskUseCase useCase,
            CancellationToken cancellationToken)
        {

            var response = await useCase.Execute(request, cancellationToken);

            return Created(string.Empty, response);

        }
    }
}
