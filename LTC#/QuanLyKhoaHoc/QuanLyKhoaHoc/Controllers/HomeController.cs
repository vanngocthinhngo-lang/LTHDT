using Microsoft.AspNetCore.Mvc;
using QuanLyKhoaHoc.Models;
using System.Diagnostics;

namespace QuanLyKhoaHoc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var sv = new Student()
            {
                MaSV = "2415053122244",
                TenSV = "Ngô Văn Ngọc Thịnh"
            };
            return View(sv);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
