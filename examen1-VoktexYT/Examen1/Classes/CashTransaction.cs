using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen1.Classes
{
    public class CashTransaction : Transaction
    {
        public Currency Currency { get; set; } = Currency.None;

        public override string ToString()
        {
            return $"{base.ToString()} {Currency}";
        }
    }
}
