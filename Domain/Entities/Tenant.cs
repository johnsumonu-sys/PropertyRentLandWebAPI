using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;

namespace Domain.Entities
{
    public class Tenant : User
    {
        public Tenant(string firstName, string lastName, string email, string passwordHash, string hashSalt) : base(firstName, lastName, email, passwordHash, hashSalt)
        {
            Role = UserRole.TENANT;
        }
    }
}
