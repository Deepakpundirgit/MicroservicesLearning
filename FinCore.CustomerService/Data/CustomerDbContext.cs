using FinCore.CustomerService.Models;
using Microsoft.EntityFrameworkCore;

namespace FinCore.CustomerService.Data
{
    public class CustomerDbContext:DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }
    }
}
