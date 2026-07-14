using Microsoft.EntityFrameworkCore;
using EmployeesApi.Models;  

namespace EmployeesApi.Data;

public class EmployeeDbContext : DbContext
{
    public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
        : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
}