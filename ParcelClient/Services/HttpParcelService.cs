using System.Net;
using System.Net.Http.Json;

namespace ParcelClient.Services;

public class HttpParcelService
{
    private readonly HttpClient httpClient;

    // Connect to the Java server
    public HttpParcelService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    // Save a new parcel
    public async Task<ParcelResponse> CreateAsync(
        CreateParcelRequest parcel)
    {
        HttpResponseMessage response =
            await httpClient.PostAsJsonAsync(
                "parcels", parcel);

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"Parcel registration failed: {error}");
        }

        return await response.Content
            .ReadFromJsonAsync<ParcelResponse>()
            ?? throw new Exception(
                "Empty response from server");
    }

    // Get every parcel (Admin page)
    public async Task<List<ParcelResponse>> GetAllAsync()
    {
        return await httpClient.GetFromJsonAsync<List<ParcelResponse>>("parcels")
               ?? new List<ParcelResponse>();
    }

    // Dashboard: all parcels plus how many there are per status.
    // Counted here from GET /parcels, so no extra server endpoint is needed.
    public async Task<DashboardResponse> GetDashboardAsync()
    {
        List<ParcelResponse> parcels = await GetAllAsync();

        List<StatusCountResponse> counts = parcels
            .GroupBy(p => (p.Status ?? "").ToUpperInvariant())
            .Select(g => new StatusCountResponse { Status = g.Key, Count = g.Count() })
            .ToList();

        return new DashboardResponse { Parcels = parcels, StatusCounts = counts };
    }

    // Set a parcel's status ("DISPATCHED" or "DELAYED").
    // Returns null when the parcel does not exist.
    // NOTE: needs PUT /parcels/{id}/status on the Java server.
    public async Task<ParcelResponse?> UpdateStatusAsync(int parcelId, string status)
    {
        HttpResponseMessage response =
            await httpClient.PutAsJsonAsync(
                $"parcels/{parcelId}/status",
                new UpdateStatusRequest { Status = status });

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Status update failed: {error}");
        }

        return await response.Content.ReadFromJsonAsync<ParcelResponse>()
               ?? throw new Exception("Empty response from server");
    }

    // Find a parcel using its ID
    public async Task<ParcelResponse?> GetByIdAsync(
        int parcelId)
    {
        HttpResponseMessage response =
            await httpClient.GetAsync(
                $"parcels/{parcelId}");

        if (response.StatusCode ==
            HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<ParcelResponse>();
    }

    // Update an existing parcel
    public async Task<ParcelResponse> UpdateAsync(
        int parcelId, UpdateParcelRequest parcel)
    {
        HttpResponseMessage response =
            await httpClient.PutAsJsonAsync(
                $"parcels/{parcelId}", parcel);

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"Parcel update failed: {error}");
        }

        return await response.Content
            .ReadFromJsonAsync<ParcelResponse>()
            ?? throw new Exception(
                "Empty response from server");
    }

    // Delete an existing parcel
    public async Task DeleteAsync(int parcelId)
    {
        HttpResponseMessage response =
            await httpClient.DeleteAsync(
                $"parcels/{parcelId}");

        if (!response.IsSuccessStatusCode)
        {
            string error = await response.Content
                .ReadAsStringAsync();

            throw new HttpRequestException(
                $"Parcel deletion failed: {error}");
        }
    }

    // Assign a parcel to a selected van
    public async Task<ParcelResponse> AssignVanAsync(
        int parcelId, int vanId)
    {
        if (parcelId <= 0 || vanId <= 0)
        {
            throw new ArgumentException(
                "Invalid parcel or van ID.");
        }

        ParcelResponse? parcel =
            await GetByIdAsync(parcelId);

        if (parcel == null)
        {
            throw new Exception("Parcel not found.");
        }

        var request = new UpdateParcelRequest
        {
            Volume = parcel.Volume,
            Weight = parcel.Weight,
            Destination = parcel.Destination,
            VanId = vanId
        };

        return await UpdateAsync(parcelId, request);
    }
}

// Information needed to register a parcel
public class CreateParcelRequest
{
    public double Volume { get; set; }

    public double Weight { get; set; }

    public string Destination { get; set; } = "";

    public int RegisteredByUserId { get; set; }

    public int? PreferredVanId { get; set; }
}

// Information received from the server
public class ParcelResponse
{
    public int ParcelId { get; set; }

    public double Volume { get; set; }

    public double Weight { get; set; }

    public string Destination { get; set; } = "";

    public string Status { get; set; } = "";

    public string? TimeRegistered { get; set; }

    public int? VanId { get; set; }

    public int RegisteredByUserId { get; set; }
}

// Information needed to update a parcel
public class UpdateParcelRequest
{
    public double Volume { get; set; }

    public double Weight { get; set; }

    public string Destination { get; set; } = "";

    public int VanId { get; set; }
}

// Number of parcels per status (Dashboard page)
public class StatusCountResponse
{
    public string Status { get; set; } = "";

    public int Count { get; set; }
}

// Everything the Dashboard page shows
public class DashboardResponse
{
    public List<ParcelResponse> Parcels { get; set; } = new();

    public List<StatusCountResponse> StatusCounts { get; set; } = new();
}

// Body for PUT /parcels/{id}/status
public class UpdateStatusRequest
{
    public string Status { get; set; } = "";
}
