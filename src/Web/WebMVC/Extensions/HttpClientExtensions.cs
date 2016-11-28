using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.eShopOnContainers.WebMVC.Extensions
{
    public static class HttpClientExtensions
    {
        public static void SetBasicAuthentication(this HttpClient client, string userName, string [REDACTED-kv_secret])
        {
            client.DefaultRequestHeaders.Authorization = new BasicAuthenticationHeaderValue(userName, [REDACTED-kv_secret]);
        }

        public static void SetToken(this HttpClient client, string scheme, string token)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(scheme, token);
        }

        public static void SetBearerToken(this HttpClient client, string token)
        {
            client.SetToken(JwtConstants.TokenType, token);
        }
    }

    public class BasicAuthenticationHeaderValue : AuthenticationHeaderValue
    {
        public BasicAuthenticationHeaderValue(string userName, string [REDACTED-kv_secret])
            : base("Basic", EncodeCredential(userName, [REDACTED-kv_secret]))
        { }

        private static string EncodeCredential(string userName, string [REDACTED-kv_secret])
        {
            Encoding encoding = Encoding.GetEncoding("iso-8859-1");
            string credential = String.Format("{0}:{1}", userName, [REDACTED-kv_secret]);

            return Convert.ToBase64String(encoding.GetBytes(credential));
        }
    }
}
