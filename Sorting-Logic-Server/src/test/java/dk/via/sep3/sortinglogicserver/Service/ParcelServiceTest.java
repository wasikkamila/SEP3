
package dk.via.sep3.sortinglogicserver.Service;

import dk.via.sep3.grpc.ParcelResponse;
import dk.via.sep3.grpc.ParcelStatusType;
import dk.via.sep3.sortinglogicserver.gRPC.ParcelGrpcClient;
import dk.via.sep3.sortinglogicserver.gRPC.VanGrpcClient;

import dk.via.sep3.sortinglogicserver.service.ParcelService;
import dk.via.sep3.sortinglogicserver.service.VanSuggestionService;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.http.HttpStatus;
import org.springframework.web.server.ResponseStatusException;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

class ParcelServiceTest {

  private ParcelGrpcClient parcelGrpcClient;
  private ParcelService parcelService;

  @BeforeEach
  void setUp() {
    parcelGrpcClient = mock(ParcelGrpcClient.class);

    VanGrpcClient vanGrpcClient = mock(VanGrpcClient.class);
    VanSuggestionService vanSuggestionService =
        mock(VanSuggestionService.class);

    parcelService = new ParcelService(
        parcelGrpcClient,
        vanGrpcClient,
        vanSuggestionService
    );
  }

  @Test
  void shouldAllowDispatched() {
    ParcelResponse response = ParcelResponse.newBuilder()
        .setSuccess(true)
        .build();

    when(parcelGrpcClient.updateStatus(
        25, ParcelStatusType.DISPATCHED))
        .thenReturn(response);

    ParcelResponse result = parcelService.updateStatus(
        25, ParcelStatusType.DISPATCHED);

    assertTrue(result.getSuccess());

    verify(parcelGrpcClient).updateStatus(
        25, ParcelStatusType.DISPATCHED);
  }

  @Test
  void shouldAllowDelayed() {
    ParcelResponse response = ParcelResponse.newBuilder()
        .setSuccess(true)
        .build();

    when(parcelGrpcClient.updateStatus(
        25, ParcelStatusType.DELAYED))
        .thenReturn(response);

    ParcelResponse result = parcelService.updateStatus(
        25, ParcelStatusType.DELAYED);

    assertTrue(result.getSuccess());

    verify(parcelGrpcClient).updateStatus(
        25, ParcelStatusType.DELAYED);
  }

  @Test
  void shouldRejectRegistered() {
    ResponseStatusException exception = assertThrows(
        ResponseStatusException.class,
        () -> parcelService.updateStatus(
            25, ParcelStatusType.REGISTERED)
    );

    assertEquals(HttpStatus.BAD_REQUEST,
        exception.getStatusCode());

    verifyNoInteractions(parcelGrpcClient);
  }

  @Test
  void shouldRejectInvalidParcelId() {
    ResponseStatusException exception = assertThrows(
        ResponseStatusException.class,
        () -> parcelService.updateStatus(
            -1, ParcelStatusType.DISPATCHED)
    );

    assertEquals(HttpStatus.BAD_REQUEST,
        exception.getStatusCode());

    verifyNoInteractions(parcelGrpcClient);
  }
}
