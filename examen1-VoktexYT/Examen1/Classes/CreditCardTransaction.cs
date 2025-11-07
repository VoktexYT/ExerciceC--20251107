using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen1.Classes
{
    public class CreditCardTransaction : Transaction
    {
        public string CardNumber { get; set; } = "";

        public override string ToString()
        {
            return $"{base.ToString()} Card : {CardNumber}";
        }
    }
}
