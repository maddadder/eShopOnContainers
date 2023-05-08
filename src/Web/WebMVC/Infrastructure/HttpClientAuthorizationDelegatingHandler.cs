namespace WebMVC.Infrastructure;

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
        var [REDACTED-kv_secret] = await _httpContextAccessor.HttpContext.GetTokenAsync("[REDACTED-kv_secret]");

        if ([REDACTED-kv_secret] is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", [REDACTED-kv_secret]);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
