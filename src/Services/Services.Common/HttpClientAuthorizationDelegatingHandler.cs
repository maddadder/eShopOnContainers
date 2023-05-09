using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

namespace Services.Common;

public class HttpClientAuthorizationDelegatingHandler
    : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpClientAuthorizationDelegatingHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (_httpContextAccessor.HttpContext is HttpContext context)
        {
            var [REDACTED-kv_secret] = await context.GetTokenAsync("[REDACTED-kv_secret]");

            if ([REDACTED-kv_secret] is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", [REDACTED-kv_secret]);
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
