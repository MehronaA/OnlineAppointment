using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Queries;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;

namespace OnlineAppointment.WebApi.Controllers.Client
{
    [ApiController]
    [Route("api/client/appointments")]
    [ApiExplorerSettings(GroupName = "client")]
    public class AppointmentController(
        ICommandHandler<CreateAppointmentCommand,Result<AppointmentResponseDTO>> createItem,
        IQueryHandler<GetSlotsByDoctorIdAndDateQuery,Result<List<SlotResponseDTO>>> getSlots
        ) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateItemsAsync(CreateAppointmentCommand command)
        {
            var result = await createItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet("slots/{doctorId:guid}")]
        public async Task<IActionResult> GetSlotsAsync([FromRoute] Guid doctorId, [FromQuery] DateOnly date)
        {
            var result = await getSlots.HandleAsync(new GetSlotsByDoctorIdAndDateQuery { DoctorId = doctorId, Date = date });
            if(!result.IsSuccess)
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
