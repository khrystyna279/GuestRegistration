using System.ComponentModel.DataAnnotations;
namespace GuestRegistration.Mvc.Models;
public sealed class RecoveryViewModel
{
    [Required(ErrorMessage="Введіть логін."), StringLength(30), Display(Name="Логін")]
    public string Login { get; set; } = "";
    [Required(ErrorMessage="Введіть ключове слово."), StringLength(100), DataType(DataType.Password), Display(Name="Ключове слово")]
    public string RecoveryWord { get; set; } = "";
    [Required(ErrorMessage="Введіть новий пароль."), StringLength(100, MinimumLength=8), DataType(DataType.Password), Display(Name="Новий пароль")]
    public string Password { get; set; } = "";
    [Required(ErrorMessage="Підтвердьте пароль."), Compare(nameof(Password), ErrorMessage="Паролі мають збігатися."), DataType(DataType.Password), Display(Name="Підтвердження нового пароля")]
    public string ConfirmPassword { get; set; } = "";
}
