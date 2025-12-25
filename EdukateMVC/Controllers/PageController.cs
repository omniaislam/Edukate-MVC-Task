using Microsoft.AspNetCore.Mvc;

namespace EdukateMVC.Controllers
{
    public class PageController : Controller
    {
        public IActionResult CourseDetail()
        {
            return View();
        }
        public IActionResult OurFeatures()
        {
            return View();
        }
        public IActionResult Instructors()
        {
            return View();
        }
        public IActionResult Testimonial()
        {
            return View();
        }
    }
}
