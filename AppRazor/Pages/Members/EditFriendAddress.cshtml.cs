using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages;

public class EditFriendAddressModel : PageModel
{
    private readonly IFriendsService _friendsService;
    private readonly IAddressesService _addressesService;

    [BindProperty]
    public FriendAddressEditInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public int PageNr { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool UseSeeds { get; set; } = true;

    [BindProperty(SupportsGet = true)]
    public string SearchFilter { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public string CountryFilter { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public string CityFilter { get; set; } = string.Empty;

    public EditFriendAddressModel(IFriendsService friendsService, IAddressesService addressesService)
    {
        _friendsService = friendsService;
        _addressesService = addressesService;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            var friend = (await _friendsService.ReadFriendAsync(id, flat: false)).Item;
            Input.FriendId = friend.FriendId;

            if (friend.Address is not null)
            {
                var address = (await _addressesService.ReadAddressAsync(friend.Address.AddressId, flat: false)).Item;
                Input.StreetAddress = address.StreetAddress;
                Input.ZipCode = address.ZipCode;
                Input.City = address.City;
                Input.Country = address.Country;
            }

            return Page();
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        var friendId = Input.FriendId;
        if (friendId == Guid.Empty)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        IFriend friend;
        try
        {
            friend = (await _friendsService.ReadFriendAsync(friendId, flat: false)).Item;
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

        update.StreetAddress = Input.StreetAddress.Trim();
        update.ZipCode = Input.ZipCode;
        update.City = Input.City.Trim();
        update.Country = Input.Country.Trim();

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
            return Page();
        }

        return RedirectToPage("/ViewFriend", new
        {
            id = friendId,
            PageNr,
            UseSeeds,
            SearchFilter,
            CountryFilter,
            CityFilter
        });
    }

    public IActionResult OnPostCancel()
    {
        if (Input.FriendId == Guid.Empty)
        {
            return NotFound();
        }

        return RedirectToPage("/ViewFriend", new
        {
            id = Input.FriendId,
            PageNr,
            UseSeeds,
            SearchFilter,
            CountryFilter,
            CityFilter
        });
    }
}

public class FriendAddressEditInput
{
    public Guid FriendId { get; set; }

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string StreetAddress { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Zip code must be greater than zero.")]
    public int ZipCode { get; set; }

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string City { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string Country { get; set; } = string.Empty;
}
