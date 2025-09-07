using System.Text.RegularExpressions;

namespace TemplateName.Domain;

public class PhoneNumber
{
    public string Number { get; private set; }

    private static readonly Regex CelularBRRegex = new(
    @"^\d{2}9\d{8}$",
    RegexOptions.Compiled);

    internal PhoneNumber(string number)
    {
        // Basic validation, needs to be improved. Like preventing consecutive dots, huge domains, etc.
        if (!IsValidPhoneNumber(number))
            throw new ArgumentException("Invalid phone number.");

        Number = number;
    }
    
    public static bool IsValidPhoneNumber(string number) => string.IsNullOrWhiteSpace(number) && CelularBRRegex.IsMatch(number);

}
