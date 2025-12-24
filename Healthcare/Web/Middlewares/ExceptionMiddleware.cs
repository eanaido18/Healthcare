namespace Healthcare.Web.Middlewares
{
    using Healthcare.Domain.Exceptions;
    using System.Net;
    using System.Text.Json;

    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DomainException ex)
            {
                await HandleDomainException(context, ex);
            }
            catch (Exception)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Unexpected server error"
                });
            }
        }

        private static Task HandleDomainException(HttpContext context, DomainException ex)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = ex switch
            {
                BadRequestException => (int)HttpStatusCode.BadRequest,
                ConflictException => (int)HttpStatusCode.Conflict,
                _ => (int)HttpStatusCode.BadRequest
            };

            return context.Response.WriteAsJsonAsync(new
            {
                message = ex.Message
            });
        }
    }

}
