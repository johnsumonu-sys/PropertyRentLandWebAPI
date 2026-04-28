using Domin.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lease
{
    public class RenewLeaseDto
    {
        [Required]
        public Guid LeaseId { get; set; }

        [Required]
        public DateTime NewStartDate { get; set; }

        [Required]
        public DateTime NewEndDate { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Rent amount must be greater than zero.")]
        public decimal NewRentAmount { get; set; }

        [Required]
        public RentFrequency RentFrequency { get; set; }

        public string? Notes { get; set; }
    }
}