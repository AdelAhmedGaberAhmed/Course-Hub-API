using System;
using System.Security.Claims;
using CourseHub.Api.Authorization.Requirements;
using CourseHub.DataAccess.Constant;
using Microsoft.AspNetCore.Authorization;
namespace CourseHub.Api.Authorization.Handlers;

public class OwnerOrAdminAuthorizationHandler : AuthorizationHandler<OwnerOrAdminRequirement, int>
{
     protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,OwnerOrAdminRequirement requirement, int resourceId)
    {
        if (context.User.IsInRole(RoleStatus.Admin))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userId, out int authenticatedOwnerId) && authenticatedOwnerId == resourceId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }


}
