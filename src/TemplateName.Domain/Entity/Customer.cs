namespace TemplateName.Domain;

public class Customer
{
    /// <summary>
    /// Primary key.
    /// </summary>
    public int ID { get; private set; }

    /// <summary>
    /// External unique identifier.
    /// </summary>
    public Guid ExternalID { get; private set; }

    /// <summary>
    /// Customer name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Customer email.
    /// </summary>
    public Email Email { get; private set; }

    /// <summary>
    /// Customer phone number.
    /// </summary>
    public PhoneNumber PhoneNumber { get; private set; }


    protected Customer()
    {
        Name = null!;
        Email = null!;
        PhoneNumber = null!;
    }

    internal Customer(string name, Email email, PhoneNumber phoneNumber, Guid externalID)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        PhoneNumber = phoneNumber ?? throw new ArgumentNullException(nameof(phoneNumber));
        ExternalID = externalID;
    }



}
