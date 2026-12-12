using System;
using System.Collections.Generic;
using System.Text;

namespace Assifnment04.EF_Core
{
    internal class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }

        public Branch? Branch { get; set; }
    }
}
