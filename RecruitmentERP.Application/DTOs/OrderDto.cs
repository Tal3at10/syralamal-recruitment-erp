using RecruitmentERP.Domain.Enums;

namespace RecruitmentERP.Application.DTOs;

public class OrderDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string Nationality { get; set; }
    public string Occupation { get; set; }
    public DateTime CreatedAt { get; set; }
    public int AssignedUserId { get; set; }
    public string AssignedUserName { get; set; }
    public int? ForeignOfficeId { get; set; }
    public string ForeignOfficeName { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusText { get; set; }
    public string Notes { get; set; }
}

public class CreateOrderDto
{
    public int CustomerId { get; set; }
    public string Nationality { get; set; }
    public string Occupation { get; set; }
    public int AssignedUserId { get; set; }
    public int? ForeignOfficeId { get; set; }
    public string Notes { get; set; }
}

public class UpdateOrderStatusDto
{
    public OrderStatus NewStatus { get; set; }
}

public class OrderStatusLogDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public OrderStatus OldStatus { get; set; }
    public string OldStatusText { get; set; }
    public OrderStatus NewStatus { get; set; }
    public string NewStatusText { get; set; }
    public int ChangedByUserId { get; set; }
    public string ChangedByUserName { get; set; }
    public DateTime ChangedAt { get; set; }
}
