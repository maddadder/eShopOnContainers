using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Microsoft.eShopOnContainers.Services.Identity.API.Models.ManageViewModels
{
    public record IndexViewModel
    {
        public bool Has[REDACTED-kv_secret] { get; init; }

        public IList<UserLoginInfo> Logins { get; init; }

        public string PhoneNumber { get; init; }

        public bool TwoFactor { get; init; }

        public bool BrowserRemembered { get; init; }
    }
}
