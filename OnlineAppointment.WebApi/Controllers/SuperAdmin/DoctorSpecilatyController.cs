using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.DoctorScheduleException.Queries;
using OnlineAppointment.Application.DoctorSpecialty.Commands;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.DoctorSpecialty.Queries;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Entities;

namespace OnlineAppointment.WebApi.Controllers.SuperAdmin
{
    [ApiController]
    [Route("api/superadmin/doctor-specialties")]
    [ApiExplorerSettings(GroupName = "superAdmin")]
    [Authorize(Roles = "SuperAdmin")]
    public class DoctorSpecilatyController(
        IQueryHandler<GetDoctorSpecialtyQuery,Result<List<DoctorSpecialtyResponseDTO>>>  getItem,
        ICommandHandler<CreateDoctorSpecialtyCommand,Result<DoctorSpecialtyResponseDTO>> createItem,
        ICommandHandler<DeleteDoctorSpecialtyCommand,Result<string>> deleteItem
        ):ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetItemAsync()
        {
            var result = await getItem.HandleAsync(new GetDoctorSpecialtyQuery());

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }
        [HttpPost]
        public async Task<IActionResult> CreateItemAsync(CreateDoctorSpecialtyCommand command)
        {
            var result = await createItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteItemsAsync([FromQuery]Guid DoctorId,[FromQuery] int specialtyId)
        {
            var result = await deleteItem.HandleAsync(new DeleteDoctorSpecialtyCommand
            {
                DoctorId = DoctorId,
                SpecialtyId = specialtyId
            });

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
