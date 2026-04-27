using Domain.Entities;
using Domin.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IPaymentRepository
    {
        Task<Payment?> GetByIdAsync(Guid id);
        Task<IEnumerable<Payment>> GetByTenantIdAsync(Guid tenantId);
        Task<IEnumerable<Payment>> GetByLeaseIdAsync(Guid leaseId);
        Task AddAsync(Payment payment);
        Task UpdateAsync(Payment payment);
        Task DeleteAsync(Payment payment);
    }
}
