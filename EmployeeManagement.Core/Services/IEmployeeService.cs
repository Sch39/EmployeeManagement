using EmployeeManagement.Core.Models;

namespace EmployeeManagement.Core.Services;

public interface IEmployeeService
{
    IEnumerable<Employee> GetAll();

    Employee? GetById(int id);

    Employee Create(Employee employee);

    bool Update(int id, Employee employee);

    void Delete(int id);
}