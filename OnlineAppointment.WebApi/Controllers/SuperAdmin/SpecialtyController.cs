using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.DoctorScheduleException.Queries;
using OnlineAppointment.Application.DoctorSpecialty.Queries;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.Commands;
using OnlineAppointment.Application.Specialties.DTOs;
using OnlineAppointment.Application.Specialties.Queries;

namespace OnlineAppointment.WebApi.Controllers.SuperAdmin
{
    [ApiController]
    [Route("api/superadmin/specialties")]
    [ApiExplorerSettings(GroupName = "superAdmin")]
    [Authorize(Roles = "SuperAdmin")]
    public class SpecialtyController(
        ICommandHandler<ChangeSpecialtyStatusCommand, Result<SpecialtyResponseDTO>> changeStatus,
        ICommandHandler<CreateSpecialtyCommand, Result<SpecialtyResponseDTO>> createItem,
        ICommandHandler<UpdateSpecialtyCommand, Result<SpecialtyResponseDTO>> updateItem,
        IQueryHandler<GetSpecialtyByIdQuery, Result<SpecialtyResponseDTO>> getById,
        IQueryHandler<GetSpecialtiesQuery, Result<List<SpecialtyResponseDTO>>> getItems
        ) : ControllerBase
    {
        [HttpPatch("change-status/{id:int}")]
        public async Task<IActionResult> ChangeItemsAsync([FromRoute] int id, [FromBody]ChangeSpecialtyStatusCommand command)
        {
            command.Id = id;
            var result = await changeStatus.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }
        [HttpPost]
        public async Task<IActionResult> CreateItemsAsync(CreateSpecialtyCommand command)
        {
            var result = await createItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateItemAsync([FromRoute] int id, UpdateSpecialtyCommand command)
        {
            command.Id = id;
            var result = await updateItem.HandleAsync(command);

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetItemByIdAsync([FromRoute] int id)
        {
            var result = await getById.HandleAsync(new GetSpecialtyByIdQuery(id));

            if (!result.IsSuccess)
                return HandleError(result);

            return Ok(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetItemAsync()
        {
            var result = await getItems.HandleAsync(new GetSpecialtiesQuery());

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

