using BookStoreApp.Core.Models;
using BookStoreApp.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.UI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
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

            if (_context.Categories.Any(c => c.Name.ToLower() == category.Name.ToLower()))
            {
                ModelState.AddModelError("", "Category name already exist.");
            }

            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                _context.SaveChanges();
                TempData["success"] = "Category created successfully.";
                return RedirectToAction("Index");
            }
            return View(category);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category category)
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

                if (_context.Categories.Any(c =>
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
                    _context.Categories.Update(category);
                    _context.SaveChanges();
                    TempData["success"] = "Category updated successfully.";
                return RedirectToAction(nameof(Index));
                }

                return View(category);
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();
            TempData["success"] = "Category deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
