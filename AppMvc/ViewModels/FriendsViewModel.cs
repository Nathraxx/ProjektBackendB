namespace AppMvc.ViewModels;

public class FriendsViewModel
{
    public List<FriendListItemViewModel> Friends { get; set; } = new();
}

public class FriendListItemViewModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string StreetAddress { get; set; }
    public string City { get; set; }
    public int? ZipCode { get; set; }
    public string Country { get; set; }
}