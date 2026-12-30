using Models.DTO;

namespace AppMvc.ViewModels;

public class DataSourceInfoViewModel
{
    public GstUsrInfoAllDto Info { get; set; }
    public string SelectedCountry { get; set; } = string.Empty;
    public List<string> Countries { get; set; } = new();
    public List<CityOverviewRowViewModel> Cities { get; set; } = new();
}

public class CityOverviewRowViewModel
{
    public string City { get; set; } = string.Empty;
    public int NrFriends { get; set; }
    public int NrPets { get; set; }
}
