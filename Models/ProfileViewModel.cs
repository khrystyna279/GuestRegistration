namespace GuestRegistration.Mvc.Models;
public sealed class ProfileViewModel
{
    public string Login { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Gender { get; set; } = "";
    public string Address { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public List<CardViewModel> Cards { get; set; } = new();
}
public sealed class CardViewModel
{
    public string Holder { get; set; } = "";
    public string Brand { get; set; } = "";
    public string LastFourDigits { get; set; } = "";
    public int Month { get; set; }
    public int Year { get; set; }
}
