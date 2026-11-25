using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementBlazor.Business.Models;

/// <summary>
/// Partial-update contract used by PATCH /api/employees/{id}.
/// Null properties are omitted from the request JSON.
/// </summary>
public sealed class EmployeePatchDto
{
    [StringLength(100)]
    public string? Name { get; set; }

    [EmailAddress, StringLength(256)]
    public string? Email { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }
}
