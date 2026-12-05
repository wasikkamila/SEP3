package dk.via.sep3.sortinglogicserver.Controller;

import dk.via.sep3.sortinglogicserver.dto.DashboardDto;
import dk.via.sep3.sortinglogicserver.service.DashboardService;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
public class DashBoardController
{
  private final DashboardService dashboardService;

  public DashBoardController(DashboardService dashboardService)
  {
    this.dashboardService=dashboardService;
  }
  @GetMapping("/dashboard")
  public ResponseEntity<DashboardDto> getDashboard()
  {
    DashboardDto dashboardDto= dashboardService.getDashBoard();

    return ResponseEntity.ok(dashboardDto);
  }
}
