using System;
using System.Collections.Generic;

namespace BankApiWinforms.Data
{
    public static class DataStore
    {
        // Users in memory
        public static List<User> Users { get; } = new List<User>();

        // Accounts in memory
        public static List<Account> Accounts { get; } = new List<Account>();

        // Auto-increment IDs
        private static int nextUserId = 1;
        private static int _nextAccountNumber = 1000;

        public static List<Transaction> Transactions { get; } = new List<Transaction>();
        private static int nextTransactionId = 1;


        public static int NextAccountNumber
        {
            get { return _nextAccountNumber; }
            set { _nextAccountNumber = value; }
        }

        // Add a new user

        public static User AddUser(string fullName, string username)
        {
            var user = new User
            {
                Id = nextUserId++,
                FullName = fullName,
                Username = username
            };
            Users.Add(user);
            return user;
        }



        // Add a new account for a user
        public static Account AddAccount(User user, string accountType)
        {
            var account = new Account
            {
                AccountNumber = NextAccountNumber++,
                User = user,                 // assign the actual user object
                AccountType = accountType,
                Balance = 0m
            };

            Accounts.Add(account);
            return account;
        }


        
        public static Transaction AddTransaction(Account account, string type, decimal amount)
        {
            var transaction = new Transaction
            {
                Id = nextTransactionId++,
                AccountNumber = account.AccountNumber,
                UserName = account.User.FullName,
                Type = type,
                Amount = amount,
                Date = DateTime.Now
            };
            Transactions.Add(transaction);
            return transaction;
        }


        // Models
        
        
        
        
        public class User
        {
            public int Id { get; set; }
            public string FullName { get; set; } = "";
            public string Username { get; set; } = "";
        }

        public class Account
        {
            public int AccountNumber { get; set; }
            public User User { get; set; }       // link to the actual user
            public string AccountType { get; set; } = "";
            public decimal Balance { get; set; }
        }


        public class Transaction
        {
            public int Id { get; set; }
            public int AccountNumber { get; set; }
            public string UserName { get; set; } = "";
            public string Type { get; set; } = ""; // Deposit / Withdrawal
            public decimal Amount { get; set; }
            public DateTime Date { get; set; }
        }
    }
}
