using System;
using System.Collections.Generic;
using System.Text;
using static Assifnment04.EF_Core.Enums;

namespace Assifnment04.EF_Core
{
    internal class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public CustomerType CustomerType { get; set; }

        public ICollection<CustomerAccount> Accounts { get; set; } = new HashSet<CustomerAccount>();
    }
}
