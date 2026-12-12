using System;
using System.Collections.Generic;
using System.Text;
using static Assifnment04.EF_Core.Enums;

namespace Assifnment04.EF_Core
{
    internal class Account
    {
        public string AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        public string BranchCode { get; set; }
        public Branch? Branch { get; set; }

        public ICollection<CustomerAccount> Customers { get; set; } = new HashSet<CustomerAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
    }
}
