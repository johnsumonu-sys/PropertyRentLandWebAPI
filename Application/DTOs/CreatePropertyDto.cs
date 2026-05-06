using Domin.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class CreatePropertyDto
    {
        public string Title { get; set; }
        
        public string Description { get; set; }
        public string Location { get; set; }
        public decimal Price { get; set; }
        public PropertyType Type { get; set; }
        public Guid LandlordId { get; set; }
    }
}

