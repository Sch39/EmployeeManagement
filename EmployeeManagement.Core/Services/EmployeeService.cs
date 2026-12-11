using EmployeeManagement.Core.Models;
using EmployeeManagement.Core.Repositories;


namespace EmployeeManagement.Core.Services;

public class EmployeeService: IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Employee>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    public Task<Employee?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return _repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<Employee> CreateAsync(
        Employee employee,
        CancellationToken cancellationToken)
    {
        await _repository.AddAsync(employee, cancellationToken);
        return employee;
    }

    public async Task<bool> UpdateAsync(
        int id,
        Employee employee,
        CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(
            id, cancellationToken);

        if (existing is null)
            return false;

        existing.Name = employee.Name;
        existing.Email = employee.Email;
        existing.Department = employee.Department;
        existing.Salary = employee.Salary;

        await _repository.UpdateAsync(existing, cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var employee = await _repository.GetByIdAsync(
            id, cancellationToken);

        if (employee is null)
            return false;

        await _repository.DeleteAsync(employee, cancellationToken);

        return true;
    }
}
