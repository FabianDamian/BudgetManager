using System;

namespace BudgetApp
{
    public class Transaction
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }  // dodatnie = przychód, ujemne = wydatek
        public string Category { get; set; }
        public DateTime Date { get; set; }
    }
}
