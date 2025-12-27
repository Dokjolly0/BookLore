using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class MaxAttribute(int value) : ValidationAttribute
    {
        public int Value { get; } = value;

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value == null) return ValidationResult.Success;

            if (value is int intValue)
            {
                if (intValue > Value)
                {
                    return new ValidationResult(
                        ErrorMessage ?? $"Value must not exceed {Value}."
                    );
                }

                return ValidationResult.Success;
            }

            return new ValidationResult("Unsupported type for Max validation.");
        }
    }
}
