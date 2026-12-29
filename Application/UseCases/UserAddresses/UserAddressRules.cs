using Application.DTOs.UserAddresses;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces.UnitOfWork;
using Domain.Specification.UserAddresses;

namespace Application.UseCases.UserAddresses;

public static class UserAddressRules
{
    // Another user's address answers "not found", so nobody can read or change it by guessing ids
    public static async Task<UserAddress> GetOwn(IUnitOfWork unitOfWork, int id, string userId)
    {
        var model = await unitOfWork.GetRepository<UserAddress>().GetById(id);
        return model == null || model.UserId != userId ? throw new NotFoundException(nameof(UserAddress), id) : model;
    }

    public static void Check(CreateUserAddressDto dto)
    {
        if ((dto.Latitude == null) != (dto.Longitude == null)) throw new BadRequestException("The location is not correct");
    }

    // Only one address is the default. Nothing is saved until Complete()
    public static async Task ClearOtherDefaults(IUnitOfWork unitOfWork, string userId, int exceptId)
    {
        var repository = unitOfWork.GetRepository<UserAddress>();
        foreach (var other in (await repository.GetAllWithSpec(new GetUserAddressSpec(userId))).Where(x => x.IsDefault && x.Id != exceptId))
        {
            other.IsDefault = false;
            await repository.Update(other);
        }
    }
}
