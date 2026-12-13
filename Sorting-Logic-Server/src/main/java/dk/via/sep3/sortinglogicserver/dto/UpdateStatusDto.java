package dk.via.sep3.sortinglogicserver.dto;

import jakarta.validation.constraints.NotBlank;

public record UpdateStatusDto
    (
       @NotBlank String status
    )
{

}
