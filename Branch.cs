using System;
using System.Collections.Generic;
using System.Text;

namespace Assifnment04.EF_Core
{
    internal class Branch
    {
        public string Code { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public int PhoneNumber { get; set; }

        public int ManagerId { get; set; }   
        public Manager? Manager { get; set; }

        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();
    }
}
