using System.Security.Claims;
using AutoMapper;
using GuestRegistration.Business.Interfaces;
using GuestRegistration.Business.Models;
using GuestRegistration.DTO;
using GuestRegistration.Mvc.Authentication;
using GuestRegistration.Mvc.Controllers;
using GuestRegistration.Mvc.Mapping;
using GuestRegistration.Mvc.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GuestRegistration.Tests.Mvc;

internal static class ControllerTestContext
{
    public static readonly MapperConfiguration Configuration = new(configuration => configuration.AddProfile<WebMappingProfile>(), NullLoggerFactory.Instance);
    public static IMapper Mapper => Configuration.CreateMapper();
    public static RegistrationViewModel Registration() => new()
    {
        Login="new_guest", FirstName="Test", LastName="User", Password="Student123!", ConfirmPassword="Student123!",
        RecoveryWord="school", Gender="Other", Address="Lviv", Email="guest@example.com", Phone="+380990000001",
        CardNumber="4111111111111111", CardHolder="TEST USER", ExpirationMonth="12", ExpirationYear="2099"
    };
    public static T Attach<T>(T controller, RecordingAuthentication? authentication = null, bool signedIn = false, string role = "Guest") where T:Controller
    {
        var services = new ServiceCollection().AddSingleton<IAuthenticationService>(authentication ?? new RecordingAuthentication()).BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices=services };
        if (signedIn) context.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role,role), new Claim(ClaimTypes.Name,"guest") }, "Cookies"));
        controller.ControllerContext = new ControllerContext { HttpContext=context };
        controller.ControllerContext.RouteData = new Microsoft.AspNetCore.Routing.RouteData();
        controller.Url = new Microsoft.AspNetCore.Mvc.Routing.UrlHelper(controller.ControllerContext);
        controller.TempData = new TempDataDictionary(context,new TestTempDataProvider());
        return controller;
    }
}

internal sealed class RecordingAuthentication : IAuthenticationService
{
    public ClaimsPrincipal? SignedIn { get; private set; }
    public bool SignedOut { get; private set; }
    public AuthenticationProperties? Properties { get; private set; }
    public Task<AuthenticateResult> AuthenticateAsync(HttpContext context,string? scheme) => Task.FromResult(AuthenticateResult.NoResult());
    public Task ChallengeAsync(HttpContext context,string? scheme,AuthenticationProperties? properties) => Task.CompletedTask;
    public Task ForbidAsync(HttpContext context,string? scheme,AuthenticationProperties? properties) => Task.CompletedTask;
    public Task SignInAsync(HttpContext context,string? scheme,ClaimsPrincipal principal,AuthenticationProperties? properties)
    { SignedIn=principal; Properties=properties; return Task.CompletedTask; }
    public Task SignOutAsync(HttpContext context,string? scheme,AuthenticationProperties? properties)
    { SignedOut=true; return Task.CompletedTask; }
}
internal sealed class TestTempDataProvider : ITempDataProvider
{
    public IDictionary<string,object> LoadTempData(HttpContext context) => new Dictionary<string,object>();
    public void SaveTempData(HttpContext context,IDictionary<string,object> values) { }
}
internal sealed class StubAccounts : IAccountService
{
    private readonly WebSessionStore _store;
    public StubAccounts(WebSessionStore store) => _store=store;
    public AuthenticatedUser? CurrentUser { get; set; }
    public AccountResult Result { get; set; } = AccountResult.Success();
    public int Calls { get; private set; }
    public bool LoggedOut { get; private set; }
    public object? Input { get; private set; }
    public AuthenticatedUser? Restored { get; set; }
    public AccountResult Register(RegistrationInput input) { Calls++;Input=input;return Result; }
    public AccountResult Login(LoginInput input)
    {
        Calls++; Input=input;
        if (Result.IsSuccess && Result.User != null) _store.Save(new(Result.User.Id,new string('a',64)));
        return Result;
    }
    public AccountResult RecoverPassword(RecoveryInput input) { Calls++;Input=input;return Result; }
    public AuthenticatedUser? RestoreSession() => Restored;
    public void Logout() { LoggedOut=true;_store.Clear(); }
}
internal sealed class StubProfiles : IProfileService
{
    public bool Denied { get; set; }
    public UserProfileDto GetCurrentProfile() => Denied ? throw new UnauthorizedAccessException() : new("guest","Test","User","Other","Lviv","guest@example.com","+380990000001",
        new[] { new CardSummaryDto("TEST USER","Visa","1111",12,2099) });
}
