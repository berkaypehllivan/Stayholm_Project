using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class CategoryController : AdminBaseController
{
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public CategoryController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> CreateCategory(string? id)
    {
        if (string.IsNullOrEmpty(id))
            return View(new CreateCategoryDto());

        var existing = await _categoryService.GetByIdCategoryAsync(id);
        if (existing is null)
            return NotFound();

        var model = _mapper.Map<CreateCategoryDto>(existing);
        ViewData["CategoryId"] = id;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory(string? id, CreateCategoryDto createCategoryDto)
    {
        if (!ModelState.IsValid)
        {
            ViewData["CategoryId"] = id;
            return View(createCategoryDto);
        }

        if (string.IsNullOrEmpty(id))
        {
            await _categoryService.CreateCategoryAsync(createCategoryDto);
            TempData["SuccessMessage"] = "Kategori başarıyla eklendi.";
        }
        else
        {
            var updateDto = _mapper.Map<UpdateCategoryDto>(createCategoryDto);
            updateDto.Id = id;

            var isUpdated = await _categoryService.UpdateCategoryAsync(updateDto);
            if (!isUpdated)
                return NotFound();

            TempData["SuccessMessage"] = "Kategori başarıyla güncellendi.";
        }
        return RedirectToAction("CategoryList");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(string id)
    {
        if (await _categoryService.IsCategoryInUseAsync(id))
        {
            TempData["ErrorMessage"] = "Bu kategori bir veya daha fazla ev tarafından kullanıldığı için silinemez.";
            return RedirectToAction("CategoryList");
        }
        var isDeleted = await _categoryService.DeleteCategoryAsync(id);
        if (!isDeleted)
            return NotFound();

        TempData["SuccessMessage"] = "Kategori başarıyla silindi.";
        return RedirectToAction("CategoryList");
    }


    public async Task<IActionResult> CategoryList()
    {
        var values = await _categoryService.GetAllCategoriesAsync();
        return View(values);
    }
}
