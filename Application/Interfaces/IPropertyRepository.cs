using Domain.Entities;
using Domin.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IPropertyRepository
    {
        Task<Property?> GetByIdAsync(Guid id);
        Task<IEnumerable<Property>> GetAllAsync();
        Task<IEnumerable<Property>> GetByLandlordIdAsync(Guid landlordId);
        Task AddAsync(Property property);
        Task UpdateAsync(Property property);
        Task DeleteAsync(Property property);
        Task<bool> ExistsAsync(Guid id);
    }
}
