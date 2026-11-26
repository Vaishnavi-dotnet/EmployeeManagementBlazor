using EmployeeManagementBlazor.Business.Interfaces;
using Microsoft.Identity.Web;

namespace EmployeeManagementBlazor.DataAccess.Authentication;

public class EntraApiAccessTokenProvider : IApiAccessTokenProvider
{
    private readonly ITokenAcquisition _tokenAcquisition;

    public EntraApiAccessTokenProvider(
        ITokenAcquisition tokenAcquisition)
    {
        _tokenAcquisition = tokenAcquisition;
    }

    public Task<string> GetAccessTokenAsync(
        CancellationToken cancellationToken = default)
    {
        return _tokenAcquisition.GetAccessTokenForUserAsync(
            new[]
            {
                "api://4d33a777-b508-4b4e-9e88-84ce1eeb0b25/access_as_user"
            });
    }
}