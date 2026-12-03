using DataServer.Entities;
using DataServer.Repositories;
using Grpc.Core;

namespace DataServer.Services;

public class VanServiceImpl : VanService.VanServiceBase
{
    private readonly IVanRepository repository;

    public VanServiceImpl(IVanRepository repository)
    {
        this.repository = repository;
    }

    public override async Task<GetAvailableVansResponse> GetAvailableVans(GetAvailableVansRequest request,
        ServerCallContext context)
    {
        var vans = await repository.GetAllAsync();

        var response = new GetAvailableVansResponse();
        response.Vans.AddRange(vans
            .Where(v => v.Destination.Equals(request.Destination,
                StringComparison.OrdinalIgnoreCase))
            .Select(v => new VanData
        {
            VanId = v.Id,
            Destination = v.Destination,
            Capacity = v.Capacity
        }));
        return response;
    }

    public override async Task<GetParcelCountsResponse> GetParcelCounts(
        GetParcelCountsRequest request, ServerCallContext context)
    {
        var counts = await repository.GetParcelCountAsync();
        
        var response = new GetParcelCountsResponse();
        response.Counts.AddRange(counts.Select(c => new DataServer.VanParcelCount
        {
            VanId = c.VanId,
            ParcelCount = c.ParcelCount
        }));
        return response;
    }
}