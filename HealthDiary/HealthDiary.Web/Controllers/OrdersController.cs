using HealthDiary.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthDiary.Web.Controllers
{
    [AllowAnonymous]
    public class OrdersController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View(new InsoleOrderViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InsoleOrderViewModel model)
        {
            // Завдання 3: Серверна валідація через ModelState.IsValid
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["SuccessMessage"] = $"Замовлення для {model.ClientName} на суму {model.OrderAmount:C} успішно оформлено!";
            return RedirectToAction(nameof(Create));
        }
    }
}