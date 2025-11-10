using Store.Domain.Excaptions.Notfoundexcaption;
using Store.g02.Shared;

namespace Store.web.Middelwares
{
    public class GlobalErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        GlobalErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invokeasync(HttpContext context)
        {
            try
            {
                _next.Invoke(context);
            }
            catch (Exception ex)
            {
               
                context.Response.StatusCode = ex switch 
                {
                    ProductsNotFoundExcaption => StatusCodes.Status404NotFound,
                    _ => StatusCodes.Status500InternalServerError
                };
                context.Response.ContentType = "applecation/jason";
                var errordetails = new ErrorDetailscs
                {
                    Message = ex.Message,
                    StatusCode= StatusCodes.Status500InternalServerError
                };
                await context.Response.WriteAsJsonAsync(errordetails);
            }
        }
    }
}
