using System.Text.RegularExpressions;

namespace TemplateName.Domain;

public sealed class Email
{
    public string Address { get; private set; }

    private static readonly Regex BasicPattern = new(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

    internal Email(string address)
    {
        // Basic validation, needs to be improved. Like preventing consecutive dots, huge domains, etc.
        if (!IsValidEmail(address))
            throw new ArgumentException("Invalid email.");
            
        Address = address;
    }
    
    public static bool IsValidEmail(string email) => BasicPattern.IsMatch(email);

}
