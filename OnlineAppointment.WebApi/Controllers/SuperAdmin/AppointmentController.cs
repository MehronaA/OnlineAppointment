using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Queries;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.DoctorScheduleException.Queries;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;

namespace OnlineAppointment.WebApi.Controllers.SuperAdmin
{
    [ApiController]
    [Route("api/superadmin/appointments")]
    [ApiExplorerSettings(GroupName = "superAdmin")]
    [Authorize(Roles = "SuperAdmin")]


    public class AppointmentController(
        ICommandHandler<ChangeAppoinmentStatusCommand,Result<AppointmentResponseDTO>> changeStatus,
        ICommandHandler<CreateAppointmentCommand,Result<AppointmentResponseDTO>> createItem,
        IQueryHandler<GetAppointmentQuery,Result<List<AppointmentResponseDTO>>> getItem,
        IQueryHandler<GetAppointmentByIdQuery,Result<AppointmentResponseDTO>> getById,
        ICommandHandler<UpdateAppointmentCommand,Result<AppointmentResponseDTO>> updateItem,
        IQueryHandler<GetAppointmentsByDoctorIdQuery,Result<List<AppointmentResponseDTO>>> getByDoctorId
        ):ControllerBase
    {
        [HttpPatch("change-status/{id:guid}")]
        public async Task<IActionResult> ChangeItemsAsync(Guid id, [FromQuery] AppointmentStatus status)
        {
            var result = await changeStatus.HandleAsync(new ChangeAppoinmentStatusCommand() { Id = id, Status=status});

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);

        }

        [HttpPost]
        public async Task<IActionResult> CreateItemsAsync(CreateAppointmentCommand command)
        {
            var result = await createItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }
        [HttpGet]
        public async Task<IActionResult> GetItemAsync()
        {
            var result = await getItem.HandleAsync(new GetAppointmentQuery());

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetItemByIdAsync([FromRoute] Guid id)
        {
            var result = await getById.HandleAsync(new GetAppointmentByIdQuery(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet("get-by-doctorId-{id:guid}")]
        public async Task<IActionResult> GetItemsByDoctorIdAsync(Guid id)
        {
            var result = await getByDoctorId.HandleAsync(new GetAppointmentsByDoctorIdQuery(id));

            if(!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateItemAsync([FromRoute] Guid id, [FromBody] UpdateAppointmentCommand command)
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
