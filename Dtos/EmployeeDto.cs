namespace EmployeesApi.Dtos;

using EmployeesApi.Models;

public class EmployeeDto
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

    public EmployeeDto() { }

    public EmployeeDto(Employee employee)
    {
        Id = employee.Id;
        LastName = employee.LastName;
        FirstName = employee.FirstName;
        MiddleName = employee.MiddleName;
        Position = employee.Position;
        Department = employee.Department;
        HireDate = employee.HireDate;
        Salary = employee.Salary;
        Phone = employee.Phone;
    }
}