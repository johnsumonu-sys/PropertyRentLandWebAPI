using Domain.Entities;
using Infrastructure;

namespace Application.Interfaces.Repositories
{
    public interface IRentScheduleRepository
    {
        Task<RentSchedule?> GetByIdAsync(Guid id);
        Task<IEnumerable<RentSchedule>> GetByLeaseIdAsync(Guid leaseId);
        Task<IEnumerable<RentSchedule>> GetOverdueRentAsync();
        Task AddAsync(RentSchedule rentSchedule);
        Task UpdateAsync(RentSchedule rentSchedule);
        Task DeleteAsync(RentSchedule rentSchedule);
    }
}
