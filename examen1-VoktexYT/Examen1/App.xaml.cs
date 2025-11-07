using Examen1.Classes;
using System.Windows;

namespace Examen1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static int GetNextAvailableId<T>(IDictionary<int, T> dictionary) => dictionary.Count > 0 ? dictionary.Keys.Max() + 1 : 1;


        public static Dictionary<int, User> Users { get; } = new Dictionary<int, User>()
        {
            { 1000, new User() { Id = 1000, Name = "Scrooge McDuck" } },
            { 2000, new User() { Id = 2000, Name = "Average Joe" } },
            { 3000, new User() { Id = 3000, Name = "Poor McPoor" } },
            { 4000, new User() { Id = 4000, Name = "Ubert Guertin" } },
        };

        public static Dictionary<int, Transaction> Transactions { get; } = new Dictionary<int, Transaction>()
        {
            { 10, new CashTransaction() { Id = 10, UserId = 1000, Amount = 10000, Currency = Currency.USD, Status = Status.PENDING } },
            { 20, new CreditCardTransaction() { Id = 20, UserId = 2000, Amount = 50, CardNumber = "1234 5647 8901 2345", Status = Status.UNPROCESSED } },
            { 30, new CashTransaction() { Id = 30, UserId = 1000, Amount = 50000, Currency = Currency.CAD, Status = Status.PENDING } },
            { 40, new CashTransaction() { Id = 40, UserId = 1000, Amount = 25000, Currency = Currency.EUR, Status = Status.PROCESSED } },
            { 50, new CashTransaction() { Id = 50, UserId = 2000, Amount = 100, Currency = Currency.USD, Status = Status.PENDING } },
            { 60, new CreditCardTransaction() { Id = 60, UserId = 1000, Amount = 10000, CardNumber = "1111 1111 1111 1111", Status = Status.PENDING } },
            { 70, new CashTransaction() { Id = 70, UserId = 2000, Amount = 75, Currency = Currency.CAD, Status = Status.PENDING } },
            { 80, new CashTransaction() { Id = 80, UserId = 1000, Amount = 10000, Currency = Currency.USD , Status = Status.PROCESSED} },
            { 90, new CreditCardTransaction() { Id = 90, UserId = 1000, Amount = 10000, CardNumber = "2222 2222 2222 2222", Status = Status.PENDING } },
            { 100, new CashTransaction() { Id = 100, UserId = 1000, Amount = 10000, Currency = Currency.EUR , Status = Status.UNPROCESSED} },

            { 110, new CreditCardTransaction() { Id = 110, UserId = 4000, Amount = 5000, CardNumber = "3333 3333 3333 3333", Status = Status.PENDING } },
            { 120, new CashTransaction() { Id = 120, UserId = 4000, Amount = 5000, Currency = Currency.CAD, Status = Status.PENDING } },
        };

        public int ProcessedTrasactionsTotal
        {
            get
            {
                return Transactions.Values.Where(t => t.Status == Status.PROCESSED).Sum(t => t.Amount);
            }
        }

        public IEnumerable<User> UsersWithutPayment
                    {
            get
            {
                return Users.Values.Where(u => u.PaymentCound == 0);
            }
        }

        public IEnumerable<Transaction> TransactionMoreThan1000Sorted
        {
            get
            {
                return Transactions.Values.Where(t => t.Amount > 1000).OrderByDescending(t => t.Amount);
            }
        }
    }

}
