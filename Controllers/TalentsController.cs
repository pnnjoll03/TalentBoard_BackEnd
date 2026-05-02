using Microsoft.AspNetCore.Mvc;
using TalentBoard.API.DTOs;
using TalentBoard.API.Services;

namespace TalentBoard.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class TalentsController : ControllerBase
{
    private readonly ITalentService _service;

    public TalentsController(ITalentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTalents()
    {
        var talents = await _service.GetAllTalentsAsync();
        return Ok(talents);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTalentById(int id)
    {
        var talent = await _service.GetTalentByIdAsync(id);
        return talent == null ? NotFound() : Ok(talent);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTalent(TalentCreateDto dto)
    {
        var result = await _service.CreateTalentAsync(dto);
        return CreatedAtAction(nameof(GetTalentById), new { id = result.id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTalent(int id, TalentCreateDto dto)
    {
        var result = await _service.UpdateTalentAsync(id, dto);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTalent(int id)
    {
        var result = await _service.DeleteTalentAsync(id);
        return result ? NoContent() : NotFound();
    }
}
