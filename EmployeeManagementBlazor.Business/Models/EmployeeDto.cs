using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementBlazor.Business.Models;

public sealed class EmployeeDto
{
    public int EmployeeId { get; set; }

    [Required, StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [MinLength(3, ErrorMessage = "Please enter at least three skills.")]
    public List<string> Skills { get; set; } = ["", "", ""];
}
