using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ViewFriendModel : PageModel
    {
        private readonly IFriendsService _friendsService;
        private readonly IPetsService _petsService;
        private readonly IQuotesService _quotesService;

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

        public IFriend Friend { get; private set; }

        public ViewFriendModel(
            IFriendsService friendsService,
            IPetsService petsService,
            IQuotesService quotesService)
        {
            _friendsService = friendsService;
            _petsService = petsService;
            _quotesService = quotesService;
        }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            try
            {
                Friend = (await _friendsService.ReadFriendAsync(id, flat: false)).Item;
                return Page();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> OnPostDeletePetAsync(Guid id, Guid petId)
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

            return RedirectToFriend(id);
        }

        public async Task<IActionResult> OnPostDeleteQuoteAsync(Guid id, Guid quoteId)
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

            return RedirectToFriend(id);
        }

        private IActionResult RedirectToFriend(Guid id)
        {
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
}
