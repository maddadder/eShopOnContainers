using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Microsoft.eShopOnContainers.Services.Identity.API.Models.ManageViewModels
{
    public class IndexViewModel
    {
        public bool Has[REDACTED-kv_secret] { get; set; }

        public IList<UserLoginInfo> Logins { get; set; }

        public string PhoneNumber { get; set; }

        public bool TwoFactor { get; set; }

        public bool BrowserRemembered { get; set; }
    }
}
