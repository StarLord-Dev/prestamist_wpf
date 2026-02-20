using Microsoft.EntityFrameworkCore;
using prestamist.data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.domain.services
{
    public class TicketGenerator : ITicketGenerator
    {
        public async Task<string> GenerateAsync(TicketType type)
        {
            using var context = new AppDbContext();

            StringBuilder sb = new StringBuilder();

            DateTime today = DateTime.Today;
            string datePart = today.ToString("ddMMyy");
            string prefix = type switch
            {
                TicketType.LOAN => "PRT",
                TicketType.PAYMENT => "PAY",
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            }; 
            sb.Append(prefix);
            sb.Append("-");
            sb.Append(datePart);

            string? lastTicket = type switch
            {
                TicketType.LOAN => await context.Loans
                .AsNoTracking()
                .Where(l => l.Ticket.StartsWith(sb.ToString()))
                .OrderByDescending(l => l.Ticket)
                .Select(l => l.Ticket)
                .FirstOrDefaultAsync(),

                TicketType.PAYMENT => await context.Payments
               .AsNoTracking()
               .Where(p => p.Ticket.StartsWith(sb.ToString()))
               .OrderByDescending(l => l.Ticket)
               .Select(p => p.Ticket)
               .FirstOrDefaultAsync(),
               _ => null
            };

            int nextNumber = 1;

            if (lastTicket != null)
            {
                var parts = lastTicket.Split('-');
                nextNumber = int.Parse(parts[^1]) + 1;
            }

            sb.Append("-");
            sb.Append($"{nextNumber:D6}");

            return sb.ToString();

        }
    }
}
