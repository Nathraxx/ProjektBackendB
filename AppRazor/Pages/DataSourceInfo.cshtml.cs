using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class DataSourceInfoModel : PageModel
    {
        public Models.DTO.GstUsrInfoAllDto Info { get; set; }

        readonly IAdminService _service;

        public DataSourceInfoModel(IAdminService service)
        {
            _service = service;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Info = (await _service.GuestInfoAsync()).Item;
            return Page();
        }
    }
}
