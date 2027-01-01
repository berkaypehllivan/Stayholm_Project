using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.CustomerDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

public class CustomerController : AdminBaseController
{
    private readonly ICustomerService _customerService;
    private readonly IMapper _mapper;

    public CustomerController(IMapper mapper, ICustomerService customerService)
    {
        _mapper = mapper;
        _customerService = customerService;
    }

    public async Task<IActionResult> CustomerList()
    {
        var values = await _customerService.GetAllCustomersAsync();
        return View(values);
    }

    [HttpGet]
    public async Task<IActionResult> CreateCustomer(string? id)
    {
        if (string.IsNullOrEmpty(id))
            return View(new CreateCustomerDto());

        var existing = await _customerService.GetByIdCustomerAsync(id);
        if (existing is null)
            return NotFound();

        ViewData["CustomerId"] = id;
        return View(_mapper.Map<CreateCustomerDto>(existing));
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer(string? id, CreateCustomerDto createCustomerDto)
    {
        if (!ModelState.IsValid)
        {
            ViewData["CustomerId"] = id;
            return View(createCustomerDto);
        }

        if (string.IsNullOrEmpty(id))
        {
            await _customerService.CreateCustomerAsync(createCustomerDto);
            TempData["SuccessMessage"] = "Müşteri başarıyla eklendi.";
        }
        else
        {
            var updateDto = _mapper.Map<UpdateCustomerDto>(createCustomerDto);
            updateDto.Id = id;
            if (!await _customerService.UpdateCustomerAsync(updateDto))
                return NotFound();

            TempData["SuccessMessage"] = "Müşteri başarıyla güncellendi.";
        }

        return RedirectToAction("CustomerList");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCustomer(string id)
    {
        if (await _customerService.IsCustomerInUseAsync(id))
        {
            TempData["ErrorMessage"] = "Rezervasyonu olan müşteri silinemez.";
            return RedirectToAction(nameof(CustomerList));
        }

        if (!await _customerService.DeleteCustomerAsync(id))
            return NotFound();

        TempData["SuccessMessage"] = "Müşteri başarıyla silindi.";
        return RedirectToAction(nameof(CustomerList));
    }
}
