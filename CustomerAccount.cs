using System;
using System.Collections.Generic;
using System.Text;
using static Assifnment04.EF_Core.Enums;

namespace Assifnment04.EF_Core
{
    internal class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public string AccountNumber { get; set; }
        public Account? Account { get; set; }

        public OwnershipType OwnershipType { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
}
