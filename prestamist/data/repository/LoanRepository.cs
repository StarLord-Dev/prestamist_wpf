using Microsoft.EntityFrameworkCore;
using prestamist.data.models;
using prestamist.domain.services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace prestamist.data.repository
{
    public class LoanRepository : ILoanRepository
    {

        private ITicketGenerator _ticketGenerator;

        public LoanRepository() { _ticketGenerator = new TicketGenerator(); }

        public async Task<Loan?> GetByIdAsync(int id)
        {
            using var context = new AppDbContext();
            return await context.Loans.FindAsync(id);     
        }

        public async Task<Loan?> GetByTicketAsync(string ticket)
        {
            using var context = new AppDbContext();
            return 
                await context.Loans
                    .AsNoTracking()
                    .Include(l  => l.Client)
                    .Include(l  => l.Installments)
                    .FirstOrDefaultAsync(l => l.Ticket == ticket);
        }                                                                                                                   

        public async Task SaveAsync(Loan loan)
        {
            using var context = new AppDbContext();
            if (string.IsNullOrEmpty(loan.Ticket)) loan.Ticket = await _ticketGenerator.GenerateAsync(TicketType.LOAN);
            context.Loans.Add(loan);
            await context.SaveChangesAsync();
        }
    }
}
