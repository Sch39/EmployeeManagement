using EmployeeManagement.Core.Models;

namespace EmployeeManagement.Core.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<Employee>> GetAllAsync(
            CancellationToken cancellationToken);

    Task<Employee?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<Employee> CreateAsync(
        Employee employee,
        CancellationToken cancellationToken);

    Task<bool> UpdateAsync(
        int id,
        Employee employee,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}