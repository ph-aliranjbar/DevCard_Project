using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    [Required(ErrorMessage = "لطفاً سرویس مورد نظر را انتخاب نمائید")]
    [Range(1,int.MaxValue)]
    public int Service { get; set; }

    [DisplayName("پیغام")]
    public string Message { get; set; }

    [ValidateNever]
    public SelectList Services { get; set; }
}
