namespace Examen1.Classes
{
    public abstract class Transaction
    {
        required public int Id = -1;
        required public int UserId = -1;
        required public int Amount = 0;
        required public Status Status = Status.UNPROCESSED;

        public User? User => App.Users[Id];

        public override string ToString() => $"Transaction Id: {Id}, User Id: {UserId}, Amount: {Amount}";
    }
}
