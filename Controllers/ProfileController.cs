using AutoMapper;
using GuestRegistration.Business.Interfaces;
using GuestRegistration.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GuestRegistration.Mvc.Controllers;
[Authorize(Roles="Guest")]
[ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
public sealed class ProfileController : Controller
{
    private readonly IProfileService _profiles;
    private readonly IMapper _mapper;
    public ProfileController(IProfileService profiles, IMapper mapper) { _profiles = profiles; _mapper = mapper; }
    [HttpGet]
    public IActionResult Index()
    {
        try { return View(_mapper.Map<ProfileViewModel>(_profiles.GetCurrentProfile())); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }
}
