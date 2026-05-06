using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RentController : ControllerBase
{
    private readonly IRentService _service;

    public RentController(IRentService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Create(CreateRentDto dto)
    {
        var result = _service.Create(dto.Amount, dto.PropertyId);
        return Ok(result);
    }
}