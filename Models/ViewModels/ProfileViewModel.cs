using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models.ViewModels
{
    public class ProfileViewModel : IValidatableObject
    {
        public string Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string PhoneNumber { get; set; } // Optional

        [Required]
        public string Username { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
        // ✅ New: Account status
        public bool IsActive { get; set; }

        // ✅ New: Whether to show the toggle button
        public bool CanToggleActivation { get; set; }

        // Optional: Display label
        public string StatusLabel => IsActive ? "Active" : "Inactive";


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrWhiteSpace(NewPassword) || !string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                if (string.IsNullOrWhiteSpace(NewPassword))
                {
                    yield return new ValidationResult("New password is required.", new[] { nameof(NewPassword) });
                }

                if (string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    yield return new ValidationResult("Please confirm your password.", new[] { nameof(ConfirmPassword) });
                }

                if (NewPassword != ConfirmPassword)
                {
                    yield return new ValidationResult("Passwords do not match.", new[] { nameof(ConfirmPassword) });
                }
            }
        }
    }
}