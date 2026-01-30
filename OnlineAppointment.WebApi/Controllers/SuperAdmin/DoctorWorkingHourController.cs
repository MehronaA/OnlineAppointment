using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Update;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.Doctors.Queries;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.DoctorWorkingHour.Handlers;
using OnlineAppointment.Application.DoctorWorkingHour.Queries;
using OnlineAppointment.Application.Interfaces;
using System.Windows.Input;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace OnlineAppointment.WebApi.Controllers.SuperAdmin
{
    [ApiController]
    [Route("api/superadmin/doctor-working-hour")]
    [ApiExplorerSettings(GroupName = "superAdmin")]
    [Authorize(Roles = "SuperAdmin")]
    public class DoctorWorkingHourController(
        IQueryHandler<GetDoctorWorkingHourQuery,Result<List<DoctorWorkingHourResponseDTO>>> getItems,
        IQueryHandler<GetDoctorWorkingHourByIdQuery,Result<DoctorWorkingHourResponseDTO>> getById,
        ICommandHandler<ChangeDoctorWorkingHourStatusCommand,Result<DoctorWorkingHourResponseDTO>> changeStatus,
        ICommandHandler<CreateDoctorWorkinHourCommand,Result<DoctorWorkingHourResponseDTO>> createItem,
        ICommandHandler<UpdateDoctorWorkingHourCommand,Result<DoctorWorkingHourResponseDTO>> updateItem,
        ICommandHandler<DeleteDoctorWorkingHourCommand,Result<string>> deleteItem
        ):ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetItemsAsync()
        {
            var result = await getItems.HandleAsync(new GetDoctorWorkingHourQuery());

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetItemById(Guid id)
        {
            var result = await getById.HandleAsync(new GetDoctorWorkingHourByIdQuery(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpPatch("change-status/{id:guid}")]
        public async Task<IActionResult> ChangeItemsAsync(Guid id, [FromQuery] bool status)
        {
            var result = await changeStatus.HandleAsync(new ChangeDoctorWorkingHourStatusCommand() { Id = id, IsActive = status });

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);

        }

        [HttpPost]
        public async Task<IActionResult> CreateItemsAsync([FromBody]CreateDoctorWorkinHourCommand command)
        {
            var result = await createItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateItemAsync([FromRoute]Guid id, UpdateDoctorWorkingHourCommand command)
        {
            command.Id = id;
            var result = await updateItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteItemsAsync(Guid id)
        {
            var result = await deleteItem.HandleAsync(new DeleteDoctorWorkingHourCommand(id));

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
