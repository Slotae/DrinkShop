using DrinkShop.Models;
using Microsoft.AspNetCore.Mvc;
using DrinkShop.Models;

public class DrinkController : Controller
{
  
    List<Drink> drinks = new List<Drink>()
    {
        new Drink { Id = 1, Name = "ชาไทย", Price = 35, ImagePath = "/img/thai_tea.png" },
        new Drink { Id = 2, Name = "โกโก้", Price = 40, ImagePath = "/img/cocoa.png" },
        new Drink { Id = 3, Name = "ชาเขียว", Price = 45, ImagePath = "/img/greentea.png" }
    };

    public IActionResult Index()
    {
        return View(drinks);
    }

    public IActionResult Cart()
    {
        return View();
    }


    public IActionResult Details(int id)
    {
        var drink = drinks.FirstOrDefault(x => x.Id == id);
        return View(drink);
    }

    [HttpPost]
    public IActionResult Order(int drinkId, int quantity)
    {
        var drink = drinks.First(x => x.Id == drinkId);
        decimal total = quantity * drink.Price;

        ViewBag.Total = total;
        ViewBag.Drink = drink;
        ViewBag.Quantity = quantity;

        return View("Order");
    }
}
