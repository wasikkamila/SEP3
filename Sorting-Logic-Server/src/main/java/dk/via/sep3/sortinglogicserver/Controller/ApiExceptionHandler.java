package dk.via.sep3.sortinglogicserver.Controller;

import org.springframework.http.HttpStatusCode;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.server.ResponseStatusException;

import java.util.Map;

@RestControllerAdvice
public class ApiExceptionHandler {

  @ExceptionHandler(ResponseStatusException.class)
  public ResponseEntity<Map<String, String>> handle(
      ResponseStatusException ex) {

    return ResponseEntity
        .status(ex.getStatusCode())
        .body(Map.of(
            "message",
            ex.getReason() == null
                ? "Request failed"
                : ex.getReason()
        ));
  }
}
