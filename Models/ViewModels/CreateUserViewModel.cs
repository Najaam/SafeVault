using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models.ViewModels
{
    public class CreateUserViewModel : IValidatableObject
    {
        public string? Id { get; set; } // Needed for editing

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Username { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }

        // ✅ Custom validation logic
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            bool isEdit = !string.IsNullOrEmpty(Id);
            if (isEdit)
            {
                // Editing: Id must be present and valid
                if (string.IsNullOrWhiteSpace(Id))
                {
                    yield return new ValidationResult("Id is required for editing.", new[] { nameof(Id) });
                }
            }
            else
            {
                // Creating: Password must be present
                if (string.IsNullOrWhiteSpace(Password))
                {
                    yield return new ValidationResult("Password is required when creating a user.", new[] { nameof(Password) });
                }
            }

        }
    }
}