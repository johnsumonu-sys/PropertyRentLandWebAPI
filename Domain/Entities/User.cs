using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class User : BaseEntity
    {


        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }
        public string HashSalt { get; set; }
        public string? Address { get; set; }
        public Gender Gender { get; set; }

        public string? PhoneNumber { get; set; }

        public UserRole Role { get; set; }



        public User(string firstName, string lastName, string email, string passwordHash, string hashSalt, string? address, Gender gender, string phoneNumber, UserRole role)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;
            HashSalt = hashSalt;
            Address = address;
            Gender = gender;
            PhoneNumber = phoneNumber;
            Role = role;
        }

        public User(string firstName, string lastName, string email, string passwordHash, string hashSalt)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;
            HashSalt = hashSalt;
            Role = UserRole.GUEST;
           
           
        }


    }
}

