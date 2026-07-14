namespace EmployeesApi.Models;

public class Employee
{
    public int Id { get; set; } = 0;
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; } = null;
    public string Position { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime HireDate { get; set; } = DateTime.MinValue;
    public decimal Salary { get; set; } = 0m;
    public string? Phone { get; set; } = null;

}