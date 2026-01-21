namespace DapperCRUD.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Email { get; set; }
    public decimal Salary { get; set; }
    public int Company_Id { get; set; }
    public Company Company { get; set; }
}
