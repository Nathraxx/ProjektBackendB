namespace AppMvc.ViewModels;

public class FriendsViewModel
{
    public List<FriendListItemViewModel> Friends { get; set; } = new();
    public int NrOfFriends { get; set; }
    public int PageNr { get; set; }
    public int PageSize { get; set; } = 10;
    public int NrVisiblePages { get; set; }
    public int PrevPageNr => Math.Max(PageNr - 1, 0);
    public int NextPageNr => Math.Min(PageNr + 1, Math.Max(NrVisiblePages - 1, 0));
    public bool UseSeeds { get; set; } = true;
    public string SearchFilter { get; set; } = string.Empty;
    public string CountryFilter { get; set; } = string.Empty;
    public string CityFilter { get; set; } = string.Empty;
}

public class FriendListItemViewModel
{
    public Guid FriendId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string StreetAddress { get; set; }
    public string City { get; set; }
    public int? ZipCode { get; set; }
    public string Country { get; set; }
}