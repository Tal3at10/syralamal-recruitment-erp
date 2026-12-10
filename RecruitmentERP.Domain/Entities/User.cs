using RecruitmentERP.Domain.Common;
using RecruitmentERP.Domain.Enums;

namespace RecruitmentERP.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public UserRole Role { get; private set; }

    // Navigation property
    public virtual ICollection<RecruitmentOrder> AssignedOrders { get; private set; }

    // Private constructor for EF
    private User() 
    {
        AssignedOrders = new List<RecruitmentOrder>();
    }

    // Factory method
    public static User Create(string name, string email, string passwordHash, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name is required", nameof(name));
        
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("User email is required", nameof(email));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required", nameof(passwordHash));

        return new User
        {
            Name = name,
            Email = email,
            PasswordHash = passwordHash,
            Role = role
        };
    }

    // Business logic
    public bool CanAccessOrder(RecruitmentOrder order)
    {
        return Role switch
        {
            UserRole.Admin => true,
            UserRole.Sales => order.AssignedUserId == Id,
            UserRole.Operations => order.Status >= OrderStatus.Processing,
            _ => false
        };
    }

    public bool CanUpdateOrderStatus(OrderStatus newStatus)
    {
        return Role switch
        {
            UserRole.Admin => true,
            UserRole.Sales => newStatus <= OrderStatus.CVSelected,
            UserRole.Operations => newStatus >= OrderStatus.Processing,
            _ => false
        };
    }
}
