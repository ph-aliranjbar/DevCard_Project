using System.Diagnostics;
using DevCard_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevCard_Project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var topSection = new TopSection("me.jpeg","علی رنجبر" , "برنامه نویس ارشد" , "من علی رنجبر هستم؛ برنامه‌نویس ارشد و عاشق ساخت سیستم‌های" +
                " حرفه‌ای مبتنی بر .NET.\r\nیادگیری مداوم، به‌اشتراک‌گذاری تجربه‌ها و خلق راه‌حل‌های واقعی، سه چیزی است که" +
                " همیشه من را در مسیر توسعه نگه می‌دارد." , "https://ProgrammersHouse.ir");
            return View(topSection);
        }

        [HttpGet]
        public IActionResult ContactUs()
        {
            var contactUs = new ContactUs();
            return View(contactUs);
        }

        [HttpPost]
        public IActionResult ContactUs(ContactUs form)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Success = "پیغام شما با موفقیت ارسال شد . با تشکر از شما";
                ModelState.Clear();
                return View();
            }

            ViewBag.Error = "اطلاعات شما کامل نمی باشد لطفاً مقادیر خواسته شده شده را به درستی پر نمیائید";
            return View(form);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
