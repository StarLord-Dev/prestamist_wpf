using Microsoft.EntityFrameworkCore;
using prestamist.data.models;
using prestamist.data.models.enums;
using prestamist.domain.exception;
using prestamist.domain.helpers.usecase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.repository
{
    public class PaymentRepository : IPaymentRepository
    {
        public async Task CancellPaymentAsync(int id)
        {

            Require.That(id > 0, "El ID debe ser mayor a 0.");

            using var context = new AppDbContext();
            
            var pay = await context.Payments.FirstOrDefaultAsync(x => x.Id == id) 
                ?? throw new ArgumentNullException("Pago no encontrado.");

            pay.Status = PaymentStatus.CANCELLED;   

            await context.SaveChangesAsync();
        }

        public async Task<Payment?> GetPaymentByIdAsync(int id)
        {
            using var context = new AppDbContext();
                return await context.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Payment?> GetPaymentByTicketAsync(string ticket)
        {
            using ( var context = new AppDbContext())
            {
                return await context.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.Ticket == ticket);
            }    
        }

        public async Task<List<Payment>?> GetPaymentsByLoanAsync(int loanId)
        {
            using var context = new AppDbContext();

            return await context.Payments.AsNoTracking().Where(x => x.LoanId == loanId).ToListAsync();
        }

        public async Task SaveAsync(Payment payment)
        {
            using var context = new AppDbContext();
            
            await context.Payments.AddAsync(payment);
            

            var loanInstallments = await 
                context.Installments
                .Where(x => x.LoanId == payment.LoanId && (x.Status == InstallmentStatus.PENDING || x.Status == InstallmentStatus.PARTIAL))
                .ToListAsync();

            var result = PaymentUseCase.ApplyPayment(loanInstallments, payment.PaidAmount);

            context.Installments.UpdateRange(result.Installments);

            await context.SaveChangesAsync();

            List<PaymentInstallment> paymentInstallments = new();
            foreach (var installment in result.AppliedInstallments)
            {
                paymentInstallments.Add(new PaymentInstallment
                {
                    PaymentId = payment.Id, 
                    InstallmentId = installment.Id,
                    AmountInterestAplied = installment.InterestPaid,
                    AmountPrincipalAplied = installment.PrincipalPaid
                });                   
            }

            await context.PaymentInstallments.AddRangeAsync(paymentInstallments);
            await context.SaveChangesAsync();

        }
    }
}
