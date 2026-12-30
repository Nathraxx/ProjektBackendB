using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using AppMvc.ViewModels;
using Models.DTO;
using Models.Interfaces;

namespace AppMvc.Controllers;

public class FriendsController : Controller
{
    private readonly IFriendsService _friendsService;
    private readonly IAddressesService _addressesService;
    private readonly IPetsService _petsService;
    private readonly IQuotesService _quotesService;
    private const int FriendsPageSize = 10;

    public FriendsController(
        IFriendsService friendsService,
        IAddressesService addressesService,
        IPetsService petsService,
        IQuotesService quotesService)
    {
        _friendsService = friendsService;
        _addressesService = addressesService;
        _petsService = petsService;
        _quotesService = quotesService;
    }

    [HttpGet]
    public async Task<IActionResult> Friends(
        bool useSeeds = true,
        string searchFilter = "",
        string countryFilter = "",
        string cityFilter = "",
        int pageNr = 0)
    {
        pageNr = Math.Max(pageNr, 0);
        var response = await _friendsService.ReadFriendsAsync(
            seeded: useSeeds,
            flat: false,
            filter: searchFilter,
            pageNumber: pageNr,
            pageSize: FriendsPageSize,
            country: countryFilter,
            city: cityFilter);

        var model = new FriendsViewModel
        {
            NrOfFriends = response.DbItemsCount,
            PageNr = pageNr,
            PageSize = FriendsPageSize,
            NrVisiblePages = response.PageCount,
            UseSeeds = useSeeds,
            SearchFilter = searchFilter,
            CountryFilter = countryFilter,
            CityFilter = cityFilter
        };

        var lastPage = Math.Max(model.NrVisiblePages - 1, 0);
        if (pageNr > lastPage)
        {
            model.PageNr = lastPage;
            response = await _friendsService.ReadFriendsAsync(
                seeded: useSeeds,
                flat: false,
                filter: searchFilter,
                pageNumber: model.PageNr,
                pageSize: FriendsPageSize,
                country: countryFilter,
                city: cityFilter);
        }

        model.Friends = response.PageItems.Select(friend => new FriendListItemViewModel
        {
            FriendId = friend.FriendId,
            FirstName = friend.FirstName,
            LastName = friend.LastName,
            StreetAddress = friend.Address?.StreetAddress,
            City = friend.Address?.City,
            ZipCode = friend.Address?.ZipCode,
            Country = friend.Address?.Country
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ViewFriend(
        Guid id,
        int pageNr = 0,
        bool useSeeds = true,
        string searchFilter = "",
        string countryFilter = "",
        string cityFilter = "")
    {
        try
        {
            var friend = (await _friendsService.ReadFriendAsync(id, flat: false)).Item;
            var model = new ViewFriendViewModel
            {
                Friend = friend,
                PageNr = Math.Max(pageNr, 0),
                UseSeeds = useSeeds,
                SearchFilter = searchFilter,
                CountryFilter = countryFilter,
                CityFilter = cityFilter
            };

            return View(model);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditFriend(
        Guid id,
        int pageNr = 0,
        bool useSeeds = true,
        string searchFilter = "",
        string countryFilter = "",
        string cityFilter = "")
    {
        try
        {
            var friend = (await _friendsService.ReadFriendAsync(id, flat: false)).Item;
            var model = new EditFriendViewModel
            {
                FriendId = friend.FriendId,
                FirstName = friend.FirstName,
                LastName = friend.LastName,
                Email = friend.Email,
                Birthday = friend.Birthday?.Date,
                PageNr = Math.Max(pageNr, 0),
                UseSeeds = useSeeds,
                SearchFilter = searchFilter,
                CountryFilter = countryFilter,
                CityFilter = cityFilter
            };

            return View(model);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditFriend(EditFriendViewModel model)
    {
        if (model.FriendId == Guid.Empty)
        {
            return NotFound();
        }

        if (model.Birthday.HasValue &&
            (model.Birthday.Value.Year < 1900 || model.Birthday.Value.Date > DateTime.Today))
        {
            ModelState.AddModelError(nameof(model.Birthday), "Birthday must be between 1900 and today.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var currentFriend = (await _friendsService.ReadFriendAsync(model.FriendId, flat: false)).Item;
            var update = new FriendCuDto(currentFriend)
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim(),
                Birthday = model.Birthday?.Date
            };
            update.EnsureValidity();
            await _friendsService.UpdateFriendAsync(update);

            return RedirectToFriend(
                model.FriendId,
                model.PageNr,
                model.UseSeeds,
                model.SearchFilter,
                model.CountryFilter,
                model.CityFilter);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditAddress(
        Guid id,
        int pageNr = 0,
        bool useSeeds = true,
        string searchFilter = "",
        string countryFilter = "",
        string cityFilter = "")
    {
        try
        {
            var friend = (await _friendsService.ReadFriendAsync(id, flat: false)).Item;
            var model = new EditFriendAddressViewModel
            {
                FriendId = friend.FriendId,
                PageNr = Math.Max(pageNr, 0),
                UseSeeds = useSeeds,
                SearchFilter = searchFilter,
                CountryFilter = countryFilter,
                CityFilter = cityFilter
            };

            if (friend.Address is not null)
            {
                var address = (await _addressesService.ReadAddressAsync(
                    friend.Address.AddressId, flat: false)).Item;
                model.StreetAddress = address.StreetAddress;
                model.ZipCode = address.ZipCode;
                model.City = address.City;
                model.Country = address.Country;
            }

            return View(model);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAddress(EditFriendAddressViewModel model)
    {
        if (model.FriendId == Guid.Empty)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        IFriend friend;
        try
        {
            friend = (await _friendsService.ReadFriendAsync(model.FriendId, flat: false)).Item;
        }
        catch (ArgumentException)
        {
            return NotFound();
        }

        AddressCuDto update;
        if (friend.Address is not null)
        {
            try
            {
                var currentAddress = (await _addressesService.ReadAddressAsync(
                    friend.Address.AddressId, flat: false)).Item;
                update = new AddressCuDto(currentAddress);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }
        else
        {
            update = new AddressCuDto
            {
                FriendsId = new List<Guid> { friend.FriendId }
            };
        }

        update.StreetAddress = model.StreetAddress.Trim();
        update.ZipCode = model.ZipCode;
        update.City = model.City.Trim();
        update.Country = model.Country.Trim();

        try
        {
            update.EnsureValidity();
            if (update.AddressId.HasValue)
            {
                await _addressesService.UpdateAddressAsync(update);
            }
            else
            {
                await _addressesService.CreateAddressAsync(update);
            }
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }

        return RedirectToFriend(
            model.FriendId,
            model.PageNr,
            model.UseSeeds,
            model.SearchFilter,
            model.CountryFilter,
            model.CityFilter);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePet(
        Guid id,
        Guid petId,
        int pageNr = 0,
        bool useSeeds = true,
        string searchFilter = "",
        string countryFilter = "",
        string cityFilter = "")
    {
        if (id == Guid.Empty || petId == Guid.Empty)
        {
            return NotFound();
        }

        try
        {
            var pet = (await _petsService.ReadPetAsync(petId, flat: false)).Item;
            if (pet.Friend?.FriendId != id)
            {
                return NotFound();
            }

            await _petsService.DeletePetAsync(petId);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }

        return RedirectToFriend(id, pageNr, useSeeds, searchFilter, countryFilter, cityFilter);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteQuote(
        Guid id,
        Guid quoteId,
        int pageNr = 0,
        bool useSeeds = true,
        string searchFilter = "",
        string countryFilter = "",
        string cityFilter = "")
    {
        if (id == Guid.Empty || quoteId == Guid.Empty)
        {
            return NotFound();
        }

        try
        {
            var quote = (await _quotesService.ReadQuoteAsync(quoteId, flat: false)).Item;
            var remainingFriendIds = quote.Friends?
                .Where(friend => friend.FriendId != id)
                .Select(friend => friend.FriendId)
                .ToList();

            if (remainingFriendIds is null || remainingFriendIds.Count == quote.Friends.Count)
            {
                return NotFound();
            }

            if (remainingFriendIds.Count == 0)
            {
                await _quotesService.DeleteQuoteAsync(quoteId);
            }
            else
            {
                var update = new QuoteCuDto(quote)
                {
                    FriendsId = remainingFriendIds
                };
                await _quotesService.UpdateQuoteAsync(update);
            }
        }
        catch (ArgumentException)
        {
            return NotFound();
        }

        return RedirectToFriend(id, pageNr, useSeeds, searchFilter, countryFilter, cityFilter);
    }

    private IActionResult RedirectToFriend(
        Guid id,
        int pageNr,
        bool useSeeds,
        string searchFilter,
        string countryFilter,
        string cityFilter)
    {
        return RedirectToAction(nameof(ViewFriend), new
        {
            id,
            pageNr,
            useSeeds,
            searchFilter,
            countryFilter,
            cityFilter
        });
    }
}