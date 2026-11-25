using EmployeeManagementBlazor.Business.Models;

namespace EmployeeManagementBlazor.Business.Interfaces;

public interface IEmployeeApiService
{
    Task<IReadOnlyList<EmployeeResponseDto>> GetEmployeesAsync(CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto employee, CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto> UpdateEmployeeAsync(int id, EmployeeRequestDto employee, CancellationToken cancellationToken = default);
    Task PatchEmployeeAsync(int id, EmployeePatchDto employee, CancellationToken cancellationToken = default);
    Task DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default);
}
