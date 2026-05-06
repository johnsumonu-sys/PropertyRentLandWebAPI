using Domin.Entities;
using System;
using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class Landlord : User
    {
        public Landlord(string firstName, string lastName, string email, string passwordHash, string hashSalt) : base(firstName, lastName, email, passwordHash, hashSalt)
        {
            Role = UserRole.LANDLORD;
        }
    }
        

        
}
