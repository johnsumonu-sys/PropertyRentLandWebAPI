using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class CreateRentDto
    {
        [Required]
        [Range(0.01, 1000000000)]
        public decimal Amount { get; set; }

        [Required]
        public int PropertyId { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        public string PaymentMethod { get; set; } // e.g., Cash, Transfer

        public string Notes { get; set; }
    }
}
