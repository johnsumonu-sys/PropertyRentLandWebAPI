using Application.DTOs;
using Application.DTOs.Lease;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ILeaseService
    {
        Task<LeaseDto> CreateLeaseAsync(CreateLeaseDto dto);
        Task<LeaseDto?> GetLeaseByIdAsync(Guid id);
        Task<IEnumerable<LeaseDto>> GetAllLeasesAsync();
        Task<IEnumerable<LeaseDto>> GetLeasesByPropertyAsync(Guid propertyId);
        Task<IEnumerable<LeaseDto>> GetLeasesByTenantAsync(Guid tenantId);
        Task<LeaseDto> RenewLeaseAsync(Guid leaseId, RenewLeaseDto dto);
        Task TerminateLeaseAsync(Guid leaseId);
    }
}
