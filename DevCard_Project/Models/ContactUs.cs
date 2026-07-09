using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DevCard_Project.Models;

public class ContactUs
{
    [Required(ErrorMessage = " فیلد نام اجباری می باشد")]
    [MinLength(3,ErrorMessage = " حداقل تعداد کاراکترهای وارد شده باید 3 باشد")]
    [MaxLength(100, ErrorMessage = " حداکثر تعداد کاراکترهای وارد شده باید 100 باشد")]
    [DisplayName("نام")]
    public string Name { get; set; }

    [DisplayName("ایمیل")]
    [Required(ErrorMessage = "مقدار ایمیل اجباری می باشد")]
    [EmailAddress(ErrorMessage = "ایمیل وارد شده صحیح نمی باشد")]
    public string Email { get; set; }

    [DisplayName("سرویس")]
    public string Service { get; set; }

    [DisplayName("پیغام")]
    public string Message { get; set; }
}
