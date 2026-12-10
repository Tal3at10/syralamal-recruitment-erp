using RecruitmentERP.Domain.Common;
using RecruitmentERP.Domain.Enums;

namespace RecruitmentERP.Domain.Entities;

public class RecruitmentOrder : BaseEntity
{
    public string OrderNumber { get; private set; }
    public int CustomerId { get; private set; }
    public string Nationality { get; private set; }
    public string Occupation { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public int AssignedUserId { get; private set; }
    public int? ForeignOfficeId { get; private set; }
    public OrderStatus Status { get; private set; }
    public string Notes { get; private set; }

    // Navigation properties
    public virtual Customer Customer { get; private set; }
    public virtual User AssignedUser { get; private set; }
    public virtual ForeignOffice? ForeignOffice { get; private set; }
    public virtual ICollection<OrderStatusLog> StatusLogs { get; private set; }

    // Private constructor for EF
    private RecruitmentOrder() 
    {
        StatusLogs = new List<OrderStatusLog>();
    }

    // Factory method
    public static RecruitmentOrder Create(
        string orderNumber,
        int customerId,
        string nationality,
        string occupation,
        int assignedUserId,
        int? foreignOfficeId = null,
        string notes = null)
    {
        if (string.IsNullOrWhiteSpace(orderNumber))
            throw new ArgumentException("Order number is required", nameof(orderNumber));

        if (customerId <= 0)
            throw new ArgumentException("Invalid customer ID", nameof(customerId));

        if (string.IsNullOrWhiteSpace(nationality))
            throw new ArgumentException("Nationality is required", nameof(nationality));

        if (string.IsNullOrWhiteSpace(occupation))
            throw new ArgumentException("Occupation is required", nameof(occupation));

        if (assignedUserId <= 0)
            throw new ArgumentException("Invalid assigned user ID", nameof(assignedUserId));

        return new RecruitmentOrder
        {
            OrderNumber = orderNumber,
            CustomerId = customerId,
            Nationality = nationality,
            Occupation = occupation,
            AssignedUserId = assignedUserId,
            ForeignOfficeId = foreignOfficeId,
            Status = OrderStatus.New,
            Notes = notes ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Business logic methods
    public OrderStatusLog UpdateStatus(OrderStatus newStatus, int changedByUserId)
    {
        if (newStatus == Status)
            throw new InvalidOperationException("New status must be different from current status");

        var oldStatus = Status;
        Status = newStatus;

        var log = OrderStatusLog.Create(Id, oldStatus, newStatus, changedByUserId);
        StatusLogs.Add(log);

        return log;
    }

    public void UpdateNotes(string notes)
    {
        Notes = notes ?? string.Empty;
    }

    public void AssignToOffice(int foreignOfficeId)
    {
        if (foreignOfficeId <= 0)
            throw new ArgumentException("Invalid foreign office ID", nameof(foreignOfficeId));

        ForeignOfficeId = foreignOfficeId;
    }

    public void ReassignUser(int newUserId)
    {
        if (newUserId <= 0)
            throw new ArgumentException("Invalid user ID", nameof(newUserId));

        AssignedUserId = newUserId;
    }
}
