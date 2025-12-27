using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class SizeAttribute : ValidationAttribute
    {
        public int Min { get; set; } = 0;
        public int Max { get; set; } = int.MaxValue;

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is null)
                return ValidationResult.Success; // Bean Validation behavior

            int length = value switch
            {
                string s => s.Length,
                ICollection c => c.Count,
                IEnumerable e => GetEnumerableCount(e),
                _ => -1
            };

            if (length < 0)
                return new ValidationResult("Unsupported type for Size validation.");

            if (length < Min || length > Max)
            {
                return new ValidationResult(
                    ErrorMessage ?? $"Size must be between {Min} and {Max}."
                );
            }

            return ValidationResult.Success;
        }

        private static int GetEnumerableCount(IEnumerable enumerable)
        {
            int count = 0;
            foreach (var _ in enumerable)
                count++;
            return count;
        }
    }
}