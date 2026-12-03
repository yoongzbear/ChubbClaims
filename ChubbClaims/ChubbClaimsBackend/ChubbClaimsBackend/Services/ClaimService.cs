using ChubbClaimsBackend.Data;
using ChubbClaimsBackend.Dtos;
using ChubbClaimsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace ChubbClaimsBackend.Services;

public class ClaimService(ClaimsDbContext db)
{
    public async Task<ServiceResult<ClaimDto>> ReportIncident(int claimantId, ReportIncidentRequest request)
    {
        if (request.IncidentDate > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            return ServiceResult<ClaimDto>.Fail(400, "Incident date cannot be in the future.");
        }

        var now = DateTimeOffset.UtcNow;
        var claim = new Claim
        {
            UserId = claimantId,
            ClaimType = request.ClaimType,
            Description = request.Description.Trim(),
            Amount = request.Amount,
            Status = ClaimStatus.Applied,
            IncidentDate = request.IncidentDate,
            SubmittedAt = now,
            UpdatedAt = now
        };

        db.Claims.Add(claim);
        await db.SaveChangesAsync();

        return ServiceResult<ClaimDto>.Success(await MapClaim(claim.Id));
    }

    public async Task<ServiceResult<IReadOnlyList<ClaimDto>>> ListForClaimant(int claimantId)
    {
        var claims = await QueryClaims()
            .Where(c => c.UserId == claimantId)
            .OrderByDescending(c => c.SubmittedAt)
            .ToListAsync();

        return ServiceResult<IReadOnlyList<ClaimDto>>.Success(claims.Select(Map).ToList());
    }

    public async Task<ServiceResult<TrackClaimDto>> Track(int claimantId, int claimId)
    {
        var claim = await QueryClaims()
            .Include(c => c.Activities).ThenInclude(a => a.Author)
            .FirstOrDefaultAsync(c => c.Id == claimId && c.UserId == claimantId);

        if (claim is null)
        {
            return ServiceResult<TrackClaimDto>.Fail(404, "Claim not found.");
        }

        var activities = claim.Activities
            .OrderBy(a => a.CreatedAt)
            .Select(MapActivity)
            .ToList();

        return ServiceResult<TrackClaimDto>.Success(new TrackClaimDto(Map(claim), activities));
    }

    public async Task<ServiceResult<ActivityDto>> AddInfo(int claimantId, int claimId, AdditionalInfoRequest request)
    {
        var claim = await db.Claims.FirstOrDefaultAsync(c => c.Id == claimId && c.UserId == claimantId);
        if (claim is null)
        {
            return ServiceResult<ActivityDto>.Fail(404, "Claim not found.");
        }

        if (claim.Status is ClaimStatus.Settled or ClaimStatus.Rejected)
        {
            return ServiceResult<ActivityDto>.Fail(409, "This claim is already closed.");
        }

        var now = DateTimeOffset.UtcNow;
        var activity = new ClaimActivity
        {
            ClaimId = claim.Id,
            AuthorUserId = claimantId,
            Kind = ActivityKind.AdditionalInfo,
            Note = request.Note.Trim(),
            ResultingStatus = claim.Status,
            CreatedAt = now
        };
        claim.UpdatedAt = now;
        db.ClaimActivities.Add(activity);
        await db.SaveChangesAsync();

        var authorName = await db.Users.Where(u => u.Id == claimantId).Select(u => u.Name).FirstAsync();
        return ServiceResult<ActivityDto>.Success(new ActivityDto(
            activity.Id,
            activity.Kind,
            activity.Note,
            activity.ResultingStatus,
            claimantId,
            authorName,
            activity.CreatedAt));
    }

    public async Task<ServiceResult<ClaimDecisionsDto>> Decisions(int claimantId, int claimId)
    {
        var claim = await db.Claims
            .Include(c => c.Activities).ThenInclude(a => a.Author)
            .FirstOrDefaultAsync(c => c.Id == claimId && c.UserId == claimantId);

        if (claim is null)
        {
            return ServiceResult<ClaimDecisionsDto>.Fail(404, "Claim not found.");
        }

        var decisions = claim.Activities
            .Where(a => a.Kind == ActivityKind.Decision)
            .OrderBy(a => a.CreatedAt)
            .Select(a => new DecisionDto(
                a.Id,
                a.ResultingStatus ?? claim.Status,
                a.Note,
                a.Author.Name,
                a.CreatedAt))
            .ToList();

        return ServiceResult<ClaimDecisionsDto>.Success(
            new ClaimDecisionsDto(claim.Id, claim.Status, decisions));
    }

    public async Task<ServiceResult<IReadOnlyList<ClaimDto>>> ListForStaff(
        ClaimStatus? status,
        ClaimType? claimType,
        int? assignedStaffId)
    {
        var query = QueryClaims();
        if (status is not null)
        {
            query = query.Where(c => c.Status == status);
        }

        if (claimType is not null)
        {
            query = query.Where(c => c.ClaimType == claimType);
        }

        if (assignedStaffId is not null)
        {
            query = query.Where(c => c.AssignedStaffId == assignedStaffId);
        }

        var claims = await query.OrderByDescending(c => c.SubmittedAt).ToListAsync();
        return ServiceResult<IReadOnlyList<ClaimDto>>.Success(claims.Select(Map).ToList());
    }

    public async Task<ServiceResult<ClaimDto>> Assess(int staffId, int claimId, AssessClaimRequest request)
    {
        var claim = await db.Claims.FirstOrDefaultAsync(c => c.Id == claimId);
        if (claim is null)
        {
            return ServiceResult<ClaimDto>.Fail(404, "Claim not found.");
        }

        if (claim.Status is ClaimStatus.Settled or ClaimStatus.Rejected)
        {
            return ServiceResult<ClaimDto>.Fail(409, "This claim is already closed.");
        }

        if (!Enum.IsDefined(request.Outcome))
        {
            return ServiceResult<ClaimDto>.Fail(400, "Outcome must be 1 (reviewing) or 2 (accepted).");
        }

        var next = request.Outcome == AssessOutcome.Accepted
            ? ClaimStatus.Accepted
            : ClaimStatus.Reviewing;

        if (claim.Status == ClaimStatus.Accepted && next == ClaimStatus.Reviewing)
        {
            return ServiceResult<ClaimDto>.Fail(409, "An accepted claim cannot move back to reviewing.");
        }

        var now = DateTimeOffset.UtcNow;
        claim.Status = next;
        claim.AssignedStaffId = staffId;
        claim.UpdatedAt = now;
        db.ClaimActivities.Add(new ClaimActivity
        {
            ClaimId = claim.Id,
            AuthorUserId = staffId,
            Kind = next == ClaimStatus.Accepted ? ActivityKind.Decision : ActivityKind.Assessment,
            Note = request.Notes.Trim(),
            ResultingStatus = next,
            CreatedAt = now
        });
        await db.SaveChangesAsync();

        return ServiceResult<ClaimDto>.Success(await MapClaim(claim.Id));
    }

    public async Task<ServiceResult<ClaimDto>> Settle(int staffId, int claimId, SettleClaimRequest request)
    {
        var claim = await db.Claims.FirstOrDefaultAsync(c => c.Id == claimId);
        if (claim is null)
        {
            return ServiceResult<ClaimDto>.Fail(404, "Claim not found.");
        }

        if (claim.Status != ClaimStatus.Accepted)
        {
            return ServiceResult<ClaimDto>.Fail(409, "Only an accepted claim can be settled.");
        }

        return await Close(claim, staffId, ClaimStatus.Settled, string.IsNullOrWhiteSpace(request.Notes)
            ? "Claim settled."
            : request.Notes.Trim());
    }

    public async Task<ServiceResult<ClaimDto>> Reject(int staffId, int claimId, RejectClaimRequest request)
    {
        var claim = await db.Claims.FirstOrDefaultAsync(c => c.Id == claimId);
        if (claim is null)
        {
            return ServiceResult<ClaimDto>.Fail(404, "Claim not found.");
        }

        if (claim.Status is ClaimStatus.Settled or ClaimStatus.Rejected)
        {
            return ServiceResult<ClaimDto>.Fail(409, "This claim is already closed.");
        }

        return await Close(claim, staffId, ClaimStatus.Rejected, request.Reason.Trim());
    }

    public async Task<TeamPerformanceDto> TeamPerformance()
    {
        var staffUsers = await db.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRole.Staff)
            .Select(u => new { u.Id, u.Name, u.Username })
            .ToListAsync();

        var grouped = await db.Claims
            .AsNoTracking()
            .Where(c => c.AssignedStaffId != null)
            .GroupBy(c => new { c.AssignedStaffId, c.Status })
            .Select(g => new
            {
                StaffId = g.Key.AssignedStaffId!.Value,
                g.Key.Status,
                Count = g.Count(),
                Amount = g.Sum(c => c.Amount)
            })
            .ToListAsync();

        var staff = staffUsers
            .Select(u =>
            {
                var rows = grouped.Where(g => g.StaffId == u.Id).ToList();
                int Count(ClaimStatus status) => rows.Where(r => r.Status == status).Sum(r => r.Count);
                var reviewing = Count(ClaimStatus.Reviewing);
                var accepted = Count(ClaimStatus.Accepted);
                return new StaffWorkloadDto(
                    u.Id,
                    u.Name,
                    u.Username,
                    reviewing,
                    accepted,
                    Count(ClaimStatus.Settled),
                    Count(ClaimStatus.Rejected),
                    reviewing + accepted,
                    rows.Where(r => r.Status == ClaimStatus.Settled).Sum(r => r.Amount));
            })
            .OrderBy(s => s.Name)
            .ToList();

        var openStatuses = new[] { ClaimStatus.Applied, ClaimStatus.Reviewing, ClaimStatus.Accepted };
        var unassigned = await db.Claims.CountAsync(c =>
            c.AssignedStaffId == null && openStatuses.Contains(c.Status));
        var open = await db.Claims.CountAsync(c => openStatuses.Contains(c.Status));
        var settled = await db.Claims.CountAsync(c => c.Status == ClaimStatus.Settled);
        var rejected = await db.Claims.CountAsync(c => c.Status == ClaimStatus.Rejected);
        var settledAmount = await db.Claims
            .Where(c => c.Status == ClaimStatus.Settled)
            .SumAsync(c => (decimal?)c.Amount) ?? 0;

        return new TeamPerformanceDto(unassigned, open, settled, rejected, settledAmount, staff);
    }

    public async Task<OutstandingClaimsDto> Outstanding()
    {
        var openStatuses = new[] { ClaimStatus.Applied, ClaimStatus.Reviewing, ClaimStatus.Accepted };
        var claims = await QueryClaims()
            .Where(c => openStatuses.Contains(c.Status))
            .OrderBy(c => c.SubmittedAt)
            .ToListAsync();

        var mapped = claims.Select(Map).ToList();
        return new OutstandingClaimsDto(mapped.Count, mapped.Sum(c => c.Amount), mapped);
    }

    private async Task<ServiceResult<ClaimDto>> Close(Claim claim, int staffId, ClaimStatus status, string note)
    {
        var now = DateTimeOffset.UtcNow;
        claim.Status = status;
        claim.AssignedStaffId ??= staffId;
        claim.UpdatedAt = now;
        db.ClaimActivities.Add(new ClaimActivity
        {
            ClaimId = claim.Id,
            AuthorUserId = staffId,
            Kind = ActivityKind.Decision,
            Note = note,
            ResultingStatus = status,
            CreatedAt = now
        });
        await db.SaveChangesAsync();
        return ServiceResult<ClaimDto>.Success(await MapClaim(claim.Id));
    }

    private async Task<ClaimDto> MapClaim(int id)
    {
        var claim = await QueryClaims().FirstAsync(c => c.Id == id);
        return Map(claim);
    }

    private IQueryable<Claim> QueryClaims() =>
        db.Claims.AsNoTracking().Include(c => c.User).Include(c => c.AssignedStaff);

    private static ClaimDto Map(Claim claim) => new(
        claim.Id,
        claim.UserId,
        claim.User.Name,
        claim.ClaimType,
        claim.Description,
        claim.Amount,
        claim.Status,
        claim.IncidentDate,
        claim.SubmittedAt,
        claim.UpdatedAt,
        claim.AssignedStaffId,
        claim.AssignedStaff?.Name);

    private static ActivityDto MapActivity(ClaimActivity activity) => new(
        activity.Id,
        activity.Kind,
        activity.Note,
        activity.ResultingStatus,
        activity.AuthorUserId,
        activity.Author.Name,
        activity.CreatedAt);
}

public class ServiceResult<T>
{
    public T? Value { get; private init; }
    public int? ErrorStatus { get; private init; }
    public string? Error { get; private init; }
    public bool IsSuccess => ErrorStatus is null;

    public static ServiceResult<T> Success(T value) => new() { Value = value };

    public static ServiceResult<T> Fail(int status, string message) =>
        new() { ErrorStatus = status, Error = message };
}
