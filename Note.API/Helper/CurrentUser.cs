using System.Security.Claims;

namespace Note.API.Helper
{
    public static class CurrentUser
    {
        public static int GetUserId(ClaimsPrincipal user)
        {
            return Convert.ToInt32(user.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        }
    }
}
