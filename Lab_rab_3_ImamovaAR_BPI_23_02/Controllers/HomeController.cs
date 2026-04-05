using Microsoft.AspNetCore.Mvc;
using Lab_rab_3_ImamovaAR_BPI_23_02.Models;
using Lab_rab_3_ImamovaAR_BPI_23_02.Helpers;

namespace Lab_rab_3_ImamovaAR_BPI_23_02.Controllers
{
    public class HomeController : Controller
    {
        private List<Vegetable> GetData()
        {
            return new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Томат" },
                new Vegetable { Id = 2, Name = "Огурец" },
                new Vegetable { Id = 3, Name = "Перец болгарский" },
                new Vegetable { Id = 4, Name = "Баклажан" },
                new Vegetable { Id = 5, Name = "Кабачок" },
                new Vegetable { Id = 6, Name = "Тыква" },
                new Vegetable { Id = 7, Name = "Брокколи" },
                new Vegetable { Id = 8, Name = "Цветная капуста" },
                new Vegetable { Id = 9, Name = "Морковь" },
                new Vegetable { Id = 10, Name = "Редис" },
                new Vegetable { Id = 11, Name = "Сельдерей" },
                new Vegetable { Id = 12, Name = "Картофель" }
            };
        }

        public IActionResult Index() => View();

        public IActionResult FirstViewMethod() => View(GetData());

        public IActionResult SecondViewMethod()
        {
            var items = GetData();
            items.Sort(new VegetableNameComparer());
            return View(items);
        }

        public IActionResult ThirdViewMethod()
        {
            var grouped = GetData()
                .OrderBy(v => v.Name)
                .GroupBy(v => v.Name[0])
                .ToList();
            return View(grouped);
        }
    }
}