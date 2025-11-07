namespace Examen1.Classes
{
    public class User
    {
        public int Id { get; init; } = -1;
        public string Name { get; init; } = "";

        public int PaymentCound 
        { 
            get 
            { 
                return App.Transactions.Where(allTransactions => allTransactions.Value.UserId == Id).Count();
            }
        }

        public int PaypalPaymentCount
        {
            get
            {
                return App.Transactions.Where(allTransactions => allTransactions.Value.UserId == Id && allTransactions.Value is CreditCardTransaction).Count();
            }
        }

        public IEnumerable<Transaction> GetTransactionWithStatus(Status status)
        {
            return App.Transactions.Values.Where(t => t.UserId == Id && t.Status == status);
        }

        public IEnumerable<Transaction> TransactionSmalllestToLargestAmount
        {
            get
            {
                return App.Transactions.Values.OrderBy(t => t.Amount).Where(t => t.UserId == Id);
            }
        }

        public IEnumerable<Transaction> Transactions
        {
            get
            {
                return App.Transactions.Values.Where(t => t.UserId == Id);
            }
        }

        public int TransactionsTotal
        {
            get
            {
                return App.Transactions.Values.Where(t => t.UserId == Id).Sum(t => t.Amount);
            }
        }

        public override string ToString()
        {
            return $"{Id} - {Name}";
        }
    }
}
