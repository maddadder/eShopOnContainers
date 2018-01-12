using Newtonsoft.Json;

namespace eShopOnContainers.Core.Models.Token
{
    public class UserToken
    {
        [JsonProperty("id_token")]
        public string IdToken { get; set; }

		[JsonProperty("[REDACTED-kv_secret]")]
        public string [REDACTED-kv_secret] { get; set; }

		[JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

		[JsonProperty("token_type")]
        public string TokenType { get; set; }

		[JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }
    }
}
