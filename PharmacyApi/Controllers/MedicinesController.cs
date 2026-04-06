using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyApi.DTOs;
using PharmacyApi.Models;
using PharmacyApi.Services;

namespace PharmacyApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public MedicinesController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Medicine>>> GetAll([FromQuery] string? search)
    {
        var medicines = string.IsNullOrWhiteSpace(search)
            ? await _medicineService.GetAllAsync()
            : await _medicineService.SearchAsync(search);

        return Ok(medicines);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Medicine>> GetById(Guid id)
    {
        var medicine = await _medicineService.GetByIdAsync(id);
        if (medicine == null) return NotFound();
        return Ok(medicine);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ActionResult<Medicine>> Create([FromBody] CreateMedicineRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var created = await _medicineService.AddAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Medicine>> Update(Guid id, [FromBody] UpdateMedicineRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var updated = await _medicineService.UpdateAsync(id, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _medicineService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
