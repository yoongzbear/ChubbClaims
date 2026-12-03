using ChubbClaimsBackend.Data;
using ChubbClaimsBackend.Dtos;
using ChubbClaimsBackend.Infrastructure;
using ChubbClaimsBackend.Models;
using ChubbClaimsBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChubbClaimsBackend.Controllers;

[ApiController]
[Route("api/claimant/claims")]
public class ClaimantClaimsController(ClaimsDbContext db, ClaimService claims) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ClaimDto>> ReportIncident(ReportIncidentRequest request)
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Claimant);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        var result = await claims.ReportIncident(actor.Id, request);
        if (!result.IsSuccess)
        {
            return ActorGuard.From(this, result);
        }

        return CreatedAtAction(nameof(Track), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClaimDto>>> MyClaims()
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Claimant);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return ActorGuard.From(this, await claims.ListForClaimant(actor.Id));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrackClaimDto>> Track(int id)
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Claimant);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return ActorGuard.From(this, await claims.Track(actor.Id, id));
    }

    [HttpPost("{id:int}/info")]
    public async Task<ActionResult<ActivityDto>> ProvideInfo(int id, AdditionalInfoRequest request)
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Claimant);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return ActorGuard.From(this, await claims.AddInfo(actor.Id, id, request));
    }

    [HttpGet("{id:int}/decisions")]
    public async Task<ActionResult<ClaimDecisionsDto>> Decisions(int id)
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Claimant);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return ActorGuard.From(this, await claims.Decisions(actor.Id, id));
    }
}
