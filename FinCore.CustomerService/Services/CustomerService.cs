using Azure.Core;
using FinCore.CustomerService.Data;
using FinCore.CustomerService.DTO_s;
using FinCore.CustomerService.Models;
using FinCore.CustomerService.ServicesContracts;

namespace FinCore.CustomerService.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly CustomerDbContext _dbContext;
        public CustomerService(CustomerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Guid> CreateCustomerAsync(CustomerCreateRequest request,CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var customer = new Customer
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                Email = request.Email,
                MobileNumber = request.MobileNumber,
                Address = request.Address,
                City = request.City,
                State = request.State,
                PostalCode = request.PostalCode
            };

            await _dbContext.Customers.AddAsync(
                customer,
                cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return customer.CustomerId;
        }

        public async Task DeleteCustomerAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var customer = await _dbContext.Customers.FindAsync(new object[] { id }, cancellationToken);
            if (customer == null)
            {
                throw new InvalidOperationException("Customer not found");
            }

            _dbContext.Customers.Remove(customer);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<CustomerCreateRequest> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(id);

            var customer = await _dbContext.Customers.FindAsync(new object[] { id }, cancellationToken);
            if (customer == null)
            {
                throw new InvalidOperationException("Customer not found");
            }

            return new CustomerCreateRequest
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                DateOfBirth = customer.DateOfBirth,
                Email = customer.Email,
                MobileNumber = customer.MobileNumber,
                Address = customer.Address,
                City = customer.City,
                State = customer.State,
                PostalCode = customer.PostalCode
            };
        }

        public async Task<CustomerCreateRequest> UpdateCustomerAsync(Guid id, CustomerCreateRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var customer = await _dbContext.Customers.FindAsync(new object[] { id }, cancellationToken);
            if (customer == null)
            {
                throw new InvalidOperationException("Customer not found");
            }

            customer.FirstName = request.FirstName;
            customer.LastName = request.LastName;
            customer.DateOfBirth = request.DateOfBirth;
            customer.Email = request.Email;
            customer.MobileNumber = request.MobileNumber;
            customer.Address = request.Address;
            customer.City = request.City;
            customer.State = request.State;
            customer.PostalCode = request.PostalCode;

            _dbContext.Customers.Update(customer);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new CustomerCreateRequest
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                DateOfBirth = customer.DateOfBirth,
                Email = customer.Email,
                MobileNumber = customer.MobileNumber,
                Address = customer.Address,
                City = customer.City,
                State = customer.State,
                PostalCode = customer.PostalCode
            };
        }
    }
}
