using System.Security.Claims;
using GuestRegistration.Business.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace GuestRegistration.Mvc.Authentication;

public static class SessionPrincipal
{
    public const string StampClaim = "guest:credential-stamp";
    public const string DisplayNameClaim = "guest:display-name";
    public static ClaimsPrincipal Create(AuthenticatedUser user, RememberedSession ticket) => new(new ClaimsIdentity(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)),
        new Claim(ClaimTypes.Name, user.Login),
        new Claim(ClaimTypes.Role, user.HasGuestAccess ? "Guest" : "Restricted"),
        new Claim(DisplayNameClaim, user.DisplayName),
        new Claim(StampClaim, ticket.CredentialStamp)
    }, CookieAuthenticationDefaults.AuthenticationScheme));
}
