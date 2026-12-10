using RecruitmentERP.Domain.Common;

namespace RecruitmentERP.Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; private set; }
    public string Mobile { get; private set; }
    public string City { get; private set; }
    public DateTime RegisteredAt { get; private set; }

    // Navigation property
    public virtual ICollection<RecruitmentOrder> Orders { get; private set; }

    // Private constructor for EF
    private Customer() 
    {
        Orders = new List<RecruitmentOrder>();
    }

    // Factory method (DDD pattern)
    public static Customer Create(string name, string mobile, string city)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required", nameof(name));
        
        if (string.IsNullOrWhiteSpace(mobile))
            throw new ArgumentException("Customer mobile is required", nameof(mobile));

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("Customer city is required", nameof(city));

        return new Customer
        {
            Name = name,
            Mobile = mobile,
            City = city,
            RegisteredAt = DateTime.UtcNow
        };
    }

    // Business logic methods
    public void UpdateDetails(string name, string mobile, string city)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Name = name;
        
        if (!string.IsNullOrWhiteSpace(mobile))
            Mobile = mobile;
        
        if (!string.IsNullOrWhiteSpace(city))
            City = city;
    }
}
