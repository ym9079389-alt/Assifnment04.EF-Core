using Microsoft.EntityFrameworkCore;
using static Assifnment04.EF_Core.Enums;

namespace Assifnment04.EF_Core;

internal class Program
{
    static void Main(string[] args)
    {
        var db = new BankDbContext();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("  National Bank - Management");
            Console.WriteLine("========================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("----------------------------------------");
            Console.Write("  Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Please enter a number from the menu.");
            }
            else if (choice == 0)
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else
            {
                try
                {
                    if (choice == 1) AddCustomer();
                    else if (choice == 2) OpenAccount();
                    else if (choice == 3) UpdateAccountStatus();
                    else if (choice == 4) RemoveAccountFromCustomer();
                    else if (choice == 5) ListCustomers();
                    else Console.WriteLine("Invalid choice, pick a number from 0 to 5.");
                }
                catch (Exception ex)
                {
                    Exception? error = ex;
                    while (error != null)
                    {
                        Console.WriteLine("Error: " + error.Message);
                        error = error.InnerException;
                    }
                }

            }

            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }
    }

    static void AddCustomer()
    {
        using var db = new BankDbContext();

        Console.WriteLine();
        Console.WriteLine("--- Add New Customer ---");

        string fullName = "";
        while (fullName == "")
        {
            Console.Write("Full Name: ");
            fullName = Console.ReadLine();
            if (fullName == "")
                Console.WriteLine("Full name cannot be empty.");
        }

        string nationalId = "";
        while (nationalId == "")
        {
            Console.Write("National ID: ");
            nationalId = Console.ReadLine();
            if (nationalId == "" || !nationalId.All(char.IsDigit))
            {
                Console.WriteLine("National ID must contain digits only.");
                nationalId = "";
            }
            else if (db.Customers.Any(c => c.NationalId == nationalId))
            {
                Console.WriteLine("  A customer with this National ID already exists.");
                nationalId = "";
            }
        }

        DateTime dateOfBirth;
        Console.Write("Date of Birth: (yyyy-MM-dd) ");
        while (!DateTime.TryParse(Console.ReadLine(), out dateOfBirth) || dateOfBirth > DateTime.Today)
        {
            Console.WriteLine("  Enter a valid past date like 2000-01-25.");
            Console.Write("Date of Birth  : (yyyy-MM-dd) ");
        }

        string email = "";
        while (email == "")
        {
            Console.Write("Email: ");
            email = Console.ReadLine();
            if (!email.Contains("@") || !email.Contains("."))
            {
                Console.WriteLine("  Enter a valid email like name@mail.com.");
                email = "";
            }
        }

        string phone = "";
        while (phone == "")
        {
            Console.Write("Phone: ");
            phone = Console.ReadLine()?.Trim() ?? "";
            if (phone.Length != 11 || !phone.All(char.IsDigit))
            {
                Console.WriteLine("  Phone must be exactly 11 digits.");
                phone = "";
            }
        }

        string address = "";
        while (address == "")
        {
            Console.Write("Address: ");
            address = Console.ReadLine();
            if (address == "" || address.Length > 100)
            {
                Console.WriteLine("Address cannot be empty and must be less than 100 characters.");
                address = "";
            }
        }

        Console.WriteLine("Customer Type:");
        Console.WriteLine("  1) Individual");
        Console.WriteLine("  2) Business");
        Console.Write("  Choice: ");
        int typeChoice;
        while (!int.TryParse(Console.ReadLine(), out typeChoice) || typeChoice < 1 || typeChoice > 2)
        {
            Console.WriteLine("  Please enter 1 or 2.");
            Console.Write("  Choice: ");
        }

        Customer customer = new Customer
        {
           FullName = fullName,
           NationalId = nationalId,
           DateOfBirth = dateOfBirth,
           Email = email,
           PhoneNumber = phone,
           Address = address,
           CustomerType = (CustomerType)typeChoice
        };
        

        db.Customers.Add(customer);
        db.SaveChanges();

        Console.WriteLine();
        Console.WriteLine("Customer created successfully. CustomerId = " + customer.Id);
    }
    static void OpenAccount()
    {
        using var db = new BankDbContext();

        Console.WriteLine();
        Console.WriteLine("--- Open New Account ---");

        string accountNumber = "";
        while (accountNumber == "")
        {
            Console.Write("Account Number : ");
            accountNumber = Console.ReadLine();
            if (accountNumber == "" || accountNumber.Length > 20)
            {
                Console.WriteLine("  Account number is required (max 20 characters).");
                accountNumber = "";
            }
        }

        Console.WriteLine("Account Type:");
        Console.WriteLine("  1) Savings");
        Console.WriteLine("  2) Current");
        Console.WriteLine("  3) Business");
        int accountTypeChoice;
        Console.Write("  Choice: ");
        while (!int.TryParse(Console.ReadLine(), out accountTypeChoice) || accountTypeChoice < 1 || accountTypeChoice > 3)
        {
            Console.WriteLine("  Please enter 1, 2 or 3.");
            Console.Write("  Choice: ");
        }

        string branchCode = "";
        while (branchCode == "")
        {
            Console.Write("Branch Code    : ");
            branchCode = Console.ReadLine();
            if (branchCode == "")
                Console.WriteLine("  Branch code cannot be empty.");
        }

        int customerId;
        Console.Write("Customer Id : ");
        while (!int.TryParse(Console.ReadLine(), out customerId))
        {
            Console.WriteLine("  Please enter a valid number.");
            Console.Write("Customer I   : ");
        }

        Console.WriteLine("Ownership Role:");
        Console.WriteLine("  1) Primary");
        Console.WriteLine("  2) CoHolder");
        int roleChoice;
        Console.Write("  Choice: ");
        while (!int.TryParse(Console.ReadLine(), out roleChoice) || roleChoice < 1 || roleChoice > 2)
        {
            Console.WriteLine("  Please enter 1 or 2.");
            Console.Write("  Choice: ");
        }
        OwnershipType role = (OwnershipType)roleChoice;

        Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

        Branch? branch = db.Branches.FirstOrDefault(b => b.Code == branchCode);
        if (branch == null)
        {
            Console.WriteLine($"Branch '{branchCode}' does not exist.");
            return;
        }

        Customer? customer = db.Customers.FirstOrDefault(c => c.Id == customerId);
        if (customer == null)
        {
            Console.WriteLine($"Customer #{customerId} does not exist.");
            return;
        }

        Account? account = db.Accounts
            .Include(a => a.Customers)
            .FirstOrDefault(a => a.AccountNumber == accountNumber);

        bool isNewAccount = (account == null);

        if (account == null)
        {
            account = new Account();
            account.AccountNumber = accountNumber;
            account.AccountType = (AccountType)accountTypeChoice;
            account.BranchCode = branch.Code;
            account.CurrentBalance = 0;
            account.OpeningDate = DateTime.Today;
            db.Accounts.Add(account);
        }
        else
        {
            if (account.Customers.Any(ca => ca.CustomerId == customerId))
            {
                Console.WriteLine($"Customer #{customerId} already owns account '{account.AccountNumber}'.");
                return;
            }
            if (role == OwnershipType.Primary && account.Customers.Any(ca => ca.OwnershipType == OwnershipType.Primary))
            {
                Console.WriteLine($"Account '{account.AccountNumber}' already has a Primary owner.");
                return;
            }
        }

        CustomerAccount link = new CustomerAccount
        {
            CustomerId = customerId,
            AccountNumber = account.AccountNumber,
            OwnershipType = role,
            OwnershipStartDate = DateTime.Today,
            AccountStatus = AccountStatus.Active
        };

        db.SaveChanges();

        if (isNewAccount)
            Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.");
        else
            Console.WriteLine($"Existing account '{accountNumber}' linked to customer {customerId} as {role} owner.");
    }
    static void UpdateAccountStatus()
    {
        using var db = new BankDbContext();

        Console.WriteLine("--- Update Account Status ---");

        string accountNumber = "";
        while (accountNumber == "")
        {
            Console.Write("Account Number : ");
            accountNumber = Console.ReadLine();
            if (accountNumber == "")
                Console.WriteLine("  Account number cannot be empty.");
        }

        int customerId;
        Console.Write("Customer Id : ");
        while (!int.TryParse(Console.ReadLine(), out customerId))
        {
            Console.WriteLine("Please enter a valid number.");
            Console.Write("Customer Id : ");
        }

        CustomerAccount? link = db.CustomerAccounts
                                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

        if (link == null)
        {
            Console.WriteLine("No ownership link found for this account and customer.");
            return;
        }

        Console.WriteLine("New Status:");
        Console.WriteLine("  1) Active");
        Console.WriteLine("  2) Closed");
        int statusChoice;
        Console.Write("  Choice: ");
        while (!int.TryParse(Console.ReadLine(), out statusChoice) || statusChoice < 1 || statusChoice > 2)
        {
            Console.WriteLine("  Please enter 1 or 2.");
            Console.Write("  Choice: ");
        }

        link.AccountStatus = (AccountStatus)statusChoice;
        db.SaveChanges();

        Console.WriteLine("Status updated to " + link.AccountStatus + ".");
    }
    static void RemoveAccountFromCustomer()
    {
        using var db = new BankDbContext();

        Console.WriteLine("--- Remove Account From Customer ---");

        string accountNumber = "";
        while (accountNumber == "")
        {
            Console.Write("Account Number : ");
            accountNumber = Console.ReadLine();
            if (accountNumber == "" || accountNumber.Length > 20)
                Console.WriteLine("  Account number cannot be empty or exceed 20 characters.");
        }

        int customerId;
        Console.Write("Customer Id : ");
        while (!int.TryParse(Console.ReadLine(), out customerId))
        {
            Console.WriteLine("  Please enter a valid number.");
            Console.Write("Customer Id : ");
        }

        CustomerAccount? link = db.CustomerAccounts
            .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

        if (link == null)
        {
            Console.WriteLine("No ownership link found for this account and customer.");
            return;
        }

        db.CustomerAccounts.Remove(link);
        db.SaveChanges();

        Console.WriteLine("Ownership link deleted.");
    }
    static void ListCustomers()
    {
        using var db = new BankDbContext();

        Console.WriteLine("--- All Customers ---");

        var customers = db.Customers
            .Include(c => c.Accounts)
            .ThenInclude(ca => ca.Account)
            .ThenInclude(a => a!.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("(no customers yet)");
            return;
        }

        foreach (Customer c in customers)
        {
            Console.WriteLine($"#{c.Id} {c.FullName} ({c.CustomerType})");

            if (c.Accounts.Count == 0)
            {
                Console.WriteLine("(no accounts)");
            }

            foreach (CustomerAccount ca in c.Accounts)
            {
                Account a = ca.Account!;
                Console.WriteLine($"   {a.AccountNumber,-10} {a.AccountType,-9} Balance: {a.CurrentBalance,10:N2}  {ca.OwnershipType,-9} {ca.AccountStatus,-7} @ {a.Branch?.Name}");
            }
        }
    }
}