using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BudgetApp
{
    public class BudgetManager
    {
        private const string FilePath = "transactions.json";
        public List<Transaction> Transactions { get; private set; }

        public BudgetManager()
        {
            LoadTransactions();
        }

        public void AddTransaction(Transaction transaction)
        {
            Transactions.Add(transaction);
            SaveTransactions();
        }

        public decimal TotalIncome() => Transactions.Where(t => t.Amount > 0).Sum(t => t.Amount);
        public decimal TotalExpense() => Transactions.Where(t => t.Amount < 0).Sum(t => t.Amount);
        public decimal Balance() => TotalIncome() + TotalExpense();

        public void SaveTransactions()
        {
            string json = JsonSerializer.Serialize(Transactions);
            File.WriteAllText(FilePath, json);
        }

        public void LoadTransactions()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                Transactions = JsonSerializer.Deserialize<List<Transaction>>(json) ?? new List<Transaction>();
            }
            else
            {
                Transactions = new List<Transaction>();
            }
        }
    }
}
