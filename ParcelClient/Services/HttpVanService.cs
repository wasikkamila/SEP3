using System.Net;
using System.Net.Http.Json;

namespace ParcelClient.Services;

public class HttpVanService
{
    private readonly HttpClient httpClient;

    public HttpVanService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    // Get a suitable van for the destination
    public async Task<VanSuggestionResponse?> GetSuggestionAsync(
        string destination)
    {
        HttpResponseMessage response = await httpClient.GetAsync(
            $"vans/suggestion?destination={Uri.EscapeDataString(destination)}");

        // No suitable van available
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
                   .ReadFromJsonAsync<VanSuggestionResponse>()
               ?? throw new Exception("Empty response from server");
    }

    // Get how many parcels are assigned to each van
    public async Task<List<VanParcelCountResponse>> GetCountAsync()
    {
        HttpResponseMessage response =
            await httpClient.GetAsync("vans/counts");

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"Could not load van parcel counts: {error}");
        }

        return await response.Content
                   .ReadFromJsonAsync<List<VanParcelCountResponse>>()
               ?? new List<VanParcelCountResponse>();
    }
}

// Information received from the Java server
public class VanSuggestionResponse
{
    public int VanId { get; set; }

    public string Destination { get; set; } = "";
}

// Number of parcels assigned to one van
public class VanParcelCountResponse
{
    public int VanId { get; set; }

    public int ParcelCount { get; set; }
}
