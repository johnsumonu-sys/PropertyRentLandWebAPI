using Domain.Entities;
using Domin.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domin.Entities
{
    public class Property : BaseEntity
    {
    public Guid Id {get; set;}
    public string Title {get; set;} // "A Mini Flat at Ijaiye 
    
    public string Description {get; set;}   
    public string Location {get; set;} // City or area
    public string Address {get; set;} // Full address
    public decimal RentAmount {get; set;}
    public PropertyType Type {get; set;}
    public PropertyStatus Status { get; set; } = PropertyStatus.Available;

    public Guid Landlord { get; set;} 
    
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;



    }
}
