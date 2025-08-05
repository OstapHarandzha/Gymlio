using GymlioAPI.DTO;
using GymlioAPI.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace GymlioAPI.Extenstions.Routes;

public static class MembershipRoutes
{
    private const string MembershipRoute = "/membership";
    
    public static void MapMembershipRoutes(this WebApplication app)
    {
        app.MapPost(MembershipRoute, 
            async ([FromServices] IMembershipService membershipService, 
                    [FromBody] CreateMembershipDto createMembershipDto, 
                    CancellationToken ct) => await membershipService.CreateMembershipAsync(createMembershipDto, ct)).RequireAuthorization();
        
        app.MapGet(MembershipRoute, 
            async ([FromServices] IMembershipService membershipService, 
                    CancellationToken ct,
                    [FromQuery] int pageNumber = 1, 
                    [FromQuery] int pageSize = 10) => await membershipService.GetMembershipsAsync(pageNumber, pageSize, ct));

        app.MapGet(MembershipRoute + "/{id}",
            async ([FromServices] IMembershipService membershipService,
                CancellationToken ct,
                [FromQuery] int membershipId) => await membershipService.GetByIdAsync(membershipId, ct));

        app.MapPut(MembershipRoute + "/{id}",
            async ([FromServices] IMembershipService membershipService,
                CancellationToken ct,
                [FromBody] UpdateMembershipDto updateMembershipDto,
                [FromQuery] int membershipId) => await membershipService.UpdateById(membershipId, updateMembershipDto, ct));

        app.MapDelete(MembershipRoute + "/{id}",
            async ([FromServices] IMembershipService membershipService,
                CancellationToken ct,
                [FromQuery] int membershipId) => await membershipService.DeleteById(membershipId, ct));
    }
}