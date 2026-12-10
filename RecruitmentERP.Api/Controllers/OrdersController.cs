using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentERP.Application.DTOs;
using RecruitmentERP.Application.Interfaces;
using RecruitmentERP.Domain.Entities;
using RecruitmentERP.Domain.Enums;
using RecruitmentERP.Infrastructure.Data;
using System.Security.Claims;

namespace RecruitmentERP.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppDbContext _context;

    public OrdersController(IUnitOfWork unitOfWork, AppDbContext context)
    {
        _unitOfWork = unitOfWork;
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    private string GetCurrentUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value ?? "";
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            var currentRole = GetCurrentUserRole();

            var query = _context.RecruitmentOrders
                .Include(o => o.Customer)
                .Include(o => o.AssignedUser)
                .Include(o => o.ForeignOffice)
                .AsQueryable();

            if (currentRole == "Sales")
            {
                query = query.Where(o => o.AssignedUserId == currentUserId);
            }
            else if (currentRole == "Operations")
            {
                query = query.Where(o => o.Status >= OrderStatus.Processing);
            }

            var orders = await query.ToListAsync();

            var orderDtos = orders.Select(o => new OrderDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer.Name,
                Nationality = o.Nationality,
                Occupation = o.Occupation,
                CreatedAt = o.CreatedAt,
                AssignedUserId = o.AssignedUserId,
                AssignedUserName = o.AssignedUser.Name,
                ForeignOfficeId = o.ForeignOfficeId,
                ForeignOfficeName = o.ForeignOffice?.Name ?? "",
                Status = o.Status,
                StatusText = o.Status.ToString(),
                Notes = o.Notes
            });

            return Ok(orderDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving orders", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        try
        {
            var order = await _context.RecruitmentOrders
                .Include(o => o.Customer)
                .Include(o => o.AssignedUser)
                .Include(o => o.ForeignOffice)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            var currentUserId = GetCurrentUserId();
            var currentRole = GetCurrentUserRole();

            if (currentRole == "Sales" && order.AssignedUserId != currentUserId)
            {
                return Forbid();
            }

            if (currentRole == "Operations" && order.Status < OrderStatus.Processing)
            {
                return Forbid();
            }

            var orderDto = new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.Name,
                Nationality = order.Nationality,
                Occupation = order.Occupation,
                CreatedAt = order.CreatedAt,
                AssignedUserId = order.AssignedUserId,
                AssignedUserName = order.AssignedUser.Name,
                ForeignOfficeId = order.ForeignOfficeId,
                ForeignOfficeName = order.ForeignOffice?.Name ?? "",
                Status = order.Status,
                StatusText = order.Status.ToString(),
                Notes = order.Notes
            };

            return Ok(orderDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving order", error = ex.Message });
        }
    }

    [HttpGet("{id}/logs")]
    public async Task<ActionResult<IEnumerable<OrderStatusLogDto>>> GetOrderLogs(int id)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null)
                return NotFound(new { message = "Order not found" });

            var currentUserId = GetCurrentUserId();
            var currentRole = GetCurrentUserRole();

            if (currentRole == "Sales" && order.AssignedUserId != currentUserId)
            {
                return Forbid();
            }

            if (currentRole == "Operations" && order.Status < OrderStatus.Processing)
            {
                return Forbid();
            }

            var logs = await _context.OrderStatusLogs
                .Include(l => l.ChangedByUser)
                .Where(l => l.OrderId == id)
                .OrderByDescending(l => l.ChangedAt)
                .ToListAsync();

            var logDtos = logs.Select(l => new OrderStatusLogDto
            {
                Id = l.Id,
                OrderId = l.OrderId,
                OldStatus = l.OldStatus,
                OldStatusText = l.OldStatus.ToString(),
                NewStatus = l.NewStatus,
                NewStatusText = l.NewStatus.ToString(),
                ChangedByUserId = l.ChangedByUserId,
                ChangedByUserName = l.ChangedByUser.Name,
                ChangedAt = l.ChangedAt
            });

            return Ok(logDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving order logs", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Sales")]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto dto)
    {
        try
        {
            var lastOrder = await _context.RecruitmentOrders
                .OrderByDescending(o => o.Id)
                .FirstOrDefaultAsync();

            var nextOrderNumber = lastOrder != null 
                ? (int.Parse(lastOrder.OrderNumber) + 1).ToString() 
                : "1001";

            var order = RecruitmentOrder.Create(
                nextOrderNumber,
                dto.CustomerId,
                dto.Nationality,
                dto.Occupation,
                dto.AssignedUserId,
                dto.ForeignOfficeId,
                dto.Notes
            );

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            var createdOrder = await _context.RecruitmentOrders
                .Include(o => o.Customer)
                .Include(o => o.AssignedUser)
                .Include(o => o.ForeignOffice)
                .FirstOrDefaultAsync(o => o.Id == order.Id);

            var orderDto = new OrderDto
            {
                Id = createdOrder!.Id,
                OrderNumber = createdOrder.OrderNumber,
                CustomerId = createdOrder.CustomerId,
                CustomerName = createdOrder.Customer.Name,
                Nationality = createdOrder.Nationality,
                Occupation = createdOrder.Occupation,
                CreatedAt = createdOrder.CreatedAt,
                AssignedUserId = createdOrder.AssignedUserId,
                AssignedUserName = createdOrder.AssignedUser.Name,
                ForeignOfficeId = createdOrder.ForeignOfficeId,
                ForeignOfficeName = createdOrder.ForeignOffice?.Name ?? "",
                Status = createdOrder.Status,
                StatusText = createdOrder.Status.ToString(),
                Notes = createdOrder.Notes
            };

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, orderDto);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error creating order", error = ex.Message });
        }
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<OrderDto>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        try
        {
            var order = await _context.RecruitmentOrders
                .Include(o => o.Customer)
                .Include(o => o.AssignedUser)
                .Include(o => o.ForeignOffice)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            var currentUserId = GetCurrentUserId();
            var currentRole = GetCurrentUserRole();

            if (currentRole == "Sales" && order.AssignedUserId != currentUserId)
            {
                return Forbid();
            }

            if (currentRole == "Operations" && order.Status < OrderStatus.Processing)
            {
                return Forbid();
            }

            var user = await _unitOfWork.Users.GetByIdAsync(currentUserId);
            if (user != null && !user.CanUpdateOrderStatus(dto.NewStatus))
            {
                return Forbid();
            }

            var log = order.UpdateStatus(dto.NewStatus, currentUserId);
            await _unitOfWork.SaveChangesAsync();

            var orderDto = new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.Name,
                Nationality = order.Nationality,
                Occupation = order.Occupation,
                CreatedAt = order.CreatedAt,
                AssignedUserId = order.AssignedUserId,
                AssignedUserName = order.AssignedUser.Name,
                ForeignOfficeId = order.ForeignOfficeId,
                ForeignOfficeName = order.ForeignOffice?.Name ?? "",
                Status = order.Status,
                StatusText = order.Status.ToString(),
                Notes = order.Notes
            };

            return Ok(orderDto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error updating order status", error = ex.Message });
        }
    }

    [HttpPut("{id}/assign")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> ReassignOrder(int id, [FromBody] int newUserId)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null)
                return NotFound(new { message = "Order not found" });

            var user = await _unitOfWork.Users.GetByIdAsync(newUserId);
            if (user == null)
                return BadRequest(new { message = "User not found" });

            order.ReassignUser(newUserId);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Order reassigned successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error reassigning order", error = ex.Message });
        }
    }
}
