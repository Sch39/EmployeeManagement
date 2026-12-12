using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs.Requests;

public class CreateEmployeeRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [Range(0, 1000000000)]
    public decimal Salary { get; set; }
}