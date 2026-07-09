using System.Diagnostics;
using DevCard_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DevCard_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly List<Service> _services = new List<Service>()
        {
            new Service(1,"نقره‌ای"),
            new Service(1,"طلایی"),
            new Service(1,"پلاتین"),
            new Service(1,"الماس"),
            new Service(1,"تیتانیوم"),

        };
        public IActionResult Index()
        {
            var topSection = new TopSection("me.jpeg", "علی رنجبر", "برنامه نویس ارشد", "من علی رنجبر هستم؛ برنامه‌نویس ارشد و عاشق ساخت سیستم‌های" +
                " حرفه‌ای مبتنی بر .NET.\r\nیادگیری مداوم، به‌اشتراک‌گذاری تجربه‌ها و خلق راه‌حل‌های واقعی، سه چیزی است که" +
                " همیشه من را در مسیر توسعه نگه می‌دارد.", "https://ProgrammersHouse.ir");
            return View(topSection);
        }

        [HttpGet]
        public IActionResult ContactUs()
        {
            var contactUs = new ContactUs()
            {
                Services = new SelectList(_services, "Id", "Name")
            };
            return View(contactUs);
        }

        [HttpPost]
        public IActionResult ContactUs(ContactUs form)
        {
            form.Services = new SelectList(_services, "Id", "Name");

            if (ModelState.IsValid)
            {
                ViewBag.Success = "پیغام شما با موفقیت ارسال شد . با تشکر از شما";
                ModelState.Clear();

                var model = new ContactUs()
                {
                    Services = new SelectList(_services, "Id", "Name")
                };

                return View(model);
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
