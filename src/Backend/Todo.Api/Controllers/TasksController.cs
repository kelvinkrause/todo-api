using Microsoft.AspNetCore.Mvc;
using Todo.Application.UseCase.Tasks.Complete;
using Todo.Application.UseCase.Tasks.GetById;
using Todo.Application.UseCase.Tasks.Register;
using Todo.Application.UseCase.Tasks.Reopen;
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
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(
            [FromBody] RequestRegisterTaskJson request,
            [FromServices] IRegisterTaskUseCase useCase,
            CancellationToken cancellationToken)
        {

            var response = await useCase.Execute(request, cancellationToken);

            return CreatedAtAction(nameof(GetTaskById), new { id = response.Id }, response);

        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTaskById(
            [FromRoute] Guid id,
            [FromServices] IGetTaskByIdUseCase useCase,
            CancellationToken cancellationToken)
        {
            var response = await useCase.Execute(id, cancellationToken);

            return Ok(response);
        }

        [HttpPost("{id:guid}/complete")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CompleteTask(
            [FromRoute] Guid id,
            [FromServices] ICompleteTaskUseCase useCase,
            CancellationToken cancellationToken)
        {
            await useCase.Execute(id, cancellationToken);
            return NoContent();
        }

        [HttpPost("{id:guid}/reopen")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ReopenTask(
            [FromRoute] Guid id,
            [FromServices] IReopenTaskUseCase useCase,
            CancellationToken cancellationToken)
        {
            await useCase.Execute(id, cancellationToken);
            return NoContent();
        }
    }
}
