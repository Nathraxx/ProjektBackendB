using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class DataSourceInfoModel : PageModel
    {
        private readonly IAdminService _service;

        [BindProperty(SupportsGet = true)]
        public string SelectedCountry { get; set; } = string.Empty;

        public GstUsrInfoAllDto Info { get; private set; }
        public List<string> Countries { get; private set; } = new();
        public List<CityOverviewRow> Cities { get; private set; } = new();

        public DataSourceInfoModel(IAdminService service)
        {
            _service = service;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Info = (await _service.GuestInfoAsync()).Item;

            Countries = Info.Friends
                .Where(friend => friend.Country is not null && friend.City is null)
                .Select(friend => friend.Country)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(country => country)
                .ToList();

            if (string.IsNullOrWhiteSpace(SelectedCountry))
            {
                SelectedCountry = Countries.FirstOrDefault() ?? string.Empty;
            }

            var citiesByName = new Dictionary<string, CityOverviewRow>(StringComparer.OrdinalIgnoreCase);

            foreach (var friendCity in Info.Friends.Where(friend =>
                         friend.City is not null &&
                         string.Equals(friend.Country, SelectedCountry, StringComparison.OrdinalIgnoreCase)))
            {
                var city = GetOrAddCity(citiesByName, friendCity.City);
                city.NrFriends += friendCity.NrFriends;
            }

            foreach (var petCity in Info.Pets.Where(pet =>
                         pet.City is not null &&
                         string.Equals(pet.Country, SelectedCountry, StringComparison.OrdinalIgnoreCase)))
            {
                var city = GetOrAddCity(citiesByName, petCity.City);
                city.NrPets += petCity.NrPets;
            }

            Cities = citiesByName.Values
                .OrderBy(city => city.City)
                .ToList();

            return Page();
        }

        private static CityOverviewRow GetOrAddCity(
            Dictionary<string, CityOverviewRow> citiesByName,
            string cityName)
        {
            if (!citiesByName.TryGetValue(cityName, out var city))
            {
                city = new CityOverviewRow { City = cityName };
                citiesByName.Add(cityName, city);
            }

            return city;
        }
    }

    public class CityOverviewRow
    {
        public string City { get; set; }
        public int NrFriends { get; set; }
        public int NrPets { get; set; }
    }
}
