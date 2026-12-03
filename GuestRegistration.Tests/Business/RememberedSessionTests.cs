using GuestRegistration.Business.Models;
using GuestRegistration.Business.Services;
using Xunit;

namespace GuestRegistration.Tests.Business;

public sealed class RememberedSessionTests
{
    private readonly MemorySessions _data = new();
    private readonly MemoryRememberedSessions _remembered = new();
    private AccountService NewApplication() => new(_data, new TestSecretHasher(), new AccountValidator(new FixedClock()),
        new UserSession(), new FixedClock(), _remembered);

    private void SignIn()
    {
        _data.SeedUser();
        Assert.True(NewApplication().Login(new("guest_user", "Student123!")).IsSuccess);
    }

    [Fact]
    public void Restart_RestoresUserWithoutAnotherPasswordOrLoginAttempt()
    {
        SignIn();
        var restarted = NewApplication();
        Assert.Null(restarted.CurrentUser);
        var restored = restarted.RestoreSession();
        Assert.Equal("guest_user", restored!.Login);
        Assert.True(restored.HasGuestAccess);
        Assert.Equal(restored, restarted.CurrentUser);
        Assert.Single(_data.State.Attempts);
        Assert.Equal(_data.Opened, _data.Disposed);
    }

    [Fact]
    public void Logout_RemovesRememberedSessionAcrossRestarts()
    {
        SignIn();
        var restarted = NewApplication();
        restarted.RestoreSession();
        restarted.Logout();
        Assert.Null(restarted.CurrentUser);
        Assert.Null(_remembered.Saved);
        Assert.Null(NewApplication().RestoreSession());
    }

    [Fact]
    public void MissingSession_DoesNotAccessDatabase()
    {
        Assert.Null(NewApplication().RestoreSession());
        Assert.Equal(0, _data.Opened);
    }

    [Fact]
    public void DeletedUser_CannotBeRestored()
    {
        SignIn();
        _data.State.Users.Clear();
        Assert.Null(NewApplication().RestoreSession());
        Assert.Null(_remembered.Saved);
    }

    [Fact]
    public void PasswordRecovery_InvalidatesPreviouslyRememberedLogin()
    {
        SignIn();
        Assert.True(NewApplication().RecoverPassword(new("guest_user", "school", "NewPass123!", "NewPass123!")).IsSuccess);
        Assert.Null(NewApplication().RestoreSession());
        Assert.Null(_remembered.Saved);
    }

    [Theory]
    [InlineData("Restricted")]
    [InlineData("Admin")]
    [InlineData("")]
    public void Restart_ReadsCurrentRoleInsteadOfRememberedAccess(string role)
    {
        SignIn();
        _data.State.Users[0].RoleCode = role;
        var restored = NewApplication().RestoreSession();
        Assert.NotNull(restored);
        Assert.False(restored.HasGuestAccess);
    }

    [Fact]
    public void Restart_ReadsCurrentProfileName()
    {
        SignIn();
        _data.State.Users[0].FirstName = "Updated";
        Assert.Equal("Updated User", NewApplication().RestoreSession()!.DisplayName);
    }

    [Fact]
    public void WrongLogin_ClearsPreviousRememberedIdentity()
    {
        SignIn();
        Assert.False(NewApplication().Login(new("guest_user", "wrong")).IsSuccess);
        Assert.Null(NewApplication().RestoreSession());
    }

    [Fact]
    public void ChangedStamp_IsRejected()
    {
        SignIn();
        _remembered.Save(_remembered.Load()! with { CredentialStamp = new string('0', 64) });
        Assert.Null(NewApplication().RestoreSession());
    }

    [Fact]
    public void ReusedUserIdWithAnotherAccount_CannotRestoreOldLogin()
    {
        SignIn();
        _data.State.Users[0].Login = "another_user";
        Assert.Null(NewApplication().RestoreSession());
    }
}
