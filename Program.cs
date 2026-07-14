using Microsoft.EntityFrameworkCore;
using EmployeesApi.Data;
using EmployeesApi.Dtos;
using EmployeesApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EmployeeDbContext>(options =>
    options.UseInMemoryDatabase("EmployeesDb"));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

var app = builder.Build();

var employeesGroup = app.MapGroup("/api/employees");

// Get All Employees
employeesGroup.MapGet("/", async (EmployeeDbContext db) =>
{
    var employees = await db.Employees
        .Select(e => new EmployeeDto(e))
        .ToListAsync();
    return Results.Ok(employees);
});

// Get Employee by id
employeesGroup.MapGet("/{id}", async (int id, EmployeeDbContext db) =>
{
    var employee = await db.Employees.FindAsync(id);
    if (employee is null)
        return Results.NotFound();
    return Results.Ok(new EmployeeDto(employee));
});

// Create Employee
employeesGroup.MapPost("/", async (EmployeeDto dto, EmployeeDbContext db) =>
{
    var employee = new Employee
    {
        LastName = dto.LastName,
        FirstName = dto.FirstName,
        MiddleName = dto.MiddleName,
        Position = dto.Position,
        Department = dto.Department,
        HireDate = dto.HireDate,
        Salary = dto.Salary,
        Phone = dto.Phone
    };

    db.Employees.Add(employee);
    await db.SaveChangesAsync();

    return Results.Created($"/api/employees/{employee.Id}", new EmployeeDto(employee));
});

// Update Employee
employeesGroup.MapPut("/{id}", async (int id, EmployeeDto dto, EmployeeDbContext db) =>
{
    var employee = await db.Employees.FindAsync(id);
    if (employee is null)
        return Results.NotFound();

    employee.LastName = dto.LastName;
    employee.FirstName = dto.FirstName;
    employee.MiddleName = dto.MiddleName;
    employee.Position = dto.Position;
    employee.Department = dto.Department;
    employee.HireDate = dto.HireDate;
    employee.Salary = dto.Salary;
    employee.Phone = dto.Phone;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Delete Employee
employeesGroup.MapDelete("/{id}", async (int id, EmployeeDbContext db) =>
{
    var employee = await db.Employees.FindAsync(id);
    if (employee is null)
        return Results.NotFound();

    db.Employees.Remove(employee);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Create 5 Employees
employeesGroup.MapPost("/batch", async (List<EmployeeDto> dtos, EmployeeDbContext db) =>
{
    var employees = new List<Employee>();
    foreach (var dto in dtos)
    {
        var employee = new Employee
        {
            LastName = dto.LastName,
            FirstName = dto.FirstName,
            MiddleName = dto.MiddleName,
            Position = dto.Position,
            Department = dto.Department,
            HireDate = dto.HireDate,
            Salary = dto.Salary,
            Phone = dto.Phone
        };
        employees.Add(employee);
    }
    db.Employees.AddRange(employees);
    await db.SaveChangesAsync();
    var resultDtos = employees.Select(e => new EmployeeDto(e)).ToList();
    return Results.Created("/api/employees/batch", resultDtos);
});

// Delete All Employees
employeesGroup.MapDelete("/", async (EmployeeDbContext db) =>
{
    var allEmployees = await db.Employees.ToListAsync();
    db.Employees.RemoveRange(allEmployees);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();