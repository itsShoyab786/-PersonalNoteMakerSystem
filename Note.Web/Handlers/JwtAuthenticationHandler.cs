using Note.Web.Helper;
using System.Net.Http.Headers;

namespace Note.Web.Handlers
{
    public class JwtAuthenticationHandler : DelegatingHandler
    {
        public static readonly HttpRequestOptionsKey<bool> SkipAuthenticationKey = new("SkipAuthentication");

        private readonly JwtTokenHelper _tokenHelper;

        public JwtAuthenticationHandler(JwtTokenHelper tokenHelper)
        {
            _tokenHelper = tokenHelper;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Options.TryGetValue(SkipAuthenticationKey, out var skipAuthentication) && skipAuthentication)
            {
                return await base.SendAsync(request, cancellationToken);
            }

            var token = _tokenHelper.GetToken();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
