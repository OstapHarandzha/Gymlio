using Gymlio.Application.DTOs;
using Gymlio.Application.Services.Implementations;
using Gymlio.Domain.Entities.Membership;
using Gymlio.Domain.Exceptions;
using Gymlio.Domain.Interfaces;
using NSubstitute;

namespace Gymlio.Tests.Application;

public class MembershipServiceTests
{
    private const int Id = 1;
    private const string MembershipName = "PremiumTest";
    private const decimal Price = 199.99m;
    private const string Description = "Membership";
    private const int AmountOfPersonalTrainingsPerWeek = 5;
    private const int PageNumber = 1;
    private const int PageSize = 10;
    private const string MembershipNotFoundExceptionMessage = "Membership not found";



    [Fact]
    public async Task CreateMembershipAsync_SuccessfulCreation()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);

        var createDto = new CreateMembershipDto
        {
            MembershipName = MembershipName,
            Price = Price,
            Description = Description,
            AmountOfPersonalTrainingsPerWeek = AmountOfPersonalTrainingsPerWeek
        };

        // Act
        await membershipService.CreateMembershipAsync(createDto, CancellationToken.None);

        // Assert
        await membershipRepository.Received(1).AddAsync(
            Arg.Is<Membership>(m =>
                m.MembershipName == MembershipName &&
                m.Price == Price &&
                m.Description == Description &&
                m.AmountOfPersonalTrainingsPerWeek == AmountOfPersonalTrainingsPerWeek),
            CancellationToken.None);
        await unitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }
    
    [Fact]
    public async Task GetMembershipsAsync_WhenMembershipsExist_ShouldReturnMappedDtos()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);
        
        var membershipsFromRepo = new List<Membership>
        {
            new Membership { Id = Id, MembershipName = MembershipName, Price = Price, AmountOfPersonalTrainingsPerWeek = AmountOfPersonalTrainingsPerWeek, Description = Description },
            new Membership { Id = 2, MembershipName = "Premium Plus", Price = 299.99m, AmountOfPersonalTrainingsPerWeek = 7, Description = "Premium membership with extra benefits" }
        };
        
        membershipRepository
            .GetMembershipsAsync(PageNumber, PageSize, CancellationToken.None)
            .Returns(membershipsFromRepo);

        // Act
        var result = await membershipService.GetMembershipsAsync(PageNumber, PageSize, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());

        var firstResult = result.First();
        var firstSource = membershipsFromRepo.First();
        Assert.IsType<MembershipDto>(firstResult);
        Assert.Equal(firstSource.Id, firstResult.Id);
        Assert.Equal(firstSource.MembershipName, firstResult.MembershipName);
        Assert.Equal(firstSource.Price, firstResult.Price);
        Assert.Equal(firstSource.AmountOfPersonalTrainingsPerWeek, firstResult.AmountOfPersonalTrainingsPerWeek);
        Assert.Equal(firstSource.Description, firstResult.Description);
        
        await membershipRepository
            .Received(1)
            .GetMembershipsAsync(PageNumber, PageSize, CancellationToken.None);
    }

    [Fact]
    public async Task GetMembershipsAsync_WhenRepositoryReturnsEmpty_ShouldReturnEmptyCollection()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);
        
        var emptyList = new List<Membership>();
        
        membershipRepository
            .GetMembershipsAsync(PageNumber, PageSize, CancellationToken.None)
            .Returns(emptyList);

        // Act
        var result = await membershipService.GetMembershipsAsync(PageNumber, PageSize, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        
        await membershipRepository
            .Received(1)
            .GetMembershipsAsync(PageNumber, PageSize, CancellationToken.None);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMembershipFound_ShouldReturnMappedDto()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);
        
        var membership = new Membership
        {
            Id = Id, 
            MembershipName = MembershipName, 
            Price = Price,
            AmountOfPersonalTrainingsPerWeek = AmountOfPersonalTrainingsPerWeek, 
            Description = Description
        };
        membershipRepository.GetByIdAsync(Id, CancellationToken.None)
            .Returns(membership);
        
        // Act
        var result = await membershipService.GetByIdAsync(Id, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result);
        Assert.IsType<MembershipDto>(result);
        Assert.Equal(Id, result.Id);
        Assert.Equal(MembershipName, result.MembershipName);
        Assert.Equal(Price, result.Price);
        Assert.Equal(AmountOfPersonalTrainingsPerWeek, result.AmountOfPersonalTrainingsPerWeek);
        Assert.Equal(Description, result.Description);

        await membershipRepository
            .Received(1)
            .GetByIdAsync(Id, CancellationToken.None);
    }
        
    [Fact]
    public async Task GetByIdAsync_WhenMembershipNotFound_ShouldThrow()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);
        
        membershipRepository.GetByIdAsync(Id, CancellationToken.None)
            .Returns((Membership)null!);
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(
            async () => await membershipService.GetByIdAsync(Id, CancellationToken.None));

        Assert.StartsWith(MembershipNotFoundExceptionMessage, exception.Message);
        await membershipRepository
            .Received(1)
            .GetByIdAsync(Id, CancellationToken.None);
    }
        
    [Fact]
    public async Task UpdateById_WhenMembershipExists_ShouldUpdateAndSaveChanges()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);
        
        var existingMembership = new Membership 
        { 
            Id = Id, 
            MembershipName = "Old Name", 
            Price = 149.99m, 
            AmountOfPersonalTrainingsPerWeek = 2, 
            Description = "Old description"
        };
        var updateDto = new UpdateMembershipDto 
        { 
            MembershipName = MembershipName, 
            Price = Price, 
            AmountOfPersonalTrainingsPerWeek = AmountOfPersonalTrainingsPerWeek, 
            Description = Description
        };
        
        membershipRepository.GetByIdAsync(Id, CancellationToken.None)
            .Returns(existingMembership);

        // Act
        await membershipService.UpdateById(Id, updateDto, CancellationToken.None);

        // Assert
        await membershipRepository.Received(1).GetByIdAsync(Id, CancellationToken.None);
        
        Assert.Equal(updateDto.MembershipName, existingMembership.MembershipName);
        Assert.Equal(updateDto.Price, existingMembership.Price);
        Assert.Equal(updateDto.AmountOfPersonalTrainingsPerWeek, existingMembership.AmountOfPersonalTrainingsPerWeek);
        Assert.Equal(updateDto.Description, existingMembership.Description);
        
        membershipRepository.Received(1).Update(Arg.Any<Membership>());
        await unitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }
        
    [Fact]
    public async Task UpdateById_WhenMembershipDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);
        
        var nonExistentId = 99;
        var updateDto = new UpdateMembershipDto
        {
            MembershipName = MembershipName,
            Price = Price,
            AmountOfPersonalTrainingsPerWeek = AmountOfPersonalTrainingsPerWeek,
            Description = Description
        };
        
        membershipRepository.GetByIdAsync(nonExistentId, CancellationToken.None)
            .Returns((Membership)null!);
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => 
            membershipService.UpdateById(nonExistentId, updateDto, CancellationToken.None));
        
        Assert.StartsWith(MembershipNotFoundExceptionMessage, exception.Message);
        await membershipRepository.Received(1).GetByIdAsync(nonExistentId, CancellationToken.None);
        await unitOfWork.DidNotReceive().SaveChangesAsync(CancellationToken.None);
    }
        
    [Fact]
    public async Task DeleteById_WhenMembershipExists_ShouldDeleteAndSaveChanges()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);
        
        var existingMembership = new Membership 
        { 
            Id = Id, 
            MembershipName = MembershipName, 
            Price = Price, 
            AmountOfPersonalTrainingsPerWeek = AmountOfPersonalTrainingsPerWeek, 
            Description = Description
        };
        membershipRepository.GetByIdAsync(Id, CancellationToken.None)
            .Returns(existingMembership);

        // Act
        await membershipService.DeleteById(Id, CancellationToken.None);

        // Assert
        await membershipRepository.Received(1).GetByIdAsync(Id, CancellationToken.None);
        membershipRepository.Received(1).Delete(existingMembership);
        await unitOfWork.Received(1).SaveChangesAsync(CancellationToken.None);
    }

    [Fact]
    public async Task DeleteById_WhenMembershipDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var membershipRepository = Substitute.For<IMembershipRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork.Memberships.Returns(membershipRepository);
        
        var membershipService = new MembershipService(unitOfWork);
        
        var nonExistentId = 99;
        membershipRepository.GetByIdAsync(nonExistentId, CancellationToken.None)
            .Returns((Membership)null!);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => 
            membershipService.DeleteById(nonExistentId, CancellationToken.None));

        Assert.StartsWith(MembershipNotFoundExceptionMessage, exception.Message);
        await membershipRepository.Received(1).GetByIdAsync(nonExistentId, CancellationToken.None);
        membershipRepository.DidNotReceive().Delete(Arg.Any<Membership>());
        await unitOfWork.DidNotReceive().SaveChangesAsync(CancellationToken.None);
    }
}