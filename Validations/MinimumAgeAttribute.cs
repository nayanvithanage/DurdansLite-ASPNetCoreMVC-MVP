using System.ComponentModel.DataAnnotations;

namespace DurdansLite.Validations
{
    public class MinimumAgeAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;

        public MinimumAgeAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime dateOfBirth)
            {
                var age = DateTime.Today.Year - dateOfBirth.Year;
                if (age < _minimumAge)
                    return new ValidationResult($"Minimum age is {_minimumAge}.");
            }
            return ValidationResult.Success;
        }
    }
}
