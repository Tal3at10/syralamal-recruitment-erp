using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentERP.Application.DTOs;
using RecruitmentERP.Application.Interfaces;
using RecruitmentERP.Domain.Entities;
using RecruitmentERP.Infrastructure.Data;

namespace RecruitmentERP.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ForeignOfficesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppDbContext _context;

    public ForeignOfficesController(IUnitOfWork unitOfWork, AppDbContext context)
    {
        _unitOfWork = unitOfWork;
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ForeignOfficeDto>>> GetForeignOffices()
    {
        var offices = await _context.ForeignOffices
            .Include(o => o.Orders)
            .OrderBy(o => o.Name)
            .ToListAsync();

        return Ok(offices.Select(MapOffice).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ForeignOfficeDto>> GetForeignOffice(int id)
    {
        var office = await _context.ForeignOffices
            .Include(o => o.Orders)
            .ThenInclude(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (office == null)
            return NotFound(new { message = "Foreign office not found" });

        return Ok(MapOffice(office));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ForeignOfficeDto>> CreateForeignOffice([FromBody] CreateForeignOfficeDto dto)
    {
        try
        {
            var office = ForeignOffice.Create(dto.Name, dto.Country, dto.ContactInfo ?? string.Empty);
            await _unitOfWork.ForeignOffices.AddAsync(office);
            await _unitOfWork.SaveChangesAsync();
            return Ok(MapOffice(office));
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error creating foreign office", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ForeignOfficeDto>> UpdateForeignOffice(int id, [FromBody] UpdateForeignOfficeDto dto)
    {
        var office = await _unitOfWork.ForeignOffices.GetByIdAsync(id);
        if (office == null)
            return NotFound(new { message = "Foreign office not found" });

        office.UpdateDetails(dto.Name ?? office.Name, dto.Country ?? office.Country, dto.ContactInfo ?? office.ContactInfo);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _context.ForeignOffices
            .Include(o => o.Orders)
            .ThenInclude(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == id);

        return Ok(MapOffice(updated!));
    }

    private static ForeignOfficeDto MapOffice(ForeignOffice office)
    {
        return new ForeignOfficeDto
        {
            Id = office.Id,
            Name = office.Name,
            Country = office.Country,
            ContactInfo = office.ContactInfo,
            OrdersCount = office.Orders?.Count ?? 0,
            Orders = office.Orders?
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new ForeignOfficeOrderDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer?.Name ?? string.Empty,
                    Nationality = o.Nationality,
                    Occupation = o.Occupation,
                    Status = (int)o.Status,
                    StatusText = o.Status.ToString(),
                    CreatedAt = o.CreatedAt
                }).ToList() ?? new List<ForeignOfficeOrderDto>()
        };
    }
}
