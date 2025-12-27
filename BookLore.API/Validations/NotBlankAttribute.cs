using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Validations
{
    public sealed class NotBlankAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is string s && !string.IsNullOrWhiteSpace(s))
                return ValidationResult.Success;

            return new ValidationResult(ErrorMessage ?? "Field must not be blank.");
        }
    }
}
