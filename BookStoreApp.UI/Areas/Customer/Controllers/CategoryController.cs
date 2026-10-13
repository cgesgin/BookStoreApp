using BookStoreApp.Core.Models;
using BookStoreApp.Core.Services;
using BookStoreApp.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.UI.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CategoryController : Controller
    {
        private readonly ICategoryServices _categoryServices;

        public CategoryController(ICategoryServices categoryServices)
        {
            _categoryServices = categoryServices;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryServices.GetAllAsync();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (string.IsNullOrEmpty(category.Name))
            {
                ModelState.AddModelError("","Category name can not be null"); 
            }

            if (category.DisplayOrder <= 0 || category.DisplayOrder >= 1001)
            {
                ModelState.AddModelError(
                    nameof(category.DisplayOrder),
                    "DisplayOrder must be between 1 and 1000."
                );
            }

            if ((await _categoryServices.GetAllAsync()).Any(c => c.Name.ToLower() == category.Name.ToLower()))
            {
                ModelState.AddModelError("", "Category name already exist.");
            }

            if (ModelState.IsValid)
            {
                await _categoryServices.AddAsync(category);
                TempData["success"] = "Category created successfully.";
                return RedirectToAction("Index");
            }
            return View(category);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var category = await _categoryServices.GetByIdAsync((int)id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {

                if (id != category.Id)
                {
                    return NotFound();
                }

                if (string.IsNullOrWhiteSpace(category.Name))
                {
                    ModelState.AddModelError(
                        nameof(category.Name),
                        "Category name cannot be null."
                    );
                }

                if (category.DisplayOrder <= 0 || category.DisplayOrder > 1000)
                {
                    ModelState.AddModelError(
                        nameof(category.DisplayOrder),
                        "DisplayOrder must be between 1 and 1000."
                    );
                }

                if (_categoryServices.GetAllAsync().Result.Any(c =>
                    c.Name.ToLower() == category.Name.ToLower() &&
                    c.Id != category.Id))
                {
                    ModelState.AddModelError(
                        nameof(category.Name),
                        "Category name already exists."
                    );
                }

                if (ModelState.IsValid)
                {
                    await _categoryServices.UpdateAsync(category);
                    TempData["success"] = "Category updated successfully.";
                    return RedirectToAction(nameof(Index));
                }

                return View(category);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            var category = await _categoryServices.GetByIdAsync((int)id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryServices.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            await _categoryServices.DeleteAsync(category.Id);

            TempData["success"] = "Category deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
