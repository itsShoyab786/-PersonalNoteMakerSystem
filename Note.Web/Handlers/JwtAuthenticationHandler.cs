using Note.Web.Helper;
using System.Net.Http.Headers;

namespace Note.Web.Handlers
{
    public class JwtAuthenticationHandler : DelegatingHandler
    {
        private readonly JwtTokenHelper _tokenHelper;

        public JwtAuthenticationHandler(JwtTokenHelper tokenHelper)
        {
            _tokenHelper = tokenHelper;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _tokenHelper.GetToken();

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
