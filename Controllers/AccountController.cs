using AutoMapper;
using GuestRegistration.Business.Interfaces;
using GuestRegistration.Business.Models;
using GuestRegistration.Mvc.Authentication;
using GuestRegistration.Mvc.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuestRegistration.Mvc.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AccountController : Controller
{
    private readonly IAccountService _accounts;
    private readonly IMapper _mapper;
    private readonly WebSessionStore _store;
    public AccountController(IAccountService accounts, IMapper mapper, WebSessionStore store)
    { _accounts = accounts; _mapper = mapper; _store = store; }

    private IActionResult SignedInPage() => User.IsInRole("Guest") ? RedirectToAction("Index", "Profile") : RedirectToAction(nameof(AccessDenied));

    [HttpGet, AllowAnonymous]
    public IActionResult Login() => User.Identity?.IsAuthenticated == true ? SignedInPage() : View(new LoginViewModel());

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true) return SignedInPage();
        if (!ModelState.IsValid) return LoginForm(model);
        var result = _accounts.Login(_mapper.Map<LoginInput>(model));
        if (!result.IsSuccess) { Errors(result); return LoginForm(model); }
        var ticket = _store.Load() ?? throw new InvalidOperationException("Сеанс входу не створено.");
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, SessionPrincipal.Create(result.User!, ticket),
            new AuthenticationProperties { IsPersistent = true, AllowRefresh = true });
        return result.User!.HasGuestAccess ? RedirectToAction("Index", "Profile") : RedirectToAction(nameof(AccessDenied));
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Register() => User.Identity?.IsAuthenticated == true ? SignedInPage() : View(new RegistrationViewModel());

    [HttpPost, AllowAnonymous]
    public IActionResult Register(RegistrationViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true) return SignedInPage();
        if (!ModelState.IsValid) return RegistrationForm(model);
        var result = _accounts.Register(_mapper.Map<RegistrationInput>(model));
        if (!result.IsSuccess) { Errors(result); return RegistrationForm(model); }
        TempData["Notice"] = "Реєстрація успішна. Увійдіть зі своїм логіном і паролем.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Recover() => User.Identity?.IsAuthenticated == true ? SignedInPage() : View(new RecoveryViewModel());

    [HttpPost, AllowAnonymous]
    public IActionResult Recover(RecoveryViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true) return SignedInPage();
        if (!ModelState.IsValid) return RecoveryForm(model);
        var result = _accounts.RecoverPassword(_mapper.Map<RecoveryInput>(model));
        if (!result.IsSuccess) { Errors(result); return RecoveryForm(model); }
        TempData["Notice"] = "Пароль змінено. Увійдіть з новим паролем.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        _accounts.Logout();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, Authorize]
    public IActionResult AccessDenied() { Response.StatusCode = StatusCodes.Status403Forbidden; return View(); }

    private void Errors(AccountResult result)
    { foreach (var error in result.Errors) ModelState.AddModelError(error.Key, error.Value); }
    private void Blank(params string[] fields)
    { foreach (string field in fields) ModelState.SetModelValue(field, "", ""); }
    private ViewResult LoginForm(LoginViewModel model)
    { model.Password = ""; Blank(nameof(model.Password)); return View("Login", model); }
    private ViewResult RegistrationForm(RegistrationViewModel model)
    {
        model.Password = model.ConfirmPassword = model.RecoveryWord = model.CardNumber = "";
        Blank(nameof(model.Password), nameof(model.ConfirmPassword), nameof(model.RecoveryWord), nameof(model.CardNumber));
        return View("Register", model);
    }
    private ViewResult RecoveryForm(RecoveryViewModel model)
    {
        model.Password = model.ConfirmPassword = model.RecoveryWord = "";
        Blank(nameof(model.Password), nameof(model.ConfirmPassword), nameof(model.RecoveryWord));
        return View("Recover", model);
    }
}
