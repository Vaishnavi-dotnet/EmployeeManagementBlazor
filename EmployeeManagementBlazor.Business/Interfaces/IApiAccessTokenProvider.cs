namespace EmployeeManagementBlazor.Business.Interfaces;

/// <summary>
/// Supplies a delegated access token for the EmployeeManagementAPI.
/// Implement this with Microsoft.Identity.Web / Entra ID during the identity phase.
/// Tokens must remain server-side and must never be placed in browser storage.
/// </summary>
public interface IApiAccessTokenProvider
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}
