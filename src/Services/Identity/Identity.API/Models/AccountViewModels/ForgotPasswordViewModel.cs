using System.ComponentModel.DataAnnotations;

namespace Microsoft.eShopOnContainers.Services.Identity.API.Models.AccountViewModels
{
    public record Forgot[REDACTED-kv_secret]ViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; init; }
    }
}
