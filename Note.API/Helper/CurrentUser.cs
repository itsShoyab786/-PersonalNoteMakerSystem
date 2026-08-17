using System.Security.Claims;

namespace Note.API.Helper
{
    public static class CurrentUser
    {
        public static int GetUserId(ClaimsPrincipal user)
        {
            var userId = user.FindFirst("UserId")?.Value;
            if (!int.TryParse(userId, out var id))
            {
                throw new UnauthorizedAccessException("User ID claim is missing or invalid.");
            }
            return id;
        }
    }
}
