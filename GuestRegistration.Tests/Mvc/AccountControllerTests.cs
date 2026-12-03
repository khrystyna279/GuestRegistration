using System.Security.Claims;
using GuestRegistration.Business.Models;
using GuestRegistration.Mvc.Authentication;
using GuestRegistration.Mvc.Controllers;
using GuestRegistration.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GuestRegistration.Tests.Mvc;

public sealed class AccountControllerTests
{
    [Theory]
    [InlineData("Login")][InlineData("Register")][InlineData("Recover")]
    public void AnonymousGet_ShowsForm(string action)
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store);
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store));
        var result=action=="Login"?controller.Login():action=="Register"?controller.Register():controller.Recover();
        Assert.IsType<ViewResult>(result);Assert.Equal(0,accounts.Calls);
    }

    [Theory]
    [InlineData("Login")][InlineData("Register")][InlineData("Recover")]
    public async Task InvalidModel_DoesNotCallBusinessAndClearsSecrets(string action)
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store);
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store));
        controller.ModelState.AddModelError("Login","Invalid");
        IActionResult result=action=="Login"?await controller.Login(new LoginViewModel{Password="secret"}):
            action=="Register"?controller.Register(ControllerTestContext.Registration()):
            controller.Recover(new RecoveryViewModel{Password="secret",ConfirmPassword="secret",RecoveryWord="secret"});
        var view=Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);Assert.Equal(0,accounts.Calls);
        foreach(string property in new[]{"Password","ConfirmPassword","RecoveryWord","CardNumber"})
            if(view.Model!.GetType().GetProperty(property) is {} field) Assert.Equal("",field.GetValue(view.Model));
    }

    [Fact]
    public async Task WrongPassword_ShowsBusinessErrorAndDoesNotSignIn()
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store){Result=AccountResult.Failure("Wrong credentials")};var auth=new RecordingAuthentication();
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store),auth);
        var result=Assert.IsType<ViewResult>(await controller.Login(new LoginViewModel{Login="guest",Password="wrong"}));
        Assert.Equal("Login",result.ViewName);Assert.Null(auth.SignedIn);Assert.False(controller.ModelState.IsValid);
        Assert.Equal("wrong",Assert.IsType<LoginInput>(accounts.Input).Password);
        Assert.Equal("",Assert.IsType<LoginViewModel>(result.Model).Password);
    }

    [Theory]
    [InlineData(true,"Profile","Index")][InlineData(false,null,"AccessDenied")]
    public async Task ValidLogin_SignsInBothGuestAndUserWithoutPrivileges(bool permitted,string? destination,string action)
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store){Result=AccountResult.Success(new(7,"guest","Test User",permitted))};var auth=new RecordingAuthentication();
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store),auth);
        var result=Assert.IsType<RedirectToActionResult>(await controller.Login(new LoginViewModel{Login="guest",Password="Student123!"}));
        Assert.Equal(action,result.ActionName);Assert.Equal(destination,result.ControllerName);
        var principal = Assert.IsType<ClaimsPrincipal>(auth.SignedIn);
        Assert.Equal("7",principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.True(principal.IsInRole(permitted?"Guest":"Restricted"));Assert.True(auth.Properties!.IsPersistent);
        Assert.DoesNotContain(principal.Claims,claim=>claim.Value=="Student123!");
    }

    [Fact]
    public void Register_MapsAllFieldsToBusinessAndRedirectsToLogin()
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store);
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store));
        var result=Assert.IsType<RedirectToActionResult>(controller.Register(ControllerTestContext.Registration()));
        var input=Assert.IsType<RegistrationInput>(accounts.Input);
        Assert.Equal("new_guest",input.Login);Assert.Equal("4111111111111111",input.CardNumber);Assert.Equal("school",input.RecoveryWord);
        Assert.Equal("2099",input.ExpirationYear);Assert.Equal("Login",result.ActionName);Assert.NotNull(controller.TempData["Notice"]);
    }

    [Theory]
    [InlineData("Login")][InlineData("Email")]
    public void Register_BusinessErrorIsShownAtMatchingField(string field)
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store){Result=AccountResult.Failure("Already exists",field)};
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store));
        var view=Assert.IsType<ViewResult>(controller.Register(ControllerTestContext.Registration()));
        Assert.Equal("Register",view.ViewName);Assert.Equal("Already exists",Assert.Single(controller.ModelState[field]!.Errors).ErrorMessage);
        Assert.Equal("",Assert.IsType<RegistrationViewModel>(view.Model).CardNumber);
    }

    [Theory]
    [InlineData(true)][InlineData(false)]
    public void Recover_MapsInputAndHandlesSuccessOrError(bool success)
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store){Result=success?AccountResult.Success():AccountResult.Failure("Wrong keyword")};
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store));
        var result=controller.Recover(new RecoveryViewModel{Login="guest",RecoveryWord="school",Password="NewPass123!",ConfirmPassword="NewPass123!"});
        Assert.Equal("school",Assert.IsType<RecoveryInput>(accounts.Input).RecoveryWord);
        if(success) Assert.Equal("Login",Assert.IsType<RedirectToActionResult>(result).ActionName);
        else {Assert.IsType<ViewResult>(result);Assert.False(controller.ModelState.IsValid);}
    }

    [Fact]
    public async Task Logout_ClearsBusinessSessionAndAuthenticationCookie()
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store);var auth=new RecordingAuthentication();
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store),auth,true);
        store.Save(new(1,new string('a',64)));
        var result=Assert.IsType<RedirectToActionResult>(await controller.Logout());
        Assert.True(accounts.LoggedOut);Assert.True(auth.SignedOut);Assert.Null(store.Load());Assert.Equal("Home",result.ControllerName);
    }

    [Theory]
    [InlineData("Guest","Index")][InlineData("Restricted","AccessDenied")]
    public async Task SignedInUser_CannotRegisterRecoverOrLoginAgain(string role,string expectedAction)
    {
        var store=new WebSessionStore();var accounts=new StubAccounts(store);
        var controller=ControllerTestContext.Attach(new AccountController(accounts,ControllerTestContext.Mapper,store),signedIn:true,role:role);
        foreach(var result in new[]{controller.Login(),controller.Register(),controller.Recover(),await controller.Login(new LoginViewModel()),controller.Register(new RegistrationViewModel()),controller.Recover(new RecoveryViewModel())})
            Assert.Equal(expectedAction,Assert.IsType<RedirectToActionResult>(result).ActionName);
        Assert.Equal(0,accounts.Calls);
    }

    [Fact]
    public void AccessDenied_HasForbiddenStatusAndLogoutIsPostOnly()
    {
        var store=new WebSessionStore();var controller=ControllerTestContext.Attach(new AccountController(new StubAccounts(store),ControllerTestContext.Mapper,store));
        Assert.IsType<ViewResult>(controller.AccessDenied());Assert.Equal(403,controller.Response.StatusCode);
        var logout=typeof(AccountController).GetMethod(nameof(AccountController.Logout))!;
        Assert.NotEmpty(logout.GetCustomAttributes(typeof(HttpPostAttribute),false));Assert.NotEmpty(logout.GetCustomAttributes(typeof(AuthorizeAttribute),false));
    }
}
