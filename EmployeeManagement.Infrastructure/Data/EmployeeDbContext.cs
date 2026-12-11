using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Core.Models;
namespace EmployeeManagement.Infrastructure.Data;

public class EmployeeDbContext : DbContext
{
    public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
}