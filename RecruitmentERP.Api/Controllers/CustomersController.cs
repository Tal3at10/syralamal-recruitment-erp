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
public class CustomersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppDbContext _context;

    public CustomersController(IUnitOfWork unitOfWork, AppDbContext context)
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
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomers([FromQuery] string? search = null)
    {
        try
        {
            IEnumerable<Customer> customers;

            if (!string.IsNullOrWhiteSpace(search))
            {
                customers = await _unitOfWork.Customers.FindAsync(c =>
                    c.Name.Contains(search) ||
                    c.Mobile.Contains(search) ||
                    c.City.Contains(search));
            }
            else
            {
                customers = await _unitOfWork.Customers.GetAllAsync();
            }

            var customerDtos = customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Mobile = c.Mobile,
                City = c.City,
                RegisteredAt = c.RegisteredAt
            });

            return Ok(customerDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving customers", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
    {
        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            var customerDto = new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Mobile = customer.Mobile,
                City = customer.City,
                RegisteredAt = customer.RegisteredAt
            };

            return Ok(customerDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving customer", error = ex.Message });
        }
    }

    [HttpGet("{id}/orders")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetCustomerOrders(int id)
    {
        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            var currentUserId = GetCurrentUserId();
            var currentRole = GetCurrentUserRole();

            var query = _context.RecruitmentOrders
                .Include(o => o.Customer)
                .Include(o => o.AssignedUser)
                .Include(o => o.ForeignOffice)
                .Where(o => o.CustomerId == id);

            if (currentRole == "Sales")
                query = query.Where(o => o.AssignedUserId == currentUserId);
            else if (currentRole == "Operations")
                query = query.Where(o => o.Status >= OrderStatus.Processing);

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
            return StatusCode(500, new { message = "Error retrieving customer orders", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Sales")]
    public async Task<ActionResult<CustomerDto>> CreateCustomer([FromBody] CreateCustomerDto dto)
    {
        try
        {
            var customer = Customer.Create(dto.Name, dto.Mobile, dto.City);

            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            var customerDto = new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Mobile = customer.Mobile,
                City = customer.City,
                RegisteredAt = customer.RegisteredAt
            };

            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customerDto);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error creating customer", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Sales")]
    public async Task<ActionResult<CustomerDto>> UpdateCustomer(int id, [FromBody] UpdateCustomerDto dto)
    {
        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            customer.UpdateDetails(dto.Name, dto.Mobile, dto.City);
            await _unitOfWork.SaveChangesAsync();

            var customerDto = new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Mobile = customer.Mobile,
                City = customer.City,
                RegisteredAt = customer.RegisteredAt
            };

            return Ok(customerDto);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error updating customer", error = ex.Message });
        }
    }
}
