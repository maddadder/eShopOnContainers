using System.ComponentModel.DataAnnotations;

namespace Microsoft.eShopOnContainers.Services.Identity.API.Models.AccountViewModels
{
    public record RegisterViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; init; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "[REDACTED-kv_secret]")]
        public string [REDACTED-kv_secret] { get; init; }

        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "Confirm [REDACTED-kv_secret]")]
        [Compare("[REDACTED-kv_secret]", ErrorMessage = "The [REDACTED-kv_secret] and confirmation [REDACTED-kv_secret] do not match.")]
        public string Confirm[REDACTED-kv_secret] { get; init; }

        public ApplicationUser User { get; init; }
    }
}
