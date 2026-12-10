namespace RecruitmentERP.Application.DTOs;

public class DashboardDto
{
    public int TotalOrders { get; set; }
    public int NewOrders { get; set; }
    public int ProcessingOrders { get; set; }
    public int ArrivedOrders { get; set; }
    public Dictionary<string, int> OrdersByNationality { get; set; }
    public Dictionary<string, int> OrdersByOffice { get; set; }
}
