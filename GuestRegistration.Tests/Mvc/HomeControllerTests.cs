using GuestRegistration.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GuestRegistration.Tests.Mvc;

public sealed class HomeControllerTests
{
    [Fact]
    public void Index_ShowsPublicHomePage()
    {
        var controller = ControllerTestContext.Attach(new HomeController());
        Assert.IsType<ViewResult>(controller.Index());
    }

    [Fact]
    public void Error_ShowsServiceUnavailableWithoutExceptionDetails()
    {
        var controller = ControllerTestContext.Attach(new HomeController());
        Assert.IsType<ViewResult>(controller.Error());
        Assert.Equal(503, controller.Response.StatusCode);
    }
}
