using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class SeedModel : PageModel
    {
        //Just like for WebApi
        readonly IAdminService _admin_service = null;

        public int NrOfFriends { get; set; }

        [BindProperty]
        [Required (ErrorMessage = "You must enter nr of items to seed")]
        public int NrOfItemsToSeed { get; set; } = 100;

        [BindProperty]
        public bool RemoveSeeds { get; set; } = true;

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadNrOfFriendsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                if (RemoveSeeds)
                {
                    await _admin_service.RemoveSeedAsync(true);
                    await _admin_service.RemoveSeedAsync(false);
                }
                await _admin_service.SeedAsync(NrOfItemsToSeed);

                return RedirectToPage("/DataSourceInfo");
            }

            await LoadNrOfFriendsAsync();
            return Page();
        }

        private async Task LoadNrOfFriendsAsync()
        {
            var info = await _admin_service.GuestInfoAsync();
            NrOfFriends = info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends;
        }

        //Inject services just like in WebApi
        public SeedModel(IAdminService admin_service)
        {
            _admin_service = admin_service;
        }
    }
}
