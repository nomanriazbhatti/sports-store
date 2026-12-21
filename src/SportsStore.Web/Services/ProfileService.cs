using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Data;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.ViewModels;

namespace SportsStore.Web.Services;

public class ProfileService : IProfileService
{
    private readonly AppDbContext _db;

    public ProfileService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ProfileViewModel?> GetProfileAsync(string userId)
    {
        var user = await _db.Users
            .Include(u => u.CustomerProfile)
            .Include(u => u.Addresses)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null)
        {
            return null;
        }

        return new ProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.CustomerProfile?.PhoneNumber ?? user.PhoneNumber,
            DateOfBirth = user.CustomerProfile?.DateOfBirth,
            Gender = user.CustomerProfile?.Gender,
            FavouriteSport = user.CustomerProfile?.FavouriteSport,
            Addresses = user.Addresses.OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id).ToList()
        };
    }

    public async Task<bool> UpdateProfileAsync(string userId, ProfileViewModel model)
    {
        var user = await _db.Users
            .Include(u => u.CustomerProfile)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null)
        {
            return false;
        }

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber?.Trim();

        if (user.CustomerProfile is null)
        {
            user.CustomerProfile = new CustomerProfile { UserId = userId };
            _db.CustomerProfiles.Add(user.CustomerProfile);
        }

        user.CustomerProfile.PhoneNumber = model.PhoneNumber?.Trim();
        user.CustomerProfile.DateOfBirth = model.DateOfBirth;
        user.CustomerProfile.Gender = model.Gender;
        user.CustomerProfile.FavouriteSport = model.FavouriteSport?.Trim();

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<Address>> GetAddressesAsync(string userId)
    {
        return await _db.Addresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<Address?> GetAddressAsync(string userId, int addressId)
    {
        return await _db.Addresses
            .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
    }

    public async Task<Address> AddAddressAsync(string userId, AddressFormViewModel model)
    {
        var hasExisting = await _db.Addresses.AnyAsync(a => a.UserId == userId);
        var makeDefault = model.IsDefault || !hasExisting;

        if (makeDefault)
        {
            await ClearDefaultAsync(userId);
        }

        var address = new Address
        {
            UserId = userId,
            Label = model.Label.Trim(),
            RecipientName = model.RecipientName.Trim(),
            PhoneNumber = model.PhoneNumber.Trim(),
            AddressLine1 = model.AddressLine1.Trim(),
            AddressLine2 = model.AddressLine2?.Trim(),
            City = model.City.Trim(),
            Province = model.Province,
            PostalCode = model.PostalCode?.Trim(),
            IsDefault = makeDefault
        };

        _db.Addresses.Add(address);
        await _db.SaveChangesAsync();
        return address;
    }

    public async Task<bool> UpdateAddressAsync(string userId, AddressFormViewModel model)
    {
        var address = await _db.Addresses
            .FirstOrDefaultAsync(a => a.Id == model.Id && a.UserId == userId);

        if (address is null)
        {
            return false;
        }

        if (model.IsDefault && !address.IsDefault)
        {
            await ClearDefaultAsync(userId);
        }

        address.Label = model.Label.Trim();
        address.RecipientName = model.RecipientName.Trim();
        address.PhoneNumber = model.PhoneNumber.Trim();
        address.AddressLine1 = model.AddressLine1.Trim();
        address.AddressLine2 = model.AddressLine2?.Trim();
        address.City = model.City.Trim();
        address.Province = model.Province;
        address.PostalCode = model.PostalCode?.Trim();
        address.IsDefault = model.IsDefault || address.IsDefault;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAddressAsync(string userId, int addressId)
    {
        var address = await _db.Addresses
            .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

        if (address is null)
        {
            return false;
        }

        var wasDefault = address.IsDefault;
        _db.Addresses.Remove(address);
        await _db.SaveChangesAsync();

        if (wasDefault)
        {
            var next = await _db.Addresses.FirstOrDefaultAsync(a => a.UserId == userId);
            if (next is not null)
            {
                next.IsDefault = true;
                await _db.SaveChangesAsync();
            }
        }

        return true;
    }

    public async Task<bool> SetDefaultAddressAsync(string userId, int addressId)
    {
        var address = await _db.Addresses
            .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

        if (address is null)
        {
            return false;
        }

        await ClearDefaultAsync(userId);
        address.IsDefault = true;
        await _db.SaveChangesAsync();
        return true;
    }

    private async Task ClearDefaultAsync(string userId)
    {
        var currentDefaults = await _db.Addresses
            .Where(a => a.UserId == userId && a.IsDefault)
            .ToListAsync();

        foreach (var addr in currentDefaults)
        {
            addr.IsDefault = false;
        }
    }
}
