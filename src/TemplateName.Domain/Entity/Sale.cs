namespace TemplateName.Domain;

public class Sale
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
    /// Creation date.
    /// </summary>
    public DateTimeOffset CreateAt { get; private set; }

    /// <summary>
    /// Last update date.   
    /// </summary>
    public DateTimeOffset? UpdateAt { get; private set; }

    /// <summary>
    /// Deletion date.
    /// </summary>
    public DateTimeOffset? DeleteAt { get; private set; }

    /// <summary>
    /// Customer associated with the sale.
    /// </summary>
    public Customer Customer { get; private set; }


    protected Sale()
    {
        Customer = null!;
    }

    internal Sale(Customer customer, Guid externalID)
    {
        ExternalID = externalID;
        CreateAt = DateTimeOffset.UtcNow;
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));        
    }

}
