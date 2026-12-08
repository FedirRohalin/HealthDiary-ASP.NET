using System.Text;
using HealthDiary.Data.Interfaces;
using HealthDiary.Data.Models;
using HealthDiary.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthDiary.Web.Controllers
{
    [AllowAnonymous]
    public class PatientsController : Controller
    {
        private readonly IHealthDiaryRepository _repository;

        public PatientsController(IHealthDiaryRepository repository)
        {
            _repository = repository;
        }

        // 1. GET-запит із фільтрацією та пагінацією (?search=...&minShoeSize=...&page=1&pageSize=3)
        [HttpGet]
        public async Task<IActionResult> Index(string? search, double? minShoeSize, int page = 1, int pageSize = 3)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 3;

            var query = _repository.ReadAll<Patient>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.FullName.Contains(search) || p.DiagnosisNotes.Contains(search));
            }

            if (minShoeSize.HasValue)
            {
                query = query.Where(p => p.ShoeSize >= minShoeSize.Value);
            }

            query = query.OrderBy(p => p.Id);

            var paginatedPatients = await PaginatedList<Patient>.CreateAsync(query, page, pageSize);

            ViewData["Search"] = search;
            ViewData["MinShoeSize"] = minShoeSize;
            ViewData["PageSize"] = pageSize;
            ViewBag.PageTitle = "Реєстр пацієнтів (Step Lab)";
            ViewData["TotalCount"] = paginatedPatients.TotalItems;

            return View(paginatedPatients);
        }

        // 2. GET-запит із примітивним параметром int? id + різні результати дій (BadRequest, NotFound, View)
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
                return BadRequest("Не вказано ідентифікатор пацієнта.");

            var patient = await _repository.ReadSingleAsync<Patient>(p => p.Id == id.Value);
            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // 3. GET-запит для відображення форми створення пацієнта
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Patient { DateOfBirth = new DateTime(2000, 1, 1), ShoeSize = 42, WeightKg = 75 });
        }

        // 4. POST-запит зі складним параметром типу Patient (Model Binding з форми)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (patient == null || string.IsNullOrWhiteSpace(patient.FullName))
            {
                ModelState.AddModelError(nameof(Patient.FullName), "Вкажіть ПІБ пацієнта.");
                return View(patient);
            }

            await _repository.AddAsync(patient);
            return RedirectToAction(nameof(Index));
        }

        // 5. Додаткові типи результатів дій: JsonResult та FileContentResult
        [HttpGet]
        public async Task<IActionResult> GetJson(int id)
        {
            var patient = await _repository.ReadSingleAsync<Patient>(p => p.Id == id);
            if (patient == null)
                return NotFound(new { message = $"Пацієнта з Id={id} не знайдено" });

            return Json(new
            {
                patient.Id,
                patient.FullName,
                patient.ShoeSize,
                patient.WeightKg,
                patient.DiagnosisNotes
            });
        }

        [HttpGet]
        public async Task<IActionResult> ExportCard(int id)
        {
            var patient = await _repository.ReadSingleAsync<Patient>(p => p.Id == id);
            if (patient == null)
                return NotFound();

            var content = $"Step Lab — Картка пацієнта #{patient.Id}\n" +
                          $"ПІБ: {patient.FullName}\n" +
                          $"Дата народження: {patient.DateOfBirth:dd.MM.yyyy}\n" +
                          $"Вага: {patient.WeightKg} кг | Розмір взуття: {patient.ShoeSize}\n" +
                          $"Примітки діагностики: {patient.DiagnosisNotes}";

            var bytes = Encoding.UTF8.GetBytes(content);
            return File(bytes, "text/plain; charset=utf-8", $"patient_{patient.Id}_steplab.txt");
        }

        // Редагування пацієнта (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var patient = await _repository.ReadSingleAsync<Patient>(p => p.Id == id.Value);
            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // Редагування пацієнта (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Patient patient)
        {
            if (string.IsNullOrWhiteSpace(patient.FullName))
            {
                ModelState.AddModelError(nameof(Patient.FullName), "Вкажіть ПІБ пацієнта.");
                return View(patient);
            }

            await _repository.UpdateAsync(patient);
            return RedirectToAction(nameof(Index));
        }

        // Видалення пацієнта (GET — сторінка підтвердження)
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var patient = await _repository.ReadSingleAsync<Patient>(p => p.Id == id.Value);
            if (patient == null)
                return NotFound();

            return View(patient);
        }

        // Видалення пацієнта (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _repository.FirstOrDefaultAsync<Patient>(p => p.Id == id);
            if (patient != null)
            {
                await _repository.RemoveAsync(patient);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}