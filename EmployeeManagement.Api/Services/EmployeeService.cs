using EmployeeManagement.Core.Models;
using EmployeeManagement.Core.Services;


namespace EmployeeManagement.Api.Services;

public class EmployeeService: IEmployeeService
{
    private readonly List<Employee> _employees = new List<Employee>
    {
        new Employee
        {
            Id = 1,
            Name = "John Doe",
            Email = "john@example.com",
            Department = "IT",
            Salary = 8000000,
            CreatedAt = DateTime.UtcNow
        },
        new Employee
        {
            Id = 2,
            Name = "Jane Smith",
            Email = "jane@example.com",
            Department = "Finance",
            Salary = 9000000,
            CreatedAt = DateTime.UtcNow
        }
    };

    private int _nextId = 3;

    public IEnumerable<Employee> GetAll()
    {
        return _employees;
    }

    public Employee? GetById(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public Employee Create(Employee employee)
    {
        employee.Id = _nextId++;
        employee.CreatedAt = DateTime.UtcNow;
        _employees.Add(employee);
        return employee;
    }

    public bool Update(int id, Employee employee)
    {
        var existingEmployee = GetById(id);
        if (existingEmployee == null)
        {
            return false;
        }
        existingEmployee.Name = employee.Name;
        existingEmployee.Email = employee.Email;
        existingEmployee.Department = employee.Department;
        existingEmployee.Salary = employee.Salary;
        existingEmployee.UpdatedAt = DateTime.UtcNow;
        return true;
    }

    public void Delete(int id)
    {
        var employee = GetById(id);
        if (employee != null)
        {
            _employees.Remove(employee);
        }
    }
}
