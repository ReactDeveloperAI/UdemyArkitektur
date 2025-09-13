using Arkitektur.WebUI.DTOs.CategoryDtos;
using Arkitektur.WebUI.Services.CategoryServices;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController(ICategoryService _categoryService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var response = await _categoryService.GetAllAsync();
            return View(response.Data);
        }

        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto categoryDto)
        {
            var response = await _categoryService.CreateAsync(categoryDto);
            if (response.IsFailure)
            {
                foreach (var error in response.Errors)
                {
                    ModelState.AddModelError(error.PropertyName,error.ErrorMessage);
                }

                return View(categoryDto);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditCategory(int id)
        {
            var response = await _categoryService.GetByIdAsync(id);
            return View(response.Data);
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(UpdateCategoryDto categoryDto)
        {
            var response = await _categoryService.UpdateAsync(categoryDto);
            if (response.IsFailure)
            {
                foreach (var error in response.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return View(categoryDto);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _categoryService.DeleteAsync(id);
            await Task.Delay(2000);
            return RedirectToAction(nameof(Index));
        }
    }
}
