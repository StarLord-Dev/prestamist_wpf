using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.domain.services
{
    public interface ITicketGenerator
    {
        Task<string> GenerateAsync(TicketType type);
    }
}
