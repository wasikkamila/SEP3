package dk.via.sep3.sortinglogicserver.dto;

import java.util.List;
import java.util.Map;

public record DashboardDto
    (
        List<ParcelResponse> parcels,
        Map<String, Integer> statusCounts
    )
{
}
