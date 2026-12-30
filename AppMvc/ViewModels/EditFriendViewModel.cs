using System.ComponentModel.DataAnnotations;

namespace AppMvc.ViewModels;

public class EditFriendViewModel
{
    public Guid FriendId { get; set; }
    public int PageNr { get; set; }
    public bool UseSeeds { get; set; } = true;
    public string SearchFilter { get; set; } = string.Empty;
    public string CountryFilter { get; set; } = string.Empty;
    public string CityFilter { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9åäöÅÄÖ\s]+$", ErrorMessage = "Use letters, numbers, and spaces only.")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [RegularExpression(
        @"^[A-Za-z0-9åäöÅÄÖ!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Za-z0-9åäöÅÄÖ!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Za-z0-9åäöÅÄÖ](?:[A-Za-z0-9åäöÅÄÖ-]{0,61}[A-Za-z0-9åäöÅÄÖ])?\.)+[A-Za-zåäöÅÄÖ]{2,63}$",
        ErrorMessage = "Enter a valid email address, such as name@example.com.")]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime? Birthday { get; set; }
}
