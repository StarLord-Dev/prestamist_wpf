using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.domain.helpers.usecase
{
    public class AppliedInstallmentPayment
    {
        public int Id { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal PrincipalPaid { get; set; }

        public AppliedInstallmentPayment(int Id, decimal InteresPaid, decimal PrincipalPaid)
        {
            this.Id = Id;
            this.InterestPaid = InteresPaid;
            this.PrincipalPaid = PrincipalPaid;
        }

    }
}
