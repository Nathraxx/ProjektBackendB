using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ListOfFriendsModel : PageModel
    {
        private readonly IFriendsService _service;

        [BindProperty(SupportsGet = true)]
        public bool UseSeeds { get; set; } = true;

        [BindProperty(SupportsGet = true)]
        public string SearchFilter { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string CountryFilter { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string CityFilter { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public int PageNr { get; set; }

        public List<IFriend> Friends { get; set; }
        public int NrOfFriends { get; set; }
        public int PageSize { get; } = 10;
        public int NrVisiblePages { get; set; }
        public int PrevPageNr => Math.Max(PageNr - 1, 0);
        public int NextPageNr => Math.Min(PageNr + 1, Math.Max(NrVisiblePages - 1, 0));

        public async Task<IActionResult> OnGetAsync()
        {
            PageNr = Math.Max(PageNr, 0);
            var response = await _service.ReadFriendsAsync(
                UseSeeds, false, SearchFilter, PageNr, PageSize, CountryFilter, CityFilter);

            NrOfFriends = response.DbItemsCount;
            NrVisiblePages = response.PageCount;

            var lastPage = Math.Max(NrVisiblePages - 1, 0);
            if (PageNr > lastPage)
            {
                PageNr = lastPage;
                response = await _service.ReadFriendsAsync(
                    UseSeeds, false, SearchFilter, PageNr, PageSize, CountryFilter, CityFilter);
            }

            Friends = response.PageItems;

            return Page();
        }

        public ListOfFriendsModel(IFriendsService service)
        {
            _service = service;
        }
    }
}
