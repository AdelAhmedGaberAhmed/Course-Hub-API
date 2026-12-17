using System;
using Microsoft.AspNetCore.Authorization;

namespace CourseHub.Api.Authorization.Requirements;

public class OwnerOrAdminRequirement : IAuthorizationRequirement
{

}
