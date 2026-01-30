using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Doctors.Queries;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;

namespace OnlineAppointment.WebApi.Controllers.Client
{
    [ApiController]
    [Route("api/client/doctors")]
    [ApiExplorerSettings(GroupName = "client")]

    public class DoctorController(IQueryHandler<GetActiveDoctorQuery, Result<List<DoctorResponseDTO>>> getActiveItemsAsync,
        IQueryHandler<GetDoctorByIdQuery,Result<DoctorResponseDTO>> getItemById,
        IQueryHandler<GetDoctorQuery,Result<List<DoctorResponseDTO>>> getAllItems,
        IQueryHandler<GetDoctorsBySpecialtyQuery,Result<List<DoctorResponseDTO>>> getItemsBySpecialty,
        ICommandHandler<ChangeStatusCommand,Result<DoctorResponseDTO>> changeStatus,
        ICommandHandler<CreateDoctorCommand,Result<DoctorResponseDTO>> createItem,
        ICommandHandler<UpdateDoctorCommand,Result<DoctorResponseDTO>> updateItem
        ):ControllerBase
    {
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveItemsAsync()
        {
            var result = await getActiveItemsAsync.HandleAsync(new GetActiveDoctorQuery());

            if(!result.IsSuccess)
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
