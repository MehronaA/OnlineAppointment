using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.DoctorScheduleException.Queries;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.Interfaces;

namespace OnlineAppointment.WebApi.Controllers.SuperAdmin
{
    [ApiController]
    [Route("api/superadmin/doctor-schedule-exception")]
    [ApiExplorerSettings(GroupName = "superAdmin")]
    [Authorize(Roles = "SuperAdmin")]

    public class DoctorScheduleExceptionController(
        IQueryHandler<GetDoctorScheduleExceptionQuery,Result<List<DoctorScheduleExceptionResponseDTO>>> getItem,
        IQueryHandler<GetDoctorScheduleExceptionByIdQuery,Result<DoctorScheduleExceptionResponseDTO>> getById,
        ICommandHandler<CreateDoctorScheduleExceptionCommand,Result<DoctorScheduleExceptionResponseDTO>> createItem,
        ICommandHandler<DeleteDoctorScheduleExceptionCommand,Result<string>> deleteItem,
        ICommandHandler<UpdateDoctorScheduleExceptionCommand,Result<DoctorScheduleExceptionResponseDTO>> updateItem
        ):ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetItemAsync()
        {
            var result = await getItem.HandleAsync(new GetDoctorScheduleExceptionQuery());

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetItemByIdAsync([FromRoute]Guid id)
        {
            var result = await getById.HandleAsync(new GetDoctorScheduleExceptionByIdQuery(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateItemAsync(CreateDoctorScheduleExceptionCommand command)
        {
            var result = await createItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteItemsAsync(Guid id)
        {
            var result = await deleteItem.HandleAsync(new DeleteDoctorScheduleExceptionCommand(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateItemAsync(Guid id,UpdateDoctorScheduleExceptionCommand command)
        {
            command.Id = id;
            var result = await updateItem.HandleAsync(command);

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
