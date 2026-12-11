using System.ComponentModel.DataAnnotations;

namespace CarRentalManagement.API.Validation;

public class ETBAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        if(value is not decimal amount || amount <= 0)
        {
            return new ValidationResult("Amount must be a positive decimal value.");
        }
        if(decimal.Round(amount, 2) != amount)
        {
            return new ValidationResult("Amount must have at most two decimal places.");
        }
        return ValidationResult.Success;
    }

}