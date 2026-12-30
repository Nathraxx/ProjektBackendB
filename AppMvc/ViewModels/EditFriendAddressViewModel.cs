using System.ComponentModel.DataAnnotations;

namespace AppMvc.ViewModels;

public class EditFriendAddressViewModel
{
    public Guid FriendId { get; set; }
    public int PageNr { get; set; }
    public bool UseSeeds { get; set; } = true;
    public string SearchFilter { get; set; } = string.Empty;
    public string CountryFilter { get; set; } = string.Empty;
    public string CityFilter { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string StreetAddress { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Zip code must be greater than zero.")]
    public int ZipCode { get; set; }

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string City { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string Country { get; set; } = string.Empty;
}
