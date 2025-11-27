using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BudgetApp
{
    public partial class MainWindow : Window
    {
        private BudgetManager budgetManager;

        public MainWindow()
        {
            InitializeComponent();
            budgetManager = new BudgetManager();
            RefreshDataGrid();
        }

        private void AddTransaction_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(AmountTextBox.Text, out decimal amount))
            {
                var transaction = new Transaction
                {
                    Name = NameTextBox.Text,
                    Amount = amount,
                    Category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Inne",
                    Date = DatePicker.SelectedDate ?? DateTime.Now
                };
                budgetManager.AddTransaction(transaction);
                RefreshDataGrid();

                NameTextBox.Clear();
                AmountTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Niepoprawna kwota.");
            }
        }

        private void RefreshDataGrid()
        {
            TransactionDataGrid.ItemsSource = null;
            TransactionDataGrid.ItemsSource = budgetManager.Transactions;

            IncomeText.Text = $"Przychód: {budgetManager.TotalIncome():C}";
            ExpenseText.Text = $"Wydatek: {budgetManager.TotalExpense():C}";
            BalanceText.Text = $"Saldo: {budgetManager.Balance():C}";
        }
    }
}
