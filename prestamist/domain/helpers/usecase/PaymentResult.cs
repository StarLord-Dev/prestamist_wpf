using prestamist.data.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.domain.helpers.usecase
{
    public record PaymentResult(List<Installment> Installments, List<AppliedInstallmentPayment> AppliedInstallments, decimal CreditBalance);
}
