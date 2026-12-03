using System.ComponentModel.DataAnnotations;
namespace GuestRegistration.Mvc.Models;
public sealed class LoginViewModel
{
    [Required(ErrorMessage="Введіть логін."), StringLength(30), Display(Name="Логін")]
    public string Login { get; set; } = "";
    [Required(ErrorMessage="Введіть пароль."), StringLength(100), DataType(DataType.Password), Display(Name="Пароль")]
    public string Password { get; set; } = "";
}
