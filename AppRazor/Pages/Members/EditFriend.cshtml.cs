using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages;

public class EditFriendModel : PageModel
{
    private readonly IFriendsService _friendsService;

    [BindProperty]
    public FriendEditInput Input { get; set; } = new();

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

    public EditFriendModel(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            var friend = (await _friendsService.ReadFriendAsync(id, flat: false)).Item;
            Input = new FriendEditInput
            {
                FriendId = friend.FriendId,
                FirstName = friend.FirstName,
                LastName = friend.LastName,
                Email = friend.Email,
                Birthday = friend.Birthday?.Date
            };

            return Page();
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        var id = Input.FriendId;
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        if (Input.Birthday.HasValue &&
            (Input.Birthday.Value.Year < 1900 || Input.Birthday.Value.Date > DateTime.Today))
        {
            ModelState.AddModelError("Input.Birthday", "Birthday must be between 1900 and today.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var currentFriend = (await _friendsService.ReadFriendAsync(id, flat: false)).Item;
            var update = new FriendCuDto(currentFriend)
            {
                FirstName = Input.FirstName.Trim(),
                LastName = Input.LastName.Trim(),
                Email = Input.Email.Trim(),
                Birthday = Input.Birthday?.Date
            };

            update.EnsureValidity();
            await _friendsService.UpdateFriendAsync(update);

            return RedirectToPage("/ViewFriend", new
            {
                id,
                PageNr,
                UseSeeds,
                SearchFilter,
                CountryFilter,
                CityFilter
            });
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }
    }

    public IActionResult OnPostCancel()
    {
        var id = Input.FriendId;
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        return RedirectToPage("/ViewFriend", new
        {
            id,
            PageNr,
            UseSeeds,
            SearchFilter,
            CountryFilter,
            CityFilter
        });
    }
}

public class FriendEditInput
{
    public Guid FriendId { get; set; }

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [RegularExpression(
        @"^[A-Za-z0-9åäöÅÄÖ!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Za-z0-9åäöÅÄÖ!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Za-z0-9åäöÅÄÖ](?:[A-Za-z0-9åäöÅÄÖ-]{0,61}[A-Za-z0-9åäöÅÄÖ])?\.)+[A-Za-zåäöÅÄÖ]{2,63}$",
        ErrorMessage = "Enter a valid email address, such as name@example.com.")]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime? Birthday { get; set; }
}
