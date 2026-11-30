using HealthDiary.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HealthDiary.Web.Controllers
{
    [AllowAnonymous]
    public class ValidationController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ValidationController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // Завдання 5: Remote Validation для перевірки унікальності email
        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> CheckEmailUnique(string clientEmail)
        {
            if (string.IsNullOrWhiteSpace(clientEmail))
                return Json(true);

            var existingUser = await _userManager.FindByEmailAsync(clientEmail);
            if (existingUser != null)
            {
                return Json($"Email '{clientEmail}' вже використовується іншим користувачем.");
            }

            return Json(true);
        }

        // Завдання 6: Залежна Remote Validation з AdditionalFields (промокод залежно від суми замовлення)
        [AcceptVerbs("GET", "POST")]
        public IActionResult CheckPromoCode(string? promoCode, decimal orderAmount)
        {
            if (string.IsNullOrWhiteSpace(promoCode))
                return Json(true);

            if (!promoCode.Equals("STEPLAB20", StringComparison.OrdinalIgnoreCase))
            {
                return Json("Невідомий промокод. Доступний код: STEPLAB20.");
            }

            if (orderAmount < 3000)
            {
                return Json("Промокод STEPLAB20 діє лише для замовлень на суму від 3000 грн.");
            }

            return Json(true);
        }
    }
}