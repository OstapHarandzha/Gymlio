using GymlioAPI.DTO;
using GymlioAPI.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace GymlioAPI.Extenstions;

public static class MembershipRoutes
{
    private const string MembershipRoute = "/membership";
    
    public static void MapMembershipRoutes(this WebApplication app)
    {
        app.MapPost(MembershipRoute, 
            async ([FromServices] IMembershipService membershipService, 
                    [FromBody] MembershipDto membershipDto, 
                    CancellationToken ct) => await membershipService.CreateMembershipAsync(membershipDto, ct)).RequireAuthorization();
        
        app.MapGet(MembershipRoute, 
            async ([FromServices] IMembershipService membershipService, 
                    CancellationToken ct,
                    [FromQuery] int pageNumber = 1, 
                    [FromQuery] int pageSize = 10) => await membershipService.GetMembershipsAsync(pageNumber, pageSize, ct));
    }
}