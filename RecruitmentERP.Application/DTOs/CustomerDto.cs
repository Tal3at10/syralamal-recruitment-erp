namespace RecruitmentERP.Application.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Mobile { get; set; }
    public string City { get; set; }
    public DateTime RegisteredAt { get; set; }
}

public class CreateCustomerDto
{
    public string Name { get; set; }
    public string Mobile { get; set; }
    public string City { get; set; }
}

public class UpdateCustomerDto
{
    public string Name { get; set; }
    public string Mobile { get; set; }
    public string City { get; set; }
}
