using System.ComponentModel.DataAnnotations;
using ChubbClaimsBackend.Models;

namespace ChubbClaimsBackend.Dtos;

public class ReportIncidentRequest
{
    [Required]
    public ClaimType ClaimType { get; set; }

    [Required]
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 999_999_999)]
    public decimal Amount { get; set; }

    [Required]
    public DateOnly IncidentDate { get; set; }
}

public class AdditionalInfoRequest
{
    [Required]
    [MaxLength(4000)]
    public string Note { get; set; } = string.Empty;
}

public class AssessClaimRequest
{
    [Required]
    [MaxLength(4000)]
    public string Notes { get; set; } = string.Empty;

    [Required]
    public AssessOutcome Outcome { get; set; }
}

public class SettleClaimRequest
{
    [MaxLength(4000)]
    public string? Notes { get; set; }
}

public class RejectClaimRequest
{
    [Required]
    [MaxLength(4000)]
    public string Reason { get; set; } = string.Empty;
}

public record ActivityDto(
    int Id,
    ActivityKind Kind,
    string Note,
    ClaimStatus? ResultingStatus,
    int AuthorUserId,
    string AuthorName,
    DateTimeOffset CreatedAt);

public record ClaimDto(
    int Id,
    int UserId,
    string ClaimantName,
    ClaimType ClaimType,
    string Description,
    decimal Amount,
    ClaimStatus Status,
    DateOnly IncidentDate,
    DateTimeOffset SubmittedAt,
    DateTimeOffset UpdatedAt,
    int? AssignedStaffId,
    string? AssignedStaffName);

public record TrackClaimDto(
    ClaimDto Claim,
    IReadOnlyList<ActivityDto> Activities);

public record DecisionDto(
    int ActivityId,
    ClaimStatus Status,
    string Note,
    string AuthorName,
    DateTimeOffset CreatedAt);

public record ClaimDecisionsDto(
    int ClaimId,
    ClaimStatus CurrentStatus,
    IReadOnlyList<DecisionDto> Decisions);

public record StaffWorkloadDto(
    int UserId,
    string Name,
    string Username,
    int Reviewing,
    int Accepted,
    int Settled,
    int Rejected,
    int OpenClaims,
    decimal SettledAmount);

public record TeamPerformanceDto(
    int UnassignedOpenClaims,
    int OpenClaims,
    int SettledClaims,
    int RejectedClaims,
    decimal SettledAmount,
    IReadOnlyList<StaffWorkloadDto> Staff);

public record OutstandingClaimsDto(
    int Count,
    decimal TotalAmount,
    IReadOnlyList<ClaimDto> Claims);
