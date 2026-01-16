using System;
using System.ComponentModel.DataAnnotations;

namespace _2IS225_Project_EnvironmentCrime.Validations
{
    public class ValidDateRangeAttribute : ValidationAttribute
    {
        private readonly DateTime minDate = new DateTime(1900, 1, 1);
        private readonly DateTime maxDate = DateTime.Now;

        public ValidDateRangeAttribute()
            : base($"Datumet måste vara mellan {new DateTime(1900, 1, 1):yyyy-MM-dd} och {DateTime.Now:yyyy-MM-dd}.")
        {
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is not null && value is DateTime date)
            {
                var dateOnly = date.Date;
                var minDateOnly = minDate.Date;
                var maxDateOnly = maxDate.Date;

                return (dateOnly < minDateOnly || dateOnly > maxDateOnly)
                    ? new ValidationResult(ErrorMessage)
                    : ValidationResult.Success;
            }

            return new ValidationResult("Invalid date format.");
        }
    }
}
