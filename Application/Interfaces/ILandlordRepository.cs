using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ILandlordRepository
    {
        Task<Landlord?> GetByIdAsync(Guid id);
        Task<IEnumerable<Landlord>> GetAllAsync();
        Task AddAsync(Landlord landlord);
        Task UpdateAsync(Landlord landlord);
        Task DeleteAsync(Landlord landlord);
        Task<bool> ExistsAsync(Guid id);
    }
}
