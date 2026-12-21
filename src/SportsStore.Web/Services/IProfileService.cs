using SportsStore.Web.Models.Entities;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public interface IProfileService
{
    Task<ProfileViewModel?> GetProfileAsync(string userId);
    Task<bool> UpdateProfileAsync(string userId, ProfileViewModel model);
    Task<List<Address>> GetAddressesAsync(string userId);
    Task<Address?> GetAddressAsync(string userId, int addressId);
    Task<Address> AddAddressAsync(string userId, AddressFormViewModel model);
    Task<bool> UpdateAddressAsync(string userId, AddressFormViewModel model);
    Task<bool> DeleteAddressAsync(string userId, int addressId);
    Task<bool> SetDefaultAddressAsync(string userId, int addressId);
}
