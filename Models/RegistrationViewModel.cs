using System.ComponentModel.DataAnnotations;
namespace GuestRegistration.Mvc.Models;
public sealed class RegistrationViewModel
{
    [Required(ErrorMessage="Введіть логін."), StringLength(30, MinimumLength=3), RegularExpression(@"[A-Za-z0-9_]{3,30}", ErrorMessage="Логін: 3–30 латинських літер, цифр або _."), Display(Name="Логін")]
    public string Login { get; set; } = "";
    [Required(ErrorMessage="Введіть ім’я."), StringLength(50), Display(Name="Ім’я")]
    public string FirstName { get; set; } = "";
    [Required(ErrorMessage="Введіть прізвище."), StringLength(50), Display(Name="Прізвище")]
    public string LastName { get; set; } = "";
    [Required(ErrorMessage="Введіть пароль."), StringLength(100, MinimumLength=8), DataType(DataType.Password), Display(Name="Пароль")]
    public string Password { get; set; } = "";
    [Required(ErrorMessage="Підтвердьте пароль."), Compare(nameof(Password), ErrorMessage="Паролі мають збігатися."), DataType(DataType.Password), Display(Name="Підтвердження пароля")]
    public string ConfirmPassword { get; set; } = "";
    [Required(ErrorMessage="Введіть ключове слово."), StringLength(100), DataType(DataType.Password), Display(Name="Ключове слово для відновлення")]
    public string RecoveryWord { get; set; } = "";
    [Required(ErrorMessage="Оберіть стать."), RegularExpression("Female|Male|Other", ErrorMessage="Оберіть стать зі списку."), Display(Name="Стать")]
    public string Gender { get; set; } = "";
    [Required(ErrorMessage="Введіть адресу."), StringLength(200), Display(Name="Адреса")]
    public string Address { get; set; } = "";
    [Required(ErrorMessage="Введіть e-mail."), StringLength(254), EmailAddress(ErrorMessage="Введіть коректний e-mail."), Display(Name="E-mail")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage="Введіть телефон."), RegularExpression(@"\+?[0-9]{7,15}", ErrorMessage="Телефон: 7–15 цифр, можна з + на початку."), Display(Name="Телефон")]
    public string Phone { get; set; } = "";
    [Required(ErrorMessage="Введіть навчальний номер картки."), StringLength(25), Display(Name="Навчальний номер картки")]
    public string CardNumber { get; set; } = "";
    [Required(ErrorMessage="Введіть ім’я власника латиницею."), StringLength(100), Display(Name="Власник картки латиницею")]
    public string CardHolder { get; set; } = "";
    [Required(ErrorMessage="Введіть місяць."), Range(1,12, ErrorMessage="Місяць: від 1 до 12."), Display(Name="Місяць завершення дії")]
    public string ExpirationMonth { get; set; } = "";
    [Required(ErrorMessage="Введіть рік."), Range(1,2100, ErrorMessage="Введіть рік до 2100."), Display(Name="Рік завершення дії")]
    public string ExpirationYear { get; set; } = "";
}
