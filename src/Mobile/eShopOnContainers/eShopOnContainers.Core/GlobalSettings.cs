namespace eShopOnContainers.Core
{
    public static class GlobalSetting
    {
        public const string RegisterWebsite = "http://[REDACTED-public_ip]/Account/Register";

        public const string CatalogEndpoint = "http://[REDACTED-public_ip]:5101/";

        public const string OrdersEndpoint = "http://[REDACTED-public_ip]:5102/";

        public const string BasketEndpoint = "http://[REDACTED-public_ip]:5103/";

        public const string IdentityEndpoint = "http://[REDACTED-public_ip]:5105/connect/authorize";

        public const string LogoutEndpoint = "http://[REDACTED-public_ip]:5105/connect/endsession";

        public const string IdentityCallback = "http://localhost:5003/callback.html";
    }
}