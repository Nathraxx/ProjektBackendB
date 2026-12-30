using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AppMvc.ViewModels;
using Services;
using Microsoft.Extensions.Options;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class HomeController : Controller
{
    readonly ILogger<HomeController> _logger;
    readonly IAdminService _service = null;


    public HomeController(ILogger<HomeController> logger, IAdminService service)
    {
        _logger = logger;
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        return View();
    }

    public async Task<IActionResult> Overview()
    {
        var info = await _service.GuestInfoAsync();
        return View(info.Item);
    }

    [HttpGet]
    public async Task<IActionResult> Seed()
    {
        var model = new SeedViewModel();
        await LoadNrOfFriendsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seed(SeedViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadNrOfFriendsAsync(model);
            return View(model);
        }

        if (model.RemoveSeeds)
        {
            await _service.RemoveSeedAsync(true);
            await _service.RemoveSeedAsync(false);
        }

        await _service.SeedAsync(model.NrOfItemsToSeed);
        return RedirectToAction(nameof(Overview));
    }

    private async Task LoadNrOfFriendsAsync(SeedViewModel model)
    {
        var info = await _service.GuestInfoAsync();
        model.NrOfFriends = info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Error { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    
}