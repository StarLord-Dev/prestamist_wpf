using prestamist.data.models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models
{
    public class Payment
    {

        public int Id { get; set; }

        public string Ticket { get; set; } = null!;
        public PaymentStatus Status { get; set; }
        
        public PaymentMethod Method { get; set; }

        public Currency Currency { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal ExchangeRate { get; set; }

        public DateTime CreatedAt{ get; set; }

        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        public ICollection<PaymentInstallment> PaymentInstallments { get; set; } = new List<PaymentInstallment>();

    }
}
