using Microsoft.AspNetCore.Mvc;
using PcManagementEFCore.DTOs;
using PcManagementEFCore.Services;

namespace PcManagementEFCore.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController(IDbService dbService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PcResponseDto>>> GetAll()
    {
        return Ok(await dbService.GetAllAsync());
    }

    [HttpGet("{id:int}/components", Name = nameof(GetWithComponents))]
    public async Task<ActionResult<PcComponentsResponseDto>> GetWithComponents(int id)
    {
        var pc = await dbService.GetWithComponentsAsync(id);

        if (pc is null) return NotFound();

        return Ok(pc);
    }

    [HttpPost]
    public async Task<ActionResult<PcResponseDto>> Create(PcRequestDto request)
    {
        var pc = await dbService.CreateAsync(request);

        return CreatedAtAction(nameof(GetWithComponents), new { id = pc.Id }, pc);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PcResponseDto>> Update(int id, PcRequestDto request)
    {
        var pc = await dbService.UpdateAsync(id, request);

        if (pc is null) return NotFound();

        return Ok(pc);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await dbService.DeleteAsync(id);

        if (!deleted) return NotFound();

        return NoContent();
    }
}