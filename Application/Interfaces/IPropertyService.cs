using Application.DTOs;
using Application.Property_DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IPropertyService
    {
        Task CreateAsync(CreatePropertyDto dto);
        Task<IEnumerable<PropertyDto>> GetAllAsync();
    }
}

