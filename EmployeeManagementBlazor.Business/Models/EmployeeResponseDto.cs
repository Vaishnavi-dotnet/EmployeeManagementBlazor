namespace EmployeeManagementBlazor.Business.Models;

/// <summary>
/// Response contract returned by GET, POST and PUT /api/employees.
/// </summary>
public sealed class EmployeeResponseDto
{
    public int EmployeeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = [];
}
