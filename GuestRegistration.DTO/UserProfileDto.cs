namespace GuestRegistration.DTO;

public sealed record CardSummaryDto(string Holder, string Brand, string LastFourDigits, int Month, int Year);
public sealed record UserProfileDto(string Login, string FirstName, string LastName, string Gender,
    string Address, string Email, string Phone, IReadOnlyList<CardSummaryDto> Cards);
