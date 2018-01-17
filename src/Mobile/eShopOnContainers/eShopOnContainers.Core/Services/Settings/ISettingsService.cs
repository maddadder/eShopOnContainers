namespace eShopOnContainers.Core.Services.Settings
{
    public interface ISettingsService
    {
        string Auth[REDACTED-kv_secret] { get; set; }
        string AuthIdToken { get; set; }
        bool UseMocks { get; set; }
        string UrlBase { get; set; }
        bool UseFakeLocation { get; set; }
        string Latitude { get; set; }
        string Longitude { get; set; }
        bool AllowGpsLocation { get; set; }
    }
}
