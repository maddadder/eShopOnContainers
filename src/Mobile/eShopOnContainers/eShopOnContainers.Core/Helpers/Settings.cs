using Plugin.Settings;
using Plugin.Settings.Abstractions;

namespace eShopOnContainers.Core.Helpers
{
    /// <summary>
    /// This is the Settings static class that can be used in your Core solution or in any
    /// of your client applications. All settings are laid out the same exact way with getters
    /// and setters. 
    /// </summary>
    public static class Settings
    {
        private static ISettings AppSettings
        {
            get
            {
                return CrossSettings.Current;
            }
        }

        #region Setting Constants

        private const string [REDACTED-kv_secret]";
        private const string IdToken = "id_token";
        private static readonly string [REDACTED-kv_secret]Default = string.Empty;
        private static readonly string IdTokenDefault = string.Empty;

        #endregion


        public static string Auth[REDACTED-kv_secret]
        {
            get
            {
                return AppSettings.GetValueOrDefault<string>([REDACTED-kv_secret], [REDACTED-kv_secret]Default);
            }
            set
            {
                AppSettings.AddOrUpdateValue<string>([REDACTED-kv_secret], value);
            }
        }

        public static string AuthIdToken
        {
            get
            {
                return AppSettings.GetValueOrDefault<string>(IdToken, IdTokenDefault);
            }
            set
            {
                AppSettings.AddOrUpdateValue<string>(IdToken, value);
            }
        }
    }
}