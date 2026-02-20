using prestamist.data.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.repository
{
    public interface ILoanRepository
    {
        Task SaveAsync(Loan loan);

        Task<Loan?> GetByIdAsync(int id);

        Task<Loan?> GetByTicketAsync(string ticket);
    }
}
