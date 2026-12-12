using FinCore.CustomerService.DTO_s;

namespace FinCore.CustomerService.ServicesContracts
{
    public interface ICustomerService
    {
        Task<Guid> CreateCustomerAsync(CustomerCreateRequest request, CancellationToken cancellationToken = default);
        Task<CustomerCreateRequest> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CustomerCreateRequest> UpdateCustomerAsync(Guid id, CustomerCreateRequest request, CancellationToken cancellationToken = default);
        Task DeleteCustomerAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
