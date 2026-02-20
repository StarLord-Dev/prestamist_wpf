using prestamist.data.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.repository
{
    public interface IPaymentRepository
    {
        Task<List<Payment>?> GetPaymentsByLoanAsync(int loanId);
        Task<Payment?> GetPaymentByTicketAsync(string ticket);
        Task<Payment?> GetPaymentByIdAsync(int id);

        Task SaveAsync(Payment payment);
        Task CancellPaymentAsync(int id);

    }
}
