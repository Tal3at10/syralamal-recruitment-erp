using RecruitmentERP.Domain.Common;

namespace RecruitmentERP.Domain.Entities;

public class ForeignOffice : BaseEntity
{
    public string Name { get; private set; }
    public string Country { get; private set; }
    public string ContactInfo { get; private set; }

    // Navigation property
    public virtual ICollection<RecruitmentOrder> Orders { get; private set; }

    // Private constructor for EF
    private ForeignOffice() 
    {
        Orders = new List<RecruitmentOrder>();
    }

    // Factory method
    public static ForeignOffice Create(string name, string country, string contactInfo)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Office name is required", nameof(name));
        
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country is required", nameof(country));

        return new ForeignOffice
        {
            Name = name,
            Country = country,
            ContactInfo = contactInfo ?? string.Empty
        };
    }

    public void UpdateDetails(string name, string country, string contactInfo)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Name = name;
        
        if (!string.IsNullOrWhiteSpace(country))
            Country = country;
        
        ContactInfo = contactInfo ?? string.Empty;
    }
}
