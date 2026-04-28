using System;

namespace Application.DTOs
{
    public class CreateLeaseDto
    {
        public Guid Id { get; set; }

        // Related Entities
        public Guid PropertyId { get; set; }
        public Guid LandlordId { get; set; }
        public Guid TenantId { get; set; }

        // Lease Information
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal RentAmount { get; set; }

        // Enum Values as Strings
        public string RentFrequency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        // Optional Lease Agreement Document
        public string? DocumentUrl { get; set; }

        // Audit Fields
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
