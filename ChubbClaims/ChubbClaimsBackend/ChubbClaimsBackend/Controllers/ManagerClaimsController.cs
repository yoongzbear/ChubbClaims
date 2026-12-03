using ChubbClaimsBackend.Data;
using ChubbClaimsBackend.Dtos;
using ChubbClaimsBackend.Infrastructure;
using ChubbClaimsBackend.Models;
using ChubbClaimsBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChubbClaimsBackend.Controllers;

[ApiController]
[Route("api/manager/claims")]
public class ManagerClaimsController(ClaimsDbContext db, ClaimService claims) : ControllerBase
{
    [HttpGet("outstanding")]
    public async Task<ActionResult<OutstandingClaimsDto>> Outstanding()
    {
        var actor = await ActorGuard.Require(this, db, UserRole.Manager);
        if (actor is null)
        {
            return ActorGuard.Error(this)!;
        }

        return Ok(await claims.Outstanding());
    }
}
