using System.Security.Claims;
using GuestRegistration.Business.Models;
using GuestRegistration.Mvc.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
namespace GuestRegistration.Tests.Mvc;
public sealed class SessionCookieEventsTests
{
    [Theory]
    [InlineData(true)][InlineData(false)]
    public async Task CookieValidation_RefreshesRoleFromBusiness(bool permitted)
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store){Restored=new(7,"guest","Updated User",permitted)};
        var auth=new RecordingAuthentication();var context=Context(auth,SessionPrincipal.Create(new(7,"guest","Old User",true),new(7,new string('a',64))));
        await new SessionCookieEvents(accounts,store).ValidatePrincipal(context);
        Assert.True(context.Principal!.IsInRole(permitted?"Guest":"Restricted"));Assert.True(context.ShouldRenew);
        Assert.Equal("Updated User",context.Principal.FindFirstValue(SessionPrincipal.DisplayNameClaim));Assert.False(auth.SignedOut);
    }
    [Fact]
    public async Task InvalidatedPasswordOrDeletedUser_RejectsCookie()
    {
        var store=new WebSessionStore();var auth=new RecordingAuthentication();var context=Context(auth,SessionPrincipal.Create(new(7,"guest","User",true),new(7,new string('a',64))));
        await new SessionCookieEvents(new StubAccounts(store),store).ValidatePrincipal(context);
        Assert.Null(context.Principal);Assert.True(auth.SignedOut);
    }
    [Fact]
    public async Task MalformedCookieClaims_RejectsCookie()
    {
        var store=new WebSessionStore();var auth=new RecordingAuthentication();var context=Context(auth,new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,"bad")},"Cookies")));
        await new SessionCookieEvents(new StubAccounts(store),store).ValidatePrincipal(context);
        Assert.Null(context.Principal);Assert.True(auth.SignedOut);Assert.Null(store.Load());
    }
    private static CookieValidatePrincipalContext Context(RecordingAuthentication auth,ClaimsPrincipal principal)
    {
        var http=new DefaultHttpContext{RequestServices=new ServiceCollection().AddSingleton<IAuthenticationService>(auth).BuildServiceProvider()};
        return new(http,new AuthenticationScheme("Cookies",null,typeof(CookieAuthenticationHandler)),new CookieAuthenticationOptions(),new AuthenticationTicket(principal,"Cookies"));
    }
}
