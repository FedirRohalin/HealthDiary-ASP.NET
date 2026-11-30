using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace HealthDiary.Web.ViewModels
{
    public class InsoleOrderViewModel
    {
        [Required(ErrorMessage = "ClientNameRequired")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "ClientNameLength")]
        [Display(Name = "Ім'я клієнта")]
        public string ClientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "EmailRequired")]
        [EmailAddress(ErrorMessage = "EmailInvalid")]
        [Remote(action: "CheckEmailUnique", controller: "Validation", ErrorMessage = "Цей email вже зареєстровано в системі Step Lab.")]
        [Display(Name = "Email клієнта")]
        public string ClientEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "ConfirmEmailRequired")]
        [Compare("ClientEmail", ErrorMessage = "EmailMismatch")]
        [Display(Name = "Підтвердження Email")]
        public string ConfirmEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "OrderAmountRequired")]
        [Range(1000, 25000, ErrorMessage = "OrderAmountRange")]
        [Display(Name = "Сума замовлення устілок (грн)")]
        public decimal OrderAmount { get; set; }

        [Remote(
            action: "CheckPromoCode",
            controller: "Validation",
            AdditionalFields = nameof(OrderAmount),
            ErrorMessage = "Промокод STEPLAB20 діє лише для замовлень від 3000 грн (або код невірний).")]
        [Display(Name = "Промокод (необов'язково)")]
        public string? PromoCode { get; set; }
    }
}