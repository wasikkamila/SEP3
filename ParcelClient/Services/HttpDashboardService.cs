using System.Net.Http.Json;

namespace ParcelClient.Services;

public class HttpDashboardService
{
    private readonly HttpClient httpClient;

    public HttpDashboardService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<DashboardResponse> GetDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<DashboardResponse>(
            "dashboard", cancellationToken)
            ?? throw new Exception("Empty dashboard response");
    }
}

public class DashboardResponse
{
    public List<ParcelResponse> Parcels { get; set; } = new();

    public Dictionary<string, int> StatusCounts { get; set; } = new();
}