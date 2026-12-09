using System.ComponentModel.DataAnnotations;

namespace AppMvc.ViewModels;

public class SeedViewModel
{
    [Range(0, int.MaxValue, ErrorMessage = "Enter a non-negative number of friends.")]
    public int NrOfItemsToSeed { get; set; } = 100;

    public bool RemoveSeeds { get; set; } = true;

    public int NrOfFriends { get; set; }
}
