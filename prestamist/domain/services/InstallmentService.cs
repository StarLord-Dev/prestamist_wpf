using prestamist.data.models;
using prestamist.data.models.enums;
using prestamist.domain.exception;
using prestamist.domain.helpers.date;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static prestamist.domain.exception.Require;

namespace prestamist.domain.services
{
    public class InstallmentService
    {

        public List<Installment> GenerateInstallments(int loanId, decimal amount, DateTime start, LoanTerm term, int count)
        {

            That(loanId > 0, "Prestamo Invalido.");
            That(amount > 0, "Monto Invalido.");
            That(count > 0, "Debe haber al menos UNA cuota.");

            List<Installment> installments = new List<Installment>();
            List<DateTime> dates = DateGenerator.GenerateInstallmentDates(start, term, count);

            decimal installmentAmount = Math.Round((amount / count), 2, MidpointRounding.ToEven);
            decimal frenchRounding = amount - (installmentAmount * count);

            for (int i = 0; i < count; i++)
            {
                decimal finalAmount = (i == (count - 1)) ? installmentAmount + frenchRounding : installmentAmount;
                installments.Add(new Installment
                {
                    Number = i + 1,
                    Amount = finalAmount,
                    Pending = finalAmount,
                    InterestAmount = 0,
                    DueDate = dates[i],
                    Status = InstallmentStatus.PENDING,
                    LoanId = loanId
                });

            }
            return installments;
    

        }

    }
}
