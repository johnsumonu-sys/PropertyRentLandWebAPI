using Application.DTOs;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PropertyController : ControllerBase
{
    private readonly IPropertyService _service;

    public PropertyController(IPropertyService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Create(CreatePropertyDto dto)
    {
        var result = _service.Create(dto.Name, dto.LandlordId);
        return Ok(result);
    }
}