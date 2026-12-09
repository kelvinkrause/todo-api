using Microsoft.AspNetCore.Mvc;
using Todo.Communication.Requests;
using Todo.Communication.Responses;

namespace Todo.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredTaskJson), StatusCodes.Status200OK)]
        public IActionResult Register(
            RequestRegisterTaskJson request)
        {

            var response = new ResponseRegisteredTaskJson
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                CompletedAt = null
            };

            return Created(string.Empty, response);

        }
    }
}
