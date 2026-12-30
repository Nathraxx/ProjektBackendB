using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using AppMvc.ViewModels;
using System.Linq;
namespace AppMvc.Controllers;

public class FriendsController : Controller
{
    private readonly IFriendsService _friendsService;

    public FriendsController(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task<IActionResult> Friends()
    {
        var response = await _friendsService.ReadFriendsAsync(
         seeded: true,
         flat: false,
         filter: null,
         pageNumber: 0,
         pageSize: 100);

        var model = new FriendsViewModel
        {
            Friends = response.PageItems.Select(friend => new FriendListItemViewModel
            {
                FirstName = friend.FirstName,
                LastName = friend.LastName,
                StreetAddress = friend.Address?.StreetAddress,
                City = friend.Address?.City,
                ZipCode = friend.Address?.ZipCode,
                Country = friend.Address?.Country
            }).ToList()
        };

        return View(model);
    }
}