using System.ComponentModel.DataAnnotations;

namespace Microsoft.eShopOnContainers.Services.Identity.API.Models.ManageViewModels
{
    public record Change[REDACTED-kv_secret]ViewModel
    {
        [Required]
        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "Current [REDACTED-kv_secret]")]
        public string Old[REDACTED-kv_secret] { get; init; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "New [REDACTED-kv_secret]")]
        public string New[REDACTED-kv_secret] { get; init; }

        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "Confirm new [REDACTED-kv_secret]")]
        [Compare("New[REDACTED-kv_secret]", ErrorMessage = "The new [REDACTED-kv_secret] and confirmation [REDACTED-kv_secret] do not match.")]
        public string Confirm[REDACTED-kv_secret] { get; init; }
    }
}
