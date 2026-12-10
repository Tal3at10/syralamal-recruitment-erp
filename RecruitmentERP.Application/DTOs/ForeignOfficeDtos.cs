using System.ComponentModel.DataAnnotations;

namespace RecruitmentERP.Application.DTOs;

public class ForeignOfficeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
    public List<ForeignOfficeOrderDto> Orders { get; set; } = new();
}

public class ForeignOfficeOrderDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Occupation { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateForeignOfficeDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Country { get; set; } = string.Empty;

    public string? ContactInfo { get; set; }
}

public class UpdateForeignOfficeDto
{
    public string? Name { get; set; }
    public string? Country { get; set; }
    public string? ContactInfo { get; set; }
}
