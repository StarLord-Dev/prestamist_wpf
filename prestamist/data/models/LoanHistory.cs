using prestamist.data.models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models
{
    public class LoanHistory
    {
        public int Id { get; set; }

        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        public LoanStatus? PreviousStatus { get; set; }
        public LoanStatus NewStatus { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}
