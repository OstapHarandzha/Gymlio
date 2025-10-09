using Gymlio.Application.DTOs;
using Gymlio.Application.Mappings;
using Gymlio.Application.Services.Interfaces;
using Gymlio.Domain.Exceptions;
using Gymlio.Domain.Interfaces;

namespace Gymlio.Application.Services.Implementations;

public class MembershipService : IMembershipService
{
    private readonly IUnitOfWork _unitOfWork;

    public MembershipService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task CreateMembershipAsync(CreateMembershipDto createMembershipDto, CancellationToken ct)
    {
        var membership = createMembershipDto.ToMembership();
        await _unitOfWork.Memberships.AddAsync(membership, ct);  // Changed from CreateAsync
        await _unitOfWork.SaveChangesAsync(ct);  // UnitOfWork saves!
    }

    public async Task<IEnumerable<MembershipDto>> GetMembershipsAsync(int pageNumber, int pageSize, CancellationToken ct)
    {
        var memberships = await _unitOfWork.Memberships.GetMembershipsAsync(pageNumber, pageSize, ct);
        return memberships?.Select(m => m.ToMembershipDto()) ?? Enumerable.Empty<MembershipDto>();
    }

    public async Task<MembershipDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var membership = await _unitOfWork.Memberships.GetByIdAsync(id, ct);
        if (membership == null)
            throw new NotFoundException($"Membership not found. Id: {id}. Requested at: {DateTime.UtcNow}");

        return membership.ToMembershipDto();
    }

    public async Task UpdateById(int id, UpdateMembershipDto updateMembershipDto, CancellationToken ct)
    {
        var currentMembership = await _unitOfWork.Memberships.GetByIdAsync(id, ct);
        if (currentMembership == null)
            throw new NotFoundException($"Membership not found. Id: {id}. Requested at: {DateTime.UtcNow}");

        var newMembership = updateMembershipDto.ToMembership();
        currentMembership.UpdateMembership(newMembership);

        _unitOfWork.Memberships.Update(currentMembership);  // Explicit update
        await _unitOfWork.SaveChangesAsync(ct);  // UnitOfWork saves!
    }

    public async Task DeleteById(int id, CancellationToken ct)
    {
        var membership = await _unitOfWork.Memberships.GetByIdAsync(id, ct);
        if (membership == null)
            throw new NotFoundException($"Membership not found. Id: {id}. Requested at: {DateTime.UtcNow}");

        _unitOfWork.Memberships.Delete(membership);
        await _unitOfWork.SaveChangesAsync(ct);  // UnitOfWork saves!
    }
}