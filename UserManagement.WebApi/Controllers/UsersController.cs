using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Commands.Users.Create;
using UserManagement.Application.Commands.Users.Delete;
using UserManagement.Application.Commands.Users.Update;
using UserManagement.Application.Queries.GetAllUser;
using UserManagement.Application.Queries.GetUserById;
using UserManagement.Domain.Entities;
using UserManagement.Domain.ViewModel;

namespace UserManagement.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        public async Task<ActionResult<User>> Create(CreateUserCommand command)
        {
            var user = await _mediator.Send(command);
            return Ok(user);
        }

        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAll()
        {
            var users = await _mediator.Send(new GetUsersQuery());
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserViewModel>> GetById(int id)
        {
            var user = await _mediator.Send(new GetUserByIdQuery(id));
            return Ok(user);
        }

        [HttpPut]
        public async Task<ActionResult<User>> Update(UpdateUserCommand command)
        {
            var updatedUser = await _mediator.Send(command);
            return Ok(updatedUser);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteUserCommand(id));
            return NoContent();
        }


    }
}
