using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.ConsoleUI.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
