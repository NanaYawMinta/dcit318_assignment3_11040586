using System;
using System.Collections.Generic;

namespace FinanceApp
{
    // a) Record for Transaction
    public readonly record struct Transaction(int Id, DateTime Date, decimal Amount, string Category);

    // b) Interface for processing
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }

    // c) Concrete processors
    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[BankTransfer] Processing {transaction.Amount:C} for '{transaction.Category}' on {transaction.Date:d} (TxId: {transaction.Id})");
        }
    }

    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[MobileMoney] Sent {transaction.Amount:C} for '{transaction.Category}' on {transaction.Date:d} (TxId: {transaction.Id})");
        }
    }

    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[CryptoWallet] Transferred {transaction.Amount:C} for '{transaction.Category}' on {transaction.Date:d} (TxId: {transaction.Id})");
        }
    }

    // d) Base Account
    public class Account
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public virtual void ApplyTransaction(Transaction transaction)
        {
            Balance -= transaction.Amount;
            Console.WriteLine($"[Account] Deducted {transaction.Amount:C}. New balance: {Balance:C}");
        }
    }

    // e) Sealed SavingsAccount
    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance) { }

        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds");
                return;
            }
            Balance -= transaction.Amount;
            Console.WriteLine($"[SavingsAccount] Applied {transaction.Amount:C}. Updated balance: {Balance:C}");
        }
    }

    // f) FinanceApp
    public class Program
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {
            var account = new SavingsAccount("SA-001", 1000m);

            var t1 = new Transaction(1, DateTime.Today, 120m, "Groceries");
            var t2 = new Transaction(2, DateTime.Today, 250m, "Utilities");
            var t3 = new Transaction(3, DateTime.Today, 150m, "Entertainment");

            ITransactionProcessor p1 = new MobileMoneyProcessor();
            ITransactionProcessor p2 = new BankTransferProcessor();
            ITransactionProcessor p3 = new CryptoWalletProcessor();

            p1.Process(t1);
            p2.Process(t2);
            p3.Process(t3);

            account.ApplyTransaction(t1);
            account.ApplyTransaction(t2);
            account.ApplyTransaction(t3);

            _transactions.AddRange(new[] { t1, t2, t3 });

            Console.WriteLine($"Total transactions recorded: {_transactions.Count}");
        }

        public static void Main()
        {
            new Program().Run();
        }
    }
}
