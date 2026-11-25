using EmployeeManagementBlazor.Business.Interfaces;

namespace EmployeeManagementBlazor.DataAccess.Authentication;

/// <summary>
/// Intentionally incomplete. Replace with a Microsoft.Identity.Web token-acquisition
/// implementation after creating the single-tenant Entra app registrations and API scope.
/// </summary>
public sealed class EntraApiAccessTokenProviderPlaceholder : IApiAccessTokenProvider
{
    public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
        => throw new InvalidOperationException(
            "Entra ID API token acquisition is not configured yet. Complete the identity phase before calling protected API endpoints.");
}
