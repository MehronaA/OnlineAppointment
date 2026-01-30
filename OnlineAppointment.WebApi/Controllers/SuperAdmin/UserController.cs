using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Admin.Commands;
using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Admin.Queries;
using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.Queries;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;

namespace OnlineAppointment.WebApi.Controllers.SuperAdmin
{
    [ApiController]
    [Route("api/superadmin/users")]
    [ApiExplorerSettings(GroupName = "superAdmin")]
    [Authorize(Roles = "SuperAdmin")]
    public class UserController(
        ICommandHandler<ChangeUserStatusCommand,Result<UserResponseDTO>> changeStatus,
        ICommandHandler<CreateUserCommand,Result<UserResponseDTO>> createItem,
        ICommandHandler<UpdateUserCommand,Result<UserResponseDTO>> updateItem,
        ICommandHandler<DeleteUserCommand,Result<string>> deleteItem,
        IQueryHandler<GetUserQuery,Result<List<UserResponseDTO>>> getItem,
        IQueryHandler<GetUserByIdQuery,Result<UserResponseDTO>> getById
        ):ControllerBase
    {
        [HttpPatch("change-status/{id:guid}")]
        public async Task<IActionResult> ChangeItemsAsync(Guid id, [FromQuery] bool status)
        {
            var result = await changeStatus.HandleAsync(new ChangeUserStatusCommand() { Id = id, IsActive = status });

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);

        }

        [HttpPost]
        public async Task<IActionResult> CreateItemsAsync(CreateUserCommand command)
        {
            var result = await createItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }
        [HttpGet]
        public async Task<IActionResult> GetItemAsync()
        {
            var result = await getItem.HandleAsync(new GetUserQuery());

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetItemByIdAsync([FromRoute] Guid id)
        {
            var result = await getById.HandleAsync(new GetUserByIdQuery(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateItemAsync([FromRoute] Guid id, [FromBody] UpdateUserCommand command)
        {
            command.Id = id;
            var result = await updateItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteItemsAsync([FromRoute]Guid id)
        {
            var result = await deleteItem.HandleAsync(new DeleteUserCommand(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        private IActionResult HandleError<T>(Result<T> result)
        {
            return result.ErrorType switch
            {
                ErrorType.NotFound => NotFound(new { error = result.Message }),
                ErrorType.Validation => BadRequest(new { error = result.Message }),
                ErrorType.Conflict => Conflict(new { error = result.Message }),
                ErrorType.Internal => StatusCode(500, new { error = result.Message }),
                _ => StatusCode(500, new { error = result.Message ?? "Unhandled error" })
            };
        }

    }
}
