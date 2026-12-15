using System.ComponentModel.DataAnnotations;
using FindingsTracker.Api.Models;

namespace FindingsTracker.Api.Dtos;

public record CreateFindingRequest(
    [Required, StringLength(200)] string Title,
    [Required, StringLength(2048)] string Target,
    [EnumDataType(typeof(Severity))] Severity Severity);
