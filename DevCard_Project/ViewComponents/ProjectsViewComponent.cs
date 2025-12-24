using DevCard_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevCard_Project.ViewComponents;

public class ProjectsViewComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var projects = new List<Project>
{
    new Project(1, "گوشی هوشمند", "یکی از جدیدترین و بروزترین گوشی‌های جهان معرفی شد", "project-1.jpg", "Samsung"),

    new Project(2, "اپلیکیشن هوش مصنوعی", "طراحی اپلیکیشن موبایل مبتنی بر الگوریتم‌های هوش مصنوعی", "project-2.jpg", "Google AI Lab"),

    new Project(3, "سیستم مدیریت فروشگاه", "پیاده‌سازی یک سیستم کامل برای مدیریت فروش، انبار و مشتریان", "project-3.jpg", "ShopMaster"),

    new Project(4, "وب‌سایت تجاری ریسپانسیو", "طراحی یک وب‌سایت مدرن و کاملاً ریسپانسیو برای معرفی خدمات شرکت", "project-4.jpg", "TechPlus"),

    new Project(5, "سیستم تحلیل داده‌ها", "ساخت داشبورد پیشرفته برای تحلیل داده‌های سازمانی", "project-5.jpg", "DataVision"),

    new Project(6, "ربات خودکار پردازش اطلاعات", "توسعه ربات نرم‌افزاری برای پردازش خودکار اطلاعات", "project-6.jpg", "AutoBot Industry")
};
        return View(projects);
    }
}
