using DevCard_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevCard_Project.ViewComponents;

public class LatestArticlesViewComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var articles = new List<Article>
              {
                  new Article(
                      1,
                      "Top 3 JavaScript Frameworks",
                      "مروری بر سه فریم‌ورک برتر جاوااسکریپت و بررسی کاربردهای آن‌ها در توسعه وب مدرن.",
                      "blog-post-thumb-1.jpg"
                  ),
              
                  new Article(
                      2,
                      "About Remote Working",
                      "نگاهی به مزایا، چالش‌ها و نکات کلیدی برای موفقیت در سبک کاری ریموت یا دورکاری.",
                      "blog-post-thumb-2.jpg"
                  ),
              
                  new Article(
                      3,
                      "A Guide to Becoming a Full-Stack Developer",
                      "راهنمای جامع برای ورود به مسیر فول‌استک، مهارت‌های مورد نیاز و تکنولوژی‌های ضروری.",
                      "blog-post-thumb-3.jpg"
                  )
              };

        return View(articles);
    }
}
