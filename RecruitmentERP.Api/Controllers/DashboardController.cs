using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentERP.Application.DTOs;
using RecruitmentERP.Domain.Enums;
using RecruitmentERP.Infrastructure.Data;

namespace RecruitmentERP.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardDto>> GetDashboardStats()
    {
        try
        {
            var totalOrders = await _context.RecruitmentOrders.CountAsync();
            var newOrders = await _context.RecruitmentOrders.CountAsync(o => o.Status == OrderStatus.New);
            var processingOrders = await _context.RecruitmentOrders.CountAsync(o => o.Status == OrderStatus.Processing);
            var arrivedOrders = await _context.RecruitmentOrders.CountAsync(o => o.Status == OrderStatus.Arrived);

            var ordersByNationality = await _context.RecruitmentOrders
                .GroupBy(o => o.Nationality)
                .Select(g => new { Nationality = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Nationality, x => x.Count);

            var ordersByOffice = await _context.RecruitmentOrders
                .Include(o => o.ForeignOffice)
                .Where(o => o.ForeignOffice != null)
                .GroupBy(o => o.ForeignOffice!.Name)
                .Select(g => new { Office = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Office, x => x.Count);

            var dashboard = new DashboardDto
            {
                TotalOrders = totalOrders,
                NewOrders = newOrders,
                ProcessingOrders = processingOrders,
                ArrivedOrders = arrivedOrders,
                OrdersByNationality = ordersByNationality,
                OrdersByOffice = ordersByOffice
            };

            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving dashboard stats", error = ex.Message });
        }
    }
}
