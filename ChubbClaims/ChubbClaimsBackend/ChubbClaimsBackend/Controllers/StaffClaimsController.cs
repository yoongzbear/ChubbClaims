using ChubbClaimsBackend.Data;
using ChubbClaimsBackend.Dtos;
using ChubbClaimsBackend.Infrastructure;
using ChubbClaimsBackend.Models;
using ChubbClaimsBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChubbClaimsBackend.Controllers;

[ApiController]
[Route("api/staff")]
public class StaffClaimsController(ClaimsDbContext db, ClaimService claims) : ControllerBase
{
    [HttpGet("claims")]
    public async Task<ActionResult<IReadOnlyList<ClaimDto>>> ViewClaims(
        [FromQuery] ClaimStatus? status,
        [FromQuery] ClaimType? claimType,
        [FromQuery] int? assignedStaffId)
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Staff);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return ActorGuard.From(this, await claims.ListForStaff(status, claimType, assignedStaffId));
    }

    [HttpPost("claims/{id:int}/assess")]
    public async Task<ActionResult<ClaimDto>> Assess(int id, AssessClaimRequest request)
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Staff);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return ActorGuard.From(this, await claims.Assess(actor.Id, id, request));
    }

    [HttpPost("claims/{id:int}/settle")]
    public async Task<ActionResult<ClaimDto>> Settle(int id, SettleClaimRequest request)
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Staff);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return ActorGuard.From(this, await claims.Settle(actor.Id, id, request));
    }

    [HttpPost("claims/{id:int}/reject")]
    public async Task<ActionResult<ClaimDto>> Reject(int id, RejectClaimRequest request)
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Staff);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return ActorGuard.From(this, await claims.Reject(actor.Id, id, request));
    }

    [HttpGet("team")]
    public async Task<ActionResult<TeamPerformanceDto>> Team()
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Staff);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return Ok(await claims.TeamPerformance());
    }
}
