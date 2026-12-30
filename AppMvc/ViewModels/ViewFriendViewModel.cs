using Models.Interfaces;

namespace AppMvc.ViewModels;

public class ViewFriendViewModel
{
    public IFriend Friend { get; set; }
    public int PageNr { get; set; }
    public bool UseSeeds { get; set; }
    public string SearchFilter { get; set; } = string.Empty;
    public string CountryFilter { get; set; } = string.Empty;
    public string CityFilter { get; set; } = string.Empty;
}
