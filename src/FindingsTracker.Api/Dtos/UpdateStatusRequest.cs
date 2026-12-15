using System.ComponentModel.DataAnnotations;
using FindingsTracker.Api.Models;

namespace FindingsTracker.Api.Dtos;

public record UpdateStatusRequest(
    [EnumDataType(typeof(FindingStatus))] FindingStatus Status);
