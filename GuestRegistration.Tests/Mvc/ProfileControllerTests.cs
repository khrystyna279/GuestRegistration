using GuestRegistration.Mvc.Controllers;
using GuestRegistration.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;
namespace GuestRegistration.Tests.Mvc;
public sealed class ProfileControllerTests
{
    [Fact]
    public void Index_MapsDtoAndCardsWithoutSecrets()
    {
        var controller=ControllerTestContext.Attach(new ProfileController(new StubProfiles(),ControllerTestContext.Mapper),signedIn:true);
        var model=Assert.IsType<ProfileViewModel>(Assert.IsType<ViewResult>(controller.Index()).Model);
        Assert.Equal("guest",model.Login);Assert.Equal("1111",Assert.Single(model.Cards).LastFourDigits);
        Assert.DoesNotContain(model.GetType().GetProperties(),property=>property.Name.Contains("Hash"));
    }
    [Fact]
    public void Index_ForbidsWhenBusinessRejectsAccess()
    {
        var controller=ControllerTestContext.Attach(new ProfileController(new StubProfiles{Denied=true},ControllerTestContext.Mapper));
        Assert.IsType<ForbidResult>(controller.Index());
    }
    [Fact]
    public void ProfileController_RequiresGuestRole()
    {
        var attribute=Assert.Single(typeof(ProfileController).GetCustomAttributes(typeof(AuthorizeAttribute),false));
        Assert.Equal("Guest",((AuthorizeAttribute)attribute).Roles);
    }
}
