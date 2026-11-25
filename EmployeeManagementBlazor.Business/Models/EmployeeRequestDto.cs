using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementBlazor.Business.Models;

/// <summary>
/// Request contract used by POST and PUT /api/employees.
/// </summary>
public sealed class EmployeeRequestDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [Required, MinLength(3, ErrorMessage = "An employee must have at least three skills.")]
    public List<string> Skills { get; set; } = ["", "", ""];
}
