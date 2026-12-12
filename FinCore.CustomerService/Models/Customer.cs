using System.ComponentModel.DataAnnotations;

namespace FinCore.CustomerService.Models
{
    public class Customer
    {
        public Guid CustomerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }=string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }=string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }=string.Empty;

        [Required]
        [MaxLength(15)]
        public string MobileNumber { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(50)]
        public string? City { get; set; }

        [MaxLength(50)]
        public string? State { get; set; }

        [MaxLength(10)]
        public string? PostalCode { get; set; }
        public DateTime CreatedAtUtc { get; set; }

        public bool IsActive { get; set; }

    }
}
