using ECommerceAdminPanel.Business.Services.Abstract;
using ECommerceAdminPanel.Entities.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAdminPanel.Web.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid) return View(category);

            await _categoryService.CreateCategoryAsync(category);
            TempData["SuccessMessage"] = "Kategori eklendi!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Category category)
        {
            if (!ModelState.IsValid) return View(category);

            await _categoryService.UpdateCategoryAsync(category);
            TempData["SuccessMessage"] = "Kategori güncellendi!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            TempData["SuccessMessage"] = "Kategori silindi!";
            return RedirectToAction(nameof(Index));
        }
    }
}
