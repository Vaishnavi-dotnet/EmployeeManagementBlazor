using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using EmployeeManagementBlazor.Business.Interfaces;
using EmployeeManagementBlazor.Business.Models;

namespace EmployeeManagementBlazor.DataAccess.Services;

public sealed class EmployeeApiService(
    HttpClient httpClient,
    IApiAccessTokenProvider tokenProvider) : IEmployeeApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private async Task AddBearerTokenAsync(CancellationToken cancellationToken)
    {
        var token = await tokenProvider.GetAccessTokenAsync(cancellationToken);
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<IReadOnlyList<EmployeeResponseDto>> GetEmployeesAsync(
        CancellationToken cancellationToken = default)
    {
        await AddBearerTokenAsync(cancellationToken);
        return await httpClient.GetFromJsonAsync<List<EmployeeResponseDto>>(
                   "api/employees", JsonOptions, cancellationToken) ?? [];
    }

    // The API contract exposes GET all, not a public GET-by-id route.
    public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(
        int id, CancellationToken cancellationToken = default)
    {
        var employees = await GetEmployeesAsync(cancellationToken);
        return employees.FirstOrDefault(employee => employee.EmployeeId == id);
    }

    public async Task<EmployeeResponseDto> CreateEmployeeAsync(
        EmployeeRequestDto employee, CancellationToken cancellationToken = default)
    {
        await AddBearerTokenAsync(cancellationToken);
        using var response = await httpClient.PostAsJsonAsync(
            "api/employees", employee, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EmployeeResponseDto>(
                   JsonOptions, cancellationToken)
               ?? throw new InvalidOperationException("The API did not return the created employee.");
    }

    public async Task<EmployeeResponseDto> UpdateEmployeeAsync(
        int id, EmployeeRequestDto employee, CancellationToken cancellationToken = default)
    {
        await AddBearerTokenAsync(cancellationToken);
        using var response = await httpClient.PutAsJsonAsync(
            $"api/employees/{id}", employee, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EmployeeResponseDto>(
                   JsonOptions, cancellationToken)
               ?? throw new InvalidOperationException("The API did not return the updated employee.");
    }

    public async Task PatchEmployeeAsync(
        int id, EmployeePatchDto employee, CancellationToken cancellationToken = default)
    {
        await AddBearerTokenAsync(cancellationToken);
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/employees/{id}")
        {
            Content = JsonContent.Create(employee, options: JsonOptions)
        };
        using var response = await httpClient.SendAsync(request, cancellationToken);
        EnsureSuccessOrNotFound(response, id);
    }

    public async Task DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default)
    {
        await AddBearerTokenAsync(cancellationToken);
        using var response = await httpClient.DeleteAsync($"api/employees/{id}", cancellationToken);
        EnsureSuccessOrNotFound(response, id);
    }

    private static void EnsureSuccessOrNotFound(HttpResponseMessage response, int id)
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new KeyNotFoundException($"Employee {id} was not found.");

        response.EnsureSuccessStatusCode();
    }
}
