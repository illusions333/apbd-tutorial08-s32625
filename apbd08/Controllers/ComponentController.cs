using apbd08.DTOs;
using apbd08.Exceptions;
using apbd08.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd08.Controllers;

[ApiController]
[Route("api/pcs")]
public class ComponentController : ControllerBase
{
    private readonly IComponentService _service;
    public ComponentController(IComponentService service)
    {
        _service = service;
    }
    [HttpGet]
    public async Task<IActionResult> GetPcs()
    {
        var pcs = await _service.GetPCs();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetPcWithComponents(int id)
    {
        try
        {
            var pc = await _service.GetPcWithComponents(id);
            return Ok(pc);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> AddPc(PostOrPutPcDto pc)
    {
        var addedPc = await _service.AddPc(pc);
        return CreatedAtAction(nameof(GetPcWithComponents), new { id = addedPc.Id }, addedPc);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePc(int id, PostOrPutPcDto pc)
    {
        try{
            await _service.UpdatePc(id, pc);
            return Ok();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        try{
            await _service.DeletePc(id);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}