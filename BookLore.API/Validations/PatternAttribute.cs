using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BookLore.API.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class PatternAttribute : ValidationAttribute
    {
        public string RegexPattern { get; }

        public PatternAttribute(string pattern)
        {
            RegexPattern = pattern ?? throw new ArgumentNullException(nameof(pattern));
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is null)
                return ValidationResult.Success; // Java Bean Validation behavior

            string strValue = value as string ?? value.ToString()!;

            if (!Regex.IsMatch(strValue, RegexPattern))
            {
                return new ValidationResult(
                    ErrorMessage ?? $"The field {context.DisplayName} must match pattern '{RegexPattern}'."
                );
            }

            return ValidationResult.Success;
        }
    }
}
