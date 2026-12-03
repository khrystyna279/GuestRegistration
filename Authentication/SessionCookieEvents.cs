using System.Security.Claims;
using GuestRegistration.Business.Interfaces;
using GuestRegistration.Business.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace GuestRegistration.Mvc.Authentication;

public sealed class SessionCookieEvents : CookieAuthenticationEvents
{
    private readonly IAccountService _accounts;
    private readonly WebSessionStore _store;
    public SessionCookieEvents(IAccountService accounts, WebSessionStore store) { _accounts = accounts; _store = store; }
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        string? stamp = context.Principal?.FindFirstValue(SessionPrincipal.StampClaim);
        if (!int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out int id) || id < 1 || stamp?.Length != 64)
        { await Reject(context); return; }
        var ticket = new RememberedSession(id, stamp);
        _store.Save(ticket);
        // Restore verifies the current password stamp, user existence and current role in Business.
        var user = _accounts.RestoreSession();
        if (user == null) { await Reject(context); return; }
        var fresh = SessionPrincipal.Create(user, ticket);
        bool changed = context.Principal!.FindFirstValue(ClaimTypes.Role) != fresh.FindFirstValue(ClaimTypes.Role)
            || context.Principal.FindFirstValue(SessionPrincipal.DisplayNameClaim) != user.DisplayName;
        context.ReplacePrincipal(fresh);
        context.ShouldRenew = changed;
    }
    private static async Task Reject(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
