using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Shared.Response;

namespace TodoApp.API.Controllers
{
    public class ResponseResult
    {
        public static IActionResult HandleResponse<T>(ControllerBase controller, Response result)
        {
            return result switch
            {
                // 2XX Status Codes
                SuccessResponse<T> success => controller.Ok(success.Data),
                CreatedResponse<T> created => controller.Created(),
                AcceptedResponse accepted => controller.Accepted(accepted.Message),
                NoContentResponse noContent => controller.NoContent(),

                // 4XX Status Code
                BadRequestResponse badRequest => controller.BadRequest(badRequest.Message),
                UnauthorizedResponse unauthorized => controller.Unauthorized(unauthorized.Message),
                ForbiddenResponse forbidden => controller.Forbid(forbidden.Message),
                NotFoundResponse notFound => controller.NotFound(notFound.Message),
                MethodNotAllowedResponse methodNotAllowed => controller.BadRequest(methodNotAllowed.Message),
                RequestTimeOutResponse requestTimeOut => controller.BadRequest(requestTimeOut.Message),
                InvalidParameterResponse invalidParameter => controller.UnprocessableEntity(invalidParameter.Message),
                TooManyRequestsResponse tooManyRequests => controller.BadRequest(tooManyRequests.Message),

                // 5XX Status Code
                InternalServerResponse internalServer => controller.BadRequest(internalServer.Message),
                BadGatewayResponse badGateway => controller.BadRequest(badGateway.Message),
                ServiceUnavailableResponse serviceUnavailable => controller.BadRequest(serviceUnavailable.Message),
                GatewayTimeoutResponse gatewayTimeout => controller.BadRequest(gatewayTimeout.Message),
                _ => controller.StatusCode(500, "Unexpected error occurred")
            };
        }
    }
}