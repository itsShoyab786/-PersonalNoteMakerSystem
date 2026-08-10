namespace Note.Web.Middleware
{
    public class MvcExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public MvcExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                context.Response.Redirect("/Error/Index");
            }
        }
    }
}
