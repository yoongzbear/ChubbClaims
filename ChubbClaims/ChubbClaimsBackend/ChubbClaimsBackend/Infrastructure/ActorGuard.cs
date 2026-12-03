using ChubbClaimsBackend.Data;
using ChubbClaimsBackend.Models;
using ChubbClaimsBackend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChubbClaimsBackend.Infrastructure;

public static class ActorGuard
{
    public const string HeaderName = "X-User-Id";

    public static async Task<User?> Require(ControllerBase controller, ClaimsDbContext db, params UserRole[] roles)
    {
        if (!int.TryParse(controller.Request.Headers[HeaderName], out var id))
        {
            controller.HttpContext.Items["actorError"] = controller.Unauthorized(new
            {
                message = $"Send the {HeaderName} header with your user id."
            });
            return null;
        }

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
        {
            controller.HttpContext.Items["actorError"] = controller.Unauthorized(new { message = "Unknown user." });
            return null;
        }

        if (!roles.Contains(user.Role))
        {
            controller.HttpContext.Items["actorError"] = controller.StatusCode(StatusCodes.Status403Forbidden, new
            {
                message = "This action is not allowed for your role."
            });
            return null;
        }

        return user;
    }

    public static ActionResult? Error(ControllerBase controller) =>
        controller.HttpContext.Items["actorError"] as ActionResult;

    public static ActionResult From<T>(ControllerBase controller, ServiceResult<T> result)
    {
        if (result.IsSuccess)
        {
            return controller.Ok(result.Value);
        }

        return result.ErrorStatus switch
        {
            StatusCodes.Status404NotFound => controller.NotFound(new { message = result.Error }),
            StatusCodes.Status409Conflict => controller.Conflict(new { message = result.Error }),
            _ => controller.BadRequest(new { message = result.Error })
        };
    }
}
