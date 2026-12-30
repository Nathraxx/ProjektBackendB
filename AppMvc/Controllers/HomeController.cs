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

    public async Task<IActionResult> Overview(string selectedCountry = "")
    {
        var info = await _service.GuestInfoAsync();
        var model = new DataSourceInfoViewModel
        {
            Info = info.Item,
            Countries = info.Item.Friends
                .Where(friend => friend.Country is not null && friend.City is null)
                .Select(friend => friend.Country)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(country => country)
                .ToList()
        };

        model.SelectedCountry = string.IsNullOrWhiteSpace(selectedCountry)
            ? model.Countries.FirstOrDefault() ?? string.Empty
            : selectedCountry;

        var citiesByName = new Dictionary<string, CityOverviewRowViewModel>(StringComparer.OrdinalIgnoreCase);

        foreach (var friendCity in info.Item.Friends.Where(friend =>
                     friend.City is not null &&
                     string.Equals(friend.Country, model.SelectedCountry, StringComparison.OrdinalIgnoreCase)))
        {
            var city = GetOrAddCity(citiesByName, friendCity.City);
            city.NrFriends += friendCity.NrFriends;
        }

        foreach (var petCity in info.Item.Pets.Where(pet =>
                     pet.City is not null &&
                     string.Equals(pet.Country, model.SelectedCountry, StringComparison.OrdinalIgnoreCase)))
        {
            var city = GetOrAddCity(citiesByName, petCity.City);
            city.NrPets += petCity.NrPets;
        }

        model.Cities = citiesByName.Values
            .OrderBy(city => city.City)
            .ToList();

        return View(model);
    }

    private static CityOverviewRowViewModel GetOrAddCity(
        Dictionary<string, CityOverviewRowViewModel> citiesByName,
        string cityName)
    {
        if (!citiesByName.TryGetValue(cityName, out var city))
        {
            city = new CityOverviewRowViewModel { City = cityName };
            citiesByName.Add(cityName, city);
        }

        return city;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Error { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    
}