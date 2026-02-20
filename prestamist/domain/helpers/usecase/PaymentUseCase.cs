using prestamist.data.models;
using prestamist.data.models.enums;
using prestamist.domain.exception;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.domain.helpers.usecase
{
    public class PaymentUseCase
    {

        public static PaymentResult ApplyPayment(List<Installment> installments, decimal amount)
        {
            decimal rest = amount;
            decimal balance = 0m;
            int i = 0;

            installments = installments.OrderBy(x => x.DueDate).ToList();

            List<Installment> updatedInstallments = new();
            List<AppliedInstallmentPayment> appliedInstallments = new();

            decimal totalPending = installments.Sum(x => x.Pending) + installments.Sum(x => x.InterestAmount);
            if (amount >= totalPending)
            {
                foreach (Installment installment in installments)
                {
                    appliedInstallments.Add(new AppliedInstallmentPayment(
                        installment.Id,
                        installment.InterestAmount,
                        installment.Pending
                    ));

                    installment.Pending = 0m;
                    installment.InterestAmount = 0m;
                    installment.Status = InstallmentStatus.PAID;
                    updatedInstallments.Add(installment);
                }
            }
            else
            {
                while (rest > 0 && i < installments.Count)
                {
                    var inst = installments[i];
                    var applied = new AppliedInstallmentPayment(inst.Id, 0m, 0m);

                    var interestPaid = Math.Min(rest, inst.InterestAmount);
                    inst.InterestAmount -= interestPaid;
                    rest -= interestPaid;
                    applied.InterestPaid = interestPaid;

                    var principalPaid = Math.Min(rest, inst.Pending);
                    inst.Pending -= principalPaid;
                    rest -= principalPaid;
                    applied.PrincipalPaid = principalPaid;

                    inst.Status = (inst.InterestAmount + inst.Pending) > 0 
                        ? data.models.enums.InstallmentStatus.PARTIAL 
                        : data.models.enums.InstallmentStatus.PAID;

                    updatedInstallments.Add(inst);
                    appliedInstallments.Add(applied);

                    i++;
                }
            }
            return new PaymentResult(updatedInstallments, appliedInstallments, balance);
        }

      //  public static 

    }
}
