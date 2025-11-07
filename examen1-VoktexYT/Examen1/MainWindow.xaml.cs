using Examen1.Classes;
using System.Windows;
using System.Windows.Controls;

namespace Examen1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private User? SelectedUser
        {
            get
            {
                string? selectUser = ComboBoxUsers.SelectedItem.ToString();

                foreach (var user in App.Users)
                {
                    if (user.Value.Name == selectUser)
                    {
                        return user.Value;
                    }
                }

                return null;
            }
        }

        private Transaction? SelectedTransaction
        {
            get
            {
                string? selectTransaction = ListViewTransactions.SelectedItem?.ToString();

                if (selectTransaction == null)
                    return null;

                int selectTransactionId = int.Parse(
                    selectTransaction.Split(",")[0].Replace(" ", "").Split(":")[1]
                );

                foreach (var transaction in App.Transactions)
                {
                    if (transaction.Value.Id == selectTransactionId)
                    {
                        return transaction.Value;
                    }
                }

                return null;
            }

        }

        public Currency? SelectedCurrency
        {
            get
            {
                string? selectedCurrency = ComboBoxCurrency.SelectedItem?.ToString();

                if (selectedCurrency == null)
                    return null;

                Dictionary<string, Currency> currencyMap = new Dictionary<string, Currency>
                {
                    { "None", Currency.None },
                    { "USD", Currency.USD },
                    { "CAD", Currency.CAD },
                    { "EUR", Currency.EUR }
                };

                if (currencyMap.ContainsKey(selectedCurrency))
                {
                    return currencyMap[selectedCurrency];
                }

                return null;
            }

        }

        public MainWindow()
        {
            InitializeComponent();

            foreach (var user in App.Users.Values)
            {
                ComboBoxUsers.Items.Add(user.Name);
            }

            foreach (var currency in Enum.GetNames(typeof(Currency)))
            {
                ComboBoxCurrency.Items.Add(currency);
            }

            if (ComboBoxUsers.Items.Count > 0)
            {
                ComboBoxUsers.SelectedIndex = 0;
            }

            if (ComboBoxCurrency.Items.Count > 0)
            {
                ComboBoxCurrency.SelectedIndex = 0;
            }
        }

        private void ComboBoxUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListViewTransactions.Items.Clear();
            TextBoxTransactionTotal.Text = "";

            var selectedUser = SelectedUser;
            if (selectedUser == null)
                return;

            foreach (var transaction in selectedUser.Transactions)
            {
                ListViewTransactions.Items.Add(transaction);
            }

            if (ListViewTransactions.Items.Count > 0)
            {
                ListViewTransactions.SelectedIndex = 0;
            }

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            var selecteduser = SelectedUser;
            if (selecteduser == null)
                return;

            TextBoxTransactionTotal.Text = selecteduser.TransactionsTotal.ToString();
        }

        private void ListViewTransactions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTransaction = SelectedTransaction;
            if (selectedTransaction == null)
            {
                TextBoxAmount.Text = "";
                TextBoxCreditCardNumber.Text = "";
                ComboBoxCurrency.SelectedItem = Currency.None;
                return;
            }

            TextBoxAmount.Text = selectedTransaction.Amount.ToString();

            int idx = 0;
            foreach (var curr in Enum.GetNames(typeof(Currency)))
            {
                if (selectedTransaction is CashTransaction cashTrans && cashTrans.Currency.ToString() == curr)
                {
                    ComboBoxCurrency.SelectedIndex = idx;
                    break;
                }

                idx++;
            }

            if (selectedTransaction is CashTransaction cashTransaction)
            {
                ComboBoxCurrency.SelectedItem = cashTransaction.Currency;
                TextBoxCreditCardNumber.Text = "";
            }
            else if (selectedTransaction is CreditCardTransaction creditCardTransaction)
            {
                TextBoxCreditCardNumber.Text = creditCardTransaction.CardNumber;
            }
            else
            {
                TextBoxCreditCardNumber.Text = "";
            }

            this.UpdateTotal();
        }

        private void TextBoxAmount_TextChanged(object sender, TextChangedEventArgs e)
        {

            var selectedTransaction = SelectedTransaction;
            if (selectedTransaction == null)
                return;

            ListViewTransactions.Items.Refresh();
        }

        private void ComboBoxCurrency_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTransaction = SelectedTransaction;
            if (selectedTransaction is CashTransaction cashTransaction)
            {
                if (SelectedCurrency != null && SelectedCurrency is Currency currency)
                {
                    cashTransaction.Currency = currency;
                }
            }
            ListViewTransactions.Items.Refresh();
        }

        private void TextBoxCreditCardNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            var selectedTransaction = SelectedTransaction;
            if (selectedTransaction is CreditCardTransaction creditCardTransaction)
            {
                creditCardTransaction.CardNumber = TextBoxCreditCardNumber.Text;
            }

            ListViewTransactions.Items.Refresh();
        }

        private void ButtonDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var userToDelete = SelectedUser;

            if (userToDelete == null)
                return;

            var transactions = userToDelete.Transactions;
            var transactionCount = transactions.Count();

            foreach (var transaction in transactions)
            {
                App.Transactions.Remove(transaction.Id);
            }

            App.Users.Remove(userToDelete.Id);


            if (ComboBoxUsers.Items.Count == 1)
            {
                ListViewTransactions.Items.Clear();
                TextBoxTransactionTotal.Text = "";
                TextBoxAmount.Text = "";
                TextBoxCreditCardNumber.Text = "";
                ComboBoxCurrency.SelectedItem = Currency.None;

                string userDelete = userToDelete.Name;
                ComboBoxUsers.Items.Add("None");
                ComboBoxUsers.SelectedIndex = 1;
                ComboBoxUsers.Items.Remove(userDelete);
                return;
            }

            ComboBoxUsers.SelectedIndex = 1;
            ComboBoxUsers.Items.Remove(userToDelete.Name);

            ListViewTransactions.Items.Refresh();

            MessageBox.Show($"User {userToDelete.Name} has been deleted including {transactionCount} transactions.");
        }

        private void ButtonRefundTransaction_Click(object sender, RoutedEventArgs e)
        {
            var selectedTransaction = SelectedTransaction;
            if (selectedTransaction == null)
                return;

            App.Transactions.Remove(selectedTransaction.Id);

            ListViewTransactions.Items.Remove(selectedTransaction);

            UpdateTotal();

            MessageBox.Show($"Transaction has been refunded for an amount of {selectedTransaction.Amount}");
        }

        private void ButtonAddCreditCardTransaction_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
                return;

            if (int.TryParse(TextBoxAmount.Text, out int amount))
            {
                CreditCardTransaction transaction = new()
                {
                    Id = App.Transactions.Count + 1,
                    UserId = SelectedUser.Id,
                    Amount = amount,
                    CardNumber = TextBoxCreditCardNumber.Text
                };

                AddTransaction(transaction);

            }
        }

        private void ButtonAddCashTransaction_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
                return;

            if (int.TryParse(TextBoxAmount.Text, out int amount))
            {
                CashTransaction transaction = new()
                {
                    Id = App.Transactions.Count + 1,
                    UserId = SelectedUser.Id,
                    Amount = amount,
                    Currency = SelectedCurrency ?? Currency.None
                };

                AddTransaction(transaction);
            }
        }

        private void AddTransaction(Transaction transaction)
        {
            App.Transactions[transaction.Id] = transaction;
            ListViewTransactions.Items.Add(transaction);
        }
    }
}