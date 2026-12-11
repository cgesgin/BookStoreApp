using BookStoreApp.Core.Models;
using BookStoreApp.Core.Services;
using BookStoreApp.Service.Services;
using BookStoreApp.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookStoreApp.UI.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IProductService productService,ICategoryService categoryService,IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> CreateAndUpdate(int? id)
        {
            var categories = await _categoryService.GetAllAsync();

            ProductViewModel productViewModel = new()
            {
                CategoryList = categories.Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }),
                Product = new Product()
            };
            if (id == null || id == 0)
            {
                //create
                return View(productViewModel);
            }
            else
            {
                productViewModel.Product = await _productService.GetByIdAsync(id.Value);
                return View(productViewModel);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAndUpdate(ProductViewModel productViewModel, IFormFile? file)
        {
            if (ModelState.IsValid)
            {

                string wwwRootPath = _webHostEnvironment.WebRootPath;

                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string productPath = Path.Combine("images", "products");
                    string finalPath = Path.Combine(wwwRootPath, productPath);


                    if (!Directory.Exists(finalPath))
                        Directory.CreateDirectory(finalPath);

                    using (var fileStream = new FileStream(Path.Combine(finalPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    productViewModel.Product.ImageUrl = Path.Combine(@"\", productPath, fileName).Replace("\\", "/");
                }

                if (productViewModel.Product.Id == null || productViewModel.Product.Id == 0)
                {
                    await _productService.AddAsync(productViewModel.Product);
                }
                else
                {
                    await _productService.UpdateAsync(productViewModel.Product);
                }


                TempData["success"] = "Product created successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                var categories = await _categoryService.GetAllAsync();

                productViewModel.CategoryList = categories.Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();

                return View(productViewModel);
            }
        }
        

        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Json(new { data = products });
        }

    }
}
