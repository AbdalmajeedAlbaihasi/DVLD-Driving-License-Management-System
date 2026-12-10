
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Services
{
    public sealed class JwtResponseHandler : DelegatingHandler
    {
        public JwtResponseHandler() : base(new HttpClientHandler())
        {
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);

            string? token = request.Headers.Authorization?.Parameter;

            bool isLoginRequest =
                request.RequestUri?.AbsolutePath.EndsWith(
                    "/users/Login",
                    StringComparison.OrdinalIgnoreCase) == true;

            if (response.StatusCode == HttpStatusCode.Unauthorized &&
                !string.IsNullOrWhiteSpace(token) &&
                !isLoginRequest)
            {
                BaseApiService.NotifyUnauthorized(token);
            }

            return response;
        }
    }
}
