using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Assifnment04.EF_Core
{
    internal class SeedData : ISeedData
    {
        public static void Apply(ModelBuilder mb)
        {
            mb.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Hassan Mahmoud", Email = "hassan.mahmoud@nationalbank.com", PhoneNumber = 01113370769, HireDate = new DateTime(2015, 3, 1) },
                new Manager { Id = 2, FullName = "Mona Adel", Email = "mona.adel@nationalbank.com", PhoneNumber = 01002223334, HireDate = new DateTime(2018, 7, 15) },
                new Manager { Id = 3, FullName = "Karim Samir", Email = "karim.samir@nationalbank.com", PhoneNumber = 01003334445, HireDate = new DateTime(2020, 1, 10) });

            mb.Entity<Branch>().HasData(
                new Branch { Code = "101", Name = "Cairo Branch", Address = "12 Tahrir Square, Cairo", PhoneNumber = 0227951111, ManagerId = 1 },
                new Branch { Code = "102", Name = "Alexandria Branch", Address = "45 Corniche Road, Alexandria", PhoneNumber = 01146818023, ManagerId = 2 },
                new Branch { Code = "103", Name = "PortSaid Branch", Address = "8 Palestine Street, Port Said", PhoneNumber = 0266323333, ManagerId = 3 });
        }
    }
}
