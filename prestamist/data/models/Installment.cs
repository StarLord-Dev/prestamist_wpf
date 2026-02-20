using prestamist.data.models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models
{
    public class Installment
    {

        public int Id { get; set; }

        public int Number { get; set; }

        public decimal Amount { get; set; }
        public decimal Pending { get; set; }
        public decimal InterestAmount { get; set; }

        public DateTime DueDate { get; set; }
        public InstallmentStatus Status { get; set; }

        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        public ICollection<PaymentInstallment> PaymentInstallments { get; set; } = new List<PaymentInstallment>();

    }
}
