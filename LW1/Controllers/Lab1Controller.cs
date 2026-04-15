using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace LW1.Controllers
{
    public class Lab1Controller : Controller
    {
        private readonly List<string> _vegetables = new List<string>
        {
            "Томат", "Огурец", "Картофель", "Кабачок", "Баклажан", "Капуста", "Брокколи"
        };

        public IActionResult FirstViewMethod()
        {
            return View(_vegetables);
        }

        public IActionResult SecondViewMethod()
        {
            var sorted = _vegetables.OrderBy(x => x).ToList();
            return View(sorted);
        }

        public IActionResult ThirdViewMethod()
        {
            return View(_vegetables);
        }
    }
}