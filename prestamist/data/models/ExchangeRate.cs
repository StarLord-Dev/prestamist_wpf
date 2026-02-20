using prestamist.data.models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models
{
    public class ExchangeRate
    {
        public int Id { get; set; }

        public Currency FromCurrency { get; set; }
        public Currency ToCurrency { get; set; }

        public decimal Rate { get; set; }

        public DateTime Date { get; set; }
    }
}
