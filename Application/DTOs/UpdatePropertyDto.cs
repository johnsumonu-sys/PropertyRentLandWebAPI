using Domain.Enums;
using Domin.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Property
{
    public class UpdatePropertyDto
    {
        [Required]
        public Guid Id { get; set; }

        [StringLength(200, ErrorMessage = "Property title cannot exceed 200 characters.")]
        public string? Title { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }

        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string? Address { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Rent amount must be greater than or equal to zero.")]
        public decimal? RentAmount { get; set; }

        [Range(0, 100, ErrorMessage = "Number of bedrooms must be between 0 and 100.")]
        public int? NumberOfBedrooms { get; set; }

        [Range(0, 100, ErrorMessage = "Number of bathrooms must be between 0 and 100.")]
        public int? NumberOfBathrooms { get; set; }

        public PropertyType? PropertyType { get; set; }

        public PropertyStatus? Status { get; set; }

        public bool? IsAvailable { get; set; }

        [StringLength(100, ErrorMessage = "City name cannot exceed 100 characters.")]
        public string? City { get; set; }

        [StringLength(100, ErrorMessage = "State name cannot exceed 100 characters.")]
        public string? State { get; set; }

        [StringLength(100, ErrorMessage = "Country name cannot exceed 100 characters.")]
        public string? Country { get; set; }

        [StringLength(20, ErrorMessage = "Postal code cannot exceed 20 characters.")]
        public string? PostalCode { get; set; }

        public DateTime? LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
