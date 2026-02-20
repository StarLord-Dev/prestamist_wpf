using prestamist.data.models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models
{
    public class PaymentInstallment
    {

        public int PaymentId { get; set; }
        public Payment Payment { get; set; } = null!;

        public int InstallmentId { get; set; }
        public Installment Installment { get; set; } = null!;

        public decimal AmountInterestAplied { get; set; }
        public decimal AmountPrincipalAplied { get; set; }

    }
}
