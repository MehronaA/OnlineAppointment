using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineAppointment.Application.Auth.Commands;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;

namespace OnlineAppointment.WebApi.Controllers.Admin
{ 
    [ApiController]
    [Route("api/admin/auth")]
    [ApiExplorerSettings(GroupName = "admin")]
    public class AuthController(ICommandHandler<LoginCommand,Result<string>> loginCommand):ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Login([FromBody]LoginCommand command)
        {
            var result = await loginCommand.HandleAsync(command);

            if(!result.IsSuccess)
                return HandleError(result);

            Response.Cookies.Append("access_token", result.Data!, new CookieOptions()
            {
                HttpOnly = true,
                Secure = true
            });

            return Ok();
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
