using RecruitmentERP.Domain.Common;
using RecruitmentERP.Domain.Enums;

namespace RecruitmentERP.Domain.Entities;

public class OrderStatusLog : BaseEntity
{
    public int OrderId { get; private set; }
    public OrderStatus OldStatus { get; private set; }
    public OrderStatus NewStatus { get; private set; }
    public int ChangedByUserId { get; private set; }
    public DateTime ChangedAt { get; private set; }

    // Navigation properties
    public virtual RecruitmentOrder Order { get; private set; }
    public virtual User ChangedByUser { get; private set; }

    // Private constructor for EF
    private OrderStatusLog() { }

    // Factory method
    public static OrderStatusLog Create(
        int orderId,
        OrderStatus oldStatus,
        OrderStatus newStatus,
        int changedByUserId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID", nameof(orderId));

        if (changedByUserId <= 0)
            throw new ArgumentException("Invalid user ID", nameof(changedByUserId));

        return new OrderStatusLog
        {
            OrderId = orderId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow
        };
    }
}
