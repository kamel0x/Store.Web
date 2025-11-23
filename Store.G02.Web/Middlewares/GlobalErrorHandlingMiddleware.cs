using Store.G02.Domain.Exceptions;
using Store.G02.Domain.Exceptions.UnAuthorized;
using Store.G02.Shared.ErrorModels;

namespace Store.G02.Web.Middlewares
{
    public class GlobalErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalErrorHandlingMiddleware> _logger;
        public GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }   
        public async Task InvokeAsync(HttpContext cont)
        {
            try
            {
                await _next.Invoke(cont);
                if(cont.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    await HandlingNotFoundEndPointAsync(cont);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);   //save log 
                await HandlingErrorAsync(cont, ex);
            }
        }

        private static async Task HandlingErrorAsync(HttpContext cont, Exception ex)
        {
            cont.Response.ContentType = "application/json";
            var responsebody = new ErrorDetails()
            {
                errormessage = ex.Message
            };
            responsebody.statuscode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                BadRequestException => StatusCodes.Status400BadRequest,
                UnAuthorizedException => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError
            };
            cont.Response.StatusCode = responsebody.statuscode;
            await cont.Response.WriteAsJsonAsync(responsebody);
        }

        private static async Task HandlingNotFoundEndPointAsync(HttpContext cont)
        {
            cont.Response.ContentType = "application/json";
            var responsebody = new ErrorDetails()
            {
                statuscode = StatusCodes.Status404NotFound,
                errormessage = $"End Point {cont.Request.Path} is not found"
            };
            await cont.Response.WriteAsJsonAsync(responsebody);
        }
    }
}
