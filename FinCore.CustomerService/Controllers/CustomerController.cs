using FinCore.CustomerService.DTO_s;
using FinCore.CustomerService.ServicesContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinCore.CustomerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CustomerCreateRequest request, CancellationToken cancellationToken)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var customerId = await _customerService.CreateCustomerAsync(request, cancellationToken);

                return Created(
                    $"/api/customer/{customerId}",
                    new { customerId, Message = "Customer created successfully." });
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Client disconnected or request was cancelled.
                // Usually no response can be sent to a disconnected client.
                throw;
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                var customer = await _customerService.GetCustomerByIdAsync(id, cancellationToken);
                return Ok(customer);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Client disconnected or request was cancelled.
                // Usually no response can be sent to a disconnected client.
                throw;
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(Guid id, CustomerCreateRequest request, CancellationToken cancellationToken)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                var customer = await _customerService.UpdateCustomerAsync(id, request, cancellationToken);
                return Ok(new { Message = "Customer updated successfully." });
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Client disconnected or request was cancelled.
                // Usually no response can be sent to a disconnected client.
                throw;
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                await _customerService.DeleteCustomerAsync(id, cancellationToken);
                return Ok(new { Message = "Customer deleted successfully." });
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Client disconnected or request was cancelled.
                // Usually no response can be sent to a disconnected client.
                throw;
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
