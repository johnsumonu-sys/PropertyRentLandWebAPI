using Domain.Entities;

namespace Application.Services
{
    public interface IRentService
    {
        Rent Create(decimal amount, int propertyId);
    }
}
