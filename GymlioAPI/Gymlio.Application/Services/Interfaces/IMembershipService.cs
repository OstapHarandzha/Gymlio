using Gymlio.Application.DTOs;

namespace Gymlio.Application.Services.Interfaces;

public interface IMembershipService
{
    Task CreateMembershipAsync(CreateMembershipDto createMembershipDto, CancellationToken ct);
    Task<IEnumerable<MembershipDto>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct);
    Task<MembershipDto> GetByIdAsync(int id, CancellationToken ct);
    Task UpdateById(int id, UpdateMembershipDto updateMembershipDto, CancellationToken ct);
    Task DeleteById(int id, CancellationToken ct);
}