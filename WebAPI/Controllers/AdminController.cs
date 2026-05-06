using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;
using Application.DTOs;
using System;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // CREATE Admin
        [HttpPost]
        public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminDto dto)
        {
            var result = await _adminService.CreateAdminAsync(dto);
            return Ok(result);
        }

        // GET ALL Admins
        [HttpGet]
        public async Task<IActionResult> GetAllAdmins()
        {
            var admins = await _adminService.GetAllAdminsAsync();
            return Ok(admins);
        }

        // GET Admin BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdminById(Guid id)
        {
            var admin = await _adminService.GetAdminByIdAsync(id);

            if (admin == null)
                return NotFound("Admin not found");

            return Ok(admin);
        }

        // UPDATE Admin
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdmin(Guid id, [FromBody] UpdateAdminDto dto)
        {
            var updated = await _adminService.UpdateAdminAsync(id, dto);

            if (!updated)
                return NotFound("Admin not found");

            return Ok("Admin updated successfully");
        }

        // DELETE Admin
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdmin(Guid id)
        {
            var deleted = await _adminService.DeleteAdminAsync(id);

            if (!deleted)
                return NotFound("Admin not found");

            return Ok("Admin deleted successfully");
        }
    }
}
