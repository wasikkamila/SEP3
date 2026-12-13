package dk.via.sep3.sortinglogicserver.service;

import dk.via.sep3.grpc.ParcelData;
import dk.via.sep3.sortinglogicserver.dto.DashboardDto;
import dk.via.sep3.sortinglogicserver.dto.ParcelResponse;
import dk.via.sep3.sortinglogicserver.gRPC.ParcelGrpcClient;
import org.springframework.stereotype.Service;

import java.time.Instant;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

@Service
public class DashboardService
{
  private final ParcelGrpcClient parcelGrpcClient;

  public DashboardService(ParcelGrpcClient parcelGrpcClient) {
    this.parcelGrpcClient = parcelGrpcClient;
  }

  public DashboardDto getDashBoard()
  {
    //1. Retrieve parcels from Tier3
    var allParcels= parcelGrpcClient.getAllParcels();

    //2. Retrieve counts from Tier3
    var statusResponse= parcelGrpcClient.getStatusCounts();

    //3. Convert gRPC parcels into RestDtos
    List<ParcelResponse> parcels= allParcels.getParcelsList().stream().
        map(this::toDto).toList();
    //4. Convert gPRC counts into a Map
    Map<String, Integer> statusCounts=new LinkedHashMap<>();

    for(var count: statusResponse.getCountsList())
    {
      statusCounts.put(
          count.getStatus().name(),
          count.getCount()
      );
    }
    // Return the complete  dashboard
    return new DashboardDto(parcels,statusCounts);
  }
  private ParcelResponse toDto(ParcelData parcel) {

    String registeredAt = null;

    if (parcel.hasRegisteredAt()) {
      registeredAt = Instant.ofEpochSecond(
          parcel.getRegisteredAt().getSeconds(),
          parcel.getRegisteredAt().getNanos()
      ).toString();
    }

    Integer vanId = parcel.hasVanId()
        ? parcel.getVanId()
        : null;

    return new ParcelResponse(
        parcel.getParcelId(),
        parcel.getVolume(),
        parcel.getWeight(),
        parcel.getDestination(),
        parcel.getStatus().name(),
        registeredAt,
        vanId,
        parcel.getRegisteredByUserId()
    );
  }
}
