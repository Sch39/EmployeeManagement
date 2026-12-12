using EmployeeManagement.Api.DTOs.Requests;
using EmployeeManagement.Api.DTOs.Responses;
using EmployeeManagement.Core.Models;

namespace EmployeeManagement.Api.DTOs.Mapping;

public static class EmployeeMapper
{
    public static Employee ToEntity(CreateEmployeeRequest request)
    {
        return new Employee
        {
            Name = request.Name,
            Email = request.Email,
            Department = request.Department,
            Salary = request.Salary,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
    }

    public static void ApplyUpdate(Employee employee, UpdateEmployeeRequest request)
    {
        employee.Name = request.Name;
        employee.Email = request.Email;
        employee.Department = request.Department;
        employee.Salary = request.Salary;
        employee.UpdatedAt = DateTime.UtcNow;
    }

    public static EmployeeResponse ToResponse(Employee employee)
    {
        return new EmployeeResponse
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            Salary = employee.Salary,
            CreatedAt = employee.CreatedAt,
            UpdatedAt = employee.UpdatedAt
        };
    }
}