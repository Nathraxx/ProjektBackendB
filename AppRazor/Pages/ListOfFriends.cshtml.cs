using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Models.Interfaces;
using Services;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ListOfFriendsModel : PageModel
    {
        readonly IFriendsService _service = null;
        readonly ILogger<ListOfFriendsModel> _logger = null;

        public bool UseSeeds { get; set; } = true;
        
        public List<IFriend> Friends { get; set; }

        public int NrOfFriends { get; set; }

        //will execute on a Get request
        public async Task<IActionResult> OnGetAsync()
        {   
            //Read one group to get the total count of friends in the database
            var _resp = await _service.ReadFriendsAsync(UseSeeds, false, null, 0, 1);
            Friends = _resp.PageItems;
            NrOfFriends = _resp.DbItemsCount;

            //Read all groups from the database 
            _resp = await _service.ReadFriendsAsync(UseSeeds, false, null, 0, NrOfFriends);
            Friends = _resp.PageItems;
            NrOfFriends = _resp.DbItemsCount;

            return Page();
        }

        //Inject services just like in WebApi
        public ListOfFriendsModel(IFriendsService service, ILogger<ListOfFriendsModel> logger)
        {
            _service = service;
            _logger = logger;
        }
    }
}
