using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Doctors.Queries;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;

namespace OnlineAppointment.WebApi.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/doctors")]
    [ApiExplorerSettings(GroupName = "admin")]
    [Authorize(Roles = "Admin")]
    public class DoctorController(
        IQueryHandler<GetDoctorByIdQuery,Result<DoctorResponseDTO>> getItemById,
        IQueryHandler<GetDoctorQuery,Result<List<DoctorResponseDTO>>> getAllItems,
        IQueryHandler<GetDoctorsBySpecialtyQuery,Result<List<DoctorResponseDTO>>> getItemsBySpecialty
        ):ControllerBase
    {

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetItemByIdAsync(Guid id)
        {
            var result = await getItemById.HandleAsync(new GetDoctorByIdQuery(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet("by-specialtyId-{id:int}")]
        public async Task<IActionResult> GetAllItemsAsync(int id)
        {
            var result = await getItemsBySpecialty.HandleAsync(new GetDoctorsBySpecialtyQuery(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllItemsAsync()
        {
            var result = await getAllItems.HandleAsync(new GetDoctorQuery());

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
