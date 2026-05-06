using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAdminService
    {
        Task<object> CreateAdminAsync(CreateAdminDto dto);
        Task<IEnumerable<object>> GetAllAdminsAsync();
        Task<object?> GetAdminByIdAsync(Guid id);
        Task<bool> UpdateAdminAsync(Guid id, UpdateAdminDto dto);
        Task<bool> DeleteAdminAsync(Guid id);
    }
}
