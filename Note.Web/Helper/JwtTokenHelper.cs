namespace Note.Web.Helper
{
    public class JwtTokenHelper
    {
        private readonly IHttpContextAccessor _accessor;

        public JwtTokenHelper(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public string? GetToken()
        {
            return _accessor.HttpContext?.Session.GetString("Token");
        }

        public void RemoveToken()
        {
            _accessor.HttpContext?.Session.Remove("Token");
        }
    }
}
