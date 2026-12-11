using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CarRentalManagement.API.Validation;

public class EthiopianMobileAttribute : ValidationAttribute
{
    private static readonly Regex Pattern =
        new(@"^(?:\+251|0)(?:9|7)\d{8}$",
            RegexOptions.Compiled);

    public EthiopianMobileAttribute() 
    {
        ErrorMessage = "Enter a valid Ethiopian Phone Number";
    }
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        //Required is responsible for empty values
        if (value is null)
            return ValidationResult.Success;

        if(value is not string phone ||
            !Pattern.IsMatch(phone))
        {
            return new ValidationResult(ErrorMessage);
        }

        return ValidationResult.Success;
    }
}

//{
//  "vehicleId": 2,
//  "rentalAgencyId": 2,
//  "renterName": "Abebe",
//  "renterId": 2,
//  "renterPhone": "string",
//  "startDate": "2026-12-11T12:02:15.537Z",
//  "endDate": "2026-12-11T12:02:15.537Z"
//}