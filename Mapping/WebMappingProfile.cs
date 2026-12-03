using AutoMapper;
using GuestRegistration.Business.Models;
using GuestRegistration.DTO;
using GuestRegistration.Mvc.Models;
namespace GuestRegistration.Mvc.Mapping;
public sealed class WebMappingProfile : Profile
{
    public WebMappingProfile()
    {
        CreateMap<LoginViewModel, LoginInput>();
        CreateMap<RegistrationViewModel, RegistrationInput>();
        CreateMap<RecoveryViewModel, RecoveryInput>();
        CreateMap<UserProfileDto, ProfileViewModel>();
        CreateMap<CardSummaryDto, CardViewModel>();
    }
}
