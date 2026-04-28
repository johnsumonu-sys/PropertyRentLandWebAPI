using Application.DTOs;
using Application.DTOs.Property;
using Application.Property_DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IPropertyService
    {
        Task<PropertyDto> CreatePropertyAsync(CreatePropertyDto dto);
        Task<PropertyDto?> GetPropertyByIdAsync(Guid id);
        Task<IEnumerable<PropertyDto>> GetAllPropertiesAsync();
        Task<IEnumerable<PropertyDto>> GetPropertiesByLandlordAsync(Guid landlordId);
        Task<PropertyDto> UpdatePropertyAsync(Guid id, UpdatePropertyDto dto);
        Task DeletePropertyAsync(Guid id);
    }
}

