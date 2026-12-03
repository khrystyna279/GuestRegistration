using System.ComponentModel.DataAnnotations;
using GuestRegistration.Business.Models;
using GuestRegistration.Mvc.Models;
using Xunit;
namespace GuestRegistration.Tests.Mvc;
public sealed class WebValidationAndMappingTests
{
    [Fact]
    public void AutoMapperConfigurationIsValid() => ControllerTestContext.Configuration.AssertConfigurationIsValid();
    [Fact]
    public void ValidRegistration_PassesAnnotations() => Assert.Empty(Errors(ControllerTestContext.Registration()));
    [Theory]
    [InlineData("Login","")][InlineData("Login","!")][InlineData("FirstName","")][InlineData("LastName","")]
    [InlineData("Password","short")][InlineData("ConfirmPassword","different")][InlineData("RecoveryWord","")]
    [InlineData("Gender","Admin")][InlineData("Address","")][InlineData("Email","bad")][InlineData("Phone","letters")]
    [InlineData("CardNumber","")][InlineData("CardHolder","")][InlineData("ExpirationMonth","13")][InlineData("ExpirationYear","text")]
    public void InvalidRegistrationField_IsRejected(string field,string value)
    {
        var model=ControllerTestContext.Registration();model.GetType().GetProperty(field)!.SetValue(model,value);
        Assert.Contains(Errors(model),error=>error.MemberNames.Contains(field));
    }
    [Fact]
    public void LoginAndRecoveryRequireFields()
    {
        Assert.Equal(2,Errors(new LoginViewModel()).Count);
        Assert.Contains(Errors(new RecoveryViewModel()),error=>error.MemberNames.Contains("RecoveryWord"));
    }
    [Fact]
    public void WebRegistrationCannotChooseItsOwnRole() => Assert.Null(typeof(RegistrationViewModel).GetProperty("RoleCode"));
    private static List<ValidationResult> Errors(object model)
    {
        var results=new List<ValidationResult>();Validator.TryValidateObject(model,new ValidationContext(model),results,true);return results;
    }
}
